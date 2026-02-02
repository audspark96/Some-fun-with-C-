using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AudreyParkerM7B
{
    public partial class frmRead: Form
    {
        public frmRead()
        {
            InitializeComponent();
        }
        StreamReader inputFile;
        string[] grades = new string[6];
        int count = 0;
        int total= 0;
        string line;
        int average = 0;
        
        private void frmRead_Load(object sender, EventArgs e)
        {
            inputFile = File.OpenText("grades.txt");


        //    while (!inputFile.EndOfStream)
        //    {
        //        string line = inputFile.ReadLine();
        //        grades[count] = Convert.ToDouble(line);
        //        grades = double.Parse(line);
        //        lbxGrades.Items.Add(grades[count]);
        //        count++;




            //    }
            //    inputFile.Close();

            }


          

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void btnGrades_Click(object sender, EventArgs e)
        {

            double total = 0;
            for (int i = 0; i < grades.Length; i++)
            {
                //total += grades[i];
            }

            double average = total / grades.Length;
            string letter = "";

            if (average >= 90)
            {
                letter = "A";
            }
            else if (average >= 80)
            {
                letter = "B";
            }
            else if (average >= 70)
            {
                letter = "C";
            }
            else if (average >= 60)
            {
                letter = "D";
            }
            else
            {
                letter = "F";
            }

            // Show the results in the labels
            lblTotall.Text =  total.ToString("F2");
            lblAverage.Text =  average.ToString("F2");
            lblGradeLetter.Text =   letter;
        }
    }
}
