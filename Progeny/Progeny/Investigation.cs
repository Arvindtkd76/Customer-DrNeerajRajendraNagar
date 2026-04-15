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
    public partial class Investigation : Form
    {

        string strQuery;
        clsinvestigation objInv;
        string strConcurrency1 = null;
        string strConcurrency2 = null;
        clsDBConnection objdbcon = new clsDBConnection();
        public Investigation()
        {
            InitializeComponent();
        }

       

        private void cmdexit_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        void fnRefreshFormtype()
        {
            //try
            //{
                objInv = new clsinvestigation();
                DataTable dt;
                dt = objInv.fnQuery(txtSearchtype.Text.Trim());
                grdtype.DataSource = dt;
                grdtype.Columns[0].Visible = false;
                grdtype.Columns[2].Visible = false;
                grdtype.Columns[1].Width = 200;
                grdtype.Columns[1].HeaderText = "Therapy Type";

                fnRefreshForm();
            //}
            //catch
            //{
            //    Interaction.MsgBox("Error in refresh form Type. Please contact administrator");
            //}
            //finally
            //{
                objInv = null;
            //}
        }


        void fnClearType()
        {


            txtInvType.Tag = "";
            txtInvType.Text = "";
            CmdSavetype.Text = "Save";
            txtSearchtype.Text = "";
            txtInvType.Focus();
        }

        private void Investigation_Load(object sender, EventArgs e)
        {
            fnRefreshFormtype();
            fnRefreshForm();

            txtInvType.Focus();
        }

        private void txtSearchtype_TextChanged(object sender, EventArgs e)
        {

            fnRefreshFormtype();

        }

        private void cmdcanceltype_Click(object sender, EventArgs e)
        {
            fnClearType();
        }

        private void grdtype_DoubleClick(object sender, EventArgs e)
        {

            try
            {

                txtInvType.Text = grdtype.CurrentRow.Cells[1].Value.ToString();
                txtInvType.Tag = grdtype.CurrentRow.Cells[0].Value.ToString();
                strConcurrency1 = grdtype.CurrentRow.Cells[2].Value.ToString();
                CmdSavetype.Text = "Update";
                cmbType.Text = grdtype.CurrentRow.Cells[1].Value.ToString();
                objInv = new clsinvestigation();
                DataTable dt;
                dt = objInv.fnQueryGrdDubleclick(Convert.ToInt16(txtInvType.Tag));

                if (dt != null)
                {

                    if (dt.Rows.Count != 0)
                    {
                        grdInv.DataSource = dt;
                        grdInv.Columns[0].Visible = false;
                        grdInv.Columns[2].Visible = false;
                        grdInv.Columns[3].Visible = false;
                        grdInv.Columns[4].Visible = false;
                        grdInv.Columns[1].Width = 200;
                        grdInv.Columns[1].HeaderText = "Therapy Name";

                    }

                    else
                    {
                        DataTable dt1;
                        dt1 = objInv.fnQueryInvestigation(txtSearch.Text.Trim());
                        grdInv.DataSource = dt1;
                        grdInv.Columns[0].Visible = false;
                        grdInv.Columns[2].Visible = false;
                        grdInv.Columns[3].Visible = false;
                        grdInv.Columns[4].Visible = false;
                        grdInv.Columns[1].Width = 200;
                        grdInv.Columns[1].HeaderText = "Therapy Name";

                    }


                }


            }


            catch
            {

                Interaction.MsgBox("Error in Grid Double Click. Please contact administrator");
            }
            finally
            {
                objInv = null;
            }


        }
        public Boolean fnvalidatetype()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtInvType.Text))
            {
                Interaction.MsgBox("Please Enter the Therapy Type.", MsgBoxStyle.Critical);
                txtInvType.Focus();
                return functionReturnValue;
            }
           

            functionReturnValue = true;
            return functionReturnValue;
        }
        private void CmdSavetype_Click(object sender, EventArgs e)
        {
            //objdbcon.CreateDynamicID();
            try
            {
                if (fnvalidatetype() != true)
                    return;

                
               objInv = new clsinvestigation();

               if (Convert.ToString(txtInvType.Tag) == "")
                {
                    strQuery = objInv.fnInsertType(txtInvType.Text.Trim(), clslogin.strUserName);
                }
                else
                {
                    strQuery = objInv.fnUpdateinvtype(Convert.ToInt16(txtInvType.Tag), txtInvType.Text.Trim(), clslogin.strUserName, strConcurrency1);

                }

                if (strQuery.Substring(0, 1) == "S")
                {
                    Interaction.MsgBox(strQuery.Substring(3));
                    fnClearType();
                    fnRefreshFormtype();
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
                objInv = null;
                strQuery = null;
            }



        }

        private void cmddeltype_Click(object sender, EventArgs e)
        {

            try
            {
                if (Convert.ToString(txtInvType.Tag) == "")
                {
                    Interaction.MsgBox("No record selected");
                    return;
                }

                objInv = new clsinvestigation();

                strQuery = objInv.fnDeletedtype(Convert.ToInt16(txtInvType.Tag), clslogin.strUserName);

                if (strQuery.Substring(0, 1) == "S")
                {
                    Interaction.MsgBox(strQuery.Substring(3));
                    fnClearType();
                    fnRefreshFormtype();
                }
                else
                    Interaction.MsgBox(strQuery.Substring(3));

            }
            catch
            {
                Interaction.MsgBox("Error in delete. Please contact administrator");
            }
            finally
            {
                objInv = null;
                strQuery = null;
            }



        }
        void fnRefreshForm()
        {
            //try
            //{
                objInv = new clsinvestigation();
                DataTable dt1;
                dt1 = objInv.cmbfillType();
                cmbType.DataSource = dt1;
                cmbType.DisplayMember = "Name";
                cmbType.ValueMember = "Inv1ID";
                cmbType.SelectedIndex = -1;





                DataTable dt;
                dt = objInv.fnQueryInvestigation(txtSearch.Text.Trim());
                grdInv.DataSource = dt;
                grdInv.Columns[0].Visible = false;
                grdInv.Columns[2].Visible = false;
                grdInv.Columns[3].Visible = false;
                grdInv.Columns[4].Visible = false;
                grdInv.Columns[1].Width = 200;
                grdInv.Columns[1].HeaderText = "Therapy Name";


            //}
            //catch
            //{
            //    Interaction.MsgBox("Error in refresh form. Please contact administrator");
            //}
            //finally
            //{
                objInv = null;

            //}
        }


        void fnClear()
        {

            txtInvType.Text = "";
            txtinv.Tag = "";
            txtInvType.Tag = "";
            txtinv.Text = "";
            cmdsave.Text = "Save";
            txtSearch.Text = "";
            txtinvvalue.Text = "";
            cmbType.Focus();
            cmbType.SelectedIndex = -1;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {


            fnRefreshForm();

        }


        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(cmbType.Text))
            {
                Interaction.MsgBox("Please Select the Therapy Type.", MsgBoxStyle.Critical);
                cmbType.Focus();
                return functionReturnValue;
            }
            else if (string.IsNullOrEmpty(txtinv.Text))
            {
                Interaction.MsgBox("Please Enter the Therapy Name.", MsgBoxStyle.Critical);
                txtinv.Focus();
                return functionReturnValue;
            }
            else if (string.IsNullOrEmpty(txtinvvalue.Text))
            {
                Interaction.MsgBox("Please Enter the Rate.", MsgBoxStyle.Critical);
                txtinvvalue.Focus();
                return functionReturnValue;
            }

            functionReturnValue = true;
            return functionReturnValue;
        }

        private void grdInv_DoubleClick(object sender, EventArgs e)
        {

            txtinv.Text = grdInv.CurrentRow.Cells[1].Value.ToString();
            txtinv.Tag = grdInv.CurrentRow.Cells[0].Value.ToString();
            cmbType.Text = grdInv.CurrentRow.Cells[2].Value.ToString();
            txtinvvalue.Text = grdInv.CurrentRow.Cells[3].Value.ToString();
            strConcurrency2= grdInv.CurrentRow.Cells[4].Value.ToString();
            txtInvType.Tag = "";
            txtInvType.Text = "";
            cmdsave.Text = "Update";



        }

        private void cmdsave_Click(object sender, EventArgs e)
        {

            //objdbcon.CreateDynamicID();
            try
            {
                if (fnvalidate() != true)
                    return;

                objInv = new clsinvestigation();

                if (Convert.ToString(txtinv.Tag) == "")
                {
                    strQuery = objInv.fnInsertInv(txtinv.Text.Trim(), txtinvvalue.Text.Trim(), Convert.ToInt16(cmbType.SelectedValue.ToString()), clslogin.strUserName);
                }
                else
                {
                    strQuery = objInv.fnUpdateInv(Convert.ToInt16(txtinv.Tag), txtinv.Text.Trim(),txtinvvalue.Text.Trim(), Convert.ToInt16(cmbType.SelectedValue.ToString()), clslogin.strUserName,strConcurrency2);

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
                objInv = null;
                strQuery = null;
            }



        }

        private void cmddelete_Click(object sender, EventArgs e)
        {


            try
            {
                if (Convert.ToString(txtinv.Tag) == "")
                {
                    Interaction.MsgBox("No record selected");
                    return;
                }

                objInv = new clsinvestigation();

                strQuery = objInv.fnDeletedInv(Convert.ToInt16(txtinv.Tag), clslogin.strUserName);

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
                Interaction.MsgBox("Error in delete. Please contact administrator");
            }
            finally
            {
                objInv = null;
                strQuery = null;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtInvType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void cmbType_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtinv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtinvvalue_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void cmdcancel_Click(object sender, EventArgs e)
        {


            fnClear();
            fnRefreshForm();

        }

        private void txtinvvalue_KeyPress(object sender, KeyPressEventArgs e)
        {
            // allows 0-9, backspace, and decimal
            if (((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != 46))
            {
                e.Handled = true;
                return;
            }
        }

     

       
    }
}
