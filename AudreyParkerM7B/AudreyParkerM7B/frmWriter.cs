using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;


namespace AudreyParkerM7B
{
    public partial class frmWriter: Form
    {
        public frmWriter()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            StreamWriter outputFile = new StreamWriter("even.txt");

            
            for (int i = 100; i <= 200; i += 2)
            {
                lbxEvenNum.Items.Add(i);         
                outputFile.WriteLine(i);    
            }

            outputFile.Close();
        }
    }
}
