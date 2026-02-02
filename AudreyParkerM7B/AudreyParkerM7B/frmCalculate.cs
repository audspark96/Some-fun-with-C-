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
    public partial class frmCalculate: Form
    {
        public frmCalculate()
        {
            InitializeComponent();
        }

        int numOne = 0;
        int numTwo = 0;
        int result = 0;
        
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            numOne = int.Parse(tbxNumOne.Text);
            numTwo = int.Parse(tbxNumTwo.Text);
            switch (tbxOperand.Text)
            {
                case "+":
                    
                    result = numOne + numTwo;
                    lblResult.Text = result.ToString(); break;
                case "-":

                    result = numOne - numTwo;
                    lblResult.Text = result.ToString(); break;
                case "*":

                    result = numOne * numTwo;
                    lblResult.Text = result.ToString(); break;
                case "/":

                    result = numOne / numTwo;
                    lblResult.Text = result.ToString(); break;
                default: MessageBox.Show("Enter a valid Operand."); break;
            }
            
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
