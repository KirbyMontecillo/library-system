using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Books : Form
    {
        public Books()
        {
            InitializeComponent();
        }

        private void loaddatagridview()
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    using (SqlCommand com = new SqlCommand("Select * from book order by book_id", con))
                    {
                        using (SqlDataAdapter adap = new SqlDataAdapter(com))
                        {
                            DataTable dt = new DataTable();
                            adap.Fill(dt);
                            grid1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Books_Load(object sender, EventArgs e)
        {
            loaddatagridview();
            UIStyleHelper.StyleForm(this, "Manage Master Books");
        }

        private void StyleGrid()
        {
            grid1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            grid1.EnableHeadersVisualStyles = false;
            grid1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            grid1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid1.RowHeadersVisible = false;
            grid1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid1.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string query = "Select * from book where title like @search or author like @search or book_id like @search order by book_id";
                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                        using (SqlDataAdapter adap = new SqlDataAdapter(com))
                        {
                            DataTable tab = new DataTable();
                            adap.Fill(tab);
                            grid1.DataSource = tab;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text) || string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("All fields are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    // Check if book_id already exists
                    string checkQuery = "SELECT COUNT(*) FROM book WHERE book_id = @acc";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@acc", txtBookID.Text.Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Accession Number already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO book (book_id, title, author) VALUES (@acc, @title, @author)";
                    using (SqlCommand com = new SqlCommand(insertQuery, con))
                    {
                        com.Parameters.AddWithValue("@acc", txtBookID.Text.Trim());
                        com.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                        com.Parameters.AddWithValue("@author", txtAuthor.Text.Trim());
                        com.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Successfully SAVED!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                loaddatagridview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void grid1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = grid1.Rows[e.RowIndex];
                txtBookID.Text = row.Cells["book_id"].Value.ToString();
                txtTitle.Text = row.Cells["title"].Value.ToString();
                txtAuthor.Text = row.Cells["author"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text) || string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("All fields are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE book SET title = @title, author = @author WHERE book_id = @acc";
                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@title", txtTitle.Text.Trim());
                        com.Parameters.AddWithValue("@author", txtAuthor.Text.Trim());
                        com.Parameters.AddWithValue("@acc", txtBookID.Text.Trim());
                        int rows = com.ExecuteNonQuery();
                        
                        if (rows > 0)
                        {
                            MessageBox.Show("Successfully UPDATED!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("No book found with the specified ID.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }

                loaddatagridview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookID.Text))
            {
                MessageBox.Show("Please select a book to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        con.Open();
                        // Check if the book is currently borrowed
                        string checkQuery = "SELECT COUNT(*) FROM tblTransaction WHERE book_id = @acc AND status = 'Borrowed'";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.AddWithValue("@acc", txtBookID.Text.Trim());
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("This book is currently borrowed and cannot be deleted until it is returned!", "Dependency Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                        }

                        using (SqlCommand com = new SqlCommand("Delete from book where book_id = @acc", con))
                        {
                            com.Parameters.AddWithValue("@acc", txtBookID.Text.Trim());
                            com.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Successfully DELETED!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    loaddatagridview();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("CANCELLED!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ClearFields()
        {
            txtBookID.Text = "";
            txtTitle.Text = "";
            txtAuthor.Text = "";
        }
    }
}
