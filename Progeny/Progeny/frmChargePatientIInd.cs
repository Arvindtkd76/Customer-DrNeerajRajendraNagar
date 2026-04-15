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
    public partial class frmChargePatientIInd : Form
    {
        string strQuery;
        clschargepatient objchargepatient = new clschargepatient();
        clsVisitDay newvisitday = new clsVisitDay();
        clsconfiguration objconfig = new clsconfiguration();
        clsDBConnection objdbcon = new clsDBConnection();
        public frmChargePatientIInd()
        {
            InitializeComponent();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void frmChargePatient_Load(object sender, EventArgs e)
        //{
        //    fnClear();
        //    fnRefreshform();
        //}

        void fnRefreshform()
        {
            try
            {

                if (string.IsNullOrEmpty(txtOther.Text))
                {
                    txtOther.Text = Convert.ToString(0);
                }
                if (string.IsNullOrEmpty(txtSur.Text))
                {
                    txtSur.Text = Convert.ToString(0);
                }
                if (string.IsNullOrEmpty(txtDiscount.Text))
                {
                    txtDiscount.Text = Convert.ToString(0);
                }
               
               

                objconfig = new clsconfiguration();
                DataTable dt;
                dt = objconfig.fnQuery();
                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        txtCons.Text = dt.Rows[0][1].ToString();
                    }
                }

                newvisitday = new clsVisitDay();
                DataTable dt1;
                dt1 = newvisitday.fnQueryOutstandingamount(Convert.ToInt16(clsDBConnection.patvisitdayTag.ToString()), Convert.ToDateTime(clsDBConnection.selectedvisitdate));
                if (dt1 !=null)
                {
                    if (string.IsNullOrEmpty(dt1.Rows[0][0].ToString()))
                    {
                        txtOutstanding.Text = Convert.ToString(0);
                    }
                    else
                    {
                       if (dt1.Rows.Count > 0)
                        {
                            txtOutstanding.Text = (dt1.Rows[0][0].ToString());
                        }
                    }
                }

                decimal decTotalcharge;
                decTotalcharge = Convert.ToDecimal(txtVcc.Text) + Convert.ToDecimal(txtCons.Text) + Convert.ToDecimal(txtSur.Text) + Convert.ToDecimal(txtOther.Text) + Convert.ToDecimal(txtOutstanding.Text);
                txtTotalcharge.Text= Convert.ToString(decTotalcharge);
                txtTotalamount.Text = Convert.ToString(decTotalcharge);
            }
            catch
            {
                Interaction.MsgBox("Error in refresh form . Please contact administrator");
            }
            finally
            {
                objconfig = null;
            }
        }
        void fnClear()
        {
            txtVcc.Text = Convert.ToString(0);
            txtCons.Text = Convert.ToString(0);
            txtSur.Text = Convert.ToString(0);
            txtOther.Text = Convert.ToString(0);
            txtOutstanding.Text = Convert.ToString(0);
            txtTotalcharge.Text = Convert.ToString(0);
            txtDiscount.Text = Convert.ToString(0);
            txtTotalamount.Text = Convert.ToString(0);
            txtPaidamount.Text = Convert.ToString(0);

        }

      private void CmdSave_Click(object sender, EventArgs e)
        {
            
            try
            {
                
                objchargepatient = new clschargepatient();
                strQuery = objchargepatient.fnupdatechargepatient(Convert.ToInt16(clsDBConnection.patvisitdayTag.ToString()), Convert.ToDateTime(clsDBConnection.selectedvisitdate), Convert.ToDecimal(txtVcc.Text.ToString()), Convert.ToDecimal(txtCons.Text.ToString()), Convert.ToDecimal(txtTotalamount.Text.ToString()), Convert.ToDecimal(txtPaidamount.Text.ToString()), Convert.ToDecimal(txtDiscount.Text.ToString()), Convert.ToDecimal(txtSur.Text.ToString()), Convert.ToDecimal(txtOther.Text.ToString()));
                this.Close();
               
            }
            catch
            {
                Interaction.MsgBox("Error in save. Please contact administrator");
            }
            finally
            {
                objchargepatient = null;
                strQuery = null;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                objconfig = new clsconfiguration();
                DataTable dt;
                dt = objconfig.fnQuery();
                txtCons.Text = dt.Rows[0][1].ToString();
                decimal decTotalcharge;
                decTotalcharge = Convert.ToDecimal(txtVcc.Text) + Convert.ToDecimal(txtCons.Text) + Convert.ToDecimal(txtSur.Text) + Convert.ToDecimal(txtOther.Text) + Convert.ToDecimal(txtOutstanding.Text);
                txtTotalcharge.Text = Convert.ToString(decTotalcharge);
                txtTotalamount.Text = Convert.ToString(decTotalcharge);
                txtDiscount.Text = Convert.ToString(0);
            }
            else if (checkBox1.Checked == true)
            {
                objconfig = new clsconfiguration();
                DataTable dt;
                dt = objconfig.fnQuery();
                txtCons.Text = dt.Rows[0][3].ToString();
                decimal decTotalcharge;
                decTotalcharge = Convert.ToDecimal(txtVcc.Text) + Convert.ToDecimal(txtCons.Text) + Convert.ToDecimal(txtSur.Text) + Convert.ToDecimal(txtOther.Text) + Convert.ToDecimal(txtOutstanding.Text);
                txtTotalcharge.Text = Convert.ToString(decTotalcharge);
                txtTotalamount.Text = Convert.ToString(decTotalcharge);
                txtDiscount.Text = Convert.ToString(0);
            }

        }

        private void txtVcc_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtCons_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtSur_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtOther_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtOutstanding_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtTotalcharge_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtTotalamount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtPaidamount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((Strings.Asc(e.KeyChar) >= 46 & Strings.Asc(e.KeyChar) <= 57) | Strings.Asc(e.KeyChar) == 8)
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;

            }
        }

        private void txtCons_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtVcc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtSur_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtOther_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtOutstanding_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtTotalcharge_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtDiscount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtTotalamount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtPaidamount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtOther_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fnRefreshform();
                if (string.IsNullOrEmpty(txtOther.Text))
                {
                    txtOther.Text = Convert.ToString(0);
                }
                
                decimal decTotalcharge;
                decTotalcharge = Convert.ToDecimal(txtVcc.Text) + Convert.ToDecimal(txtCons.Text) + Convert.ToDecimal(txtSur.Text) + Convert.ToDecimal(txtOther.Text) + Convert.ToDecimal(txtOutstanding.Text);
                txtTotalcharge.Text = Convert.ToString(decTotalcharge);
                txtTotalamount.Text = Convert.ToString(decTotalcharge);
            }
            catch
            {
                Interaction.MsgBox("txtother error");
            }

        }

        private void txtSur_TextChanged(object sender, EventArgs e)
        {
            fnRefreshform();
            if (string.IsNullOrEmpty(txtSur.Text))
            {
                txtSur.Text = Convert.ToString(0);
            }

            decimal decTotalcharge;
            decTotalcharge = Convert.ToDecimal(txtVcc.Text) + Convert.ToDecimal(txtCons.Text) + Convert.ToDecimal(txtSur.Text) + Convert.ToDecimal(txtOther.Text) + Convert.ToDecimal(txtOutstanding.Text);
            txtTotalcharge.Text = Convert.ToString(decTotalcharge);
            txtTotalamount.Text = Convert.ToString(decTotalcharge);


        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            fnRefreshform();
            if (string.IsNullOrEmpty(txtDiscount.Text))
            {
                txtDiscount.Text = Convert.ToString(0);
            }

            decimal decTotalcharge;
            decTotalcharge = Convert.ToDecimal(txtVcc.Text) + Convert.ToDecimal(txtCons.Text) + Convert.ToDecimal(txtSur.Text) + Convert.ToDecimal(txtOther.Text) + Convert.ToDecimal(txtOutstanding.Text);
            txtTotalcharge.Text = Convert.ToString(decTotalcharge);
            decimal decDescount;
            decDescount=Convert.ToDecimal(txtDiscount.Text);
            txtTotalamount.Text = Convert.ToString(decTotalcharge - decDescount);


        }

        private void frmChargePatientIInd_Load(object sender, EventArgs e)
        {
            fnClear();
            fnRefreshform();
        }

        
    }
}
