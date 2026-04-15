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
    public partial class frmhistory : Form
    {
         string strQuery;
         bool arv = false;
         clshistory objhistory = new clshistory();
         clsDBConnection objdbcon = new clsDBConnection();
        public frmhistory()
        {
            InitializeComponent();
        }

        private void frmfinding_Load(object sender, EventArgs e)
        {
            fnRefreshForm();
            txtname.Focus();
        }

        void fnRefreshForm()
        {
            try
            {
                objhistory = new clshistory();
                DataTable dt;
                dt = objhistory.fnQueryNodeFill(clsDBConnection.historyflag);
                history.Nodes.Clear();
                if (dt != null)
                {
            
                foreach (DataRow dr in dt.Rows)
                {
                    
                    TreeNode parent = new TreeNode();
                    string firstnode = dr["name"].ToString() + " - " + dr["MasterId"].ToString();
                    parent.Text = firstnode;
                    string value = dr["MasterId"].ToString();
                    parent.Expand();
                    history.Nodes.Add(parent);
                    DataTable dt1;
                    dt1 = objhistory.fnQuerySubNodeFill(Convert.ToInt16(dr["MasterId"].ToString()));
                    if (dt1.Rows.Count > 0)
                    {
                        foreach (DataRow dr1 in dt1.Rows)
                        {
                            TreeNode child = new TreeNode();
                            child.Text = dr1["name"].ToString().Trim();
                            string temp = dr1["MasterId"].ToString();
                            child.Collapse();
                            parent.Nodes.Add(child);

                    DataTable dt2;
                    dt2 = objhistory.fnQuerySubsubNodeFill(Convert.ToInt16(dr1["MasterId"].ToString()));
                    if (dt2.Rows.Count > 0)
                    {
                        foreach (DataRow dr2 in dt2.Rows)
                        {
                            TreeNode subchild= new TreeNode();
                            subchild.Text = dr2["name"].ToString().Trim();
                            string temp1 = dr2["MasterId"].ToString();
                            subchild.Collapse();
                            child.Nodes.Add(subchild);

                              DataTable dt3;
                              dt3 = objhistory.fnQueryLASTSubsubNodeFill(Convert.ToInt16(dr2["MasterId"].ToString()));
                              if (dt3.Rows.Count > 0)
                              {
                                  foreach (DataRow dr3 in dt3.Rows)
                                  {
                                      TreeNode Subsubchild = new TreeNode();
                                      Subsubchild.Text = dr3["name"].ToString().Trim();
                                       Subsubchild.Collapse();
                                      subchild.Nodes.Add(Subsubchild);
                                  }


                              }

                        }

                    }

                           
                        }
                    }
                }
                }

            }
            catch
            {
                Interaction.MsgBox("Error in refresh form . Please contact administrator");
            }
            finally
            {
                objhistory = null;
            }

        }

        private void CmdSave_Click(object sender, EventArgs e)
        {

            try
            {
                if (fnvalidate() != true)
                    return;

                objhistory = new clshistory();

                if (Convert.ToString(txtname.Tag) == "")
                {

                    if (arv == false)
                    {

                        int inthnumber = 0, intrelid = 0;
                        strQuery = objhistory.fnInserthistory(clsDBConnection.historyflag,txtname.Text.Trim(), inthnumber, intrelid, txtpostfix.Text.Trim(), Convert.ToInt16(txtseq.Text.ToString()), clslogin.strUserName);

                    }
                    else if (arv == true)
                    {
                        int inthnumber = 0, intrelid = 0;
                        objhistory = new clshistory();
                        DataTable dt;
                        dt = objhistory.fnQueryNodeFindDubleClick(history.SelectedNode.Text);

                        if (dt != null)
                        {

                            intrelid = Convert.ToInt16(dt.Rows[0][2].ToString());

                            if (dt.Rows[0][3] == null)
                            {
                                inthnumber = 1;
                            }

                            else
                            {
                                inthnumber = Convert.ToInt16(dt.Rows[0][3].ToString());
                                inthnumber = inthnumber + 1;
                            }



                        }

                        strQuery = objhistory.fnInserthistory(clsDBConnection.historyflag,txtname.Text.Trim(), inthnumber, intrelid, txtpostfix.Text.Trim(), Convert.ToInt16(txtseq.Text.ToString()), clslogin.strUserName);

                    }

                }
                else
                {

                    int inthnumber = 0, intrelid = 0;
                    objhistory = new clshistory();
                    DataTable dt;
                    dt = objhistory.fnQueryNodeFindDubleClick(history.SelectedNode.Text);
                    if (dt != null)
                    {
                        intrelid = Convert.ToInt16(dt.Rows[0][2].ToString());
                      if (dt.Rows[0][3] == null)
                        {
                            inthnumber = 0;
                        }

                        else
                        {
                            inthnumber = Convert.ToInt16(dt.Rows[0][3].ToString());

                        }

                    }
                    strQuery = objhistory.fnUpdateFind(Convert.ToInt16(txtname.Tag), txtname.Text.Trim(), inthnumber, intrelid, txtpostfix.Text.Trim(), Convert.ToInt16(txtseq.Text.ToString()), clslogin.strUserName);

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
                objhistory = null;
                strQuery = null;
            }


        }

        private void cmdclose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void txtname_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }
        }

        private void txtpostfix_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }

        private void txtseq_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.KeyValue == 13)
            {
                SendKeys.Send("{TAB}");
            }

        }
        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;

            if (string.IsNullOrEmpty(txtname.Text))
            {
                Interaction.MsgBox("Please Enter the  Name.", MsgBoxStyle.Critical);
                txtname.Focus();
                return functionReturnValue;
            }


            functionReturnValue = true;
            return functionReturnValue;
        }
        void fnClear()
        {

            txtname.Text = "";
            txtpostfix.Text = "";
            txtname.Tag = "";
            txtseq.Text = Convert.ToString(0);
            arv = false;
            CmdSave.Text = "Save";
            txtname.Focus();


        }
        private void cmdcancel_Click(object sender, EventArgs e)
        {
            fnClear();
        }

        private void trefind_DoubleClick(object sender, EventArgs e)
        {

            arv = false;
            string arvind;
            arvind = history.SelectedNode.Text;

            txtname.Text = arvind;


            objhistory = new clshistory();
            DataTable dt;
            dt = objhistory.fnQueryNodeFindDubleClick(history.SelectedNode.Text);

            if (dt != null)

            {

                if (dt.Rows.Count > 0)
                {
                    txtpostfix.Text = dt.Rows[0][0].ToString();
                    txtseq.Text = dt.Rows[0][1].ToString();
                    txtname.Tag = dt.Rows[0][2].ToString();
                }

            }



            CmdSave.Text = "Update";



        }

        private void trefind_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            arv = true;
            txtname.Tag = "";
            CmdSave.Text = "UnderSave";
            txtname.Text = "";
            txtpostfix.Text = "";
            txtseq.Text = Convert.ToString(0);
           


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

                objhistory = new clshistory();

                strQuery = objhistory.fnDeleteFind(Convert.ToInt16(txtname.Tag), clslogin.strUserName);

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
                objhistory = null;
                strQuery = null;
            }





        }

     

        

       
        
      
       

       
        


       
      

      



    }
}
