using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Apps
{
    public partial class Form1 : Form
    {
        List<object> info = new List<object>();
        List<double> temp = new List<double>();
        double? firstValue = null;
        double currentvalue = 0;
        string currentOperator = "";
 

        public Form1()
        {
            InitializeComponent();
        }


        private void digitclick(object sender, MouseEventArgs e)
       {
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
            if (double.TryParse(input.Text, out double parsedValue) || firstValue != null)
            {
                info.Add(parsedValue);
            }
            if (firstValue == null)
            {
                firstValue = parsedValue;
            }

            currentOperator = button.Text;

            info.Add(currentOperator);

            currentOperator = "";

            input.Clear();
        }

        private void clearclick(object sender, EventArgs e)
        {
            input.Clear();
            temp.Clear();
            firstValue = null;
            info.Clear();
            currentvalue = 0;
            currentOperator = "";
        }

        private void equal(object sender, MouseEventArgs e)
        {
  
            if (double.TryParse(input.Text, out double parsedValue))
            {
                info.Add(parsedValue);
            }

            string operatorname = "+";

            currentvalue = 0; 
          
            foreach (object unknown in info)
            {
                Type unknownType = unknown.GetType();

                if (unknownType == typeof(double))
                {
                    double number = Convert.ToDouble(unknown);

                  
                    if (operatorname == "+")
                    {
                        currentvalue += number;
                    }
                    else if (operatorname == "-")
                    {
                        currentvalue -= number;
                    }
                    else if (operatorname == "*")
                    {
                        currentvalue *= number;
                    }
                    else if (operatorname == "/")
                    {
                        currentvalue /= number;
                    }

                }

                if (unknownType == typeof(string))
                {
                    
                    operatorname = unknown.ToString();
                }
            }

           
            input.Text = currentvalue.ToString();
            info.Clear();
            temp.Clear();
            firstValue = null;
        }
    }
}
