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
    public partial class NewUser : Form
    {
       string strQuery;
       clsuser objuser;
       clsDBConnection objdbcon = new clsDBConnection();
        string strConcurrency = null;
        string strRoleRights = "";

        public NewUser()
        {
            InitializeComponent();
        }

    public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (CmbRole.SelectedIndex==-1)
            {
                Interaction.MsgBox("Please select the role.", MsgBoxStyle.Critical);
                CmbRole.Focus();
                 return functionReturnValue;
            }
            if (string.IsNullOrEmpty(txtusrname.Text.Trim()))
            {
                Interaction.MsgBox("Please enter the username.", MsgBoxStyle.Critical);
                txtusrname.Focus();
                return functionReturnValue;
            }
            if (string.IsNullOrEmpty(txtpwd.Text.Trim()))
            {
                Interaction.MsgBox("Please enter the password.", MsgBoxStyle.Critical);
                txtpwd.Focus();
                return functionReturnValue;
            }

            functionReturnValue = true;
            return functionReturnValue;

        }
   
        void fnClear()
        {
            txtusrname.Tag = "";
            txtusrname.Text = "";
            txtpwd.Text = "";
            CmdSave.Text = "Save";
            CmbRole.Text = "";
            CmbRole.Focus();
            //if (strRoleRights.IndexOf("S") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;
            
        }
 
        private void cmdclose_Click_2(object sender, EventArgs e)
        {
            this.Close();

        }


        void fnRefreshForm()
        {
            try
            {
                objuser= new clsuser();
                //Fill Grid ;              
                DataTable dt;
                dt = objuser.fnQuery1();
                grduser.DataSource = dt;

                grduser.Columns[0].Visible = false;
                grduser.Columns[2].Visible = false;
                grduser.Columns[3].Visible = false;
                grduser.Columns[4].Visible = false;
                grduser.Columns[1].Width = 200;
                grduser.Columns[1].HeaderText = "User Name";

                if (dt.Rows.Count == 1)
                {
                    txtusrname.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][1].ToString());
                    txtusrname.Tag = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][4].ToString());
                    txtpwd.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0][2].ToString());
                    strConcurrency = dt.Rows[0][3].ToString();
                    CmbRole.SelectedValue = dt.Rows[0][0].ToString();
                    CmdSave.Text = "&Update";
                    //if (strRoleRights.IndexOf("U") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
                else
                {
                    txtusrname.Tag = "";
                    txtusrname.Text = "";
                    txtpwd.Text = "";
                    CmbRole.SelectedIndex = -1;
                    CmdSave.Text = "&Save";

                    //if (strRoleRights.IndexOf("S") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
              

            }
            catch
            {
                Interaction.MsgBox("Error in refresh form. Please contact administrator");
            }
            finally
            {
                objuser= null;
            }
        }

      

        private void NewUser_Load(object sender, EventArgs e)
        {
            objuser = new clsuser();
            DataTable dt;
            dt = objuser.fnQuery();
            CmbRole.DataSource = dt;
            CmbRole.DisplayMember = "RoleName";
            CmbRole.ValueMember = "RoleID";
            CmbRole.SelectedIndex = -1;

            strRoleRights = clsCommonFunction.fnRoleRight("User", clslogin.intRoleID);
            fnRefreshForm();
            CmbRole.Focus();
           
        }

        private void cmdclose_Click_1(object sender, EventArgs e)
        {

            this.Close();

        }

     

        private void grduser_DoubleClick(object sender, EventArgs e)
        {
            txtusrname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grduser.CurrentRow.Cells[1].Value.ToString());
            txtusrname.Tag = clsCommonFunction.fnStringWithoutSingleQuote(grduser.CurrentRow.Cells[4].Value.ToString());
            txtpwd.Text = clsCommonFunction.fnStringWithoutSingleQuote(grduser.CurrentRow.Cells[2].Value.ToString());
            strConcurrency = grduser.CurrentRow.Cells[3].Value.ToString();
            CmbRole.SelectedValue = grduser.CurrentRow.Cells[0].Value.ToString();
            CmdSave.Text = "&Update";
            //if (strRoleRights.IndexOf("U") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;
        }

        private void cmdcancel_Click_1(object sender, EventArgs e)
        {

            fnClear();


        }

        private void CmdSave_Click_1(object sender, EventArgs e)
        {

           
             try
             {

                 if (fnvalidate() != true)
                     return;

                 //objdbcon.CreateDynamicID();


                 objuser = new clsuser();

                 if (Convert.ToString(txtusrname.Tag) == "")
                     strQuery = objuser.fnInsert(Convert.ToInt16(CmbRole.SelectedValue.ToString()), clsCommonFunction.fnStringWithSingleQuote(txtusrname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtpwd.Text.Trim()), clslogin.strUserName);
                 else

                   strQuery = objuser.fnUpdate(Convert.ToInt16(CmbRole.SelectedValue.ToString()), clsCommonFunction.fnStringWithSingleQuote(txtusrname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtpwd.Text.Trim()), clslogin.strUserName, Convert.ToInt16(txtusrname.Tag), strConcurrency);
               
                 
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
                 objuser = null;
                 strQuery = null;
             }



        }

        private void CmbRole_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtusrname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtpwd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void cmddel_Click_1(object sender, EventArgs e)
        {
            try
            {

                objuser = new clsuser();
                //Fill Grid ;              
                DataTable dt;
                dt = objuser.fnQuery1();

                if (dt.Rows.Count == 1)
                {
                    MessageBox.Show("Only one user Available Can not Delete this user");
                    return;
                }

                if (MessageBox.Show("Do you really want to delete?", "Confirm delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (Convert.ToString(txtusrname.Tag) == "")
                    {
                        Interaction.MsgBox("No record selected");
                        return;
                    }

                    objuser = new clsuser();

                    strQuery = objuser.fnDelete(Convert.ToInt16(txtusrname.Tag), clslogin.strUserName);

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
                objuser = null;
                strQuery = null;
            }
        }

      
    }
}









       

      