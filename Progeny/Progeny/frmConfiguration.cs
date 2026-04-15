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
    public partial class frmConfiguration : Form
    {
        string strQuery;
        string strRoleRights = "";
        clsDBConnection objdbcon = new clsDBConnection();
        clsconfiguration objconfig = new clsconfiguration();
        public frmConfiguration()
        {
            InitializeComponent();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void frmConfigration_Load(object sender, EventArgs e)
        {
            fnRefreshForm();
            cmbpatient.Focus();
            strRoleRights = clsCommonFunction.fnRoleRight("Configuration", clslogin.intRoleID);
        }
        void fnRefreshForm()
        {
            try
            {
                objconfig = new clsconfiguration();
                DataTable dt;
                dt = objconfig.fnQuery();
                if (dt !=null)
                {
                    if (dt.Rows.Count == 1)
                    {

                        cmbpatient.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][0].ToString());
                        txtFirstvisit.Text=dt.Rows[0][1].ToString();
                        txtSubvisit.Text=dt.Rows[0][2].ToString();
                        Txtemergency.Text = dt.Rows[0][3].ToString();
                        txtDays.Text = dt.Rows[0][4].ToString();
                        if (Convert.ToBoolean(dt.Rows[0][5].ToString()) == true)
                        {
                            rdChart.Checked = true;
                        }
                        else
                        {
                            rdChart.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][6].ToString()) == true)
                        {
                            rdGraph.Checked = true;
                        }
                        else
                        {
                            rdGraph.Checked = false;
                        }
                        txtRevisitday.Text = dt.Rows[0][7].ToString();
                        if (Convert.ToBoolean(dt.Rows[0][8].ToString()) == true)
                        {
                            rdMax.Checked = true;
                        }
                        else
                        {
                            rdMax.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][9].ToString()) == true)
                        {
                            rdMin.Checked = true;
                        }
                        else
                        {
                            rdMin.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][10].ToString()) == true)
                        {
                            chkClosed.Checked = true;
                        }
                        else
                        {
                             chkClosed.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][11].ToString()) == true)
                        {
                            chkDuevcc.Checked = true;
                        }
                        else
                        {
                            chkDuevcc.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][12].ToString()) == true)
                        {
                            chkCasehistory.Checked = true;
                        }
                        else
                        {
                            chkCasehistory.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][13].ToString()) == true)
                        {
                            chkGrowthchart.Checked = true;
                        }
                        else
                        {
                            chkGrowthchart.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][14].ToString()) == true)
                        {
                            chkPresdrug.Checked = true;
                        }
                        else
                        {
                            chkPresdrug.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][15].ToString()) == true)
                        {
                            chkCashreceipt.Checked = true;
                        }
                        else
                        {
                            chkCashreceipt.Checked = false;
                        }
                        if (Convert.ToBoolean(dt.Rows[0][16].ToString()) == true)
                        {
                            chkClean.Checked = true;
                        }
                        else
                        {
                            chkClean.Checked = false;
                        }
                        txtCleanafter.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][17].ToString());
                        txtNextapp.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][18].ToString());
                        txtVccdue.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][19].ToString());
                        txtRefNoas.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][20].ToString());
                        if (strRoleRights.IndexOf("S") == -1)
                            save.Enabled = false;
                        else
                            save.Enabled = true;
                    }
                }

            }
            catch
            {
                Interaction.MsgBox("Error in refresh form. Please contact administrator");
            }
            finally
            {
                objconfig = null;
            }

        }

        private void cmdexit_Click(object sender, EventArgs e)
        {
            this.Dispose();

        }
        private void cmdcancel_Click(object sender, EventArgs e)
        {
            cmbpatient.SelectedIndex = 0;
            txtFirstvisit.Text =Convert.ToString(0);
            txtSubvisit.Text = Convert.ToString(0);
            txtDays.Text = Convert.ToString(0);
            Txtemergency.Text = Convert.ToString(0);

        }

        private void save_Click(object sender, EventArgs e)
        {
            try
            {
                objconfig = new clsconfiguration();
                bool blChart=false;
                if (rdChart.Checked==true)
                {
                       blChart=true;
                }
                bool blGraph=false;
                if (rdGraph.Checked==true)
                {
                      blGraph=true;
                }
                bool blMax = false;
                if (rdMax.Checked == true)
                {
                    blMax = true;
                }
                bool blMin = false;
                if (rdMin.Checked == true)
                {
                    blMin = true;
                }
                
                bool blClosed = false;
                if (chkClosed.Checked == true)
                {
                    blClosed = true;
                }
                bool blDuevcc = false;
                if (chkDuevcc.Checked == true)
                {
                    blDuevcc = true;
                }
                bool blCasehistory = false;
                if (chkCasehistory.Checked == true)
                {
                    blCasehistory = true;
                }
                bool blGrowthchart = false;
                if (chkGrowthchart.Checked == true)
                {
                    blGrowthchart = true;
                }
                bool blPresdrug = false;
                if (chkPresdrug.Checked == true)
                {
                    blPresdrug = true;
                }
              
               bool blCashreceipt = false;
                if (chkCashreceipt.Checked == true)
                {
                    blCashreceipt = true;
                }
                bool blClean = false;
                if (chkClean.Checked == true)
                {
                    blClean = true;
                }

                strQuery = objconfig.fnInsertconfiguration(clsCommonFunction.fnStringWithSingleQuote(cmbpatient.Text.Trim()), ((txtFirstvisit.Text) == "" ? 0 : Convert.ToDouble(txtFirstvisit.Text.Trim())), ((txtSubvisit.Text) == "" ? 0 : Convert.ToDouble(txtSubvisit.Text.Trim())), ((Txtemergency.Text) == "" ? 0 : Convert.ToDouble(Txtemergency.Text.Trim())), ((txtDays.Text) == "" ? 0 : Convert.ToInt16(txtDays.Text.Trim())), blChart, blGraph, ((txtRevisitday.Text) == "" ? 0 : Convert.ToInt16(txtRevisitday.Text.Trim())), blMax, blMin, blClosed, blDuevcc, blCasehistory, blGrowthchart, blPresdrug, blCashreceipt, blClean, clsCommonFunction.fnStringWithSingleQuote(txtCleanafter.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtNextapp.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtVccdue.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtRefNoas.Text.Trim()));
             
            }


            catch
            {
                Interaction.MsgBox("Error in save. Please contact administrator");
            }
            finally
            {
                objconfig = null;
                strQuery = null;
            }


        }

        private void txtCleanafter_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Strings.Trim(txtCleanafter.Text)) & Information.IsNumeric(txtCleanafter.Text) == false)
            {
                Interaction.MsgBox("Please Enter only Numeric Value.");
                txtCleanafter.Text = Convert.ToString(0);
                txtCleanafter.Focus();
                return;
            }
        }

        private void txtRevisitday_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Strings.Trim(txtRevisitday.Text)) & Information.IsNumeric(txtRevisitday.Text) == false)
            {
                Interaction.MsgBox("Please Enter only Numeric Value.");
                txtRevisitday.Text = Convert.ToString(0);
                txtRevisitday.Focus();
                return;
            }
        }

        private void txtDays_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Strings.Trim(txtDays.Text)) & Information.IsNumeric(txtDays.Text) == false)
            {
                Interaction.MsgBox("Please Enter only Numeric Value.");
                txtDays.Text = Convert.ToString(0);
                txtDays.Focus();
                return;
            }

        }

        private void txtSubvisit_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Strings.Trim(txtSubvisit.Text)) & Information.IsNumeric(txtSubvisit.Text) == false)
            {
                Interaction.MsgBox("Please Enter only Numeric Value.");
                txtSubvisit.Text = Convert.ToString(0);
                txtSubvisit.Focus();
                return;
            }
        }

        private void txtFirstvisit_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Strings.Trim(txtFirstvisit.Text)) & Information.IsNumeric(txtFirstvisit.Text) == false)
            {
                Interaction.MsgBox("Please Enter only Numeric Value.");
                txtFirstvisit.Text = Convert.ToString(0);
                txtFirstvisit.Focus();
                return;
            }

        }

        private void cmbpatient_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtFirstvisit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtSubvisit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtDays_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void rdChart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void rdGraph_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtRevisitday_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void rdMax_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void rdMin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkClosed_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkDuevcc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkCasehistory_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkGrowthchart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkPresdrug_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkCashreceipt_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void chkClean_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtCleanafter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtNextapp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

       

        private void txtRefNoas_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtVccdue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void Txtemergency_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Strings.Trim(Txtemergency.Text)) & Information.IsNumeric(Txtemergency.Text) == false)
            {
                Interaction.MsgBox("Please Enter only Numeric Value.");
                Txtemergency.Text = Convert.ToString(0);
                Txtemergency.Focus();
                return;
            }
        }

        

       
    }
}
