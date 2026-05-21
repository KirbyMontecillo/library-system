using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LibrarySystem
{
    public static class DatabaseHelper
    {
        private static string activeConnectionString = "";

        public static string GetConnectionString()
        {
            if (!string.IsNullOrEmpty(activeConnectionString))
            {
                return activeConnectionString;
            }

            // List of common local server instances to test
            string[] servers = {
                @".\SQLEXPRESS",
                @".\SQLEXPRESS01",
                @"(localdb)\MSSQLLocalDB"
            };

            foreach (var server in servers)
            {
                string testMasterString = $"Server={server};Database=master;Integrated Security=True;TrustServerCertificate=True;Connection Timeout=3;";
                try
                {
                    using (SqlConnection conn = new SqlConnection(testMasterString))
                    {
                        conn.Open(); // If it opens successfully, we found our active server!
                        activeConnectionString = $"Server={server};Database=LibrarySystemDB;Integrated Security=True;TrustServerCertificate=True;";
                        return activeConnectionString;
                    }
                }
                catch
                {
                    // Fallback to next server
                }
            }

            // Default fallback connection string
            activeConnectionString = @"Server=.\SQLEXPRESS;Database=LibrarySystemDB;Integrated Security=True;TrustServerCertificate=True;";
            return activeConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString());
        }

        public static void InitializeDatabase()
        {
            try
            {
                string connStr = GetConnectionString();
                
                // Extract Server configuration from string
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);
                string server = builder.DataSource;
                
                string masterConnStr = $"Server={server};Database=master;Integrated Security=True;TrustServerCertificate=True;";

                // 1. Create Database if not exists
                using (SqlConnection masterConn = new SqlConnection(masterConnStr))
                {
                    masterConn.Open();
                    string checkDbSql = "SELECT database_id FROM sys.databases WHERE name = 'LibrarySystemDB'";
                    using (SqlCommand checkCmd = new SqlCommand(checkDbSql, masterConn))
                    {
                        var result = checkCmd.ExecuteScalar();
                        if (result == null)
                        {
                            string createDbSql = "CREATE DATABASE LibrarySystemDB";
                            using (SqlCommand createCmd = new SqlCommand(createDbSql, masterConn))
                            {
                                createCmd.ExecuteNonQuery();
                            }
                        }
                    }
                }

                // 2. Create tables and seed initial data
                using (SqlConnection conn = GetConnection())
                {
                    conn.Open();

                    // If old table structure exists with accession_number, drop tblTransaction first, then book
                    string checkMigration = @"
                        IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[book]') AND name = 'accession_number')
                        BEGIN
                            IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblTransaction]') AND type in (N'U'))
                                DROP TABLE [dbo].[tblTransaction];
                            IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[book]') AND type in (N'U'))
                                DROP TABLE [dbo].[book];
                        END";
                    using (SqlCommand migrationCmd = new SqlCommand(checkMigration, conn))
                    {
                        migrationCmd.ExecuteNonQuery();
                    }

                    // Create book table
                    string createBookTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[book]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[book] (
                                [book_id] VARCHAR(50) NOT NULL PRIMARY KEY,
                                [title] VARCHAR(255) NOT NULL,
                                [author] VARCHAR(255) NOT NULL
                            )
                        END";
                    using (SqlCommand cmd = new SqlCommand(createBookTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Create borrowerid table
                    string createBorrowerTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[borrowerid]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[borrowerid] (
                                [borrowerid] VARCHAR(50) NOT NULL PRIMARY KEY,
                                [name] VARCHAR(255) NOT NULL,
                                [contactNum] VARCHAR(50) NOT NULL
                            )
                        END";
                    using (SqlCommand cmd = new SqlCommand(createBorrowerTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Create tblTransaction table
                    string createTransactionTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[tblTransaction]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[tblTransaction] (
                                [transaction_id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                                [book_id] VARCHAR(50) NOT NULL FOREIGN KEY REFERENCES [book]([book_id]),
                                [borrowerid] VARCHAR(50) NOT NULL FOREIGN KEY REFERENCES [borrowerid]([borrowerid]),
                                [borrow_date] DATETIME NOT NULL,
                                [due_date] DATETIME NOT NULL,
                                [return_date] DATETIME NULL,
                                [status] VARCHAR(20) NOT NULL
                            )
                        END";
                    using (SqlCommand cmd = new SqlCommand(createTransactionTable, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // Clean up and seed Wicked (2024) movie characters & books
                    string seedWickedData = @"
                        -- Clean up previous test entries to keep it perfect and consistent
                        DELETE FROM [dbo].[tblTransaction];
                        DELETE FROM [dbo].[book];
                        DELETE FROM [dbo].[borrowerid];

                        -- Seed 5 books themed around the Wicked movie
                        INSERT INTO [dbo].[book] (book_id, title, author) VALUES 
                        ('W-001', 'Grimmerie (Ancient Spellbook)', 'Ozian Sorcerers'),
                        ('W-002', 'Defying Gravity: A Guide to Flight', 'Elphaba Thropp'),
                        ('W-003', 'Popular: The Guide to Social Success', 'Glinda Upland'),
                        ('W-004', 'The Wonderful Wizard of Oz: An Autobiography', 'The Wizard of Oz'),
                        ('W-005', 'Shiz University Rules & Conduct', 'Madame Morrible');

                        -- Seed 5 borrowers (Wicked movie characters)
                        INSERT INTO [dbo].[borrowerid] (borrowerid, name, contactNum) VALUES 
                        ('BR-ELPHABA', 'Elphaba Thropp', '0917-555-0123'),
                        ('BR-GLINDA', 'Glinda Upland', '0918-555-0456'),
                        ('BR-FIYERO', 'Fiyero Tigelaar', '0919-555-0789'),
                        ('BR-MORRIBLE', 'Madame Morrible', '0920-555-0999'),
                        ('BR-WIZARD', 'The Wizard of Oz', '0921-555-0888');
                    ";
                    using (SqlCommand cmd = new SqlCommand(seedWickedData, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Server Database Initialization Error: " + ex.Message + 
                    "\n\nPlease verify that your SQL Server Express instance is running.", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
