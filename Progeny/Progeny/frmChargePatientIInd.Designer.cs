namespace Progeny
{
    partial class frmChargePatientIInd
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
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.txtPaidamount = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtTotalamount = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDiscount = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTotalcharge = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtVcc = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtOutstanding = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtOther = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCons = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CmdSave = new System.Windows.Forms.Button();
            this.cmdclose = new System.Windows.Forms.Button();
            this.txtSur = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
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
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(444, 423);
            this.panel1.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.checkBox1);
            this.groupBox1.Controls.Add(this.txtPaidamount);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtTotalamount);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.txtDiscount);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtTotalcharge);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtVcc);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtOutstanding);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtOther);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtCons);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.CmdSave);
            this.groupBox1.Controls.Add(this.cmdclose);
            this.groupBox1.Controls.Add(this.txtSur);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(434, 402);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox1.Location = new System.Drawing.Point(327, 48);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(95, 22);
            this.checkBox1.TabIndex = 27;
            this.checkBox1.Text = "Emergency";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // txtPaidamount
            // 
            this.txtPaidamount.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaidamount.Location = new System.Drawing.Point(142, 307);
            this.txtPaidamount.Name = "txtPaidamount";
            this.txtPaidamount.Size = new System.Drawing.Size(178, 28);
            this.txtPaidamount.TabIndex = 8;
            this.txtPaidamount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPaidamount_KeyDown);
            this.txtPaidamount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPaidamount_KeyPress);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(32, 310);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(101, 21);
            this.label9.TabIndex = 26;
            this.label9.Text = "Paid Amount";
            // 
            // txtTotalamount
            // 
            this.txtTotalamount.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalamount.Location = new System.Drawing.Point(142, 270);
            this.txtTotalamount.Name = "txtTotalamount";
            this.txtTotalamount.Size = new System.Drawing.Size(178, 28);
            this.txtTotalamount.TabIndex = 7;
            this.txtTotalamount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTotalamount_KeyDown);
            this.txtTotalamount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTotalamount_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(27, 273);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(106, 21);
            this.label8.TabIndex = 24;
            this.label8.Text = "Total Amount";
            // 
            // txtDiscount
            // 
            this.txtDiscount.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDiscount.Location = new System.Drawing.Point(141, 233);
            this.txtDiscount.Name = "txtDiscount";
            this.txtDiscount.Size = new System.Drawing.Size(178, 28);
            this.txtDiscount.TabIndex = 6;
            this.txtDiscount.TextChanged += new System.EventHandler(this.txtDiscount_TextChanged);
            this.txtDiscount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDiscount_KeyDown);
            this.txtDiscount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDiscount_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(62, 236);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 21);
            this.label7.TabIndex = 22;
            this.label7.Text = "Discount";
            // 
            // txtTotalcharge
            // 
            this.txtTotalcharge.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotalcharge.Location = new System.Drawing.Point(142, 195);
            this.txtTotalcharge.Name = "txtTotalcharge";
            this.txtTotalcharge.Size = new System.Drawing.Size(178, 28);
            this.txtTotalcharge.TabIndex = 5;
            this.txtTotalcharge.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTotalcharge_KeyDown);
            this.txtTotalcharge.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTotalcharge_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(36, 198);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 21);
            this.label4.TabIndex = 20;
            this.label4.Text = "Total Charge";
            // 
            // txtVcc
            // 
            this.txtVcc.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVcc.Location = new System.Drawing.Point(140, 9);
            this.txtVcc.Name = "txtVcc";
            this.txtVcc.Size = new System.Drawing.Size(179, 28);
            this.txtVcc.TabIndex = 0;
            this.txtVcc.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVcc_KeyDown);
            this.txtVcc.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtVcc_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(14, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 21);
            this.label3.TabIndex = 17;
            this.label3.Text = "Vaccination Rs. ";
            // 
            // txtOutstanding
            // 
            this.txtOutstanding.BackColor = System.Drawing.Color.White;
            this.txtOutstanding.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOutstanding.Location = new System.Drawing.Point(141, 156);
            this.txtOutstanding.Name = "txtOutstanding";
            this.txtOutstanding.ReadOnly = true;
            this.txtOutstanding.Size = new System.Drawing.Size(178, 28);
            this.txtOutstanding.TabIndex = 4;
            this.txtOutstanding.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtOutstanding_KeyDown);
            this.txtOutstanding.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOutstanding_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(37, 159);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 21);
            this.label6.TabIndex = 16;
            this.label6.Text = "Outstanding";
            // 
            // txtOther
            // 
            this.txtOther.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOther.Location = new System.Drawing.Point(142, 117);
            this.txtOther.Name = "txtOther";
            this.txtOther.Size = new System.Drawing.Size(178, 28);
            this.txtOther.TabIndex = 3;
            this.txtOther.TextChanged += new System.EventHandler(this.txtOther_TextChanged);
            this.txtOther.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtOther_KeyDown);
            this.txtOther.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtOther_KeyPress);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(76, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(57, 21);
            this.label5.TabIndex = 14;
            this.label5.Text = "Others";
            // 
            // txtCons
            // 
            this.txtCons.BackColor = System.Drawing.Color.White;
            this.txtCons.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCons.Location = new System.Drawing.Point(141, 44);
            this.txtCons.Name = "txtCons";
            this.txtCons.ReadOnly = true;
            this.txtCons.Size = new System.Drawing.Size(179, 28);
            this.txtCons.TabIndex = 1;
            this.txtCons.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCons_KeyDown);
            this.txtCons.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCons_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 21);
            this.label2.TabIndex = 7;
            this.label2.Text = "Consultation Rs.\r\n";
            // 
            // CmdSave
            // 
            this.CmdSave.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdSave.Location = new System.Drawing.Point(146, 358);
            this.CmdSave.Name = "CmdSave";
            this.CmdSave.Size = new System.Drawing.Size(70, 28);
            this.CmdSave.TabIndex = 9;
            this.CmdSave.Text = "&Save";
            this.CmdSave.UseVisualStyleBackColor = true;
            this.CmdSave.Click += new System.EventHandler(this.CmdSave_Click);
            // 
            // cmdclose
            // 
            this.cmdclose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdclose.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdclose.Location = new System.Drawing.Point(248, 358);
            this.cmdclose.Name = "cmdclose";
            this.cmdclose.Size = new System.Drawing.Size(70, 28);
            this.cmdclose.TabIndex = 10;
            this.cmdclose.Text = "E&xit";
            this.cmdclose.UseVisualStyleBackColor = true;
            this.cmdclose.Click += new System.EventHandler(this.cmdclose_Click);
            // 
            // txtSur
            // 
            this.txtSur.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSur.Location = new System.Drawing.Point(141, 80);
            this.txtSur.Name = "txtSur";
            this.txtSur.Size = new System.Drawing.Size(177, 28);
            this.txtSur.TabIndex = 2;
            this.txtSur.TextChanged += new System.EventHandler(this.txtSur_TextChanged);
            this.txtSur.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSur_KeyDown);
            this.txtSur.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSur_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(46, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 21);
            this.label1.TabIndex = 3;
            this.label1.Text = "Surgery Rs.";
            // 
            // frmChargePatientIInd
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(468, 454);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmChargePatientIInd";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmChargePatient";
            this.Load += new System.EventHandler(this.frmChargePatientIInd_Load);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSur;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtOutstanding;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtOther;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCons;
        private System.Windows.Forms.TextBox txtVcc;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button CmdSave;
        private System.Windows.Forms.Button cmdclose;
        private System.Windows.Forms.TextBox txtDiscount;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTotalcharge;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox txtPaidamount;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtTotalamount;
        private System.Windows.Forms.Label label8;
    }
}