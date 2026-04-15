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
 public partial class RefDoctorMaster : Form

   {

       string strQuery;
       clsrefdocmaster objdocmaster = new clsrefdocmaster();
       clsDBConnection objdbcon = new clsDBConnection();
       string strConcurrency = null;
       string strRoleRights = "";

        public RefDoctorMaster()
        {
            InitializeComponent();
        }

        private void RefDoctorMaster_Load(object sender, EventArgs e)
        {
            strRoleRights = clsCommonFunction.fnRoleRight("Doctor", clslogin.intRoleID);
            fnRefreshForm();
            txtname.Focus();
            radioButton1.Checked = true;
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void fnRefreshForm()
        {
            try
            {
                objdocmaster =new clsrefdocmaster();
                DataTable dt1;
                dt1 = objdocmaster.fnQuery(txtSearch.Text.Trim());
                    grddoctor.DataSource = dt1;
                    grddoctor.Columns[0].Visible = false;
                    grddoctor.Columns[1].Width = 260;
                    grddoctor.Columns[1].HeaderText = "Doctor Name";

                    
                    if (dt1.Rows.Count == 1)
                    {
                        DataTable dt;
                        dt = objdocmaster.ShowData(Convert.ToInt16(grddoctor.CurrentRow.Cells[0].Value.ToString()));

                        txtname.Tag = dt.Rows[0][0].ToString();
                        txtname.Text = dt.Rows[0][1].ToString();
                        txtadd1.Text = dt.Rows[0][2].ToString();
                        txtadd2.Text = dt.Rows[0][3].ToString();
                        txtphone.Text = dt.Rows[0][4].ToString();
                        txtfax.Text = dt.Rows[0][5].ToString();
                        txtmail.Text = dt.Rows[0][6].ToString();
                        txtmob.Text = dt.Rows[0][7].ToString();
                        radioButton1.Checked = Convert.ToBoolean(dt.Rows[0][8].ToString());
                        radioButton2.Checked = Convert.ToBoolean(dt.Rows[0][9].ToString());
                        strConcurrency = dt.Rows[0][10].ToString();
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
                        txtadd1.Text = "";
                        txtadd2.Text = "";
                        txtphone.Text = "";
                        txtfax.Text = "";
                        txtmail.Text = "";
                        txtmob.Text = "";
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
                objdocmaster = null;
            }

            
        }

        void fnClear()
        {
            txtname.Tag = "";
            txtname.Text = "";
            txtadd1.Text = "";
            txtadd2.Text = "";
            txtphone.Text = "";
            txtfax.Text = "";
            txtmail.Text = "";
            txtmob.Text = "";
            CmdSave.Text = "&Save";
            radioButton1.Checked = true;
            txtSearch.Text = "";
            //if (strRoleRights.IndexOf("S") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;
            txtname.Focus();
        }


       

        private void CmdSave_Click(object sender, EventArgs e)
        {

             try
            {
                if (fnvalidate() != true)
                    return;

                objdocmaster =new clsrefdocmaster();
                Boolean arv1=false;
                if (radioButton1.Checked == true)
                {
                    arv1 = true;

                }
                Boolean arv2 = false;
                if (radioButton2.Checked == true)
                {
                    arv2 = true;
                }

              

                if (Convert.ToString(txtname.Tag) == "")
                {

                    strQuery = objdocmaster.fnInsert(clsCommonFunction.fnStringWithSingleQuote(txtname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtadd1.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtadd2.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtphone.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtfax.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtmail.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtmob.Text.Trim()), arv1, arv2, clslogin.strUserName);
                }
                else
                {
                    strQuery = objdocmaster.fnUpdate(clsCommonFunction.fnStringWithSingleQuote(txtname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtadd1.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtadd2.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtphone.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtfax.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtmail.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtmob.Text.Trim()), arv1, arv2, clslogin.strUserName, clsDBConnection.RsSRNReceivedMaster,Convert.ToInt16(txtname.Tag.ToString()));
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
                objdocmaster = null;
                strQuery = null;
            }

        }
        private void cmdcancel_Click(object sender, EventArgs e)
        {

            fnClear();
            

        }

        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtname.Text))
            {
                Interaction.MsgBox("Please Enter the Doctor Name.", MsgBoxStyle.Critical);
                txtname.Focus();
                return functionReturnValue;

            }

            functionReturnValue = true;
            return functionReturnValue;


        }


        private void txtSearch_TextChanged(object sender, EventArgs e)
        {


            fnRefreshForm();

        }

        private void grddoctor_DoubleClick(object sender, EventArgs e)
        {
           
            objdocmaster = new clsrefdocmaster();
            DataTable dt;
            dt = objdocmaster.ShowData(Convert.ToInt16(grddoctor.CurrentRow.Cells[0].Value.ToString()));
            if (dt.Rows.Count > 0)
            {

                txtname.Tag = dt.Rows[0][0].ToString();
                txtname.Text = dt.Rows[0][1].ToString();
                txtadd1.Text = dt.Rows[0][2].ToString();
                txtadd2.Text = dt.Rows[0][3].ToString();
                txtphone.Text = dt.Rows[0][4].ToString();
                txtfax.Text = dt.Rows[0][5].ToString();
                txtmail.Text = dt.Rows[0][6].ToString();
                txtmob.Text = dt.Rows[0][7].ToString();
                radioButton1.Checked = Convert.ToBoolean(dt.Rows[0][8].ToString());
                radioButton2.Checked = Convert.ToBoolean(dt.Rows[0][9].ToString());
                strConcurrency = dt.Rows[0][10].ToString();
                CmdSave.Text = "&Update";
                //if (strRoleRights.IndexOf("U") == -1)
                //    CmdSave.Visible = false;
                //else
                //    CmdSave.Visible = true;
            }
            else
                MessageBox.Show("No record found");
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
                    objdocmaster = new clsrefdocmaster();

                    strQuery = objdocmaster.fnDelete(Convert.ToInt16(txtname.Tag), clslogin.strUserName);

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
                objdocmaster = null;
                strQuery = null;
            }



        }

        private void txtname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }


        }

        private void txtadd1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }


        }

        private void txtadd2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }


        }

        private void txtphone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }


        }

        private void txtfax_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }


        }

        private void txtmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }


        }

        private void txtmob_KeyDown(object sender, KeyEventArgs e)
        {


            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtphone_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

  
      

    }
}
