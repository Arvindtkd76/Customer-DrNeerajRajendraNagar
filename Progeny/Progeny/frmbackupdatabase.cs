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
using System.IO;

using Microsoft.VisualBasic;


namespace Progeny
{
    public partial class frmbackupdatabase : Form
    {
       string filename = "";
       
       public frmbackupdatabase()
        {
            InitializeComponent();
        }

        private void cmdclose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }
        private void frmbackupdatabase_Load(object sender, EventArgs e)
        {
            filename = "Progeny.accdb";
           
            FileStream fileStream = new FileStream(Application.StartupPath + "\\Test.txt", FileMode.Open, FileAccess.Read);
            StreamReader rr = new StreamReader(fileStream);
            while (rr.Peek() > -1)
            {
                txtTobackup.Text = rr.ReadLine();
            }
            
            fileStream.Close();
            

        }

        private void cmdclose_Click(object sender, EventArgs e)
        {

            this.Close();

        }

        private void cmdTobackup_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.InitialDirectory = txtTobackup.Text;
            ofd.Filter = "MS Access Database (*.accdb)|*.accdb";
            string path = "";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                filename = System.IO.Path.GetFileName(ofd.FileName);
                path = System.IO.Path.GetDirectoryName(ofd.FileName);
                if (path.Length == 3)
                {
                    txtTobackup.Text = "";
                    txtTobackup.Text = path + filename;
                    txtWherebackup.Text = "";
                }
                else
                {
                    txtTobackup.Text = "";
                    txtTobackup.Text = path + "\\" + filename;
                    txtWherebackup.Text = "";
                }

            }           
        
}

        private void cmdWherebackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            string path = "";
            sfd.FileName = filename;
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                path = System.IO.Path.GetDirectoryName(sfd.FileName);
                txtWherebackup.Text = "";
                txtWherebackup.Text = path + "\\"+filename;
            }
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
            if (fnvalidate() != true)
                return;
            if (MessageBox.Show("Do you really want to Give Database Back Up?", "Back Up ", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
            System.IO.File.Copy(txtTobackup.Text, txtWherebackup.Text, true);
            Interaction.MsgBox("Database Backup Completed Sucessfully");
            txtWherebackup.Text = "";
            }
        
        }
        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;
            if (string.IsNullOrEmpty(txtWherebackup.Text.Trim()))
            {
                Interaction.MsgBox("Please Enter the Destination File .", MsgBoxStyle.Critical);
                return functionReturnValue;
            }
           
            functionReturnValue = true;
            return functionReturnValue;
        }


        }

 
        }









       

      