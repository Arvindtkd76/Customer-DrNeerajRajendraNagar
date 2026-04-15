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
    public partial class frmInvoiceDialog : Form
    {

        clsRegPatient objRegPatient = new clsRegPatient();
        clsDBConnection objdbcon = new clsDBConnection();
        public string invoiceNumber { get; set; }
        public int patientID { get; set; }
        public frmInvoiceDialog()
        {
            InitializeComponent();
        }

      

        //private void frmhostorycodes_Load(object sender, EventArgs e)
        //{
        //    fnRefreshForm();
        //}

        private void cmdexit_Click(object sender, EventArgs e)
        {

            this.Close();

        }
        void fnRefreshForm()
        {
            try
            {
                objRegPatient = new clsRegPatient();
                DataTable dt;
                dt = objRegPatient.fnQueryInvoiceDialog();
                grdInvoice.DataSource = dt;
                grdInvoice.Columns[0].Visible = true;
                grdInvoice.Columns[1].Visible = false;
                grdInvoice.Columns[0].Width = 260;
                grdInvoice.Columns[0].HeaderText = "Invoice No";
                grdInvoice.Columns[1].Width = 200;
                grdInvoice.Columns[0].HeaderText = "Patient ID";

            }
            catch
            {
                Interaction.MsgBox("Error in refresh form. Please contact administrator");
            }
            finally
            {
                objRegPatient = null;
            }
        }

        private void frmInvoiceDialog_Load(object sender, EventArgs e)
        {
            fnRefreshForm();
            cmbINVSec.SelectedIndex = 0;
        }

        private void grdInvoice_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex > -1)
            {
                DialogResult = System.Windows.Forms.DialogResult.OK;
                if (grdInvoice.RowCount > 0)
                {
                    patientID = Convert.ToInt32(grdInvoice.CurrentRow.Cells[1].Value);
                    invoiceNumber = Convert.ToString(grdInvoice.CurrentRow.Cells[0].Value);
                }
                this.Close();
            }
        }
     
    }
}
