namespace VILLANUEVA_IT201NS_LabExam1_Midterm
{
    public partial class _1MAINPAGE : Form
    {
        public _1MAINPAGE()
        {
            InitializeComponent();
        }

        private void jeePOSIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _4JeePos_Inc newMDIChild = new _4JeePos_Inc();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _4JeePOS_Ordering newMDIChild = new _4JeePOS_Ordering();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Simple_POS newMDIChild = new Simple_POS();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSInc1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Admin_POS newMDIChild = new Admin_POS();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void jeePOSOrderingToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OrderingPOS_Admin newMDIChild = new OrderingPOS_Admin();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            User_AccountFrm newMDIChild = new User_AccountFrm();
            newMDIChild.MdiParent = this;
            newMDIChild.Show();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
