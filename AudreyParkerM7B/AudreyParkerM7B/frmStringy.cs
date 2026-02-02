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
    public partial class frmStringy: Form
    {
        public frmStringy()
        {
            InitializeComponent();
        }
        string input;
        string fLtrInput;
        string newOutput = "";
        
        private void btnChange_Click(object sender, EventArgs e)
        {
            input = tbxInput.Text;
            string firstLetter = input.Substring(0, 1);
            string restOfWord = input.Substring(1);

            try
            {
                if (fLtrInput == "a" || fLtrInput == "e" || fLtrInput == "i" || fLtrInput == "o" || fLtrInput == "u")
                {
                    newOutput = input + "way";
                }
                else
                {
                    newOutput = restOfWord + firstLetter + "ay";
                }

                lblOutput.Text = newOutput;
            }
            catch (Exception ex) {
                MessageBox.Show("Enter a word");
                    }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
