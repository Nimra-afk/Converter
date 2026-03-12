using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UnitConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {

            double value;

            if (!double.TryParse(txtValue.Text, out value))
            {
                MessageBox.Show("Please enter a valid number");
                return;
            }
            string fromUnit = cmbFrom.Text; string toUnit = cmbTo.Text; double result = 0;
            if (fromUnit == "Meter" && toUnit == "Kilometer") result = value / 1000; 
            else if (fromUnit == "Kilometer" && toUnit == "Meter") result = value * 1000; 
            else if (fromUnit == "Meter" && toUnit == "Centimeter") result = value * 100; 
            else if (fromUnit == "Centimeter" && toUnit == "Meter") result = value / 100; 
            else if (fromUnit == "Kilogram" && toUnit == "Gram") result = value * 1000; 
            else if (fromUnit == "Gram" && toUnit == "Kilogram") result = value / 1000; 
            else if (fromUnit == "Kilogram" && toUnit == "Pound") result = value * 2.20462; 
            else if (fromUnit == "Pound" && toUnit == "Kilogram") result = value / 2.20462; 
            else if (fromUnit == "Second" && toUnit == "Minute") result = value / 60; 
            else if (fromUnit == "Minute" && toUnit == "Second") result = value * 60; 
            else if (fromUnit == "Minute" && toUnit == "Hour") result = value / 60; 
            else if (fromUnit == "Hour" && toUnit == "Minute") result = value * 60; 
            else if (fromUnit == toUnit) result = value;


            else { MessageBox.Show("Invalid conversion between different unit categories."); return; }


            lblResult.Text = "Result: " + result.ToString();



        }
    }
}