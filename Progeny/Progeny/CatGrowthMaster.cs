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
    public partial class CatGrowthMaster : Form
    {

        string strQuery;
        clscategory objcategory;
        clsDBConnection objdbcon = new clsDBConnection();
        string strConcurrency = null;
        string strRoleRights = "";

        public CatGrowthMaster()
        {
            InitializeComponent();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void fnRefreshForm()
        {
            try
            {

                objcategory = new clscategory();
                DataTable dt;
                dt = objcategory.fnQueryCatName(txtSearch.Text.Trim());
                grdCat.DataSource = dt;
                grdCat.Columns[0].Visible = false;
                grdCat.Columns[2].Visible = false;
                grdCat.Columns[1].Width = 260;
                grdCat.Columns[1].HeaderText = "Category";
                if (dt.Rows.Count == 1)
                {
                    txtname.Text = grdCat.CurrentRow.Cells[1].Value.ToString();
                    txtname.Tag = grdCat.CurrentRow.Cells[0].Value.ToString();
                    strConcurrency = grdCat.CurrentRow.Cells[2].Value.ToString();
                    CmdSave.Text = "&Update";
                    //if (strRoleRights.IndexOf("U") == -1)
                    //    CmdSave.Visible = false;
                    //else
                    //    CmdSave.Visible = true;
                }
                else
                {
                    txtname.Tag = "";
                    txtname.Text = "";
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
                objcategory = null;
            }
        }

        void fnClear()
        {
            txtname.Tag = "";
            txtname.Text = "";
            CmdSave.Text = "&Save";
            txtSearch.Text = "";
            //checkBox1.Checked = false;
            txtname.Focus();

        }

        private void CmdSave_Click(object sender, EventArgs e)
        {

           
            try
            {
                if (fnvalidate() != true)
                    return;

                objcategory = new clscategory();

                if (Convert.ToString(txtname.Tag) == "")
                {
                    strQuery = objcategory.fnInsert(clsCommonFunction.fnStringWithSingleQuote(txtname.Text.Trim()), clslogin.strUserName);
                }
                else
                {

                    strQuery = objcategory.fnUpdate(Convert.ToInt16(txtname.Tag), clsCommonFunction.fnStringWithSingleQuote(txtname.Text.Trim()), clslogin.strUserName, strConcurrency);
                }

               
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
                objcategory = null;
                strQuery = null;
            }

        }
       public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtname.Text))
            {
                Interaction.MsgBox("Please Enter the Category Name.", MsgBoxStyle.Critical);
                txtname.Focus();
                return functionReturnValue;

            }

            functionReturnValue = true;
            return functionReturnValue;


        }

        private void CatGrowthMaster_Load(object sender, EventArgs e)
        {
            strRoleRights = clsCommonFunction.fnRoleRight("Category", clslogin.intRoleID);
            fnRefreshForm();
            txtname.Focus();

           
        }

       

        private void grdCat_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                objcategory = new clscategory();
               
                txtname.Text = grdCat.CurrentRow.Cells[1].Value.ToString();
                txtname.Tag = grdCat.CurrentRow.Cells[0].Value.ToString();
                strConcurrency = grdCat.CurrentRow.Cells[2].Value.ToString();
                CmdSave.Text = "&Update";
                //if (strRoleRights.IndexOf("U") == -1)
                //    CmdSave.Visible = false;
                //else
                //    CmdSave.Visible = true;

                
              
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void cmdcancel_Click(object sender, EventArgs e)
        {

            fnClear();
           
        }

       private void cmddel_Click(object sender, EventArgs e)
        {

            try
            {
                if (Convert.ToString(txtname.Tag) == "")
                {
                    Interaction.MsgBox("No record selected");
                    return;
                }

                if (MessageBox.Show("Do you really want to delete?", "Confirm delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    objcategory = new clscategory();

                    strQuery = objcategory.fnDeleteCategory(Convert.ToInt16(txtname.Tag), clslogin.strUserName);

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
                objcategory = null;
                strQuery = null;
            }


           }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            fnRefreshForm();

        }

        private void txtname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

    

     

       

        
    }
}
