using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apps
{
    public partial class Form1 : Form
    {
        double resultvalue = 0;
        string operationPerfomed = "";
        bool isOperationPerfomed = false;

        public Form1()
        {
            InitializeComponent();
        }


        private void digitclick(object sender, MouseEventArgs e)
        {
            if ((input.Text == "0") || (isOperationPerfomed))
                input.Clear();

            isOperationPerfomed = false;
            var button = (Button)sender;
            
            if (button.Text == ",")
            {
                if (!input.Text.Contains(","))
                    input.Text = input.Text + button.Text;
            }
            else
            {
                input.Text = input.Text + button.Text;
            }
        }

        private void operatorclick(object sender, MouseEventArgs e)
        {
            Button button = (Button)sender;
            operationPerfomed = button.Text;
            resultvalue = double.Parse(input.Text);
            isOperationPerfomed = true;
        }

        private void clearclick(object sender, EventArgs e)
        {
            input.Text = "0";
            resultvalue = 0;
        }

        private void equal(object sender, MouseEventArgs e)
        {
            switch (operationPerfomed)
            {
                case "+":
                    input.Text = (resultvalue + double.Parse(input.Text)).ToString();
                    break;
                case "-":
                    input.Text = (resultvalue - double.Parse(input.Text)).ToString();
                    break;
                case "*":
                    input.Text = (resultvalue * double.Parse(input.Text)).ToString();
                    break;
                case "/":
                    input.Text = (resultvalue / double.Parse(input.Text)).ToString();
                    break;
                default:
                    break;
            }
            isOperationPerfomed = true;
        }
    }
}
