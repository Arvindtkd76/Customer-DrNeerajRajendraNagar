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
    public partial class frmthermometer : Form
    {

       
        public frmthermometer()
        {
            InitializeComponent();
        }

        private void txtnumf_ValueChanged(object sender, EventArgs e)
        {

            textBox2.Text = (txtnumf.Value.ToString());


            double fahrenheit = System.Double.Parse(textBox2.Text);

            fahrenheit=(((fahrenheit - 32) * 5 / 9));
            textBox1.Text = Convert.ToString(fahrenheit);


           
           
        }

        private void txtnumc_ValueChanged(object sender, EventArgs e)
        {

            textBox1.Text=(txtnumc.Value.ToString());

           

            double celsius = System.Double.Parse(textBox1.Text);
            textBox2.Text=Convert.ToString(((celsius) * 9 / 5) + 32);
          


        }

       

        private void frmthermometer_Load(object sender, EventArgs e)
        {

            textBox1.Text = (txtnumc.Value.ToString());



            double celsius = System.Double.Parse(textBox1.Text);
            textBox2.Text = Convert.ToString(((celsius) * 9 / 5) + 32);

        }

        private void cmdclose_Click(object sender, EventArgs e)
        {

            this.Close();

        }
       
       
       
    }
}
