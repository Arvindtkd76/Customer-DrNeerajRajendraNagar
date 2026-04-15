namespace Progeny
{
    partial class frmbackupdatabase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmdWherebackup = new System.Windows.Forms.Button();
            this.cmdTobackup = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtWherebackup = new System.Windows.Forms.TextBox();
            this.txtTobackup = new System.Windows.Forms.TextBox();
            this.cmdclose = new System.Windows.Forms.Button();
            this.CmdSave = new System.Windows.Forms.Button();
            this.ofd = new System.Windows.Forms.OpenFileDialog();
            this.sfd = new System.Windows.Forms.SaveFileDialog();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.ForeColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Location = new System.Drawing.Point(12, 20);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(504, 239);
            this.panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmdWherebackup);
            this.groupBox1.Controls.Add(this.cmdTobackup);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.txtWherebackup);
            this.groupBox1.Controls.Add(this.txtTobackup);
            this.groupBox1.Controls.Add(this.cmdclose);
            this.groupBox1.Controls.Add(this.CmdSave);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(494, 217);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Make Backup";
            // 
            // cmdWherebackup
            // 
            this.cmdWherebackup.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdWherebackup.Location = new System.Drawing.Point(424, 139);
            this.cmdWherebackup.Name = "cmdWherebackup";
            this.cmdWherebackup.Size = new System.Drawing.Size(64, 27);
            this.cmdWherebackup.TabIndex = 9;
            this.cmdWherebackup.Text = "Select";
            this.cmdWherebackup.UseVisualStyleBackColor = true;
            this.cmdWherebackup.Click += new System.EventHandler(this.cmdWherebackup_Click);
            // 
            // cmdTobackup
            // 
            this.cmdTobackup.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdTobackup.Location = new System.Drawing.Point(424, 65);
            this.cmdTobackup.Name = "cmdTobackup";
            this.cmdTobackup.Size = new System.Drawing.Size(64, 27);
            this.cmdTobackup.TabIndex = 8;
            this.cmdTobackup.Text = "Select";
            this.cmdTobackup.UseVisualStyleBackColor = true;
            this.cmdTobackup.Click += new System.EventHandler(this.cmdTobackup_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 115);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(244, 21);
            this.label2.TabIndex = 7;
            this.label2.Text = "Destination (Where to Backed up)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(185, 21);
            this.label1.TabIndex = 6;
            this.label1.Text = "Database File (to Backup)";
            // 
            // txtWherebackup
            // 
            this.txtWherebackup.BackColor = System.Drawing.Color.White;
            this.txtWherebackup.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWherebackup.Location = new System.Drawing.Point(35, 139);
            this.txtWherebackup.MaxLength = 10;
            this.txtWherebackup.Name = "txtWherebackup";
            this.txtWherebackup.ReadOnly = true;
            this.txtWherebackup.Size = new System.Drawing.Size(383, 27);
            this.txtWherebackup.TabIndex = 2;
            // 
            // txtTobackup
            // 
            this.txtTobackup.BackColor = System.Drawing.SystemColors.Window;
            this.txtTobackup.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTobackup.Location = new System.Drawing.Point(35, 65);
            this.txtTobackup.MaxLength = 10;
            this.txtTobackup.Name = "txtTobackup";
            this.txtTobackup.ReadOnly = true;
            this.txtTobackup.Size = new System.Drawing.Size(383, 27);
            this.txtTobackup.TabIndex = 1;
            // 
            // cmdclose
            // 
            this.cmdclose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdclose.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdclose.Location = new System.Drawing.Point(247, 184);
            this.cmdclose.Name = "cmdclose";
            this.cmdclose.Size = new System.Drawing.Size(86, 27);
            this.cmdclose.TabIndex = 5;
            this.cmdclose.Text = "E&xit";
            this.cmdclose.UseVisualStyleBackColor = true;
            this.cmdclose.Click += new System.EventHandler(this.cmdclose_Click);
            // 
            // CmdSave
            // 
            this.CmdSave.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdSave.Location = new System.Drawing.Point(102, 184);
            this.CmdSave.Name = "CmdSave";
            this.CmdSave.Size = new System.Drawing.Size(89, 27);
            this.CmdSave.TabIndex = 3;
            this.CmdSave.Text = "&Ok";
            this.CmdSave.UseVisualStyleBackColor = true;
            this.CmdSave.Click += new System.EventHandler(this.CmdSave_Click);
            // 
            // ofd
            // 
            this.ofd.FileName = "openFileDialog1";
            // 
            // frmbackupdatabase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.CancelButton = this.cmdclose;
            this.ClientSize = new System.Drawing.Size(528, 275);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmbackupdatabase";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NewUser";
            this.Load += new System.EventHandler(this.frmbackupdatabase_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtWherebackup;
        private System.Windows.Forms.TextBox txtTobackup;
        private System.Windows.Forms.Button cmdclose;
        private System.Windows.Forms.Button CmdSave;
        private System.Windows.Forms.Button cmdWherebackup;
        private System.Windows.Forms.Button cmdTobackup;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.OpenFileDialog ofd;
        private System.Windows.Forms.SaveFileDialog sfd;
    }
}