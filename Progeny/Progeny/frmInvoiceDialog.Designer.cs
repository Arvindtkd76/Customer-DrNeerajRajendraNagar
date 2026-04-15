namespace Progeny
{
    partial class frmInvoiceDialog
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmdexit = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.grdInvoice = new System.Windows.Forms.DataGridView();
            this.cmbINVSec = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdInvoice)).BeginInit();
            this.SuspendLayout();
            // 
            // cmdexit
            // 
            this.cmdexit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdexit.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdexit.Location = new System.Drawing.Point(107, 278);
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
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.grdInvoice);
            this.panel1.Controls.Add(this.cmbINVSec);
            this.panel1.Controls.Add(this.cmdexit);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(292, 312);
            this.panel1.TabIndex = 7;
            // 
            // grdInvoice
            // 
            this.grdInvoice.AllowUserToAddRows = false;
            this.grdInvoice.BackgroundColor = System.Drawing.Color.LightBlue;
            this.grdInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdInvoice.Location = new System.Drawing.Point(4, 3);
            this.grdInvoice.Name = "grdInvoice";
            this.grdInvoice.RowHeadersVisible = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.LightSalmon;
            this.grdInvoice.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.grdInvoice.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdInvoice.Size = new System.Drawing.Size(282, 238);
            this.grdInvoice.TabIndex = 27;
            this.grdInvoice.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdInvoice_CellDoubleClick);
            // 
            // cmbINVSec
            // 
            this.cmbINVSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbINVSec.Font = new System.Drawing.Font("Calibri", 12F);
            this.cmbINVSec.FormattingEnabled = true;
            this.cmbINVSec.Items.AddRange(new object[] {
            "SSAPD/2024-25"});
            this.cmbINVSec.Location = new System.Drawing.Point(120, 247);
            this.cmbINVSec.Name = "cmbINVSec";
            this.cmbINVSec.Size = new System.Drawing.Size(142, 27);
            this.cmbINVSec.TabIndex = 40;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 250);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(116, 21);
            this.label5.TabIndex = 41;
            this.label5.Text = "UHID Secsion :-";
            // 
            // frmInvoiceDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(316, 336);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmInvoiceDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmInvoiceDialog_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdInvoice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button cmdexit;
        private System.Windows.Forms.Panel panel1;
        internal System.Windows.Forms.DataGridView grdInvoice;
        private System.Windows.Forms.ComboBox cmbINVSec;
        private System.Windows.Forms.Label label5;
    }
}