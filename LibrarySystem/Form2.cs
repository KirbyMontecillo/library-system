using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibrarySystem
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            UIStyleHelper.StyleForm(this);
            // Apply professional flat colors to the main MenuStrip
            if (this.MainMenuStrip != null)
            {
                this.MainMenuStrip.BackColor = UIStyleHelper.SidebarColor;
                this.MainMenuStrip.ForeColor = UIStyleHelper.White;
                this.MainMenuStrip.Font = UIStyleHelper.SmallBoldFont;
                foreach (ToolStripItem item in this.MainMenuStrip.Items)
                {
                    item.ForeColor = UIStyleHelper.White;
                    if (item is ToolStripMenuItem tsmi)
                    {
                        foreach (ToolStripItem subItem in tsmi.DropDownItems)
                        {
                            subItem.ForeColor = Color.Black; // Contrast colors for dropdown text
                        }
                    }
                }
            }
        }

        private void OpenChildForm(Form childForm)
        {
            // Close any other open child forms to make layout clean and seamless
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm.GetType() != childForm.GetType())
                {
                    openForm.Close();
                }
                else
                {
                    openForm.WindowState = FormWindowState.Maximized;
                    openForm.Activate();
                    return;
                }
            }

            childForm.MdiParent = this;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.ControlBox = false;
            childForm.MinimizeBox = false;
            childForm.MaximizeBox = false;
            childForm.Dock = DockStyle.Fill;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
        }

        private void OpenReportsForm(int tabIndex)
        {
            frmReports repForm = null;
            foreach (Form openForm in this.MdiChildren)
            {
                if (openForm is frmReports)
                {
                    repForm = (frmReports)openForm;
                }
                else
                {
                    openForm.Close();
                }
            }

            if (repForm == null)
            {
                repForm = new frmReports();
                repForm.MdiParent = this;
                repForm.FormBorderStyle = FormBorderStyle.None;
                repForm.ControlBox = false;
                repForm.MinimizeBox = false;
                repForm.MaximizeBox = false;
                repForm.Dock = DockStyle.Fill;
                repForm.WindowState = FormWindowState.Maximized;
                repForm.Show();
            }

            repForm.SelectTab(tabIndex);
            repForm.WindowState = FormWindowState.Maximized;
            repForm.Activate();
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Books());
        }

        private void borrowerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Borrower());
        }

        private void borrowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBorrow());
        }

        private void returnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmReturn());
        }

        private void bookReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenReportsForm(0);
        }

        private void borrowerReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenReportsForm(1);
        }

        private void transactionReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenReportsForm(2);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
