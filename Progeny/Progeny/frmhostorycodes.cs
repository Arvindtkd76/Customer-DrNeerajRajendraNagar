using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.OleDb;
using Microsoft.VisualBasic;
using Patient;

namespace Progeny
{
    public partial class frmhostorycodes : Form
    {

        clsDBConnection objdbcon = new clsDBConnection();
        public frmhostorycodes()
        {
            InitializeComponent();
        }

      

        private void frmhostorycodes_Load(object sender, EventArgs e)
        {

        }

        private void cmdexit_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        private void listhistorycode_Click(object sender, EventArgs e)
        {
            if (listhistorycode.Text=="Pre Natal History")
            {
                clsDBConnection.historyflag = "PEH";
                frmhistory history = new frmhistory();
                history.ShowDialog();
            }

            if (listhistorycode.Text == "Past History")
            {
                clsDBConnection.historyflag = "PAH";
                frmhistory history = new frmhistory();
                history.ShowDialog();
            }
            if (listhistorycode.Text == "Family History")
            {
                clsDBConnection.historyflag = "FH";
                frmhistory history = new frmhistory();
                history.ShowDialog();
            }
            if (listhistorycode.Text == "Genetic History")
            {
                clsDBConnection.historyflag = "GH";
                frmhistory history = new frmhistory();
                history.ShowDialog();
            }

            if (listhistorycode.Text == "Dentistry")
            {
                clsDBConnection.historyflag = "DEN";
                frmhistory history = new frmhistory();
                history.ShowDialog();
            }

        }
    }
}
