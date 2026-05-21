using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class frmBorrow : Form
    {
        public frmBorrow()
        {
            InitializeComponent();
        }

        private void frmBorrow_Load(object sender, EventArgs e)
        {
            LoadBooks();
            LoadBorrowers();
            LoadActiveBorrows();
            
            dtpBorrowDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(7);
            
            UIStyleHelper.StyleForm(this, "Borrow Book Transaction");
        }

        private void StyleGrid()
        {
            gridActiveBorrows.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            gridActiveBorrows.EnableHeadersVisualStyles = false;
            gridActiveBorrows.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            gridActiveBorrows.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridActiveBorrows.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gridActiveBorrows.RowHeadersVisible = false;
            gridActiveBorrows.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridActiveBorrows.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridActiveBorrows.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        }

        private void LoadBooks()
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT book_id, (book_id + ' - ' + title) AS display_text FROM book ORDER BY book_id", con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            DataRow dr = dt.NewRow();
                            dr["book_id"] = "";
                            dr["display_text"] = "-- Select Book --";
                            dt.Rows.InsertAt(dr, 0);

                            cmbBook.DataSource = dt;
                            cmbBook.DisplayMember = "display_text";
                            cmbBook.ValueMember = "book_id";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBorrowers()
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT borrowerid, (borrowerid + ' - ' + name) AS display_text FROM borrowerid ORDER BY borrowerid", con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            DataRow dr = dt.NewRow();
                            dr["borrowerid"] = "";
                            dr["display_text"] = "-- Select Borrower --";
                            dt.Rows.InsertAt(dr, 0);

                            cmbBorrower.DataSource = dt;
                            cmbBorrower.DisplayMember = "display_text";
                            cmbBorrower.ValueMember = "borrowerid";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrowers: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadActiveBorrows()
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string query = @"
                        SELECT 
                            t.transaction_id AS [ID], 
                            t.book_id AS [Book ID], 
                            b.title AS [Book Title], 
                            t.borrowerid AS [Borrower ID], 
                            bo.name AS [Borrower Name], 
                            t.borrow_date AS [Borrow Date], 
                            t.due_date AS [Due Date] 
                        FROM 
                            tblTransaction t
                            INNER JOIN book b ON t.book_id = b.book_id
                            INNER JOIN borrowerid bo ON t.borrowerid = bo.borrowerid
                        WHERE 
                            t.status = 'Borrowed'
                        ORDER BY 
                            t.borrow_date DESC";
                    
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gridActiveBorrows.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading active borrows: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmbBook_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBook.SelectedValue != null && !string.IsNullOrEmpty(cmbBook.SelectedValue.ToString()))
            {
                string accNum = cmbBook.SelectedValue.ToString();
                try
                {
                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT title, author FROM book WHERE book_id = @acc", con))
                        {
                            cmd.Parameters.AddWithValue("@acc", accNum);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    txtBookTitle.Text = reader["title"].ToString();
                                    txtBookAuthor.Text = reader["author"].ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving book details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                txtBookTitle.Text = "";
                txtBookAuthor.Text = "";
            }
        }

        private void cmbBorrower_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBorrower.SelectedValue != null && !string.IsNullOrEmpty(cmbBorrower.SelectedValue.ToString()))
            {
                string bId = cmbBorrower.SelectedValue.ToString();
                try
                {
                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT name, contactNum FROM borrowerid WHERE borrowerid = @id", con))
                        {
                            cmd.Parameters.AddWithValue("@id", bId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    txtBorrowerName.Text = reader["name"].ToString();
                                    txtBorrowerContact.Text = reader["contactNum"].ToString();
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error retrieving borrower details: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                txtBorrowerName.Text = "";
                txtBorrowerContact.Text = "";
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (cmbBook.SelectedValue == null || string.IsNullOrEmpty(cmbBook.SelectedValue.ToString()))
            {
                MessageBox.Show("Please select a book to borrow.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbBorrower.SelectedValue == null || string.IsNullOrEmpty(cmbBorrower.SelectedValue.ToString()))
            {
                MessageBox.Show("Please select a borrower.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string bookIdVal = cmbBook.SelectedValue.ToString();
            string borrowerId = cmbBorrower.SelectedValue.ToString();
            DateTime borrowDate = dtpBorrowDate.Value.Date;
            DateTime dueDate = dtpDueDate.Value.Date;

            if (dueDate < borrowDate)
            {
                MessageBox.Show("Due date cannot be earlier than borrow date!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    
                    // Verify book is not already borrowed
                    string checkQuery = "SELECT COUNT(*) FROM tblTransaction WHERE book_id = @acc AND status = 'Borrowed'";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@acc", bookIdVal);
                        int isBorrowed = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (isBorrowed > 0)
                        {
                            MessageBox.Show("This book is already borrowed and has not been returned yet!", "Availability Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO tblTransaction (book_id, borrowerid, borrow_date, due_date, status) 
                        VALUES (@acc, @borrower, @bDate, @dDate, 'Borrowed')";
                    
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@acc", bookIdVal);
                        cmd.Parameters.AddWithValue("@borrower", borrowerId);
                        cmd.Parameters.AddWithValue("@bDate", borrowDate);
                        cmd.Parameters.AddWithValue("@dDate", dueDate);
                        
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book successfully borrowed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearSelections();
                LoadActiveBorrows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing transaction: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearSelections();
        }

        private void ClearSelections()
        {
            cmbBook.SelectedIndex = 0;
            cmbBorrower.SelectedIndex = 0;
            txtBookTitle.Text = "";
            txtBookAuthor.Text = "";
            txtBorrowerName.Text = "";
            txtBorrowerContact.Text = "";
            dtpBorrowDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(7);
        }
    }
}
