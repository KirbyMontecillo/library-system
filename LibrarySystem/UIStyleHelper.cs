using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public static class UIStyleHelper
    {
        // Premium HSL-tailored Color Palette
        public static readonly Color PrimaryColor = Color.FromArgb(41, 128, 185);     // Sleek Blue
        public static readonly Color SuccessColor = Color.FromArgb(39, 174, 96);      // Emerald Green
        public static readonly Color DangerColor = Color.FromArgb(192, 41, 43);       // Alizarin Red
        public static readonly Color WarningColor = Color.FromArgb(243, 156, 18);     // Sun Orange
        public static readonly Color NeutralGray = Color.FromArgb(149, 165, 166);     // Cool Gray
        
        public static readonly Color BackColor = Color.FromArgb(248, 249, 250);       // Soft Off-White
        public static readonly Color SidebarColor = Color.FromArgb(44, 62, 80);        // Deep Slate Blue
        public static readonly Color White = Color.White;
        
        public static readonly Font HeaderFont = new Font("Segoe UI", 11F, FontStyle.Bold);
        public static readonly Font TextFont = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font SmallBoldFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI Semibold", 16F, FontStyle.Bold);

        public static void StyleForm(Form form, string titleText = "")
        {
            form.BackColor = BackColor;
            form.Font = TextFont;
            form.StartPosition = FormStartPosition.CenterParent;

            // Apply style recursively
            StyleControls(form.Controls);

            // If a title text is provided, inject a premium header card panel at the top
            if (!string.IsNullOrEmpty(titleText))
            {
                Panel headerPanel = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 60,
                    BackColor = PrimaryColor,
                    Padding = new Padding(15, 0, 0, 0)
                };

                Label titleLabel = new Label
                {
                    Text = titleText,
                    ForeColor = White,
                    Font = TitleFont,
                    AutoSize = true,
                    Top = 15,
                    Left = 15
                };

                headerPanel.Controls.Add(titleLabel);
                form.Controls.Add(headerPanel);
                
                // Adjust existing controls to shift down slightly
                foreach (Control ctrl in form.Controls)
                {
                    if (ctrl != headerPanel && ctrl.Dock == DockStyle.None)
                    {
                        ctrl.Top += 60;
                    }
                }
                form.Height += 60;
            }

            // ==========================================
            // DYNAMIC LAYOUT RESPONSIVENESS
            // ==========================================
            if (form.Name == "Books" || form.Name == "Borrower")
            {
                Control[] gb1Array = form.Controls.Find("groupBox1", true);
                Control[] gb2Array = form.Controls.Find("groupBox2", true);
                if (gb1Array.Length > 0 && gb2Array.Length > 0)
                {
                    GroupBox gb1 = (GroupBox)gb1Array[0];
                    GroupBox gb2 = (GroupBox)gb2Array[0];

                    gb1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                    gb1.Width = form.ClientSize.Width - (gb1.Left * 2);

                    gb2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    gb2.Width = form.ClientSize.Width - (gb2.Left * 2);
                    gb2.Height = form.ClientSize.Height - gb2.Top - 25;

                    Control[] gridArray = gb2.Controls.Find("grid1", true);
                    Control[] searchArray = gb2.Controls.Find("txtSearch", true);
                    if (gridArray.Length > 0)
                    {
                        DataGridView grid = (DataGridView)gridArray[0];
                        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        grid.Width = gb2.Width - (grid.Left * 2);
                        grid.Height = gb2.Height - grid.Top - 20;
                    }
                    if (searchArray.Length > 0)
                    {
                        TextBox txtSearch = (TextBox)searchArray[0];
                        txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                        txtSearch.Width = gb2.Width - txtSearch.Left - 25;
                    }
                    foreach (Control c in gb1.Controls)
                    {
                        if (c is Button) c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }
                }
            }
            else if (form.Name == "frmBorrow")
            {
                Control[] gb1Array = form.Controls.Find("groupBox1", true);
                Control[] gb2Array = form.Controls.Find("groupBox2", true);
                Control[] gb3Array = form.Controls.Find("groupBox3", true);
                Control[] gb4Array = form.Controls.Find("groupBox4", true);

                if (gb1Array.Length > 0 && gb2Array.Length > 0 && gb3Array.Length > 0 && gb4Array.Length > 0)
                {
                    GroupBox gb1 = (GroupBox)gb1Array[0];
                    GroupBox gb2 = (GroupBox)gb2Array[0];
                    GroupBox gb3 = (GroupBox)gb3Array[0];
                    GroupBox gb4 = (GroupBox)gb4Array[0];

                    int margin = gb1.Left;
                    int halfWidth = (form.ClientSize.Width - (margin * 3)) / 2;

                    gb1.Width = halfWidth;

                    gb2.Left = margin * 2 + halfWidth;
                    gb2.Width = halfWidth;
                    gb2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                    Control[] cmbBookArr = gb1.Controls.Find("cmbBook", true);
                    Control[] txtTitleArr = gb1.Controls.Find("txtBookTitle", true);
                    Control[] txtAuthorArr = gb1.Controls.Find("txtBookAuthor", true);
                    if (cmbBookArr.Length > 0) cmbBookArr[0].Width = gb1.Width - cmbBookArr[0].Left - 20;
                    if (txtTitleArr.Length > 0) txtTitleArr[0].Width = gb1.Width - txtTitleArr[0].Left - 20;
                    if (txtAuthorArr.Length > 0) txtAuthorArr[0].Width = gb1.Width - txtAuthorArr[0].Left - 20;

                    Control[] cmbBorrowerArr = gb2.Controls.Find("cmbBorrower", true);
                    Control[] txtNameArr = gb2.Controls.Find("txtBorrowerName", true);
                    Control[] txtContactArr = gb2.Controls.Find("txtBorrowerContact", true);
                    if (cmbBorrowerArr.Length > 0) cmbBorrowerArr[0].Width = gb2.Width - cmbBorrowerArr[0].Left - 20;
                    if (txtNameArr.Length > 0) txtNameArr[0].Width = gb2.Width - txtNameArr[0].Left - 20;
                    if (txtContactArr.Length > 0) txtContactArr[0].Width = gb2.Width - txtContactArr[0].Left - 20;

                    gb3.Width = form.ClientSize.Width - (margin * 2);
                    gb3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                    foreach (Control c in gb3.Controls)
                    {
                        if (c is Button) c.Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }

                    gb4.Width = form.ClientSize.Width - (margin * 2);
                    gb4.Height = form.ClientSize.Height - gb4.Top - 25;
                    gb4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                    Control[] gridArr = gb4.Controls.Find("gridActiveBorrows", true);
                    if (gridArr.Length > 0)
                    {
                        DataGridView grid = (DataGridView)gridArr[0];
                        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        grid.Width = gb4.Width - (grid.Left * 2);
                        grid.Height = gb4.Height - grid.Top - 20;
                    }
                }
            }
            else if (form.Name == "frmReturn")
            {
                Control[] gb1Array = form.Controls.Find("groupBox1", true);
                Control[] gb2Array = form.Controls.Find("groupBox2", true);
                Control[] gb3Array = form.Controls.Find("groupBox3", true);

                if (gb1Array.Length > 0 && gb2Array.Length > 0 && gb3Array.Length > 0)
                {
                    GroupBox gb1 = (GroupBox)gb1Array[0];
                    GroupBox gb2 = (GroupBox)gb2Array[0];
                    GroupBox gb3 = (GroupBox)gb3Array[0];

                    int margin = gb1.Left;

                    gb1.Width = form.ClientSize.Width - (margin * 2);
                    gb1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

                    Control[] gridArr = gb1.Controls.Find("gridActiveBorrows", true);
                    if (gridArr.Length > 0)
                    {
                        DataGridView grid = (DataGridView)gridArr[0];
                        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        grid.Width = gb1.Width - (grid.Left * 2);
                        grid.Height = gb1.Height - grid.Top - 15;
                    }

                    int contentWidth = form.ClientSize.Width - (margin * 3);
                    int gb2Width = (int)(contentWidth * 0.6);
                    int gb3Width = (int)(contentWidth * 0.4);

                    gb2.Width = gb2Width;
                    gb2.Height = form.ClientSize.Height - gb2.Top - 25;
                    gb2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

                    gb3.Left = gb2.Left + gb2.Width + margin;
                    gb3.Width = gb3Width;
                    gb3.Height = form.ClientSize.Height - gb3.Top - 25;
                    gb3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

                    Control[] txtBookTitleArr = gb2.Controls.Find("txtBookTitle", true);
                    Control[] txtBorrowerNameArr = gb2.Controls.Find("txtBorrowerName", true);
                    Control[] txtBorrowDateArr = gb2.Controls.Find("txtBorrowDate", true);
                    Control[] txtDueDateArr = gb2.Controls.Find("txtDueDate", true);

                    if (txtBookTitleArr.Length > 0) txtBookTitleArr[0].Width = gb2.Width - txtBookTitleArr[0].Left - 20;
                    if (txtBorrowerNameArr.Length > 0) txtBorrowerNameArr[0].Width = gb2.Width - txtBorrowerNameArr[0].Left - 20;
                    if (txtBorrowDateArr.Length > 0) txtBorrowDateArr[0].Width = gb2.Width - txtBorrowDateArr[0].Left - 20;
                    if (txtDueDateArr.Length > 0) txtDueDateArr[0].Width = gb2.Width - txtDueDateArr[0].Left - 20;

                    Control[] dtpReturnDateArr = gb3.Controls.Find("dtpReturnDate", true);
                    Control[] btnReturnArr = gb3.Controls.Find("btnReturn", true);
                    Control[] btnClearArr = gb3.Controls.Find("btnClear", true);

                    if (dtpReturnDateArr.Length > 0) dtpReturnDateArr[0].Width = gb3.Width - dtpReturnDateArr[0].Left - 20;
                    if (btnReturnArr.Length > 0) btnReturnArr[0].Width = gb3.Width - btnReturnArr[0].Left - 20;
                    if (btnClearArr.Length > 0) btnClearArr[0].Width = gb3.Width - btnClearArr[0].Left - 20;
                }
            }
            else if (form.Name == "frmReports")
            {
                Control[] tabControlArr = form.Controls.Find("tabControl1", true);
                if (tabControlArr.Length > 0)
                {
                    TabControl tabControl = (TabControl)tabControlArr[0];
                    tabControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                    tabControl.Width = form.ClientSize.Width - (tabControl.Left * 2);
                    tabControl.Height = form.ClientSize.Height - tabControl.Top - 25;

                    // Tab Page 1: Books
                    Control[] gridBooksArr = tabControl.TabPages[0].Controls.Find("gridBooksReport", true);
                    Control[] btnExportBookArr = tabControl.TabPages[0].Controls.Find("btnExportBook", true);
                    Control[] txtSearchBookArr = tabControl.TabPages[0].Controls.Find("txtSearchBook", true);

                    if (gridBooksArr.Length > 0)
                    {
                        gridBooksArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        gridBooksArr[0].Width = tabControl.TabPages[0].Width - (gridBooksArr[0].Left * 2);
                        gridBooksArr[0].Height = tabControl.TabPages[0].Height - gridBooksArr[0].Top - 60;
                    }
                    if (btnExportBookArr.Length > 0)
                    {
                        btnExportBookArr[0].Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                        btnExportBookArr[0].Left = tabControl.TabPages[0].Width - btnExportBookArr[0].Width - 20;
                        btnExportBookArr[0].Top = tabControl.TabPages[0].Height - btnExportBookArr[0].Height - 15;
                    }
                    if (txtSearchBookArr.Length > 0)
                    {
                        txtSearchBookArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                        txtSearchBookArr[0].Width = tabControl.TabPages[0].Width - txtSearchBookArr[0].Left - 20;
                    }

                    // Tab Page 2: Borrowers
                    Control[] gridBorrowersArr = tabControl.TabPages[1].Controls.Find("gridBorrowersReport", true);
                    Control[] btnExportBorrowerArr = tabControl.TabPages[1].Controls.Find("btnExportBorrower", true);
                    Control[] txtSearchBorrowerArr = tabControl.TabPages[1].Controls.Find("txtSearchBorrower", true);

                    if (gridBorrowersArr.Length > 0)
                    {
                        gridBorrowersArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        gridBorrowersArr[0].Width = tabControl.TabPages[1].Width - (gridBorrowersArr[0].Left * 2);
                        gridBorrowersArr[0].Height = tabControl.TabPages[1].Height - gridBorrowersArr[0].Top - 60;
                    }
                    if (btnExportBorrowerArr.Length > 0)
                    {
                        btnExportBorrowerArr[0].Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                        btnExportBorrowerArr[0].Left = tabControl.TabPages[1].Width - btnExportBorrowerArr[0].Width - 20;
                        btnExportBorrowerArr[0].Top = tabControl.TabPages[1].Height - btnExportBorrowerArr[0].Height - 15;
                    }
                    if (txtSearchBorrowerArr.Length > 0)
                    {
                        txtSearchBorrowerArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                        txtSearchBorrowerArr[0].Width = tabControl.TabPages[1].Width - txtSearchBorrowerArr[0].Left - 20;
                    }

                    // Tab Page 3: Transactions
                    Control[] gridTransactionsArr = tabControl.TabPages[2].Controls.Find("gridTransactionsReport", true);
                    Control[] btnExportTransactionArr = tabControl.TabPages[2].Controls.Find("btnExportTransaction", true);
                    Control[] txtSearchTransactionArr = tabControl.TabPages[2].Controls.Find("txtSearchTransaction", true);
                    Control[] filterGroupArr = tabControl.TabPages[2].Controls.Find("groupBox1", true);

                    if (filterGroupArr.Length > 0)
                    {
                        GroupBox filterGb = (GroupBox)filterGroupArr[0];
                        filterGb.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                        filterGb.Width = tabControl.TabPages[2].Width - (filterGb.Left * 2);

                        Control[] applyBtnArr = filterGb.Controls.Find("btnApplyFilter", true);
                        Control[] resetBtnArr = filterGb.Controls.Find("btnResetFilter", true);
                        if (applyBtnArr.Length > 0) applyBtnArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Right;
                        if (resetBtnArr.Length > 0) resetBtnArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Right;
                    }
                    if (gridTransactionsArr.Length > 0)
                    {
                        gridTransactionsArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
                        gridTransactionsArr[0].Width = tabControl.TabPages[2].Width - (gridTransactionsArr[0].Left * 2);
                        gridTransactionsArr[0].Height = tabControl.TabPages[2].Height - gridTransactionsArr[0].Top - 60;
                    }
                    if (btnExportTransactionArr.Length > 0)
                    {
                        btnExportTransactionArr[0].Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
                        btnExportTransactionArr[0].Left = tabControl.TabPages[2].Width - btnExportTransactionArr[0].Width - 20;
                        btnExportTransactionArr[0].Top = tabControl.TabPages[2].Height - btnExportTransactionArr[0].Height - 15;
                    }
                    if (txtSearchTransactionArr.Length > 0)
                    {
                        txtSearchTransactionArr[0].Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                        txtSearchTransactionArr[0].Width = tabControl.TabPages[2].Width - txtSearchTransactionArr[0].Left - 20;
                    }
                }
            }
        }

        private static void StyleControls(Control.ControlCollection controls)
        {
            foreach (Control ctrl in controls)
            {
                // GroupBoxes (make them cleaner)
                if (ctrl is GroupBox gb)
                {
                    gb.Font = SmallBoldFont;
                    gb.ForeColor = SidebarColor;
                    gb.BackColor = White;
                    StyleControls(gb.Controls);
                }
                // TextBoxes
                else if (ctrl is TextBox txt)
                {
                    txt.Font = TextFont;
                    txt.BackColor = White;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                // ComboBoxes
                else if (ctrl is ComboBox cmb)
                {
                    cmb.Font = TextFont;
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                // DateTimePickers
                else if (ctrl is DateTimePicker dtp)
                {
                    dtp.Font = TextFont;
                }
                // DataGridViews
                else if (ctrl is DataGridView dgv)
                {
                    StyleGrid(dgv);
                }
                // Buttons
                else if (ctrl is Button btn)
                {
                    StyleButton(btn);
                }
                // Labels
                else if (ctrl is Label lbl)
                {
                    if (lbl.Font.Size < 12)
                    {
                        lbl.Font = TextFont;
                    }
                }
                
                // Recursive call for Panels and TabControls
                if (ctrl.HasChildren)
                {
                    StyleControls(ctrl.Controls);
                }
            }
        }

        public static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = SmallBoldFont;
            btn.ForeColor = White;
            btn.Cursor = Cursors.Hand;
            btn.Height = 32;

            // Apply semantic colors depending on text name
            string text = btn.Text.ToLower();
            if (text.Contains("save") || text.Contains("borrow") || text.Contains("add"))
            {
                btn.BackColor = SuccessColor;
            }
            else if (text.Contains("delete") || text.Contains("remove"))
            {
                btn.BackColor = DangerColor;
            }
            else if (text.Contains("update") || text.Contains("edit") || text.Contains("return") || text.Contains("apply"))
            {
                btn.BackColor = PrimaryColor;
            }
            else if (text.Contains("clear") || text.Contains("reset"))
            {
                btn.BackColor = NeutralGray;
            }
            else
            {
                btn.BackColor = SidebarColor;
            }
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = White;
            grid.BorderStyle = BorderStyle.None;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 247, 250);
            grid.EnableHeadersVisualStyles = false;
            
            // Header Styles
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = White;
            grid.ColumnHeadersDefaultCellStyle.Font = SmallBoldFont;
            grid.ColumnHeadersHeight = 35;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // Row Styles
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Color.FromArgb(230, 235, 240);
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.DefaultCellStyle.Font = TextFont;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(212, 230, 241);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(44, 62, 80);
            grid.RowTemplate.Height = 30;
        }
    }
}
