namespace Progeny
{
    partial class frmhostorycodes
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
            this.cmdexit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.listhistorycode = new System.Windows.Forms.ListBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // cmdexit
            // 
            this.cmdexit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdexit.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdexit.Location = new System.Drawing.Point(70, 253);
            this.cmdexit.Name = "cmdexit";
            this.cmdexit.Size = new System.Drawing.Size(82, 27);
            this.cmdexit.TabIndex = 6;
            this.cmdexit.Text = "E&xit";
            this.cmdexit.UseVisualStyleBackColor = true;
            this.cmdexit.Click += new System.EventHandler(this.cmdexit_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.listhistorycode);
            this.panel1.Controls.Add(this.cmdexit);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(223, 303);
            this.panel1.TabIndex = 7;
            // 
            // listhistorycode
            // 
            this.listhistorycode.FormattingEnabled = true;
            this.listhistorycode.ItemHeight = 19;
            this.listhistorycode.Items.AddRange(new object[] {
            "Pre Natal History",
            "Past History",
            "Family History",
            "Genetic History",
            "Dentistry"});
            this.listhistorycode.Location = new System.Drawing.Point(3, 6);
            this.listhistorycode.Name = "listhistorycode";
            this.listhistorycode.Size = new System.Drawing.Size(211, 232);
            this.listhistorycode.TabIndex = 7;
            this.listhistorycode.Click += new System.EventHandler(this.listhistorycode_Click);
            // 
            // frmhostorycodes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(246, 336);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmhostorycodes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmhostorycodes";
            this.Load += new System.EventHandler(this.frmhostorycodes_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cmdexit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox listhistorycode;
    }
}