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
    public partial class frmRestoredatabase : Form
    {
        string filename = "";
        string strDestfilename = "";
        public frmRestoredatabase()
        {
            InitializeComponent();
        }

        private void cmdclose_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }
        private void frmRestoredatabase_Load(object sender, EventArgs e)
        {
            //txtWherebackup.Text = "F:\\Progeny";
            FileStream fileStream = new FileStream(Application.StartupPath + "\\Test.txt", FileMode.Open, FileAccess.Read);
            StreamReader rr = new StreamReader(fileStream);
            while (rr.Peek() > -1)
            {
                txtWherebackup.Text = rr.ReadLine();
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
                }
                else
                {
                    txtTobackup.Text = "";
                    txtTobackup.Text = path + "\\" + filename; 
                }

            }
        
        }

        private void CmdSave_Click(object sender, EventArgs e)
        {
                    if (fnvalidate() != true)
                    return;
            
                    if (Interaction.MsgBox("Are you sure about Source and Destination Files  ", MsgBoxStyle.YesNo) == MsgBoxResult.No)
                    {
                        return;
                    }
                    strDestfilename = "Progeny.accdb";
                    System.IO.File.Copy(txtTobackup.Text, (txtWherebackup.Text) + "\\" + strDestfilename, true);
                    Interaction.MsgBox("Database Restore Completed Sucessfully");
                    txtTobackup.Text = "";

        }
        public Boolean fnvalidate()
        {
            Boolean functionReturnValue = false;
            if (string.IsNullOrEmpty(txtTobackup.Text.Trim()))
            {
                Interaction.MsgBox("Please Select Database File .", MsgBoxStyle.Critical);
                return functionReturnValue;
            }

            functionReturnValue = true;
            return functionReturnValue;

        }
      
        }

        }









       

      