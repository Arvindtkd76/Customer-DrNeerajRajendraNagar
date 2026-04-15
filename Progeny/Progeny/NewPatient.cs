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
    public partial class NewPatient : Form
    {
        string strQuery;
        string strQueryduevcc;
        int SiblingID = 0;
        string strConcurrency = null;
        string strRefno = null;
        clsNewPatient objpatient;
        clsDBConnection objdbcon = new clsDBConnection();
        string  strRoleRights="";
        public NewPatient()
        {
            InitializeComponent();
        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void NewPatient_Load(object sender, EventArgs e)
        {
            fnRefreshForm();
            cmbpatType.Text = "";
            cmbpatType.Focus();

            if (checkBox1.Checked == false)
            {
                txtBirthTime.Enabled = false;
            }
            else
                txtBirthTime.Enabled = true;

            MaxUHID();
           
            //strRoleRights = clsCommonFunction.fnRoleRight("Patient", clslogin.intRoleID);
            //if (clsDBConnection.patupdatemode == "UpdateMode")
            //{
            //    //CmdSave.Text = "&Update";
            //    //if (strRoleRights.IndexOf("U") == -1)
            //    //    CmdSave.Visible = false;
            //    //else
            //    //    CmdSave.Visible = true;

            //    //txtname.Tag = (clsDBConnection.patupdatemodeTag.ToString());
            //    //txtname.Tag = (clsDBConnection.patsibID.ToString());
            //    //objpatient = new clsNewPatient();
            //    //DataTable dt;
            //    //dt = objpatient.fnQueryPatUpdateMaodeGRDPatient(Convert.ToInt16(txtname.Tag));
            //    //if (dt != null)
            //    //{
            //    //    //if (dt.Rows.Count > 0)
            //    //    //{
            //    //    //  if (dt.Rows[0]["PatType"].ToString() == "Non Reg. Patient")
            //    //    //    {
            //    //    //    strRefno = dt.Rows[0]["RefNo"].ToString();
            //    //    //    }
            //    //    //    else
            //    //    //    {
            //    //    //      strRefno = dt.Rows[0]["RefNo"].ToString();
            //    //    //    }
            //    //    //    cmbpatType.Text = dt.Rows[0]["PatType"].ToString();
            //    //    //    txtname.Tag = dt.Rows[0]["PatientID"].ToString();

            //    //    //    cmbtitle.Text = dt.Rows[0]["Title"].ToString();

            //    //    //    if (dt.Rows[0]["code"].ToString() == "M")
            //    //    //    {
            //    //    //        cmbsex.Text = "Male";

            //    //    //    }
            //    //    //    else if (dt.Rows[0]["code"].ToString() == "F")
            //    //    //    {
            //    //    //        cmbsex.Text = "Female";

            //    //    //    }
            //    //    //    else
            //    //    //    {
            //    //    //        cmbsex.SelectedIndex = -1; ;
            //    //    //    }

            //    //    //    if (dt.Rows[0]["BLRH"].ToString() == "P")
            //    //    //    {
            //    //    //        radioButton5.Checked = true;
            //    //    //    }
            //    //    //    else if (dt.Rows[0]["BLRH"].ToString() == "N")
            //    //    //    {
            //    //    //        radioButton6.Checked = true;

            //    //    //    }
            //    //    //    if (dt.Rows[0]["BLGR"].ToString() == "AB")
            //    //    //    {
            //    //    //        radioButton3.Checked = true;
            //    //    //    }
            //    //    //    else if (dt.Rows[0]["BLGR"].ToString() == "0")
            //    //    //    {
            //    //    //        radioButton4.Checked = true;

            //    //    //    }

            //    //    //    else if (dt.Rows[0]["BLGR"].ToString() == "B")
            //    //    //    {
            //    //    //        radioButton2.Checked = true;
            //    //    //    }

            //    //    //    else if (dt.Rows[0]["BLGR"].ToString() == "A")
            //    //    //    {
            //    //    //        radioButton1.Checked = true;
            //    //    //    }

            //    //    //    else
            //    //    //    {
            //    //    //        radioButton1.Checked = false;
            //    //    //    }

            //    //    //    if (Convert.ToBoolean(dt.Rows[0]["Adult"].ToString()) == true)
            //    //    //    {

            //    //    //        checkBoxAdult.Checked = true;
            //    //    //    }
            //    //    //    else
            //    //    //    {
            //    //    //        checkBoxAdult.Checked = false;
            //    //    //    }


            //    //    //    if (Convert.ToBoolean(dt.Rows[0]["MakeVcc"].ToString()) == true)
            //    //    //    {

            //    //    //        checkBoxMakeVcc.Checked = true;
            //    //    //    }
            //    //    //    else
            //    //    //    {
            //    //    //        checkBoxMakeVcc.Checked = false;
            //    //    //    }

            //    //    //    if (Convert.ToBoolean(dt.Rows[0]["AllVcc"].ToString()) == true)
            //    //    //    {

            //    //    //        checkBoxAllVcc.Checked = true;
            //    //    //    }
            //    //    //    else
            //    //    //    {
            //    //    //        checkBoxAllVcc.Checked = false;
            //    //    //    }

            //    //    //    txtname.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["FName"].ToString());
            //    //    //    TxtSname.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["SurName"].ToString());
            //    //    //    dtpdob.Text = dt.Rows[0]["DOB"].ToString();

            //    //    //    txtBirthTime.Text = dt.Rows[0]["TOB"].ToString();
            //    //    //    txtweight.Text = dt.Rows[0]["Weight"].ToString();
            //    //    //    txtheight.Text = dt.Rows[0]["Height"].ToString();
            //    //    //    txthead.Text = dt.Rows[0]["HC"].ToString();
            //    //    //    txtfname.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["FAName"].ToString());
            //    //    //    txtMName.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["MAName"].ToString());
            //    //    //    txtemail.Text = dt.Rows[0]["Femail"].ToString();
            //    //    //    txtFMobileNO.Text = dt.Rows[0]["Fmob"].ToString();
            //    //    //    txtFadd.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["Address"].ToString());
            //    //    //    cmbcity.Text = dt.Rows[0]["CityName"].ToString();
            //    //    //    cmbGrowth.Text = dt.Rows[0]["Category.Name"].ToString();
            //    //    //    cmbrefby.Text = dt.Rows[0]["Refer.Name"].ToString();
            //    //    //    txtpin.Text = dt.Rows[0]["Pin"].ToString();
            //    //    //    txtphoneNo.Text = dt.Rows[0]["Phone"].ToString();
            //    //    //    txtMMobileNo.Text = dt.Rows[0]["Mmob"].ToString();
            //    //    //    txtMEmail.Text = dt.Rows[0]["Memail"].ToString();
            //    //    //    txtUHID.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["PatId"].ToString());
            //    //    //    txtCGHS.Text = clsCommonFunction.fnStringWithoutSingleQuote(dt.Rows[0]["PatPwd"].ToString());
            //    //    //    strConcurrency = dt.Rows[0]["ConCurrency"].ToString();
            //    //    //    SiblingID = Convert.ToInt16(dt.Rows[0]["SibId"].ToString());

            //    //    //}

            //    //}
            //}
            //fnQueryMaxUHID;
           

        }
        void MaxUHID()
        {
            objpatient = new clsNewPatient();
            DataTable dtMax;
            dtMax = objpatient.fnQueryMaxUHID();
            
            if (Convert.ToString(dtMax.Rows[0][0]) == string.Empty)
            {
                txtUHID.Text ="SSAPD"+string.Format("{0:0000}", "0000" + 1);

            }
            else if (dtMax != null && dtMax.Rows.Count > 0 && (Convert.ToString(dtMax.Rows[0][0]) !=string.Empty))
            {
                txtUHID.Text = "SSAPD" + string.Format("{0:00000}", Convert.ToInt16(dtMax.Rows[0][0].ToString()) + 1);
            }
        }

        void fnRefreshForm()
        {
            //try
            //{
                objpatient = new clsNewPatient();
                DataTable dt;
                dt = objpatient.fnQueryGRDPatient(txtSearch.Text.Trim());
                if (dt != null && dt.Rows.Count > 0)
                {
                    grdpatient.DataSource = dt;

                    grdpatient.Columns[0].Visible = false;
                    grdpatient.Columns[2].Visible = false;
                    grdpatient.Columns[3].Visible = false;
                    grdpatient.Columns[4].Visible = false;
                    grdpatient.Columns[13].Visible = false;
                    grdpatient.Columns[14].Visible = false;
                    grdpatient.Columns[15].Visible = false;
                    grdpatient.Columns[16].Visible = false;
                    grdpatient.Columns[17].Visible = false;
                    grdpatient.Columns[18].Visible = false;
                    grdpatient.Columns[19].Visible = false;
                    grdpatient.Columns[20].Visible = false;
                    grdpatient.Columns[21].Visible = false;
                    grdpatient.Columns[22].Visible = false;
                    grdpatient.Columns[23].Visible = false;
                    grdpatient.Columns[24].Visible = false;
                    grdpatient.Columns[25].Visible = false;
                    grdpatient.Columns[26].Visible = false;
                    grdpatient.Columns[27].Visible = false;
                    grdpatient.Columns[28].Visible = false;
                    grdpatient.Columns[29].Visible = false;
                    grdpatient.Columns[30].Visible = false;
                    grdpatient.Columns[31].Visible = false;
                    grdpatient.Columns[32].Visible = false;
                    grdpatient.Columns[33].Visible = false;
                    grdpatient.Columns[1].Width = 150;
                    grdpatient.Columns[1].HeaderText = "Type Name";
                    grdpatient.Columns[4].HeaderText = "Title";
                    grdpatient.Columns[5].HeaderText = "First Name";
                    grdpatient.Columns[5].Width = 260;
                    grdpatient.Columns[6].HeaderText = "Sur Name";
                    grdpatient.Columns[6].Width = 260;
                    grdpatient.Columns[7].HeaderText = "Sex";
                    grdpatient.Columns[8].HeaderText = "Date of Birth";
                    grdpatient.Columns[9].HeaderText = "Time of Birth";
                    grdpatient.Columns[9].Width = 150;
                    grdpatient.Columns[10].HeaderText = "Father Name";
                    grdpatient.Columns[10].Width = 260;
                    grdpatient.Columns[11].HeaderText = "Mother Name";
                    grdpatient.Columns[11].Width = 260;
                    grdpatient.Columns[12].HeaderText = "Address";
                    grdpatient.Columns[12].Width = 260;
                }
                if (dt != null && dt.Rows.Count > 0)
                    {
                        for (int I = 0; I <= dt.Rows.Count - 1; I++)
                        {
                            if (dt.Rows[I][1].ToString() == "Non Reg. Patient")
                            {
                                grdpatient.Rows[I].Cells[2].Value = "T" + dt.Rows[I][2].ToString();
                            }
                        }
                        //CmdSave.Text = "&Save";
                        //if (strRoleRights.IndexOf("S") == -1)
                        //    CmdSave.Visible = false;
                        //else
                        //    CmdSave.Visible = true;

                        }
                else if (dt != null && dt.Rows.Count == 1)
                {

                   if (grdpatient.CurrentRow.Cells["PatType"].Value.ToString() == "Non Reg. Patient")
                     {
                    strRefno = grdpatient.CurrentRow.Cells["RefNo"].Value.ToString().Replace("T","");
                      }
                     else
                      {
                    strRefno = grdpatient.CurrentRow.Cells["RefNo"].Value.ToString();
                      }
                   cmbpatType.Text = grdpatient.CurrentRow.Cells["PatType"].Value.ToString();
                   txtname.Tag = grdpatient.CurrentRow.Cells["PatientID"].Value.ToString();
                   cmbtitle.Text = grdpatient.CurrentRow.Cells["Title"].Value.ToString();
                   if (grdpatient.CurrentRow.Cells["code"].Value.ToString() == "M")
                     {
                    cmbsex.Text = "Male";

                     }

                  else if (grdpatient.CurrentRow.Cells["code"].Value.ToString() == "F")
                    {
                   cmbsex.Text = "Female";

                    }
                   else
                    {
                   cmbsex.SelectedIndex = -1; ;
                    }


                 if (grdpatient.CurrentRow.Cells["BLRH"].Value.ToString() == "P")
                    {
                    radioButton5.Checked = true;
                     }
                 else if (grdpatient.CurrentRow.Cells["BLRH"].Value.ToString() == "N")
                     {
                   radioButton6.Checked = true;

                      }
                 if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "AB")
                    {
                   radioButton3.Checked = true;
                    }
                  else if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "0")
                   {
                   radioButton4.Checked = true;

                   }

                else if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "B")
                   {
                  radioButton2.Checked = true;
                    }

                else if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "A")
                  {
                radioButton1.Checked = true;
                  }

                else
                 {
                radioButton1.Checked = false;
                 }

                if (Convert.ToBoolean(grdpatient.CurrentRow.Cells["Adult"].Value.ToString()) == true)
                  {

                checkBoxAdult.Checked = true;
                  }
                else
                  {
                checkBoxAdult.Checked = false;
                  }


              if (Convert.ToBoolean(grdpatient.CurrentRow.Cells["MakeVcc"].Value.ToString()) == true)
                 {

                checkBoxMakeVcc.Checked = true;
                 }
                else
                 {
                checkBoxMakeVcc.Checked = false;
                 }

               if (Convert.ToBoolean(grdpatient.CurrentRow.Cells["AllVcc"].Value.ToString()) == true)
                 {

                checkBoxAllVcc.Checked = true;
                 }
               else
               {
                checkBoxAllVcc.Checked = false;
                }
               txtname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["FName"].Value.ToString());
               TxtSname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["SurName"].Value.ToString());
               
               dtpdob.Text = grdpatient.CurrentRow.Cells["DOB"].Value.ToString();
               
               txtBirthTime.Text = grdpatient.CurrentRow.Cells["TOB"].Value.ToString();
               txtweight.Text = grdpatient.CurrentRow.Cells["Weight"].Value.ToString();
               txtheight.Text = grdpatient.CurrentRow.Cells["Height"].Value.ToString();
               txthead.Text = grdpatient.CurrentRow.Cells["HC"].Value.ToString();
               txtfname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["FAName"].Value.ToString());
               txtMName.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["MAName"].Value.ToString());
               txtemail.Text = grdpatient.CurrentRow.Cells["Femail"].Value.ToString();
               txtFMobileNO.Text = grdpatient.CurrentRow.Cells["Fmob"].Value.ToString();
               txtFadd.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["Address"].Value.ToString());
               cmbcity.Text = grdpatient.CurrentRow.Cells["CityName"].Value.ToString();
               cmbGrowth.Text = grdpatient.CurrentRow.Cells["Category.Name"].Value.ToString();
               cmbrefby.Text = grdpatient.CurrentRow.Cells["Refer.Name"].Value.ToString();
               txtpin.Text = grdpatient.CurrentRow.Cells["Pin"].Value.ToString();
               txtphoneNo.Text = grdpatient.CurrentRow.Cells["Phone"].Value.ToString();
               txtMMobileNo.Text = grdpatient.CurrentRow.Cells["Mmob"].Value.ToString();
               txtMEmail.Text = grdpatient.CurrentRow.Cells["Memail"].Value.ToString();
               txtUHID.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["PatId"].Value.ToString());
               txtCGHS.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["PatPwd"].Value.ToString());
               strConcurrency = grdpatient.CurrentRow.Cells["ConCurrency"].Value.ToString();
               SiblingID = Convert.ToInt16(grdpatient.CurrentRow.Cells["SibId"].Value.ToString());
               CmdSave.Text = "&Update";
               //if (strRoleRights.IndexOf("U") == -1)
               //    CmdSave.Visible = false;
               //else
               //    CmdSave.Visible = true;
                }
              

                DataTable dt1;
                dt1 = objpatient.CmbFillTitle();
                cmbtitle.DataSource = dt1;
                cmbtitle.DisplayMember = "PrefixName";
                cmbtitle.ValueMember = "PrefixID";
                cmbtitle.SelectedIndex = -1;
                DataTable dt2;
                dt2 = objpatient.cmbfillgrowth();
                cmbGrowth.DataSource = dt2;
                cmbGrowth.DisplayMember = "Name";
                cmbGrowth.ValueMember = "CategoryID";
                cmbGrowth.SelectedIndex = -1;
                DataTable dt3;
                dt3 = objpatient.cmbfillcity();
                cmbcity.DataSource = dt3;
                cmbcity.DisplayMember = "CityName";
                cmbcity.ValueMember = "CityID";
                cmbcity.SelectedIndex = -1;
                DataTable dt4;
                dt4 = objpatient.cmbfillREFERBY();
                cmbrefby.DataSource = dt4;
                cmbrefby.DisplayMember = "NAME";
                cmbrefby.ValueMember = "ReferID";
                cmbrefby.SelectedIndex = -1;
                txtweight.Text = "0";
                txtheight.Text = "0";
                txthead.Text = "0";

            //}
            //catch
            //{
            //    Interaction.MsgBox("Error in refresh form . Please contact administrator");
            //}
            //finally
            //{
                objpatient = null;
            //}
        }


        void fnClear()
        {
            MaxUHID();
            SiblingID = 0;
            dtpdob.Text = "";
            CmdSave.Text = "&Save";
            txtname.Tag = "";
            cmbpatType.Text = "";
            txtname.Text = "";
            txtMName.Text = "";
            txtMMobileNo.Text = "";
            txtheight.Text = "";
            txthead.Text = "";
            txtfname.Text = "";
            txtFMobileNO.Text = "";
            txtMEmail.Text = "";
            txtFadd.Text = "";
            txtemail.Text = "";
            txtphoneNo.Text = "";
            txtpin.Text = "";
            txtSearch.Text = "";
            TxtSname.Text = "";
            txtweight.Text = "";
            cmbtitle.SelectedIndex = -1; ;
            cmbsex.SelectedIndex = -1; ;
            cmbrefby.SelectedIndex = -1; ;
            cmbGrowth.SelectedIndex = -1; ;
            cmbcity.SelectedIndex = -1;
            txtBirthTime.CustomFormat = "";

            if (checkBox1.Checked == false)
            {
                txtBirthTime.Enabled = false;
            }
            else
                txtBirthTime.Enabled = true;

            cmbpatType.SelectedIndex = -1; 
            txtCGHS.Text = "";
            checkBoxAdult.Checked = false;
            checkBoxMakeVcc.Checked = false;
            checkBoxAllVcc.Checked = false;
            checkBoxAdult.Enabled = true;
            checkBoxMakeVcc.Enabled = true;
            checkBoxAllVcc.Enabled = true;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;
            radioButton5.Checked = false;
            radioButton6.Checked = false;
            //txtUHID.Text = "";
            cmbpatType.Focus();
        }

        private void cmdclose_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void grdpatient_DoubleClick(object sender, EventArgs e)
        {
            CmdSave.Text = "&Update";
            //if (strRoleRights.IndexOf("U") == -1)
            //    CmdSave.Visible = false;
            //else
            //    CmdSave.Visible = true;

            if (grdpatient.CurrentRow.Cells["PatType"].Value.ToString() == "Non Reg. Patient")
            {
            strRefno = grdpatient.CurrentRow.Cells["RefNo"].Value.ToString().Replace("T","");
            }
            else
            {
             strRefno = grdpatient.CurrentRow.Cells["RefNo"].Value.ToString();
            }
            cmbpatType.Text = grdpatient.CurrentRow.Cells["PatType"].Value.ToString();
            txtname.Tag = grdpatient.CurrentRow.Cells["PatientID"].Value.ToString();
            cmbtitle.Text = grdpatient.CurrentRow.Cells["Title"].Value.ToString();
            if (grdpatient.CurrentRow.Cells["code"].Value.ToString() == "M")
            {
                cmbsex.Text = "Male";

            }

            else if (grdpatient.CurrentRow.Cells["code"].Value.ToString() == "F")
            {
                cmbsex.Text = "Female";

            }
            else
            {
                cmbsex.SelectedIndex = -1; ;
            }
            if (grdpatient.CurrentRow.Cells["BLRH"].Value.ToString() == "P")
            {
                radioButton5.Checked = true;
            }
            else if (grdpatient.CurrentRow.Cells["BLRH"].Value.ToString() == "N")
            {
                radioButton6.Checked = true;

            }
            if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "AB")
            {
                radioButton3.Checked = true;
            }
            else if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "0")
            {
                radioButton4.Checked = true;

            }
            else if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "B")
            {
                radioButton2.Checked = true;
            }

            else if (grdpatient.CurrentRow.Cells["BLGR"].Value.ToString() == "A")
            {
                radioButton1.Checked = true;
            }

            else
            {
                radioButton1.Checked = false;
            }

            if (Convert.ToBoolean(grdpatient.CurrentRow.Cells["Adult"].Value.ToString()) == true)
            {

                checkBoxAdult.Checked = true;
            }
            else
            {
                checkBoxAdult.Checked = false;
            }


            if (Convert.ToBoolean(grdpatient.CurrentRow.Cells["MakeVcc"].Value.ToString()) == true)
            {

                checkBoxMakeVcc.Checked = true;
            }
            else
            {
                checkBoxMakeVcc.Checked = false;
            }

            if (Convert.ToBoolean(grdpatient.CurrentRow.Cells["AllVcc"].Value.ToString()) == true)
            {

                checkBoxAllVcc.Checked = true;
            }
            else
            {
                checkBoxAllVcc.Checked = false;
            }
            txtname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["FName"].Value.ToString());
            TxtSname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["SurName"].Value.ToString());
            dtpdob.Text = grdpatient.CurrentRow.Cells["DOB"].Value.ToString();


            if (grdpatient.CurrentRow.Cells["TOB"].Value.ToString() == "")
            {
                txtBirthTime.Enabled = false;
                txtBirthTime.Text = grdpatient.CurrentRow.Cells["TOB"].Value.ToString();
            }
            else
            {
                txtBirthTime.Enabled = true;
                txtBirthTime.Text = grdpatient.CurrentRow.Cells["TOB"].Value.ToString();
            }
            
            txtweight.Text = grdpatient.CurrentRow.Cells["Weight"].Value.ToString();
            txtheight.Text = grdpatient.CurrentRow.Cells["Height"].Value.ToString();
            txthead.Text = grdpatient.CurrentRow.Cells["HC"].Value.ToString();
            txtfname.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["FAName"].Value.ToString());
            txtMName.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["MAName"].Value.ToString());
            txtemail.Text = grdpatient.CurrentRow.Cells["Femail"].Value.ToString();
            txtFMobileNO.Text = grdpatient.CurrentRow.Cells["Fmob"].Value.ToString();
            txtFadd.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["Address"].Value.ToString());
            cmbcity.Text = grdpatient.CurrentRow.Cells["CityName"].Value.ToString();
            cmbGrowth.Text = grdpatient.CurrentRow.Cells["Category.Name"].Value.ToString();
            cmbrefby.Text = grdpatient.CurrentRow.Cells["Refer.Name"].Value.ToString();
            txtpin.Text = grdpatient.CurrentRow.Cells["Pin"].Value.ToString();
            txtphoneNo.Text = grdpatient.CurrentRow.Cells["Phone"].Value.ToString();
            txtMMobileNo.Text = grdpatient.CurrentRow.Cells["Mmob"].Value.ToString();
            txtMEmail.Text = grdpatient.CurrentRow.Cells["Memail"].Value.ToString();
            txtUHID.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["PatId"].Value.ToString());
            txtCGHS.Text = clsCommonFunction.fnStringWithoutSingleQuote(grdpatient.CurrentRow.Cells["PatPwd"].Value.ToString());
            strConcurrency = grdpatient.CurrentRow.Cells["ConCurrency"].Value.ToString();
            SiblingID = Convert.ToInt16(grdpatient.CurrentRow.Cells["SibId"].Value.ToString());

        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
           
            string arbbloodgroup, arbRh;
            if (radioButton1.Checked == true)
            {
                arbbloodgroup = "A";
            }

            else if (radioButton2.Checked == true)
            {
                arbbloodgroup = "B";
            }

            else if (radioButton3.Checked == true)
            {
                arbbloodgroup = "AB";
            }
            else if (radioButton4.Checked == true)
            {
                arbbloodgroup = "O";
            }
            else
            {
                arbbloodgroup = null;
            }


            if (radioButton5.Checked == true)
            {
                arbRh = "P";
            }

            else if (radioButton6.Checked == true)
            {
                arbRh = "N";
            }
            else
            {

                arbRh = null;
            }

            bool adult = false, mkvcc = false, allvcc = false;

            if (checkBoxAdult.Checked == true)
            {
                adult = true;
            }
           if (checkBoxMakeVcc.Checked == true)
            {
                mkvcc = true;
            }

            if (checkBoxMakeVcc.Checked == true)
            {
                allvcc = true;
            }

            try
            {
                if (fnvalidate() != true)
                    return;


                objpatient = new clsNewPatient();
                //string a=(checkBox1.Checked == true ? txtBirthTime.Text.Trim() : "");

                if (Convert.ToString(txtname.Tag) == "")
                {
                    fnRefrenceNo();
                    strQuery = objpatient.fnInsertPatient(((cmbpatType.Text.Trim())), strRefno, (cmbsex.Text.Trim().Substring(0, 1)), cmbtitle.Text.Trim(), clsCommonFunction.fnStringWithSingleQuote(txtname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(TxtSname.Text.Trim()), cmbsex.Text.Trim(), dtpdob.Text.Trim(), (checkBox1.Checked == true ? txtBirthTime.Text.Trim() : ""), clsCommonFunction.fnStringWithSingleQuote(txtfname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtMName.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtFadd.Text.Trim()), txtpin.Text.Trim(), (txtweight.Text == "" ? 0 : Convert.ToDouble(txtweight.Text.Trim())), (txtheight.Text == "" ? 0 : Convert.ToDouble(txtheight.Text.Trim())), (txthead.Text == "" ? 0 : Convert.ToDouble(txthead.Text.Trim())), arbbloodgroup, arbRh, txtphoneNo.Text.Trim(), txtemail.Text.Trim(), txtFMobileNO.Text.Trim(), txtMEmail.Text.Trim(), txtMMobileNo.Text.Trim(), clsCommonFunction.fnStringWithSingleQuote(txtUHID.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtCGHS.Text.Trim()), adult, mkvcc, allvcc, (cmbGrowth.SelectedIndex == -1 ? 0 : Convert.ToInt16(cmbGrowth.SelectedValue.ToString())), (cmbrefby.SelectedIndex == -1 ? 0 : Convert.ToInt16(cmbrefby.SelectedValue.ToString())), (cmbcity.SelectedIndex == -1 ? 0 : Convert.ToInt16(cmbcity.SelectedValue.ToString())), clslogin.strUserName, SiblingID);
                 
                }
                else
                {
                    strQuery = objpatient.fnUpdatePatient(Convert.ToInt16(txtname.Tag.ToString()), ((cmbpatType.Text.Trim())), strRefno, (cmbsex.Text.Trim().Substring(0, 1)), cmbtitle.Text.Trim(), clsCommonFunction.fnStringWithSingleQuote(txtname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(TxtSname.Text.Trim()), cmbsex.Text.Trim(), dtpdob.Text.Trim(), (txtBirthTime.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtfname.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtMName.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtFadd.Text.Trim()), txtpin.Text.Trim(), (txtweight.Text == "" ? 0 : Convert.ToDouble(txtweight.Text.Trim())), (txtheight.Text == "" ? 0 : Convert.ToDouble(txtheight.Text.Trim())), (txthead.Text == "" ? 0 : Convert.ToDouble(txthead.Text.Trim())), arbbloodgroup, arbRh, txtphoneNo.Text.Trim(), txtemail.Text.Trim(), txtFMobileNO.Text.Trim(), txtMEmail.Text.Trim(), txtMMobileNo.Text.Trim(), clsCommonFunction.fnStringWithSingleQuote(txtUHID.Text.Trim()), clsCommonFunction.fnStringWithSingleQuote(txtCGHS.Text.Trim()), adult, mkvcc, allvcc, (cmbGrowth.SelectedIndex == -1 ? 0 : Convert.ToInt16(cmbGrowth.SelectedValue.ToString())), (cmbrefby.SelectedIndex == -1 ? 0 : Convert.ToInt16(cmbrefby.SelectedValue.ToString())), (cmbcity.SelectedIndex == -1 ? 0 : Convert.ToInt16(cmbcity.SelectedValue.ToString())), clslogin.strUserName, strConcurrency, SiblingID);
                 
                }
                if (strQuery.Substring(0, 1) == "S")
                {
                    Interaction.MsgBox(strQuery.Substring(3));
                    Interaction.MsgBox("Your Save Reference No. Is- " + strRefno  + "  ");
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
                objpatient = null;
                strQuery = null;
               
            }

        }
        void fnRefrenceNo()
        {
            objpatient = new clsNewPatient();
            DataTable dtMax;
            dtMax = objpatient.MaxRefNoByYear(cmbpatType.Text.Trim());
            if (dtMax.Rows.Count==0)
            {
                
              if (cmbpatType.Text == "Reg. Patient")
                {
                    strRefno = "1";
                }
              else if (cmbpatType.Text == "Non Reg. Patient")
                {
                  strRefno =  "1";
                }
            }
            else
            {
                if (cmbpatType.Text == "Reg. Patient")
                {
                    int maxnumtype;
                    maxnumtype = (Convert.ToInt16(dtMax.Rows[0][0].ToString()));
                    strRefno = Convert.ToString(maxnumtype + 1);

                }
                else if (cmbpatType.Text == "Non Reg. Patient")
                {
                    int maxnumtype;
                    maxnumtype = (Convert.ToInt16(dtMax.Rows[0][0].ToString()));
                    strRefno =  Convert.ToString(maxnumtype + 1);

                }
            }

        }

        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;
            if (string.IsNullOrEmpty(cmbpatType.Text))
            {
                Interaction.MsgBox("Please select the  Patient Type .", MsgBoxStyle.Critical);
                cmbpatType.Focus();
                return functionReturnValue;
            }
            if (string.IsNullOrEmpty(cmbtitle.Text))
            {
                Interaction.MsgBox("Please select the  Title .", MsgBoxStyle.Critical);
                cmbtitle.Focus();
                return functionReturnValue;
            }
            if (string.IsNullOrEmpty(cmbsex.Text))
            {
                Interaction.MsgBox("Please select the Sex .", MsgBoxStyle.Critical);
                cmbsex.Focus();
                return functionReturnValue;
            }
            if (string.IsNullOrEmpty(txtname.Text))
            {
                Interaction.MsgBox("Please Enter the  Name.", MsgBoxStyle.Critical);
                txtname.Focus();
                return functionReturnValue;
            }
            if (string.IsNullOrEmpty(dtpdob.Text))
            {
                Interaction.MsgBox("Please Enter the  Age.", MsgBoxStyle.Critical);
                dtpdob.Focus();
                return functionReturnValue;
            }

            if (string.IsNullOrEmpty(txtFMobileNO.Text))
            {
                Interaction.MsgBox("Please Enter the  Mobile No.", MsgBoxStyle.Critical);
                txtFMobileNO.Focus();
                return functionReturnValue;
            }
           

            functionReturnValue = true;
            return functionReturnValue;
        }

        private void cmdDelete_Click(object sender, EventArgs e)
        {
           try
            {
                if (Convert.ToString(txtname.Tag) == "")
                {
                    Interaction.MsgBox("No record selected");
                    return;
                }

                if (Interaction.MsgBox("Do You want to Delete this record ", MsgBoxStyle.YesNo) == MsgBoxResult.No)
                {
                    return;
                }
                objpatient = new clsNewPatient();
                strQuery = objpatient.fnDeletetPatient(Convert.ToInt16(txtname.Tag), clslogin.strUserName);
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
                objpatient = null;
                strQuery = null;
            }

        }

        private void cmdcancel_Click(object sender, EventArgs e)
        {

            fnClear();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            fnRefreshForm();

        }
        private void cmbpatType_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cmbpatType.SelectedIndex == 0)
            {
                checkBoxMakeVcc.Enabled = true;
                checkBoxAllVcc.Enabled = true;

            }
            else if (cmbpatType.SelectedIndex == 1)
            {
                checkBoxMakeVcc.Enabled = false;
                checkBoxAllVcc.Enabled = false;
            }

        }

        //private void dtpdob_ValueChanged(object sender, EventArgs e)
        //{

        //    //DateTime sdate = dtpdob.Value;
        //    //DateTime edate = System.DateTime.Now;
        //    //if (sdate < edate)
        //    //{

        //    //    //TimeSpan ts = edate - sdate;
        //    //    //int days = ts.Days;

        //    //    //if (days >= 6570)
        //    //    //{

        //    //    //    checkBoxAdult.Checked = true;
        //    //    //    checkBoxMakeVcc.Enabled = true;
        //    //    //    checkBoxAllVcc.Enabled = true;
        //    //    //}
        //    //    //else
        //    //    //{
        //    //    //    checkBoxAdult.Checked = false;
        //    //    //    checkBoxMakeVcc.Enabled = false;
        //    //    //    checkBoxAllVcc.Enabled = false;
        //    //    //}
        //    //}

        //}

        //private void txtFMobileNO_TextChanged(object sender, EventArgs e)
        //{

        //    if (!string.IsNullOrEmpty(Strings.Trim(txtFMobileNO.Text)) & Information.IsNumeric(txtFMobileNO.Text) == false)
        //    {
        //        Interaction.MsgBox("Please Enter only Numeric Value.");
        //        txtFMobileNO.Text = Convert.ToString(0);
        //        txtFMobileNO.Focus();
        //        return;
        //    }

        //}

        //private void txtMMobileNo_TextChanged(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(Strings.Trim(txtMMobileNo.Text)) & Information.IsNumeric(txtMMobileNo.Text) == false)
        //    {
        //        Interaction.MsgBox("Please Enter only Numeric Value.");
        //        txtMMobileNo.Text = Convert.ToString(0);
        //        txtMMobileNo.Focus();
        //        return;
        //    }

        //}

        private void txtweight_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txtheight_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        }

        private void txthead_KeyPress(object sender, KeyPressEventArgs e)
        {

            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        //private void txtpin_TextChanged(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(Strings.Trim(txtpin.Text)) & Information.IsNumeric(txtpin.Text) == false)
        //    {
        //        Interaction.MsgBox("Please Enter only Numeric Value.");
        //        txtpin.Text = Convert.ToString(0);
        //        txtpin.Focus();
        //        return;
        //    }

        //}

        //private void txtphoneNo_TextChanged(object sender, EventArgs e)
        //{

        //    if (!string.IsNullOrEmpty(Strings.Trim(txtphoneNo.Text)) & Information.IsNumeric(txtphoneNo.Text) == false)
        //    {
        //        Interaction.MsgBox("Please Enter only Numeric Value.");
        //        txtphoneNo.Text = Convert.ToString(0);
        //        txtphoneNo.Focus();
        //        return;
        //    }

        //}

        private void cmbpatType_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmbtitle_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmbsex_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void TxtSname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void dtpdob_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtBirthTime_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmbGrowth_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmbrefby_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void checkBoxAdult_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void checkBoxMakeVcc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void checkBoxAllVcc_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtweight_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtheight_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txthead_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void radioButton1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void radioButton2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void radioButton3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void radioButton4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void radioButton5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void radioButton6_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtpatID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtfname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtFMobileNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtemail_KeyDown(object sender, KeyEventArgs e)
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

        private void txtMName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtMMobileNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtMEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void cmbcity_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtFadd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtpin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtphoneNo_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtRef_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtFMobileNO_KeyPress(object sender, KeyPressEventArgs e)
        {
             e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtpin_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                txtBirthTime.Enabled =false ;
            }
            else
                txtBirthTime.Enabled = true;


        }
        }


    
}
