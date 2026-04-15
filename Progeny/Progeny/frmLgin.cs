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
  
    public partial class frmLgin : Form
         {
      public frmLgin()
        {
            InitializeComponent();
        }

      private void cmdcancel_Click(object sender, EventArgs e)
        {

        this.Close();
        }


        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;
            if (string.IsNullOrEmpty(txtusr.Text.Trim()))
            {
                Interaction.MsgBox("Please enter user Name.", MsgBoxStyle.Critical);
                txtusr.Focus();
                return functionReturnValue;
            }
            if (string.IsNullOrEmpty(txtPwd.Text.Trim()))
            {
                Interaction.MsgBox("Please enter password.", MsgBoxStyle.Critical);
                txtPwd.Focus();
                return functionReturnValue;
            }
            functionReturnValue = true;
            return functionReturnValue;
        }

       

        private void cmdok_Click(object sender, EventArgs e)
        {
            clslogin objlogin;
            DataTable dt;
            try
            {
                if (fnvalidate() != true)
                    return;
                objlogin = new clslogin();

                dt = objlogin.fnQuery(txtusr.Text.Trim(), txtPwd.Text.Trim());
                if (dt == null)
                {
                    Interaction.MsgBox("Error in login. Please contact administrator.", MsgBoxStyle.Critical);
                    return;
                }

                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["username"] == null)
                        clslogin.strUserName = "";
                    else
                        clslogin.strUserName = Convert.ToString(dt.Rows[0]["username"]);

                    if (dt.Rows[0]["roleid"] == null)
                        clslogin.intRoleID = 0;
                    else
                        clslogin.intRoleID = Convert.ToInt16(dt.Rows[0]["roleid"]);

                    try
                    {
                        this.Hide();
                        frmMain newfrmmain = new frmMain();
                        newfrmmain.ShowDialog();
                    }
                    finally
                    {
                        this.Close();
                    }
                }
                else
                {
                    Interaction.MsgBox("User name or password is incorrect.", MsgBoxStyle.Critical);
                }
            }
            catch
            {
                Interaction.MsgBox("Error in login. Please contact system Administrator.", MsgBoxStyle.Critical);
            }
            finally
            {
                objlogin = null;
                dt = null;
            }
       
        }

        private void txtusr_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtPwd_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

       
    }
}
