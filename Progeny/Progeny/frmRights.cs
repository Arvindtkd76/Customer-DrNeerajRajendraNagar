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
    public partial class frmRights : Form
    {

        string strQuery;
        clsRight objright = new clsRight();
        clsDBConnection objdbcon = new clsDBConnection();
        string strRoleRights = "";
        bool blLoad = false;
        
        public frmRights()
        {
            InitializeComponent();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (CmbRole.SelectedValue == "")
                {
                    MessageBox.Show("Please select role");
                    return;
                }

                objdbcon =new clsDBConnection();

                int intCount = 0;
                string[] str = new string[grdRight.RowCount];

                for (int i = 0; i < grdRight.RowCount; i++)
                {
                    if (grdRight.Rows[i].Cells[0].Value == "")
                    {
                        str[i] = "insert into prouserroleright (roleid, formid, save, [update], [delete], view, username, usedate) values (" + grdRight.Rows[i].Cells[2].Value +
                            "," + grdRight.Rows[1].Cells[0].Value + "," + (grdRight.Rows[i].Cells[4].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + "," + (grdRight.Rows[i].Cells[5].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + "," + (grdRight.Rows[i].Cells[6].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") +
                                "," + (grdRight.Rows[i].Cells[7].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + ",'" + clslogin.strUserName + "','" + System.DateTime.Now + "'";
                    }
                    else
                    {
                        //CheckBox chk= (CheckBox)grdRight.Rows[i].Cells[4].Value;
                        str[i] = "update prouserroleright set save=" + (grdRight.Rows[i].Cells[4].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + ", update=" + (grdRight.Rows[i].Cells[5].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + ", delete=" + (grdRight.Rows[i].Cells[6].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + ", view=" + (grdRight.Rows[i].Cells[7].Value.ToString().ToUpper() == "TRUE" ? "1" : "0") + " where rightid=" + grdRight.Rows[i].Cells[0].Value;
                    }
                    intCount += 1;
                }

                strQuery = objdbcon.fnExecuteDMLQuery(str);

                if (strQuery == "S")
                    MessageBox.Show("Record udpated successfully");
                else
                    MessageBox.Show("Record udpated failed");
            }
            catch
            {
                Interaction.MsgBox("Error in save. Please contact administrator");
            }
            finally
            {
                objright = null;
                strQuery = null;
            }
      }


        void fnRefreshForm()
        {
            try
            {
                if (blLoad == true)
                {
                    if (CmbRole.SelectedValue == "")
                        grdRight.DataSource = null;
                    else
                    {
                        objright = new clsRight();
                        DataTable dt1;
                        dt1 = objright.fnQuery1(Convert.ToInt16(CmbRole.SelectedValue));
                        grdRight.DataSource = dt1;

                        //grdRight.Columns[0].Visible = false;
                        //grdRight.Columns[1].Visible = false;
                        //grdRight.Columns[2].Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                Interaction.MsgBox("Error in refresh form. Please contact administrator");
            }
            finally
            {
                objright = null;
            }
        }

        private void frmRights_Load(object sender, EventArgs e)
        {
            strRoleRights = clsCommonFunction.fnRoleRight("Rights", clslogin.intRoleID);
            objright = new clsRight();
            DataTable dt;
            dt = objright.cmbfill();
            CmbRole.DataSource = dt;
            CmbRole.DisplayMember = "RoleName";
            CmbRole.ValueMember = "RoleID";
            CmbRole.SelectedIndex = -1;
            blLoad = true;
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {           
            fnRefreshForm();
       }

    }
}
