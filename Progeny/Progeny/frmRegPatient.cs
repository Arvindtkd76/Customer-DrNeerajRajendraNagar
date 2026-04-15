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
using Progeny.Model;
using System.Linq;

namespace Progeny
{
    public partial class frmRegPatient : Form
    {
        clsNewPatient objpatient;
        string strQuery;
        clsRegPatient objRegPatient = new clsRegPatient();
        clsDBConnection objdbcon = new clsDBConnection();
        int patientID;
        string patientName;
        string strSex;
        string strUHID;
        string strAge;
        public frmRegPatient()
        {
            InitializeComponent();
        }

        private void cmdexit1_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        void fnRefreshForm()
        {

            try
            {
                objRegPatient = new clsRegPatient();
                DataTable dt;
                dt = objRegPatient.fnQuerylstPatientFill(txtsearch.Text.Trim());
                lstpatient.DataSource = dt;
                lstpatient.DisplayMember = "Patname";
                lstpatient.ValueMember = "PatientID";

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
        void fncmbPanchkarmaTherapyName()
        {

            try
            {
                objRegPatient = new clsRegPatient();
                DataTable dt;
                dt = objRegPatient.fnQueryPanchkarmaTherapyNameFill();
                cmbPanchkarma.DataSource = dt;
                cmbPanchkarma.DisplayMember = "Name";
                cmbPanchkarma.ValueMember = "Inv2ID";
                cmbPanchkarma.SelectedIndex = -1;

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


        void fnRefMaxInvoiceNo()
        {
            objRegPatient = new clsRegPatient();
            DataTable dtMax;
            dtMax = objRegPatient.fnQueryMaxInvoice();
            if (Convert.ToString(dtMax.Rows[0][0]) == "")
            {
                txtInvoiceNo.Text = string.Format("{0:000}", "000" + 1);

            }
            else
            {
                txtInvoiceNo.Text = string.Format("{0:0000}", Convert.ToInt16(dtMax.Rows[0][0].ToString()) + 1);
            }

        }


        private void frmRegPatient_Load(object sender, EventArgs e)
        {
            fnRefreshForm();

            objRegPatient = new clsRegPatient();
            fncmbPanchkarmaTherapyName();
            cmbPaymentMode.SelectedIndex = 0;
            fnRefMaxInvoiceNo();
            cmbINVSec.SelectedIndex = 0;

        }

        private void lstpatient_Click(object sender, EventArgs e)
        {

            cmdshowDet.Text = "";
            objRegPatient = new clsRegPatient();

            DataTable dt;
            dt = objRegPatient.fnQuerylstClick(Convert.ToInt16(lstpatient.SelectedValue.ToString()));
            if (dt != null)
            {
                if (dt.Rows.Count > 0)
                {
                    string strBloodGroup = string.Empty;
                    if (Convert.ToString(dt.Rows[0][10])==string.Empty)
                      strBloodGroup = dt.Rows[0][10].ToString();
                    else if (Convert.ToString(dt.Rows[0][10]) == "P")
                      strBloodGroup = "Positive";
                   else
                        strBloodGroup = "Negative";

                    cmdshowDet.Text = (dt.Rows[0][2].ToString() + "-" + dt.Rows[0][3].ToString()) + Environment.NewLine + dt.Rows[0][4].ToString() + "  " + dt.Rows[0][1].ToString() + "  " + "  UHID  :" + dt.Rows[0][14].ToString() + "  " + Environment.NewLine + "Sex  : " + dt.Rows[0][5].ToString() + "  " + Environment.NewLine + "Age : " + dt.Rows[0][8] + Environment.NewLine + "Blood Group : " + dt.Rows[0][9] + " " + (strBloodGroup) + Environment.NewLine + "Address : " + dt.Rows[0][11] + Environment.NewLine + "Phone : " + dt.Rows[0][12] + Environment.NewLine + "Father Mobile : " + dt.Rows[0][13];
                    patientID = Convert.ToInt32(dt.Rows[0][0].ToString());
                    patientName = dt.Rows[0][1].ToString();
                    strSex = dt.Rows[0][5].ToString();
                    strUHID = dt.Rows[0][14].ToString();
                    strAge = dt.Rows[0][8].ToString();
                }

            }

        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {

            fnRefreshForm();

        }

        private void cmdcanceltype_Click(object sender, EventArgs e)
        {

            fnRefreshForm();

        }


        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtRatePerDay_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
            {
                e.Handled = true;
                return;
            }
        }

        private void txtNoOfDays_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (!string.IsNullOrEmpty(txtNoOfDays.Text))
                {
                    e.Handled = true; System.Windows.Forms.SendKeys.Send("{TAB}");
                }
            }
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            //if ((!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.')) || (txtNoOfDays.Text.IndexOf('.') > -1))
            //    e.Handled = true;
        }

        private void cmbPanchkarma_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Keys.Enter)
            {
                if (cmbPanchkarma.Text != string.Empty)
                {
                    if (cmbPanchkarma.SelectedValue != null)
                    {

                        e.Handled = true; SendKeys.Send("{TAB}");
                        int tID = Convert.ToInt32(cmbPanchkarma.SelectedValue);
                        objRegPatient = new clsRegPatient();
                        DataTable dt;
                        dt = objRegPatient.fnQueryPanchkarmaTherapyNameFind(tID);
                        if (dt != null)
                        {
                            if (dt.Rows.Count > 0)
                            {
                                txtRatePerDay.Text = "";
                                txtNoOfDays.Text = "";
                                txtRatePerDay.Text = dt.Rows[0][0].ToString();

                            }

                        }
                        //txtRatePerDay.Text = "";


                    }

                    else
                    {
                        MessageBox.Show("This Therapy Name is not Available!!");
                        cmbPanchkarma.SelectedIndex = -1;
                        cmbPanchkarma.Focus();
                    }

                }
            }
        }

        private void cmbPanchkarma_SelectionChangeCommitted(object sender, EventArgs e)
        {

            int sellerID = Convert.ToInt32(cmbPanchkarma.SelectedValue);

            if (cmbPanchkarma.SelectedValue != null)
            {
                objRegPatient = new clsRegPatient();
                DataTable dt;
                dt = objRegPatient.fnQueryPanchkarmaTherapyNameFind(sellerID);
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {

                        txtRatePerDay.Text = "";
                        txtNoOfDays.Text = "";
                        txtRatePerDay.Text = dt.Rows[0][0].ToString();

                    }

                }
                //txtRatePerDay.Text = "";
            }



        }


        List<TherapyDetailAdd> TDetail = new List<TherapyDetailAdd>();
        List<Therapy> Det = new List<Therapy>();
        public class Therapy
        {
            public string TName { get; set; }
            public int TID { get; set; }
            public decimal TRate { get; set; }
            public int TNoofDays { get; set; }

            public decimal Amount { get; set; }

            public int ID { get; set; }

            public bool Void { get; set; }

            public int patbillIDNO { get; set; }

        }
        private bool isValid(TextBox textbox, string message)
        {
            if (!string.IsNullOrEmpty(textbox.Text))
                return true;
            MessageBox.Show(message);
            textbox.Focus();
            return false;
        }
        private void CMDAddInGrid_Click(object sender, EventArgs e)
        {

            if (cmbPanchkarma.SelectedValue == null)
            {
                MessageBox.Show("Please Select Therapy Name. !! ");
                cmbPanchkarma.Focus();
                return;
            }
            if (!isValid(txtNoOfDays, "Please Enter No Of Days !!"))
                return;

            //TherapyDetailAdd T = new TherapyDetailAdd();
            Therapy T = new Therapy();

            T.TName = cmbPanchkarma.Text;
            T.TID = (int)cmbPanchkarma.SelectedValue;
            T.TRate = Convert.ToDecimal(txtRatePerDay.Text);
            T.TNoofDays = Convert.ToInt16(txtNoOfDays.Text);
            T.Amount = Convert.ToDecimal(txtRatePerDay.Text) * Convert.ToInt16(txtNoOfDays.Text);
            T.ID = Det.Count() + 1;

            var item = Det.Where(t => t.TID.Equals(T.TID) && !t.Void);
            if (item.Count() > 0)
            {
                MessageBox.Show("This Therapy Name Is Allready Added !! ");
                txtRatePerDay.Text = "";
                txtNoOfDays.Text = "";
                cmbPanchkarma.Focus();
                return;
            }
            else
                Det.Add(T);

            grdPanchkarmaDetail.Rows.Insert(0, grdPanchkarmaDetail.Rows.Count + 1, T.TID, cmbPanchkarma.Text, txtRatePerDay.Text, txtNoOfDays.Text, (Convert.ToDecimal(txtRatePerDay.Text) * Convert.ToInt64(txtNoOfDays.Text)));
            CalculateTotal();
            cmbPanchkarma.SelectedIndex = -1;
            txtRatePerDay.Text = "";
            txtNoOfDays.Text = "";
            cmbPanchkarma.Focus();
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {

            var totalRecord = Det.Where(t => !t.Void);
            if (totalRecord.Count() == 0)
            {
                MessageBox.Show("Please Add  Therapy Name IN Grid  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbPanchkarma.Focus();
                return;
            }
            if (cmdshowDet.Text == "")
            {
                MessageBox.Show("Please Select Patient Name  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lstpatient.Focus();
                return;
            }

            if (txtPaid.Text == "")
            {
                MessageBox.Show("Total Amount should be atleast 1. !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPaid.Focus();
                return;
            }

            try
            {
                objRegPatient = new clsRegPatient();
                if (Det.Any())
                {



                    foreach (Therapy D in Det.Where(t => !t.Void))
                    {
                        TherapyDetailAdd tda = new TherapyDetailAdd();
                        tda.TherapyName = D.TName;
                        tda.TherapyID = D.TID;
                        tda.TherapyNoofDays = D.TNoofDays;
                        tda.TherapyRate = D.TRate;
                        tda.Amount = D.Amount;
                        tda.ID = D.ID;
                        tda.Void = D.Void;
                        tda.PbillIDNO = D.patbillIDNO;
                        tda.CurDate = Convert.ToDateTime(dtpDate.Text);
                        tda.PaidAmount = Convert.ToDecimal(txtPaid.Text);
                        tda.PayMode = cmbPaymentMode.Text;
                        tda.PatientID = patientID;
                        tda.PatientName = patientName;
                        tda.invNo = txtInvoiceNo.Text;
                        tda.invSecsion = cmbINVSec.Text;
                        tda.sexName = strSex;
                        tda.UHID = strUHID;
                        tda.Age = strAge;
                        TDetail.Add(tda);
                    }
                    if (CmdSave.Text == "Save")
                    {
                        strQuery = objRegPatient.fnInsertTherapyDetail(TDetail);
                        if (strQuery.Substring(0, 1) == "S")
                        {
                            Interaction.MsgBox(strQuery.Substring(3));
                            if (MessageBox.Show("Do You Want Print Invoice Report !!! ", "Invoice", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                Progeny.Report.rptInvoice PO = new Report.rptInvoice(TDetail);
                                PO.ShowPreview();
                            }
                            grdPanchkarmaDetail.Rows.Clear();
                            txtPaid.Text = "";
                            Det = new List<Therapy>();
                            TDetail = new List<TherapyDetailAdd>();
                            patientID = 0;
                            patientName = "";
                            cmdshowDet.Text = "";
                            strSex = "";
                            strUHID = "";
                            strAge = "";
                            lstpatient.ClearSelected();
                            fnRefMaxInvoiceNo();
                            dtpDate.Text = Convert.ToString(DateTime.Now);
                            txtPaid.Text = "";
                            txtTotal.Text = "";

                            cmbPaymentMode.SelectedIndex = 0;
                        }

                        else
                            Interaction.MsgBox(strQuery.Substring(3));
                    }
                    else
                    {
                        strQuery = objRegPatient.fnUpdateTherapyDetail(TDetail);
                        if (strQuery.Substring(0, 1) == "S")
                        {
                            Interaction.MsgBox(strQuery.Substring(3));
                            if (MessageBox.Show("Do You Want Print Invoice Report !!! ", "Invoice", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                Progeny.Report.rptInvoice PO = new Report.rptInvoice(TDetail);
                                PO.ShowPreview();
                            }
                           
                            TDetail = new List<TherapyDetailAdd>();
                            Det = new List<Therapy>();
                            grdPanchkarmaDetail.Rows.Clear();
                            fnRefMaxInvoiceNo();
                            txtPaid.Text = "";
                            cmdshowDet.Text = "";
                            patientID = 0;
                            patientName = "";
                            strSex = "";
                            strUHID = "";
                            strAge = "";
                            CmdSave.Text = "Save";
                            CMDAddInGrid.Enabled = true;
                            dtpDate.Text = Convert.ToString(DateTime.Now);
                            txtPaid.Text = "";
                            cmbPaymentMode.SelectedIndex = 0;
                            lstpatient.ClearSelected();
                            txtTotal.Text = "";
                        }

                        else
                            Interaction.MsgBox(strQuery.Substring(3));

                    }
                }

            }
            catch
            {
                Interaction.MsgBox("Error in save. Please contact administrator");
            }
            finally
            {
                objRegPatient = null;
                strQuery = null;
            }



        }

        private void grdPanchkarmaDetail_KeyDown(object sender, KeyEventArgs e)
        {
            bool isSelected = grdPanchkarmaDetail.SelectedCells.Count > 0 && grdPanchkarmaDetail.Focus();
            if (e.KeyCode == Keys.Delete)
            {
                if (isSelected)
                {
                    DataGridViewRow row = grdPanchkarmaDetail.CurrentRow;
                    var itemToRemove = Det.FirstOrDefault(t => t.TID.Equals(Convert.ToInt32(row.Cells["TherapyID"].Value)) && t.ID.Equals(Convert.ToInt32(row.Cells["SNO"].Value)));
                    if (itemToRemove != null)
                    {
                        if (itemToRemove.Void)
                        {
                            MessageBox.Show("Already Deleted  !!", "Invoice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            grdPanchkarmaDetail.ClearSelection();
                            return;
                        }
                        else
                        {
                            itemToRemove.Void = true;
                            grdPanchkarmaDetail.CurrentRow.DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                            grdPanchkarmaDetail.ClearSelection();
                            CalculateTotal();
                        }
                    }

                }
            }
        }

        private void cmdEdit_Click(object sender, EventArgs e)
        {
            using (frmInvoiceDialog inv = new frmInvoiceDialog())
            {
                if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    try
                    {
                        string invoiceNumber = inv.invoiceNumber;
                        int patID = inv.patientID;
                        grdPanchkarmaDetail.Rows.Clear();

                        TDetail = new List<TherapyDetailAdd>();
                        Det = new List<Therapy>();
                        objRegPatient = new clsRegPatient();
                        DataTable dt;
                        dt = objRegPatient.fnQuerygrdPanchkarmaDetailFill(invoiceNumber);
                        if (dt != null && dt.Rows.Count > 0)
                        {

                            foreach (DataRow item in dt.Rows)
                            {

                                txtInvoiceNo.Text = invoiceNumber;

                                txtPaid.Text = item["TherapyPaidAmount"].ToString();
                                cmbPaymentMode.Text = item["PaymentMode"].ToString();
                                dtpDate.Text = item["TherapyDate"].ToString();

                                CmdSave.Text = "Update";
                                CMDAddInGrid.Enabled = false;
                                Therapy GRD = new Therapy();

                                GRD.TName = item["TherapyName"].ToString();
                                GRD.TID = (int)item["TherapyID"];
                                GRD.patbillIDNO = (int)item["PatBillItemId"];

                                GRD.TRate = Convert.ToDecimal(item["TherapyRate"]);
                                GRD.TNoofDays = Convert.ToInt16(item["TherapyNoofDays"]);
                                GRD.Amount = Convert.ToDecimal(item["TherapyRate"]) * Convert.ToInt16(item["TherapyNoofDays"]);
                                GRD.ID = Det.Count() + 1;

                                Det.Add(GRD);

                                grdPanchkarmaDetail.Rows.Insert(0, grdPanchkarmaDetail.RowCount + 1, item["TherapyID"], item["TherapyName"], item["TherapyRate"], item["TherapyNoofDays"], (Convert.ToDecimal(item["TherapyRate"]) * Convert.ToInt64(item["TherapyNoofDays"])));
                                
                            }



                        }
                        CalculateTotal();
                        cmdshowDet.Text = "";
                        objRegPatient = new clsRegPatient();

                        DataTable dt1;
                        dt1 = objRegPatient.fnQuerylstClick(Convert.ToInt16(patID));
                        if (dt1 != null)
                        {
                            if (dt1.Rows.Count > 0)
                            {

                               
                                
                                string strBloodGroup = string.Empty;
                                if (Convert.ToString(dt1.Rows[0][10]) == string.Empty)
                                    strBloodGroup = dt1.Rows[0][10].ToString();
                                else if (Convert.ToString(dt1.Rows[0][10]) == "P")
                                    strBloodGroup = "Positive";
                                else
                                    strBloodGroup = "Negative";
                                cmdshowDet.Text = (dt1.Rows[0][2].ToString() + "-" + dt1.Rows[0][3].ToString()) + Environment.NewLine + dt1.Rows[0][4].ToString() + "  " + dt1.Rows[0][1].ToString() + "  " + "  UHID  :" + dt1.Rows[0][14].ToString() + "  " + Environment.NewLine + "Sex  : " + dt1.Rows[0][5].ToString() + "  " + Environment.NewLine + "Age : " + dt1.Rows[0][8] + Environment.NewLine + "Blood Group : " + dt1.Rows[0][9] + " " + (strBloodGroup) + Environment.NewLine + "Address : " + dt1.Rows[0][11] + Environment.NewLine + "Phone : " + dt1.Rows[0][12] + Environment.NewLine + "Father Mobile : " + dt1.Rows[0][13];
                               
                                patientID = Convert.ToInt32(dt1.Rows[0][0].ToString());
                                patientName = dt1.Rows[0][1].ToString();
                                strSex = dt1.Rows[0][5].ToString();
                                strUHID = dt1.Rows[0][14].ToString();
                                strAge = dt1.Rows[0][8].ToString();
                            }

                        }

                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                    finally
                    {
                        objRegPatient = null;

                    }

                }
            }
        }

        private void cmdClear_Click(object sender, EventArgs e)
        {
            TDetail = new List<TherapyDetailAdd>();
            Det = new List<Therapy>();
            grdPanchkarmaDetail.Rows.Clear();
            fnRefMaxInvoiceNo();
            txtPaid.Text = "";
            cmdshowDet.Text = "";
            patientID = 0;
            patientName = "";
            strSex = "";
            strUHID = "";
            strAge = "";
            CmdSave.Text = "Save";
            CMDAddInGrid.Enabled = true;
            dtpDate.Text = Convert.ToString(DateTime.Now);
            txtPaid.Text = "";
            cmbPaymentMode.SelectedIndex = 0;
            lstpatient.ClearSelected();
            txtTotal.Text = "";
            
        }

        private void cmdReprint_Click(object sender, EventArgs e)
        {

            using (frmInvoiceDialog inv = new frmInvoiceDialog())
            {
                if (inv.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    try
                    {
                        string invoiceNumber = inv.invoiceNumber;
                        int patID = inv.patientID;
                        string paymentMode = "";
                        DateTime invDate = DateTime.Now;
                        decimal paidAmount = 0;
                        TDetail = new List<TherapyDetailAdd>();
                        Det = new List<Therapy>();
                        objRegPatient = new clsRegPatient();
                        DataTable dt;
                        dt = objRegPatient.fnQuerygrdPanchkarmaDetailFill(invoiceNumber);
                        if (dt != null && dt.Rows.Count > 0)
                        {

                            foreach (DataRow item in dt.Rows)
                            {


                                paidAmount = Convert.ToDecimal(item["TherapyPaidAmount"].ToString());
                                paymentMode = item["PaymentMode"].ToString();
                                invDate = Convert.ToDateTime(item["TherapyDate"].ToString());


                                Therapy GRD = new Therapy();

                                GRD.TName = item["TherapyName"].ToString();
                                GRD.TID = (int)item["TherapyID"];
                                GRD.patbillIDNO = (int)item["PatBillItemId"];

                                GRD.TRate = Convert.ToDecimal(item["TherapyRate"]);
                                GRD.TNoofDays = Convert.ToInt16(item["TherapyNoofDays"]);
                                GRD.Amount = Convert.ToDecimal(item["TherapyRate"]) * Convert.ToInt16(item["TherapyNoofDays"]);
                                GRD.ID = Det.Count() + 1;

                                Det.Add(GRD);


                            }
                            objRegPatient = new clsRegPatient();
                            DataTable dt1;
                            dt1 = objRegPatient.fnQuerylstClick(Convert.ToInt16(patID));
                            if (dt1 != null && dt1.Rows.Count > 0)
                            {


                                //cmdshowDet.Text = (dt1.Rows[0][2].ToString() + "-" + dt1.Rows[0][3].ToString()) + Environment.NewLine + dt1.Rows[0][4].ToString() + "  " + dt1.Rows[0][1].ToString() + " " + Environment.NewLine + "Sex  : " + dt1.Rows[0][5].ToString() + "  " + Environment.NewLine + "Age : " + dt1.Rows[0][8] + Environment.NewLine + "Blood Group : " + dt1.Rows[0][9] + " " + (dt1.Rows[0][10].ToString() == "P" ? "Positive" : "Negative") + Environment.NewLine + "Address : " + dt1.Rows[0][11] + Environment.NewLine + "Phone : " + dt1.Rows[0][12] + Environment.NewLine + "Father Mobile : " + dt1.Rows[0][13];
                                patientID = Convert.ToInt32(dt1.Rows[0][0].ToString());
                                patientName = dt1.Rows[0][1].ToString();
                                strSex = dt1.Rows[0][5].ToString();
                                strUHID = dt1.Rows[0][14].ToString();
                                strAge = dt1.Rows[0][8].ToString();
                                if (MessageBox.Show("Do You Want Really Print Invoice Report !!! ", "Invoice", MessageBoxButtons.YesNo) == DialogResult.Yes)
                                {
                                    foreach (Therapy D in Det.Where(t => !t.Void))
                                    {
                                        TherapyDetailAdd tda = new TherapyDetailAdd();
                                        tda.TherapyName = D.TName;
                                        tda.TherapyID = D.TID;
                                        tda.TherapyNoofDays = D.TNoofDays;
                                        tda.TherapyRate = D.TRate;
                                        tda.Amount = D.Amount;
                                        tda.ID = D.ID;
                                        tda.Void = D.Void;
                                        tda.PbillIDNO = D.patbillIDNO;
                                        tda.CurDate = invDate;
                                        tda.PaidAmount = paidAmount;
                                        tda.PayMode = paymentMode;
                                        tda.PatientID = patientID;
                                        tda.PatientName = patientName;
                                        tda.invNo = invoiceNumber;
                                        tda.invSecsion = cmbINVSec.Text;
                                        tda.sexName = strSex;
                                        tda.UHID = strUHID;
                                        tda.Age = strAge;
                                        TDetail.Add(tda);


                                    }


                                    Progeny.Report.rptInvoice PO = new Report.rptInvoice(TDetail);
                                    PO.ShowPreview();
                                    patientID = 0;
                                    patientName = "";
                                    strSex = "";
                                    strUHID = "";
                                    strAge = "";
                                    TDetail = new List<TherapyDetailAdd>();
                                    Det = new List<Therapy>();

                                }
                            }


                        }




                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                    finally
                    {
                        objRegPatient = null;

                    }

                }
            }
        }
        private void CalculateTotal()
        {
           

            txtTotal.Text = string.Format("{0:0.00}", Det.Where(t => !t.Void).Sum(t => t.Amount));


        }



        private void grdPanchkarmaDetail_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Column4_KeyPress);
            if (grdPanchkarmaDetail.CurrentCell.ColumnIndex == 4) //Desired Column
            {
                TextBox tb = e.Control as TextBox;
                if (tb != null)
                {
                    tb.KeyPress += new KeyPressEventHandler(Column4_KeyPress);
                }
            }
        }
        private void Column4_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void grdPanchkarmaDetail_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //   var x = e.RowIndex;
                // var y = grdItem.CurrentRow.Cells[e.ColumnIndex].Value;
                // var z = grdItem.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;

                //var product = TransDetail.FirstOrDefault(t => t.ProductID.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["ItemID"].Value)) && t.SL.Equals(Convert.ToInt32(grdItem.CurrentRow.Cells["SNO"].Value)));
                var itemTO = Det.FirstOrDefault(t => t.TID.Equals(Convert.ToInt32(grdPanchkarmaDetail.CurrentRow.Cells["TherapyID"].Value)) && t.ID.Equals(Convert.ToInt32(grdPanchkarmaDetail.CurrentRow.Cells["SNO"].Value)));
                if (itemTO != null)
                {
                    itemTO.TNoofDays = Convert.ToInt32(grdPanchkarmaDetail.Rows[grdPanchkarmaDetail.CurrentRow.Index].Cells["Column4"].Value);
                    grdPanchkarmaDetail.Rows[e.RowIndex].Cells["Column4"].Value = itemTO.TNoofDays;
                    grdPanchkarmaDetail.Rows[e.RowIndex].Cells["Column5"].Value = (Convert.ToDecimal(grdPanchkarmaDetail.Rows[e.RowIndex].Cells["Column3"].Value) * Convert.ToInt64(grdPanchkarmaDetail.Rows[e.RowIndex].Cells["Column4"].Value));
                   
                }
            }
        }

        private void cmdAddnewPatient_Click(object sender, EventArgs e)
        {
            NewPatient f2 = new NewPatient();
            f2.ShowDialog();
            fnRefreshForm();

        }

       
    }
}

