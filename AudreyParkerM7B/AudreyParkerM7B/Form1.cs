using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudreyParkerM7B
{
    public partial class FrmMain: Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void colorMeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmColor color = new frmColor();
            color.ShowDialog();
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuVWrite_Click(object sender, EventArgs e)
        {
            frmWriter writer = new frmWriter();
            writer.ShowDialog();
        }

        private void mnuVCalculate_Click(object sender, EventArgs e)
        {
            frmCalculate calculate = new frmCalculate ();
            calculate.ShowDialog();
        }

        private void mnuVStringy_Click(object sender, EventArgs e)
        {
            frmStringy stringy = new frmStringy();
            stringy.ShowDialog();
        }

        private void mnuVRead_Click(object sender, EventArgs e)
        {
            frmRead read = new frmRead();
            read.ShowDialog();
        }

        private void mnuVPayroll_Click(object sender, EventArgs e)
        {
            frmpayroll payroll = new frmpayroll();
            payroll.ShowDialog();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAbout about = new frmAbout();
            about.Show();
        }

        private void mnuVClick_Click(object sender, EventArgs e)
        {
            frmClickMe clickMe = new frmClickMe();  
            clickMe.ShowDialog();
        }
    }
}
