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
    public partial class frmColor: Form
    {
        public frmColor()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Random rand = new Random();
            int randColor = rand.Next(0, 7);
            if (randColor == 1)
            {
                this.BackColor = Color.Red; 
            }
            else if (randColor == 2)
            {
                this.BackColor = Color.Blue;
            }
            else if (randColor == 3)
            {
                this.BackColor = Color.Green;
            }
            else if (randColor == 4)
            {
                this.BackColor = Color.Purple;
            }
            else if (randColor == 5)
            {
                this.BackColor = Color.Orange;
            }
            else
            {
                this.BackColor = Color.Yellow;
            }

        }
    }
}
