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
    public partial class frmholiday : Form
    {
        string strQuery;
        clsholiday objholiday;
        clsDBConnection objdbcon = new clsDBConnection();
        string strConcurrency = null;
        string strRoleRights = "";

        public frmholiday()
        {
            InitializeComponent();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtreson.Text))
            {
                Interaction.MsgBox("Please enter the reason.", MsgBoxStyle.Critical);
                txtreson.Focus();
                return functionReturnValue;
            }
            else if (txtreson.Text.Trim().Length > 60)
            {
                Interaction.MsgBox("Length of reason can not be greater than 30.", MsgBoxStyle.Critical);
                txtreson.Focus();
                return functionReturnValue;
            }

            functionReturnValue = true;
            return functionReturnValue;
        }

        void fnClear()
        {
            txtreson.Tag = "";
            txtreson.Text = "";
            CmdSave.Text = "&Save";
            txtSearch.Text = "";
            checkBox1.Checked = false;
            dtpdate.Value = System.DateTime.Now;
            txtreson.Focus();
           
        }

        void fnRefreshForm()
        {
            try
            {
                objholiday = new clsholiday();

                DataTable dt;
                dt = objholiday.fnQueryGRDHoliday(txtSearch.Text.Trim());
                grdholiday.DataSource = dt;
                grdholiday.Columns[0].Visible = false;
                //grdholiday.Columns[1].Visible = false;
                grdholiday.Columns[4].Visible = false;
                grdholiday.Columns[3].Visible = false;
                grdholiday.Columns[2].Width = 260;
                grdholiday.Columns[2].HeaderText = "Reason";
                grdholiday.Columns[1].HeaderText = "Date";

                if (dt.Rows.Count == 1)
                {
                    dtpdate.Text = dt.Rows[0][1].ToString();
                    txtreson.Tag = dt.Rows[0][0].ToString();
                    txtreson.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][2].ToString());
                    strConcurrency = dt.Rows[0][4].ToString();

                    if (Convert.ToBoolean(dt.Rows[0][3].ToString()) == true)
                        checkBox1.Checked = true;
                    else
                        checkBox1.Checked = false;

                    CmdSave.Text = "&Update";
                    if (strRoleRights.IndexOf("U") == -1)
                        CmdSave.Visible = false;
                    else
                        CmdSave.Visible = true;
                }
                else
                {
                    dtpdate.Value = DateTime.Now ;
                    txtreson.Tag = "";
                    txtreson.Text = "";
                    CmdSave.Text = "&Save";

                    if (strRoleRights.IndexOf("S") == -1)
                        CmdSave.Visible = false;
                    else
                        CmdSave.Visible = true;
                }
            }
            catch
            {
                Interaction.MsgBox("Error in refresh form. Please contact administrator");
            }
            finally
            {
                objholiday = null;
            }
        }

        private void frmholiday_Load(object sender, EventArgs e)
        {
            strRoleRights = clsCommonFunction.fnRoleRight("Holidays", clslogin.intRoleID);
            fnRefreshForm();
            txtreson.Focus();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            fnRefreshForm();
        }

        private void grdholiday_DoubleClick(object sender, EventArgs e)
        {

            dtpdate.Text = grdholiday.CurrentRow.Cells[1].Value.ToString();
            txtreson.Tag = grdholiday.CurrentRow.Cells[0].Value.ToString();
            txtreson.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdholiday.CurrentRow.Cells[2].Value.ToString());
            strConcurrency = grdholiday.CurrentRow.Cells[4].Value.ToString();

            if (Convert.ToBoolean(grdholiday.CurrentRow.Cells[3].Value.ToString()) == true)
                checkBox1.Checked = true;
            else
                checkBox1.Checked = false;
            CmdSave.Text = "&Update";
            if (strRoleRights.IndexOf("U") == -1)
                CmdSave.Visible = false;
            else
                CmdSave.Visible = true;
        }

        private void cmdcancel_Click(object sender, EventArgs e)
        {

            fnClear();

        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
            //fnInsert(DateTime dtpdate,string strReson,bool bolAnnual, string strName)



            try
            {
                if (fnvalidate() != true)
                    return;

                objholiday= new clsholiday();                

                if (Convert.ToString(txtreson.Tag) == "")
                    strQuery = objholiday.fnInsertHoliday(Convert.ToDateTime(dtpdate.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtreson.Text.Trim()), checkBox1.Checked, clslogin.strUserName);
                else

                    strQuery = objholiday.fnUpdateHoliday(Convert.ToInt16(txtreson.Tag), Convert.ToDateTime(dtpdate.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtreson.Text.Trim()), checkBox1.Checked, clslogin.strUserName, strConcurrency);



                if (strQuery.Substring(0, 1) == "S")
                {
                    Interaction.MsgBox(strQuery.Substring(3));
                    fnClear();
                    fnRefreshForm();
                }
                else
                    Interaction.MsgBox(strQuery.Substring(3));

            }


            catch
            {
                Interaction.MsgBox("Error in save. Please contact administrator");
            }
            finally
            {
                objholiday = null;
                strQuery = null;
            }


        }

        private void cmddel_Click(object sender, EventArgs e)
        {

            try
            {
                if (Convert.ToString(txtreson.Tag) == "")
                {
                    Interaction.MsgBox("No record selected");
                    return;
                }
                if (MessageBox.Show("Do you really want to delete?", "Confirm delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    objholiday = new clsholiday();

                    strQuery = objholiday.fnDeleteHoliday(Convert.ToInt16(txtreson.Tag), clslogin.strUserName);

                    if (strQuery.Substring(0, 1) == "S")
                    {
                        Interaction.MsgBox(strQuery.Substring(3));
                        fnClear();
                        fnRefreshForm();
                    }
                    else
                        Interaction.MsgBox(strQuery.Substring(3));
                }

            }
            catch
            {
                Interaction.MsgBox("Error in delete. Please contact administrator");
            }
            finally
            {
                objholiday = null;
                strQuery = null;
            }






        }

      

        private void checkBox1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
             

        }

        private void txtreson_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
             
        }

       
       

     



    }
}
