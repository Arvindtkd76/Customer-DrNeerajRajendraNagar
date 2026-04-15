using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Progeny
{
    public partial class frmConversionScale : Form
    {
        bool blCalculate = false;
        public frmConversionScale()
        {
            InitializeComponent();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            if (blCalculate == false)
            {
                blCalculate = true;
                if (label1.Text == "Weight(Kg)")
                {
                    decimal weightkg = numericUpDown1.Value;
                    decimal dcponds;

                    dcponds = Convert.ToDecimal(2.204);
                    decimal total;
                    total = weightkg * dcponds;
                    numericUpDown2.DecimalPlaces = 3;
                    numericUpDown2.Value = total;
                }
                else if (label1.Text == "Height(Cms)")
                {
                    decimal heightcms = numericUpDown1.Value;
                    decimal heightinches;

                    heightinches = Convert.ToDecimal(.3937);
                    decimal total;
                    total = heightcms * heightinches;
                    numericUpDown2.DecimalPlaces = 3;
                    numericUpDown2.Value = total;
                }
                else if (label1.Text == "Temp(Celsius)")
                {

                    numericUpDown2.Increment = 0.1M;

                    numericUpDown1.Increment = 0.1M;

                    decimal celsius = numericUpDown1.Value;
                    decimal total;
                    total = Convert.ToDecimal(((celsius) * 9 / 5) + 32);
                    numericUpDown2.DecimalPlaces = 3;
                    numericUpDown2.Value = total;
                }
            }
            else
                blCalculate = false;
       }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            if (blCalculate == false)
            {
                blCalculate = true;
                if (label2.Text == "Weight(lb)")
                {

                    numericUpDown2.DecimalPlaces = 3;
                    decimal weightkg;
                    decimal dcponds = numericUpDown2.Value;

                    weightkg = Convert.ToDecimal(0.453);
                    decimal total;
                    total = (weightkg * dcponds);
                    numericUpDown1.DecimalPlaces = 3;
                    numericUpDown1.Value = (total);
                }
                else if (label2.Text == "Height(Inches)")
                {
                    numericUpDown2.DecimalPlaces = 3;
                    decimal heightcms;
                    decimal heightinches = numericUpDown2.Value;

                    heightcms = Convert.ToDecimal(2.54);
                    decimal total;
                    total = (heightcms * heightinches);
                    numericUpDown1.DecimalPlaces = 3;
                    numericUpDown1.Value = (total);

                }

                else if (label2.Text == "Temp(Fahrenheit)")
                {

                    numericUpDown1.Increment = 0.1M;
                    numericUpDown1.DecimalPlaces = 3;
                    numericUpDown2.DecimalPlaces = 3;
                    if (numericUpDown2.Value >= 89)
                    {

                        numericUpDown2.Increment = 0.1M;
                        decimal fahrenheit = numericUpDown2.Value;
                        decimal total;

                        total = Convert.ToDecimal((fahrenheit - 32) * 5 / 9);

                        numericUpDown1.Value = total;
                    }

                }
            }
            else
                blCalculate = false;
        }
        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void cmdwieghtpounds_Click(object sender, EventArgs e)
        {
            groupBox1.Text = "Kg-Pounds";
            label1.Text = "Weight(Kg)";
            label2.Text = "Weight(lb)";
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;

        }
        private void cmdcmsinches_Click(object sender, EventArgs e)
        {           
            groupBox1.Text = "Cms-Inches";
            label1.Text = "Height(Cms)";
            label2.Text = "Height(Inches)";
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
        }
        private void cmdcelfar_Click(object sender, EventArgs e)
        {
            groupBox1.Text = "Celsius-Fahrenheit";
            label1.Text = "Temp(Celsius)";
            label2.Text = "Temp(Fahrenheit)";
            numericUpDown1.Value = Convert.ToDecimal(0);
            numericUpDown2.Value = Convert.ToDecimal(0);
        }
        private void numericUpDown1_Click(object sender, EventArgs e)
        {
            numericUpDown1.DecimalPlaces = 0;
        }
        private void numericUpDown2_Click(object sender, EventArgs e)
        {
            numericUpDown2.DecimalPlaces = 0;
        }
    }
}
