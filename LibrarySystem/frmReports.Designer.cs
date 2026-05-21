namespace LibrarySystem
{
    partial class frmReports
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabBooks = new System.Windows.Forms.TabPage();
            this.btnExportBook = new System.Windows.Forms.Button();
            this.gridBooksReport = new System.Windows.Forms.DataGridView();
            this.txtSearchBook = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabBorrowers = new System.Windows.Forms.TabPage();
            this.btnExportBorrower = new System.Windows.Forms.Button();
            this.gridBorrowersReport = new System.Windows.Forms.DataGridView();
            this.txtSearchBorrower = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tabTransactions = new System.Windows.Forms.TabPage();
            this.btnExportTransaction = new System.Windows.Forms.Button();
            this.gridTransactionsReport = new System.Windows.Forms.DataGridView();
            this.txtSearchTransaction = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnResetFilter = new System.Windows.Forms.Button();
            this.btnApplyFilter = new System.Windows.Forms.Button();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbFilterStatus = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBooksReport)).BeginInit();
            this.tabBorrowers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBorrowersReport)).BeginInit();
            this.tabTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTransactionsReport)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabBooks);
            this.tabControl1.Controls.Add(this.tabBorrowers);
            this.tabControl1.Controls.Add(this.tabTransactions);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(20, 20);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(780, 520);
            this.tabControl1.TabIndex = 0;
            // 
            // tabBooks
            // 
            this.tabBooks.Controls.Add(this.btnExportBook);
            this.tabBooks.Controls.Add(this.gridBooksReport);
            this.tabBooks.Controls.Add(this.txtSearchBook);
            this.tabBooks.Controls.Add(this.label1);
            this.tabBooks.Location = new System.Drawing.Point(4, 25);
            this.tabBooks.Name = "tabBooks";
            this.tabBooks.Padding = new System.Windows.Forms.Padding(3);
            this.tabBooks.Size = new System.Drawing.Size(772, 491);
            this.tabBooks.TabIndex = 0;
            this.tabBooks.Text = "Book Report";
            this.tabBooks.UseVisualStyleBackColor = true;
            // 
            // btnExportBook
            // 
            this.btnExportBook.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnExportBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportBook.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportBook.ForeColor = System.Drawing.Color.White;
            this.btnExportBook.Location = new System.Drawing.Point(597, 442);
            this.btnExportBook.Name = "btnExportBook";
            this.btnExportBook.Size = new System.Drawing.Size(155, 33);
            this.btnExportBook.TabIndex = 3;
            this.btnExportBook.Text = "Export to CSV";
            this.btnExportBook.UseVisualStyleBackColor = false;
            this.btnExportBook.Click += new System.EventHandler(this.btnExportBook_Click);
            // 
            // gridBooksReport
            // 
            this.gridBooksReport.BackgroundColor = System.Drawing.Color.White;
            this.gridBooksReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridBooksReport.Location = new System.Drawing.Point(20, 60);
            this.gridBooksReport.Name = "gridBooksReport";
            this.gridBooksReport.Size = new System.Drawing.Size(732, 365);
            this.gridBooksReport.TabIndex = 2;
            // 
            // txtSearchBook
            // 
            this.txtSearchBook.Location = new System.Drawing.Point(120, 20);
            this.txtSearchBook.Name = "txtSearchBook";
            this.txtSearchBook.Size = new System.Drawing.Size(350, 24);
            this.txtSearchBook.TabIndex = 1;
            this.txtSearchBook.TextChanged += new System.EventHandler(this.txtSearchBook_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(81, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search Book:";
            // 
            // tabBorrowers
            // 
            this.tabBorrowers.Controls.Add(this.btnExportBorrower);
            this.tabBorrowers.Controls.Add(this.gridBorrowersReport);
            this.tabBorrowers.Controls.Add(this.txtSearchBorrower);
            this.tabBorrowers.Controls.Add(this.label2);
            this.tabBorrowers.Location = new System.Drawing.Point(4, 25);
            this.tabBorrowers.Name = "tabBorrowers";
            this.tabBorrowers.Padding = new System.Windows.Forms.Padding(3);
            this.tabBorrowers.Size = new System.Drawing.Size(772, 491);
            this.tabBorrowers.TabIndex = 1;
            this.tabBorrowers.Text = "Borrower Report";
            this.tabBorrowers.UseVisualStyleBackColor = true;
            // 
            // btnExportBorrower
            // 
            this.btnExportBorrower.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnExportBorrower.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportBorrower.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportBorrower.ForeColor = System.Drawing.Color.White;
            this.btnExportBorrower.Location = new System.Drawing.Point(597, 442);
            this.btnExportBorrower.Name = "btnExportBorrower";
            this.btnExportBorrower.Size = new System.Drawing.Size(155, 33);
            this.btnExportBorrower.TabIndex = 7;
            this.btnExportBorrower.Text = "Export to CSV";
            this.btnExportBorrower.UseVisualStyleBackColor = false;
            this.btnExportBorrower.Click += new System.EventHandler(this.btnExportBorrower_Click);
            // 
            // gridBorrowersReport
            // 
            this.gridBorrowersReport.BackgroundColor = System.Drawing.Color.White;
            this.gridBorrowersReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridBorrowersReport.Location = new System.Drawing.Point(20, 60);
            this.gridBorrowersReport.Name = "gridBorrowersReport";
            this.gridBorrowersReport.Size = new System.Drawing.Size(732, 365);
            this.gridBorrowersReport.TabIndex = 6;
            // 
            // txtSearchBorrower
            // 
            this.txtSearchBorrower.Location = new System.Drawing.Point(135, 20);
            this.txtSearchBorrower.Name = "txtSearchBorrower";
            this.txtSearchBorrower.Size = new System.Drawing.Size(335, 24);
            this.txtSearchBorrower.TabIndex = 5;
            this.txtSearchBorrower.TextChanged += new System.EventHandler(this.txtSearchBorrower_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 17);
            this.label2.TabIndex = 4;
            this.label2.Text = "Search Borrower:";
            // 
            // tabTransactions
            // 
            this.tabTransactions.Controls.Add(this.btnExportTransaction);
            this.tabTransactions.Controls.Add(this.gridTransactionsReport);
            this.tabTransactions.Controls.Add(this.txtSearchTransaction);
            this.tabTransactions.Controls.Add(this.label3);
            this.tabTransactions.Controls.Add(this.groupBox1);
            this.tabTransactions.Location = new System.Drawing.Point(4, 25);
            this.tabTransactions.Name = "tabTransactions";
            this.tabTransactions.Size = new System.Drawing.Size(772, 491);
            this.tabTransactions.TabIndex = 2;
            this.tabTransactions.Text = "Transaction Report";
            this.tabTransactions.UseVisualStyleBackColor = true;
            // 
            // btnExportTransaction
            // 
            this.btnExportTransaction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnExportTransaction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportTransaction.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportTransaction.ForeColor = System.Drawing.Color.White;
            this.btnExportTransaction.Location = new System.Drawing.Point(597, 444);
            this.btnExportTransaction.Name = "btnExportTransaction";
            this.btnExportTransaction.Size = new System.Drawing.Size(155, 33);
            this.btnExportTransaction.TabIndex = 8;
            this.btnExportTransaction.Text = "Export to CSV";
            this.btnExportTransaction.UseVisualStyleBackColor = false;
            this.btnExportTransaction.Click += new System.EventHandler(this.btnExportTransaction_Click);
            // 
            // gridTransactionsReport
            // 
            this.gridTransactionsReport.BackgroundColor = System.Drawing.Color.White;
            this.gridTransactionsReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridTransactionsReport.Location = new System.Drawing.Point(20, 155);
            this.gridTransactionsReport.Name = "gridTransactionsReport";
            this.gridTransactionsReport.Size = new System.Drawing.Size(732, 275);
            this.gridTransactionsReport.TabIndex = 7;
            // 
            // txtSearchTransaction
            // 
            this.txtSearchTransaction.Location = new System.Drawing.Point(145, 115);
            this.txtSearchTransaction.Name = "txtSearchTransaction";
            this.txtSearchTransaction.Size = new System.Drawing.Size(325, 24);
            this.txtSearchTransaction.TabIndex = 6;
            this.txtSearchTransaction.TextChanged += new System.EventHandler(this.txtSearchTransaction_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 118);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 17);
            this.label3.TabIndex = 5;
            this.label3.Text = "Search Keyword(s):";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnResetFilter);
            this.groupBox1.Controls.Add(this.btnApplyFilter);
            this.groupBox1.Controls.Add(this.dtpEndDate);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.dtpStartDate);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.cmbFilterStatus);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(20, 15);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(732, 85);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter Transactions";
            // 
            // btnResetFilter
            // 
            this.btnResetFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResetFilter.ForeColor = System.Drawing.Color.White;
            this.btnResetFilter.Location = new System.Drawing.Point(628, 38);
            this.btnResetFilter.Name = "btnResetFilter";
            this.btnResetFilter.Size = new System.Drawing.Size(85, 27);
            this.btnResetFilter.TabIndex = 7;
            this.btnResetFilter.Text = "Reset";
            this.btnResetFilter.UseVisualStyleBackColor = false;
            this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
            // 
            // btnApplyFilter
            // 
            this.btnApplyFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnApplyFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyFilter.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApplyFilter.ForeColor = System.Drawing.Color.White;
            this.btnApplyFilter.Location = new System.Drawing.Point(535, 38);
            this.btnApplyFilter.Name = "btnApplyFilter";
            this.btnApplyFilter.Size = new System.Drawing.Size(85, 27);
            this.btnApplyFilter.TabIndex = 6;
            this.btnApplyFilter.Text = "Apply";
            this.btnApplyFilter.UseVisualStyleBackColor = false;
            this.btnApplyFilter.Click += new System.EventHandler(this.btnApplyFilter_Click);
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(408, 40);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(110, 24);
            this.dtpEndDate.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(372, 44);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(30, 17);
            this.label6.TabIndex = 4;
            this.label6.Text = "End:";
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(245, 40);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(110, 24);
            this.dtpStartDate.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(205, 44);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(37, 17);
            this.label5.TabIndex = 2;
            this.label5.Text = "Start:";
            // 
            // cmbFilterStatus
            // 
            this.cmbFilterStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterStatus.FormattingEnabled = true;
            this.cmbFilterStatus.Items.AddRange(new object[] {
            "All",
            "Borrowed",
            "Returned"});
            this.cmbFilterStatus.Location = new System.Drawing.Point(75, 40);
            this.cmbFilterStatus.Name = "cmbFilterStatus";
            this.cmbFilterStatus.Size = new System.Drawing.Size(115, 25);
            this.cmbFilterStatus.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(46, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "Status:";
            // 
            // frmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(819, 561);
            this.Controls.Add(this.tabControl1);
            this.Name = "frmReports";
            this.Text = "Reports Center";
            this.Load += new System.EventHandler(this.frmReports_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabBooks.ResumeLayout(false);
            this.tabBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBooksReport)).EndInit();
            this.tabBorrowers.ResumeLayout(false);
            this.tabBorrowers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridBorrowersReport)).EndInit();
            this.tabTransactions.ResumeLayout(false);
            this.tabTransactions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridTransactionsReport)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.Button btnExportBook;
        private System.Windows.Forms.DataGridView gridBooksReport;
        private System.Windows.Forms.TextBox txtSearchBook;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabBorrowers;
        private System.Windows.Forms.Button btnExportBorrower;
        private System.Windows.Forms.DataGridView gridBorrowersReport;
        private System.Windows.Forms.TextBox txtSearchBorrower;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TabPage tabTransactions;
        private System.Windows.Forms.Button btnExportTransaction;
        private System.Windows.Forms.DataGridView gridTransactionsReport;
        private System.Windows.Forms.TextBox txtSearchTransaction;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Button btnApplyFilter;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbFilterStatus;
        private System.Windows.Forms.Label label4;
    }
}
