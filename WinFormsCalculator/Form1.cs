using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace newCalculator
{
    public partial class Form1 : Form
    {
        double num1 = 0;
        char op;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnNumsClick(object sender, EventArgs e)
        {
            if (txtCalculateBox.Text == "0")
            {
                txtCalculateBox.Text = "";
            }
            txtCalculateBox.Text += ((Button)sender).Text;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtCalculateBox.Text);
            num1 = 1 / num1;
            txtCalculateBox.Text = num1.ToString();
        }

        private void btnSquareRoot_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtCalculateBox.Text);
            num1 = Math.Sqrt(num1);
            txtCalculateBox.Text = num1.ToString();
        }

        private void btnReciprocalNum_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtCalculateBox.Text);
            num1 = -num1;
            txtCalculateBox.Text = num1.ToString();
        }

        private void btnClearTextbox_Click(object sender, EventArgs e)
        {
            txtCalculateBox.Text = "0";
        }

        private void btnRemoveOneNumFromRight_Click(object sender, EventArgs e)
        {
            txtCalculateBox.Text = txtCalculateBox.Text.Remove(txtCalculateBox.Text.Length - 1);
        }

        private void btnOpClick(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtCalculateBox.Text);
            op = Convert.ToChar(((Button)sender).Text);
            txtCalculateBox.Text = "0";
        }

        private void btnIsEqualTo_Click(object sender, EventArgs e)
        {
            double num2 = 0;
            num2 = Convert.ToDouble(txtCalculateBox.Text);
            switch (op)
            {
                case '+':
                    num1 = num1 + num2;
                    break;
                case '-':
                    num1 = num1 - num2;
                    break;
                case '×':
                    num1 = num1 * num2;
                    break;
                case '÷':
                    num1 = num1 / num2;
                    break;
                default:
                    break;
            }
            txtCalculateBox.Text = num1.ToString();
        }
    }
}
