using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class frmReports : Form
    {
        public frmReports()
        {
            InitializeComponent();
        }

        private void frmReports_Load(object sender, EventArgs e)
        {
            cmbFilterStatus.SelectedIndex = 0; // "All"
            dtpStartDate.Value = DateTime.Today.AddMonths(-1);
            dtpEndDate.Value = DateTime.Today;

            LoadBooks();
            LoadBorrowers();
            LoadTransactions();

            UIStyleHelper.StyleForm(this, "Reports Dashboard");
        }

        public void SelectTab(int index)
        {
            if (index >= 0 && index < tabControl1.TabCount)
            {
                tabControl1.SelectedIndex = index;
            }
        }

        private void StyleGrids()
        {
            DataGridView[] grids = { gridBooksReport, gridBorrowersReport, gridTransactionsReport };
            foreach (var grid in grids)
            {
                grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
                grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                grid.RowHeadersVisible = false;
                grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            }
        }

        // ==========================================
        // BOOK REPORT
        // ==========================================
        private void LoadBooks()
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string query = "SELECT book_id AS [Book ID], title AS [Book Title], author AS [Author] FROM book";
                    
                    if (!string.IsNullOrWhiteSpace(txtSearchBook.Text))
                    {
                        query += " WHERE title LIKE @search OR author LIKE @search OR book_id LIKE @search";
                    }
                    query += " ORDER BY book_id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearchBook.Text))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearchBook.Text.Trim() + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gridBooksReport.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchBook_TextChanged(object sender, EventArgs e)
        {
            LoadBooks();
        }

        // ==========================================
        // BORROWER REPORT
        // ==========================================
        private void LoadBorrowers()
        {
            try
            {
                using (SqlConnection con = DatabaseHelper.GetConnection())
                {
                    con.Open();
                    string query = "SELECT borrowerid AS [Borrower ID], name AS [Name], contactNum AS [Contact No] FROM borrowerid";

                    if (!string.IsNullOrWhiteSpace(txtSearchBorrower.Text))
                    {
                        query += " WHERE name LIKE @search OR borrowerid LIKE @search OR contactNum LIKE @search";
                    }
                    query += " ORDER BY borrowerid";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(txtSearchBorrower.Text))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearchBorrower.Text.Trim() + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gridBorrowersReport.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrower report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchBorrower_TextChanged(object sender, EventArgs e)
        {
            LoadBorrowers();
        }

        // ==========================================
        // TRANSACTION REPORT
        // ==========================================
        private void LoadTransactions()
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
                            t.due_date AS [Due Date], 
                            t.return_date AS [Return Date], 
                            t.status AS [Status] 
                        FROM 
                            tblTransaction t
                            INNER JOIN book b ON t.book_id = b.book_id
                            INNER JOIN borrowerid bo ON t.borrowerid = bo.borrowerid
                        WHERE 1=1";

                    if (cmbFilterStatus.SelectedIndex > 0)
                    {
                        query += " AND t.status = @status";
                    }

                    query += " AND t.borrow_date BETWEEN @start AND @end";

                    if (!string.IsNullOrWhiteSpace(txtSearchTransaction.Text))
                    {
                        query += " AND (b.title LIKE @search OR bo.name LIKE @search OR t.book_id LIKE @search OR t.borrowerid LIKE @search)";
                    }

                    query += " ORDER BY t.borrow_date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (cmbFilterStatus.SelectedIndex > 0)
                        {
                            cmd.Parameters.AddWithValue("@status", cmbFilterStatus.SelectedItem.ToString());
                        }

                        cmd.Parameters.AddWithValue("@start", dtpStartDate.Value.Date);
                        cmd.Parameters.AddWithValue("@end", dtpEndDate.Value.Date.AddDays(1).AddSeconds(-1));

                        if (!string.IsNullOrWhiteSpace(txtSearchTransaction.Text))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + txtSearchTransaction.Text.Trim() + "%");
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            gridTransactionsReport.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchTransaction_TextChanged(object sender, EventArgs e)
        {
            LoadTransactions();
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show("End Date cannot be earlier than Start Date!", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadTransactions();
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbFilterStatus.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today.AddMonths(-1);
            dtpEndDate.Value = DateTime.Today;
            txtSearchTransaction.Clear();
            LoadTransactions();
        }

        private void ExportToCSV(DataGridView dgv, string defaultFilename)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("No records available to export!", "Export Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = defaultFilename;
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (StreamWriter sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            string[] headers = new string[dgv.Columns.Count];
                            for (int i = 0; i < dgv.Columns.Count; i++)
                            {
                                headers[i] = "\"" + dgv.Columns[i].HeaderText.Replace("\"", "\"\"") + "\"";
                            }
                            sw.WriteLine(string.Join(",", headers));

                            foreach (DataGridViewRow row in dgv.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    string[] fields = new string[dgv.Columns.Count];
                                    for (int i = 0; i < dgv.Columns.Count; i++)
                                    {
                                        object val = row.Cells[i].Value;
                                        if (val is DateTime dt)
                                        {
                                            fields[i] = "\"" + dt.ToString("yyyy-MM-dd HH:mm:ss") + "\"";
                                        }
                                        else
                                        {
                                            fields[i] = val != null ? "\"" + val.ToString().Replace("\"", "\"\"") + "\"" : "\"\"";
                                        }
                                    }
                                    sw.WriteLine(string.Join(",", fields));
                                }
                            }
                        }
                        MessageBox.Show("Report successfully exported to CSV!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error exporting report: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnExportBook_Click(object sender, EventArgs e)
        {
            ExportToCSV(gridBooksReport, "BookReport_" + DateTime.Today.ToString("yyyyMMdd") + ".csv");
        }

        private void btnExportBorrower_Click(object sender, EventArgs e)
        {
            ExportToCSV(gridBorrowersReport, "BorrowerReport_" + DateTime.Today.ToString("yyyyMMdd") + ".csv");
        }

        private void btnExportTransaction_Click(object sender, EventArgs e)
        {
            ExportToCSV(gridTransactionsReport, "TransactionReport_" + DateTime.Today.ToString("yyyyMMdd") + ".csv");
        }
    }
}
