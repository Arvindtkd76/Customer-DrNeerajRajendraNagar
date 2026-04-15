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
    public partial class frmRole : Form
    {
        string strQuery;
        clsRole objRole;
        clsDBConnection objdbcon = new clsDBConnection();
        string strConcurrency = null;
        string strRoleRights = "";

        public frmRole()
        {
            InitializeComponent();            
        }

        private void CmdSave_Click_1(object sender, EventArgs e)
        {
            
            //objdbcon.CreateDynamicID();
           try
            {
                if (fnvalidate() != true)
                    return;

                objRole = new clsRole();

                if (Convert.ToString(txtrole.Tag)  == "")
                    strQuery = objRole.fnInsert(clsCommonFunction.fnStringWithSingleQuote(txtrole.Text.Trim()), clslogin.strUserName);
                else
                    strQuery = objRole.fnUpdate(Convert.ToInt16(txtrole.Tag), clsCommonFunction.fnStringWithSingleQuote(txtrole.Text.Trim()), clslogin.strUserName, strConcurrency);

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
                objRole = null;
                strQuery = null;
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

        private void frmRole_Load_1(object sender, EventArgs e)
        {
            fnRefreshForm();
            txtrole.Focus();
            //strRoleRights = clsCommonFunction.fnRoleRight("Role", clslogin.intRoleID);
            fnClear();
        }
        void fnRefreshForm()
        {
            try
            {   
                objRole = new clsRole();
                DataTable dt;
                dt = objRole.fnQuery(txtSearch.Text.Trim());
                grdRole.DataSource = dt;
                grdRole.Columns[0].Visible = false;
                grdRole.Columns[2].Visible = false;
                grdRole.Columns[1].Width = 260;
                grdRole.Columns[1].HeaderText = "Role";

                if (dt.Rows.Count == 1)
                {
                    txtrole.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdRole.CurrentRow.Cells[1].Value.ToString());
                    txtrole.Tag = grdRole.CurrentRow.Cells[0].Value.ToString();
                    strConcurrency = grdRole.CurrentRow.Cells[2].Value.ToString();
                    CmdSave.Text = "&Update";
                    //if (strRoleRights.IndexOf("U") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
                else
                {
                    txtrole.Tag = "";
                    txtrole.Text = "";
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
                objRole = null;
            }
        }

        private void grdRole_DoubleClick(object sender, EventArgs e)
        {
            txtrole.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdRole.CurrentRow.Cells[1].Value.ToString());
            txtrole.Tag = grdRole.CurrentRow.Cells[0].Value.ToString();
            strConcurrency = grdRole.CurrentRow.Cells[2].Value.ToString();
            CmdSave.Text = "&Update";
            if (strRoleRights.IndexOf("U") == -1)
                CmdSave.Visible = false;
            else
                CmdSave.Visible = true;
        }

        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtrole.Text.Trim()))
            {
                Interaction.MsgBox("Please enter the role.", MsgBoxStyle.Critical);
                txtrole.Focus();
                return functionReturnValue;                            
            }
            else if (txtrole.Text.Trim().Length > 60)
            {
                Interaction.MsgBox("Length of role can not be greater than 60.", MsgBoxStyle.Critical);
                txtrole.Focus();
                return functionReturnValue;                            
            }

            functionReturnValue = true;
            return functionReturnValue;            
        }

        void fnClear()
        {
            txtrole.Tag = "";
            txtrole.Text = "";
            CmdSave.Text = "&Save";
            txtSearch.Text = "";
            txtrole.Focus();
            if (strRoleRights.IndexOf("S") == -1)
                CmdSave.Visible = false;
            else
                CmdSave.Visible = true;
        }

        private void cmddel_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you really want to delete?", "Confirm delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (Convert.ToString(txtrole.Tag) == "")
                    {
                        Interaction.MsgBox("No record is selected to delete.");
                        return;
                    }

                    objRole = new clsRole();

                    strQuery = objRole.fnDelete(Convert.ToInt16(txtrole.Tag), clslogin.strUserName);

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
                objRole = null;
                strQuery = null;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            fnRefreshForm();
        }

        private void txtrole_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if ((Strings.Asc(e.KeyChar) > 47 & Strings.Asc(e.KeyChar) < 58) | Strings.Asc(e.KeyChar) == 39)
            //{
            //    e.Handled = true;
            //}
            //else
            //{
            //    e.Handled = false;
            //}
        }

        private void txtrole_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }   
      
    }
}
