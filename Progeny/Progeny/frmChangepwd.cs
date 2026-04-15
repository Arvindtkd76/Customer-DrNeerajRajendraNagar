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

using Microsoft.VisualBasic;


namespace Progeny
{
    public partial class frmChangepwd : Form
    {
       string strQuery;
       clsuser objuser;
       clsDBConnection objdbcon = new clsDBConnection();
      
        public frmChangepwd()
        {
            InitializeComponent();
        }

        void fnClear()
        {
         
            txtpwd.Text = "";
            txtConfirmpwd.Text = "";
            txtpwd.Focus();

        }
   
        private void cmdclose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void NewUser_Load(object sender, EventArgs e)
        {

            txtpwd.Focus();
            txtusrname.Text = clslogin.strUserName;
           
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        private void cmdcancel_Click(object sender, EventArgs e)
        {

            fnClear();

        }
        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtusrname.Text))
            {
                Interaction.MsgBox("Please Enter the User Name.", MsgBoxStyle.Critical);
                txtusrname.Focus();
                return functionReturnValue;

            }

            if (string.IsNullOrEmpty(txtpwd.Text))
            {
                Interaction.MsgBox("Please Enter the Password.", MsgBoxStyle.Critical);
                txtpwd.Focus();
                return functionReturnValue;

            }
            if (string.IsNullOrEmpty(txtConfirmpwd.Text))
            {
                Interaction.MsgBox("Please Enter the Confirm Password.", MsgBoxStyle.Critical);
                txtConfirmpwd.Focus();
                return functionReturnValue;

            }

            if ((txtpwd.Text.Trim()) != (txtConfirmpwd.Text.Trim()))
            {
                Interaction.MsgBox("New Password and Confirm Password Can Not Match .", MsgBoxStyle.Critical);
                txtpwd.Focus();
                return functionReturnValue;

            }

            functionReturnValue = true;
            return functionReturnValue;

        }

        private void CmdSave_Click(object sender, EventArgs e)
        {

             try
             {
                if (fnvalidate() != true)
                     return;

                objuser = new clsuser();

                 strQuery = objuser.fnUpdatePwd(txtusrname.Text.Trim(), txtpwd.Text.Trim());
               
                 if (strQuery.Substring(0, 1) == "S")
                 {
                     Interaction.MsgBox(strQuery.Substring(3));
                     fnClear();
                  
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

        private void txtConfirmpwd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }


        }

        }









       

      