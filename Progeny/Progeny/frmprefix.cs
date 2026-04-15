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
    public partial class frmprefix : Form
    {

        string strQuery;
        clsprefix objPrefix;
        clsDBConnection objdbcon = new clsDBConnection();
        string strConcurrency = null;
        string strRoleRights = "";

        public frmprefix()
        {
            InitializeComponent();            
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
            
           try
            {
                if (fnvalidate() != true)
                    return;

                objPrefix = new clsprefix();

                if (Convert.ToString(txtPrefix.Tag)  == "")
                    strQuery = objPrefix.fnInsert(clsCommonFunction.fnStringWithSingleQuote(txtPrefix.Text.Trim()), clslogin.strUserName);
                else
                    strQuery = objPrefix.fnUpdate(Convert.ToInt16(txtPrefix.Tag), clsCommonFunction.fnStringWithSingleQuote(txtPrefix.Text.Trim()), clslogin.strUserName, strConcurrency);

                if (strQuery.Substring(0, 1) == "S")
                {
                    Interaction.MsgBox(strQuery.Substring(3));
                    fnClear();
                    fnRefreshForm();
                }
                else
                {
                    Interaction.MsgBox(strQuery.Substring(3));
                }
            }
            catch
            {
                Interaction.MsgBox("Error in save. Please contact administrator");
            }
            finally
            {
                objPrefix = null;
                strQuery = null;
            }
        }

       
        private void frmprefix_Load(object sender, EventArgs e)
        {
            fnRefreshForm();
            txtPrefix.Focus();
            strRoleRights = clsCommonFunction.fnRoleRight("Prefix", clslogin.intRoleID);
            fnClear();
        }
        void fnRefreshForm()
        {
            try
            {
                objPrefix = new clsprefix();
                DataTable dt;
                dt = objPrefix.fnQuery(txtSearch.Text.Trim());
                grdprefix.DataSource = dt;
                grdprefix.Columns[0].Visible = false;
                grdprefix.Columns[2].Visible = false;
                grdprefix.Columns[1].Width = 260;
                grdprefix.Columns[1].HeaderText = "Prefix";

                if (dt.Rows.Count == 1)
                {
                    txtPrefix.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdprefix.CurrentRow.Cells[1].Value.ToString());
                    txtPrefix.Tag = grdprefix.CurrentRow.Cells[0].Value.ToString();
                    strConcurrency = grdprefix.CurrentRow.Cells[2].Value.ToString();
                    CmdSave.Text = "&Update";
                    //if (strRoleRights.IndexOf("U") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
                else
                {
                    txtPrefix.Tag = "";
                    txtPrefix.Text = "";
                    CmdSave.Text = "&Save";

                    //if (strRoleRights.IndexOf("S") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
                
            }
            catch
            {
                Interaction.MsgBox("Only One Record Found Find !!!");
            }
            finally
            {
                objPrefix = null;
            }
        }

        private void grdprefix_DoubleClick(object sender, EventArgs e)
        {
            txtPrefix.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdprefix.CurrentRow.Cells[1].Value.ToString());
            txtPrefix.Tag = grdprefix.CurrentRow.Cells[0].Value.ToString();
            strConcurrency = grdprefix.CurrentRow.Cells[2].Value.ToString();
            CmdSave.Text = "&Update";
            //if (strRoleRights.IndexOf("U") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;
        }

        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtPrefix.Text.Trim()))
            {
                Interaction.MsgBox("Please enter the prefix.", MsgBoxStyle.Critical);
                txtPrefix.Focus();
                return functionReturnValue;                            
            }
            else if (txtPrefix.Text.Trim().Length > 60)
            {
                Interaction.MsgBox("Length of prefix can not be greater than 60.", MsgBoxStyle.Critical);
                txtPrefix.Focus();
                return functionReturnValue;                            
            }

            functionReturnValue = true;
            return functionReturnValue;            
        }

        void fnClear()
        {
            txtPrefix.Tag = "";
            txtPrefix.Text = "";
            CmdSave.Text = "&Save";
            txtSearch.Text = "";
            txtPrefix.Focus();
            //if (strRoleRights.IndexOf("S") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;
        }

        private void cmddel_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you really want to delete?", "Confirm delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (Convert.ToString(txtPrefix.Tag) == "")
                    {
                        Interaction.MsgBox("No record is selected to delete.");
                        return;
                    }

                    objPrefix = new clsprefix();

                    strQuery = objPrefix.fnDelete(Convert.ToInt16(txtPrefix.Tag), clslogin.strUserName, grdprefix.CurrentRow.Cells[1].Value.ToString());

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
                objPrefix = null;
                strQuery = null;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            fnRefreshForm();
        }

        
        private void txtPrefix_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmdclose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmdcancel_Click_1(object sender, EventArgs e)
        {
            fnClear();
        }

       

       
    }
}
