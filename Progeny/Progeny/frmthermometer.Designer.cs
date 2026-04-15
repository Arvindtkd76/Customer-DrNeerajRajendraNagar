namespace Progeny
{
    partial class frmthermometer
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
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.txtnumf = new System.Windows.Forms.NumericUpDown();
            this.txtnumc = new System.Windows.Forms.NumericUpDown();
            this.cmdclose = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtnumf)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtnumc)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.cmdclose);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.textBox2);
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Controls.Add(this.txtnumf);
            this.panel1.Controls.Add(this.txtnumc);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(445, 323);
            this.panel1.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(199, 22);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(44, 248);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox2.Location = new System.Drawing.Point(249, 267);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 26);
            this.textBox2.TabIndex = 3;
            this.textBox2.Text = "89.8";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(93, 267);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 26);
            this.textBox1.TabIndex = 2;
            this.textBox1.Text = "37.1";
            // 
            // txtnumf
            // 
            this.txtnumf.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnumf.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.txtnumf.Location = new System.Drawing.Point(356, 266);
            this.txtnumf.Maximum = new decimal(new int[] {
            1102,
            0,
            0,
            65536});
            this.txtnumf.Minimum = new decimal(new int[] {
            898,
            0,
            0,
            65536});
            this.txtnumf.Name = "txtnumf";
            this.txtnumf.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtnumf.Size = new System.Drawing.Size(82, 26);
            this.txtnumf.TabIndex = 1;
            this.txtnumf.Value = new decimal(new int[] {
            898,
            0,
            0,
            65536});
            this.txtnumf.ValueChanged += new System.EventHandler(this.txtnumf_ValueChanged);
            // 
            // txtnumc
            // 
            this.txtnumc.DecimalPlaces = 1;
            this.txtnumc.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnumc.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.txtnumc.Location = new System.Drawing.Point(24, 266);
            this.txtnumc.Maximum = new decimal(new int[] {
            434,
            0,
            0,
            65536});
            this.txtnumc.Minimum = new decimal(new int[] {
            321,
            0,
            0,
            65536});
            this.txtnumc.Name = "txtnumc";
            this.txtnumc.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtnumc.Size = new System.Drawing.Size(63, 26);
            this.txtnumc.TabIndex = 0;
            this.txtnumc.Value = new decimal(new int[] {
            37,
            0,
            0,
            0});
            this.txtnumc.ValueChanged += new System.EventHandler(this.txtnumc_ValueChanged);
            // 
            // cmdclose
            // 
            this.cmdclose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdclose.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdclose.Location = new System.Drawing.Point(55, 132);
            this.cmdclose.Name = "cmdclose";
            this.cmdclose.Size = new System.Drawing.Size(62, 23);
            this.cmdclose.TabIndex = 5;
            this.cmdclose.Text = "E&xit";
            this.cmdclose.UseVisualStyleBackColor = true;
            this.cmdclose.Click += new System.EventHandler(this.cmdclose_Click);
            // 
            // frmthermometer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(469, 347);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.InfoText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmthermometer";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmthermometer";
            this.Load += new System.EventHandler(this.frmthermometer_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtnumf)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtnumc)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.NumericUpDown txtnumf;
        private System.Windows.Forms.NumericUpDown txtnumc;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button cmdclose;
    }
}