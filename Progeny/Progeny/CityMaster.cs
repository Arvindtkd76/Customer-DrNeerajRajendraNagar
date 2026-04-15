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
using ADODB;
namespace Progeny
{

    public partial class CityMaster : Form
    {
        string strQuery;
        clsCity objCity;
        clsDBConnection objdbcon = new clsDBConnection();
        string strConcurrency = null;
        string strRoleRights = "";

        public CityMaster()
        {
            InitializeComponent();            
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {

            //objdbcon.CreateDynamicID();
           try
            {
                if (fnvalidate() != true)
                    return;

                objCity = new clsCity();

                if (Convert.ToString(txtcity.Tag)  == "")
                    strQuery = objCity.fnInsert(clsCommonFunction.fnStringWithSingleQuote(txtcity.Text.Trim()), clslogin.strUserName);
                else
                    strQuery = objCity.fnUpdate(Convert.ToInt16(txtcity.Tag), clsCommonFunction.fnStringWithSingleQuote(txtcity.Text.Trim()), clslogin.strUserName, strConcurrency);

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
                objCity = null;
                strQuery = null;
            }

           //ADODB.Recordset rs = new ADODB.Recordset();
           //ADODB.Connection conN=new ADODB.Connection();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
           this.Dispose();
        }

        private void cmdcancel_Click(object sender, EventArgs e)
        {
            fnClear();
        }

        private void CityMaster_Load(object sender, EventArgs e)
        {
            fnRefreshForm();
            txtcity.Focus();
            strRoleRights = clsCommonFunction.fnRoleRight("City", clslogin.intRoleID);
            fnClear();
        }
        void fnRefreshForm()
        {
            try
            {
                objCity = new clsCity();
                DataTable dt;
                dt = objCity.fnQuery(txtSearch.Text.Trim());
                grdcity.DataSource = dt;
                grdcity.Columns[0].Visible = false;
                grdcity.Columns[2].Visible = false;
                grdcity.Columns[1].Width = 260;
                grdcity.Columns[1].HeaderText = "City";

                if (dt.Rows.Count == 1)
                {
                    txtcity.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdcity.CurrentRow.Cells[1].Value.ToString());
                    
                    txtcity.Tag = grdcity.CurrentRow.Cells[0].Value.ToString();
                    strConcurrency = grdcity.CurrentRow.Cells[2].Value.ToString();
                    CmdSave.Text = "&Update";
                    //if (strRoleRights.IndexOf("U") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
                else
                {
                    txtcity.Tag = "";
                    txtcity.Text = "";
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
                objCity = null;
            }
        }

        private void grdcity_DoubleClick(object sender, EventArgs e)
        {
            txtcity.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdcity.CurrentRow.Cells[1].Value.ToString());
            txtcity.Tag = grdcity.CurrentRow.Cells[0].Value.ToString();
            strConcurrency = grdcity.CurrentRow.Cells[2].Value.ToString();
            CmdSave.Text = "&Update";
            //if (strRoleRights.IndexOf("U") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;


        }

        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtcity.Text.Trim()))
            {
                Interaction.MsgBox("Please enter the city.", MsgBoxStyle.Critical);
                txtcity.Focus();
                return functionReturnValue;                            
            }
            else if (txtcity.Text.Trim().Length > 60)
            {
                Interaction.MsgBox("Length of city name can not be greater than 60.", MsgBoxStyle.Critical);
                txtcity.Focus();
                return functionReturnValue;                            
            }

            functionReturnValue = true;
            return functionReturnValue;            
        }

        void fnClear()
        {
            txtcity.Tag = "";
            txtcity.Text = "";
            CmdSave.Text = "&Save";
            txtSearch.Text = "";
            txtcity.Focus();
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
                    if (Convert.ToString(txtcity.Tag) == "")
                    {
                        Interaction.MsgBox("No record is selected to delete.");
                        return;
                    }

                    objCity = new clsCity();

                    strQuery = objCity.fnDelete(Convert.ToInt16(txtcity.Tag), clslogin.strUserName);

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
                objCity = null;
                strQuery = null;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            fnRefreshForm();
        }

        private void txtcity_KeyPress(object sender, KeyPressEventArgs e)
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

        private void txtcity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void grdcity_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
