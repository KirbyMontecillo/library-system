using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class frmReturn : Form
    {
        private int selectedTransactionId = -1;

        public frmReturn()
        {
            InitializeComponent();
        }

        private void frmReturn_Load(object sender, EventArgs e)
        {
            LoadActiveBorrows();
            dtpReturnDate.Value = DateTime.Today;
            UIStyleHelper.StyleForm(this, "Return Book Transaction");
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

        private void gridActiveBorrows_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = gridActiveBorrows.Rows[e.RowIndex];
                
                selectedTransactionId = Convert.ToInt32(row.Cells["ID"].Value);
                txtBookTitle.Text = row.Cells["Book Title"].Value.ToString();
                txtBorrowerName.Text = row.Cells["Borrower Name"].Value.ToString();
                
                DateTime bDate = Convert.ToDateTime(row.Cells["Borrow Date"].Value);
                DateTime dDate = Convert.ToDateTime(row.Cells["Due Date"].Value);
                
                txtBorrowDate.Text = bDate.ToString("MM/dd/yyyy");
                txtDueDate.Text = dDate.ToString("MM/dd/yyyy");
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (selectedTransactionId == -1)
            {
                MessageBox.Show("Please select a borrowed record from the grid first.", "Selection Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime returnDate = dtpReturnDate.Value.Date;
            
            if (!string.IsNullOrEmpty(txtBorrowDate.Text))
            {
                DateTime borrowDate = Convert.ToDateTime(txtBorrowDate.Text);
                if (returnDate < borrowDate)
                {
                    MessageBox.Show("Return date cannot be earlier than borrow date!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string updateQuery = "UPDATE tblTransaction SET return_date = @rDate, status = 'Returned' WHERE transaction_id = @id";
                    using (SqlCommand cmd = new SqlCommand(updateQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@rDate", returnDate);
                        cmd.Parameters.AddWithValue("@id", selectedTransactionId);
                        
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book successfully returned!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearDetails();
                LoadActiveBorrows();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing return: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDetails();
        }

        private void ClearDetails()
        {
            selectedTransactionId = -1;
            txtBookTitle.Text = "";
            txtBorrowerName.Text = "";
            txtBorrowDate.Text = "";
            txtDueDate.Text = "";
            dtpReturnDate.Value = DateTime.Today;
        }
    }
}
