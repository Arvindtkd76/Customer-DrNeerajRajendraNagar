namespace Progeny
{
    partial class Investigation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.grdInv = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtinvvalue = new System.Windows.Forms.TextBox();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmddelete = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.cmdsave = new System.Windows.Forms.Button();
            this.cmdexit = new System.Windows.Forms.Button();
            this.txtinv = new System.Windows.Forms.TextBox();
            this.cmdcancel = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.grdtype = new System.Windows.Forms.DataGridView();
            this.txtSearchtype = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.cmddeltype = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.CmdSavetype = new System.Windows.Forms.Button();
            this.txtInvType = new System.Windows.Forms.TextBox();
            this.cmdcanceltype = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdInv)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdtype)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.groupBox5);
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.groupBox3);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.ForeColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Location = new System.Drawing.Point(11, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(646, 606);
            this.panel1.TabIndex = 4;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.grdInv);
            this.groupBox5.Controls.Add(this.txtSearch);
            this.groupBox5.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox5.Location = new System.Drawing.Point(350, 311);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(280, 287);
            this.groupBox5.TabIndex = 18;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Search Panchkarma Therapy Name";
            // 
            // grdInv
            // 
            this.grdInv.AllowUserToAddRows = false;
            this.grdInv.BackgroundColor = System.Drawing.Color.LightBlue;
            this.grdInv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdInv.Location = new System.Drawing.Point(16, 56);
            this.grdInv.Name = "grdInv";
            this.grdInv.RowHeadersVisible = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.LightSalmon;
            this.grdInv.RowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grdInv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdInv.Size = new System.Drawing.Size(254, 219);
            this.grdInv.TabIndex = 12;
            this.grdInv.DoubleClick += new System.EventHandler(this.grdInv_DoubleClick);
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(16, 22);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(254, 28);
            this.txtSearch.TabIndex = 10;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.groupBox4.Location = new System.Drawing.Point(-2, 298);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(643, 5);
            this.groupBox4.TabIndex = 17;
            this.groupBox4.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txtinvvalue);
            this.groupBox3.Controls.Add(this.cmbType);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.cmddelete);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.cmdsave);
            this.groupBox3.Controls.Add(this.cmdexit);
            this.groupBox3.Controls.Add(this.txtinv);
            this.groupBox3.Controls.Add(this.cmdcancel);
            this.groupBox3.Location = new System.Drawing.Point(3, 311);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(341, 220);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(318, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(23, 13);
            this.label5.TabIndex = 14;
            this.label5.Text = "INR";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 92);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 21);
            this.label4.TabIndex = 10;
            this.label4.Text = "Rate(Per/Day)";
            // 
            // txtinvvalue
            // 
            this.txtinvvalue.BackColor = System.Drawing.SystemColors.Window;
            this.txtinvvalue.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvvalue.Location = new System.Drawing.Point(136, 89);
            this.txtinvvalue.MaxLength = 250;
            this.txtinvvalue.Name = "txtinvvalue";
            this.txtinvvalue.Size = new System.Drawing.Size(178, 28);
            this.txtinvvalue.TabIndex = 8;
            this.txtinvvalue.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvvalue_KeyDown);
            this.txtinvvalue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtinvvalue_KeyPress);
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(134, 18);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(178, 29);
            this.cmbType.TabIndex = 6;
            this.cmbType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbType_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 21);
            this.label3.TabIndex = 7;
            this.label3.Text = "Therapy Type";
            // 
            // cmddelete
            // 
            this.cmddelete.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmddelete.Location = new System.Drawing.Point(173, 172);
            this.cmddelete.Name = "cmddelete";
            this.cmddelete.Size = new System.Drawing.Size(71, 31);
            this.cmddelete.TabIndex = 13;
            this.cmddelete.Text = "&Delete";
            this.cmddelete.UseVisualStyleBackColor = true;
            this.cmddelete.Click += new System.EventHandler(this.cmddelete_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(111, 21);
            this.label2.TabIndex = 3;
            this.label2.Text = "Therapy Name";
            // 
            // cmdsave
            // 
            this.cmdsave.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdsave.Location = new System.Drawing.Point(93, 172);
            this.cmdsave.Name = "cmdsave";
            this.cmdsave.Size = new System.Drawing.Size(74, 31);
            this.cmdsave.TabIndex = 9;
            this.cmdsave.Text = "&Save";
            this.cmdsave.UseVisualStyleBackColor = true;
            this.cmdsave.Click += new System.EventHandler(this.cmdsave_Click);
            // 
            // cmdexit
            // 
            this.cmdexit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdexit.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdexit.Location = new System.Drawing.Point(252, 172);
            this.cmdexit.Name = "cmdexit";
            this.cmdexit.Size = new System.Drawing.Size(69, 31);
            this.cmdexit.TabIndex = 10;
            this.cmdexit.Text = "E&xit";
            this.cmdexit.UseVisualStyleBackColor = true;
            this.cmdexit.Click += new System.EventHandler(this.cmdexit_Click);
            // 
            // txtinv
            // 
            this.txtinv.BackColor = System.Drawing.SystemColors.Window;
            this.txtinv.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinv.Location = new System.Drawing.Point(135, 53);
            this.txtinv.MaxLength = 60;
            this.txtinv.Name = "txtinv";
            this.txtinv.Size = new System.Drawing.Size(178, 28);
            this.txtinv.TabIndex = 7;
            this.txtinv.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinv_KeyDown);
            // 
            // cmdcancel
            // 
            this.cmdcancel.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdcancel.Location = new System.Drawing.Point(10, 172);
            this.cmdcancel.Name = "cmdcancel";
            this.cmdcancel.Size = new System.Drawing.Size(77, 31);
            this.cmdcancel.TabIndex = 11;
            this.cmdcancel.Text = "&New";
            this.cmdcancel.UseVisualStyleBackColor = true;
            this.cmdcancel.Click += new System.EventHandler(this.cmdcancel_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.grdtype);
            this.groupBox2.Controls.Add(this.txtSearchtype);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(350, 13);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(280, 279);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Search Panchkarma Therapy Type";
            // 
            // grdtype
            // 
            this.grdtype.AllowUserToAddRows = false;
            this.grdtype.BackgroundColor = System.Drawing.Color.LightBlue;
            this.grdtype.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdtype.Location = new System.Drawing.Point(16, 61);
            this.grdtype.Name = "grdtype";
            this.grdtype.RowHeadersVisible = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.LightSalmon;
            this.grdtype.RowsDefaultCellStyle = dataGridViewCellStyle2;
            this.grdtype.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdtype.Size = new System.Drawing.Size(254, 198);
            this.grdtype.TabIndex = 4;
            this.grdtype.DoubleClick += new System.EventHandler(this.grdtype_DoubleClick);
            // 
            // txtSearchtype
            // 
            this.txtSearchtype.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchtype.Location = new System.Drawing.Point(16, 27);
            this.txtSearchtype.Name = "txtSearchtype";
            this.txtSearchtype.Size = new System.Drawing.Size(254, 28);
            this.txtSearchtype.TabIndex = 10;
            this.txtSearchtype.TextChanged += new System.EventHandler(this.txtSearchtype_TextChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.cmddeltype);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.CmdSavetype);
            this.groupBox1.Controls.Add(this.txtInvType);
            this.groupBox1.Controls.Add(this.cmdcanceltype);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(334, 269);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(250, 141);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(71, 30);
            this.button1.TabIndex = 2;
            this.button1.Text = "E&xit";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cmddeltype
            // 
            this.cmddeltype.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmddeltype.Location = new System.Drawing.Point(173, 141);
            this.cmddeltype.Name = "cmddeltype";
            this.cmddeltype.Size = new System.Drawing.Size(71, 30);
            this.cmddeltype.TabIndex = 5;
            this.cmddeltype.Text = "&Delete";
            this.cmddeltype.UseVisualStyleBackColor = true;
            this.cmddeltype.Click += new System.EventHandler(this.cmddeltype_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(1, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 21);
            this.label1.TabIndex = 3;
            this.label1.Text = "Therapy Type";
            // 
            // CmdSavetype
            // 
            this.CmdSavetype.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdSavetype.Location = new System.Drawing.Point(82, 141);
            this.CmdSavetype.Name = "CmdSavetype";
            this.CmdSavetype.Size = new System.Drawing.Size(85, 30);
            this.CmdSavetype.TabIndex = 1;
            this.CmdSavetype.Text = "&Save";
            this.CmdSavetype.UseVisualStyleBackColor = true;
            this.CmdSavetype.Click += new System.EventHandler(this.CmdSavetype_Click);
            // 
            // txtInvType
            // 
            this.txtInvType.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvType.Location = new System.Drawing.Point(144, 19);
            this.txtInvType.MaxLength = 30;
            this.txtInvType.Name = "txtInvType";
            this.txtInvType.Size = new System.Drawing.Size(177, 28);
            this.txtInvType.TabIndex = 0;
            this.txtInvType.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtInvType_KeyDown);
            // 
            // cmdcanceltype
            // 
            this.cmdcanceltype.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdcanceltype.Location = new System.Drawing.Point(6, 141);
            this.cmdcanceltype.Name = "cmdcanceltype";
            this.cmdcanceltype.Size = new System.Drawing.Size(70, 30);
            this.cmdcanceltype.TabIndex = 3;
            this.cmdcanceltype.Text = "&New";
            this.cmdcanceltype.UseVisualStyleBackColor = true;
            this.cmdcanceltype.Click += new System.EventHandler(this.cmdcanceltype_Click);
            // 
            // Investigation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.CancelButton = this.cmdexit;
            this.ClientSize = new System.Drawing.Size(669, 631);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.InfoText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Investigation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Investigation";
            this.Load += new System.EventHandler(this.Investigation_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdInv)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdtype)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox5;
        internal System.Windows.Forms.DataGridView grdInv;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button cmddelete;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button cmdsave;
        private System.Windows.Forms.Button cmdexit;
        private System.Windows.Forms.TextBox txtinv;
        private System.Windows.Forms.Button cmdcancel;
        private System.Windows.Forms.GroupBox groupBox2;
        internal System.Windows.Forms.DataGridView grdtype;
        private System.Windows.Forms.TextBox txtSearchtype;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button cmddeltype;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button CmdSavetype;
        private System.Windows.Forms.TextBox txtInvType;
        private System.Windows.Forms.Button cmdcanceltype;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtinvvalue;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;

    }
}