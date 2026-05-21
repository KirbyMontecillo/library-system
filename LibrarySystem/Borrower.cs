using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Borrower : Form
    {
        public Borrower()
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
                    using (SqlCommand com = new SqlCommand("Select * from borrowerid order by borrowerid", con))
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
                MessageBox.Show("Error loading borrower records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Borrower_Load(object sender, EventArgs e)
        {
            loaddatagridview();
            UIStyleHelper.StyleForm(this, "Manage Master Borrowers");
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
                    string query = "Select * from borrowerid where name like @search or borrowerid like @search or contactNum like @search order by borrowerid";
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
            if (string.IsNullOrWhiteSpace(txtBorrowerID.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("All fields are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    // Check if borrower already exists
                    string checkQuery = "SELECT COUNT(*) FROM borrowerid WHERE borrowerid = @id";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@id", txtBorrowerID.Text.Trim());
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            MessageBox.Show("Borrower ID already exists!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO borrowerid (borrowerid, name, contactNum) VALUES (@id, @name, @contact)";
                    using (SqlCommand com = new SqlCommand(insertQuery, con))
                    {
                        com.Parameters.AddWithValue("@id", txtBorrowerID.Text.Trim());
                        com.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        com.Parameters.AddWithValue("@contact", txtContactNumber.Text.Trim());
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
                txtBorrowerID.Text = row.Cells["borrowerid"].Value.ToString();
                txtName.Text = row.Cells["name"].Value.ToString();
                txtContactNumber.Text = row.Cells["contactNum"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBorrowerID.Text) || string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("All fields are required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string query = "UPDATE borrowerid SET name = @name, contactNum = @contact WHERE borrowerid = @id";
                    using (SqlCommand com = new SqlCommand(query, con))
                    {
                        com.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        com.Parameters.AddWithValue("@contact", txtContactNumber.Text.Trim());
                        com.Parameters.AddWithValue("@id", txtBorrowerID.Text.Trim());
                        int rows = com.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Successfully UPDATED!", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ClearFields();
                        }
                        else
                        {
                            MessageBox.Show("No borrower found with the specified ID.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (string.IsNullOrWhiteSpace(txtBorrowerID.Text))
            {
                MessageBox.Show("Please select a borrower to delete.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this borrower?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = DatabaseHelper.GetConnection())
                    {
                        con.Open();
                        // Check if the borrower has outstanding borrows
                        string checkQuery = "SELECT COUNT(*) FROM tblTransaction WHERE borrowerid = @id AND status = 'Borrowed'";
                        using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                        {
                            checkCmd.Parameters.AddWithValue("@id", txtBorrowerID.Text.Trim());
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());
                            if (count > 0)
                            {
                                MessageBox.Show("This borrower currently has borrowed books and cannot be deleted until all books are returned!", "Dependency Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                                return;
                            }
                        }

                        using (SqlCommand com = new SqlCommand("Delete from borrowerid where borrowerid = @id", con))
                        {
                            com.Parameters.AddWithValue("@id", txtBorrowerID.Text.Trim());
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
            txtBorrowerID.Text = "";
            txtName.Text = "";
            txtContactNumber.Text = "";
        }
    }
}
