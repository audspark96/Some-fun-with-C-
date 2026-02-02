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
    public partial class frmpayroll : Form
    {
        public frmpayroll()
        {
            InitializeComponent();
        }
        const double FICArate = 0.065;
        double hours = 0;
        double rate = 0;

        private double grossPay(double hours, double rate)
        {
            double grossPay;

            if (hours <= 40)
            {
                grossPay = hours * rate;
            }
            else
            {
                double regularPay = 40 * rate;
                double overtimePay = (hours - 40) * rate * 1.5;
                grossPay = regularPay + overtimePay;
            }


            return grossPay;
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            this.Hide();
        }


        //Clear button
        private void button2_Click(object sender, EventArgs e)
        {
            tbxHours.Clear();
            tbxPayRate.Clear();
            lbxCalculation.Items.Clear();   
            tbxHours.Focus();

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double hoursWorked = Convert.ToDouble(tbxHours.Text);
            double rateOfPay = Convert.ToDouble(tbxPayRate.Text);

            double gross = grossPay(hoursWorked, rateOfPay);
            double totalDeductions = Deductions(gross);
            NetPay(gross, totalDeductions);
        }
    
    private double Deductions(double grossPay)
        {
            double fica = grossPay * FICArate;
            double tax;

            if (grossPay <= 200)
            {
                tax = 0;
            }
            else if (grossPay < 500)
            {
                tax = grossPay * 0.05;
            }
            else
            {
                tax = grossPay * 0.075;
            }

            return fica + tax;
        }

        private void NetPay(double grossPay, double deductions)
        {
            double net = grossPay - deductions;

            lbxCalculation.Items.Clear();
            lbxCalculation.Items.Add("      Employee Pay:     ");
            lbxCalculation.Items.Add("Gross Pay:$" + grossPay.ToString("F2"));
            lbxCalculation.Items.Add("Deductions:$" + deductions.ToString("F2"));
            lbxCalculation.Items.Add("Net Pay: $" + net.ToString("F2"));
        }

        private void lbxCalculation_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    }
