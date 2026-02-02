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
    public partial class frmClickMe: Form
    {
        public frmClickMe()
        {
            InitializeComponent();
            this.MouseClick += frmMouseClick;
        }

        private void frmClickMe_Load(object sender, EventArgs e)
        {

        }
        Random random = new Random();
        private void frmMouseClick(object sender, MouseEventArgs e)
        {
            int centerX = this.ClientSize.Width / 2;
            int centerY = this.ClientSize.Height / 2;

            this.Text = "X: " + e.X + " Y: " + e.Y;

            if (e.X == centerX && e.Y == centerY)
            {
                MessageBox.Show("Awesome Job!!");
            }

            this.BackColor = Color.FromArgb(
            random.Next(256),
            random.Next(256),
            random.Next(256)
            );  
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
