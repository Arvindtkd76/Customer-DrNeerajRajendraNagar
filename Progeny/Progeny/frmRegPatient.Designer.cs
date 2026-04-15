namespace Progeny
{
    partial class frmRegPatient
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbINVSec = new System.Windows.Forms.ComboBox();
            this.cmdReprint = new System.Windows.Forms.Button();
            this.cmdClear = new System.Windows.Forms.Button();
            this.cmdEdit = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.cmbPaymentMode = new System.Windows.Forms.ComboBox();
            this.txtPaid = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtInvoiceNo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtNoOfDays = new System.Windows.Forms.TextBox();
            this.cmbPanchkarma = new System.Windows.Forms.ComboBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.txtRatePerDay = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.CMDAddInGrid = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CmdSave = new System.Windows.Forms.Button();
            this.cmdclose = new System.Windows.Forms.Button();
            this.grdPanchkarmaDetail = new System.Windows.Forms.DataGridView();
            this.SNO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TherapyID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmdshowDet = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cmdAddnewPatient = new System.Windows.Forms.Button();
            this.lstpatient = new System.Windows.Forms.ListBox();
            this.txtsearch = new System.Windows.Forms.TextBox();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPanchkarmaDetail)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Beige;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.txtTotal);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cmbINVSec);
            this.panel1.Controls.Add(this.cmdReprint);
            this.panel1.Controls.Add(this.cmdClear);
            this.panel1.Controls.Add(this.cmdEdit);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.cmbPaymentMode);
            this.panel1.Controls.Add(this.txtPaid);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtInvoiceNo);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.CmdSave);
            this.panel1.Controls.Add(this.cmdclose);
            this.panel1.Controls.Add(this.grdPanchkarmaDetail);
            this.panel1.Controls.Add(this.cmdshowDet);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.ForeColor = System.Drawing.SystemColors.InfoText;
            this.panel1.Location = new System.Drawing.Point(19, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(885, 557);
            this.panel1.TabIndex = 3;
            // 
            // cmbINVSec
            // 
            this.cmbINVSec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbINVSec.Font = new System.Drawing.Font("Calibri", 12F);
            this.cmbINVSec.FormattingEnabled = true;
            this.cmbINVSec.Items.AddRange(new object[] {
            "SSAPD/2024-25"});
            this.cmbINVSec.Location = new System.Drawing.Point(248, 10);
            this.cmbINVSec.Name = "cmbINVSec";
            this.cmbINVSec.Size = new System.Drawing.Size(142, 27);
            this.cmbINVSec.TabIndex = 39;
            // 
            // cmdReprint
            // 
            this.cmdReprint.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdReprint.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdReprint.Location = new System.Drawing.Point(204, 521);
            this.cmdReprint.Name = "cmdReprint";
            this.cmdReprint.Size = new System.Drawing.Size(124, 29);
            this.cmdReprint.TabIndex = 38;
            this.cmdReprint.Text = "Print Invoice";
            this.cmdReprint.UseVisualStyleBackColor = true;
            this.cmdReprint.Click += new System.EventHandler(this.cmdReprint_Click);
            // 
            // cmdClear
            // 
            this.cmdClear.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdClear.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdClear.Location = new System.Drawing.Point(486, 521);
            this.cmdClear.Name = "cmdClear";
            this.cmdClear.Size = new System.Drawing.Size(124, 29);
            this.cmdClear.TabIndex = 37;
            this.cmdClear.Text = "Clear";
            this.cmdClear.UseVisualStyleBackColor = true;
            this.cmdClear.Click += new System.EventHandler(this.cmdClear_Click);
            // 
            // cmdEdit
            // 
            this.cmdEdit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdEdit.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdEdit.Location = new System.Drawing.Point(343, 521);
            this.cmdEdit.Name = "cmdEdit";
            this.cmdEdit.Size = new System.Drawing.Size(124, 29);
            this.cmdEdit.TabIndex = 36;
            this.cmdEdit.Text = "Edit";
            this.cmdEdit.UseVisualStyleBackColor = true;
            this.cmdEdit.Click += new System.EventHandler(this.cmdEdit_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(510, 483);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 21);
            this.label7.TabIndex = 35;
            this.label7.Text = "Payment Mode :-";
            // 
            // cmbPaymentMode
            // 
            this.cmbPaymentMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMode.DropDownWidth = 150;
            this.cmbPaymentMode.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPaymentMode.FormattingEnabled = true;
            this.cmbPaymentMode.Items.AddRange(new object[] {
            "CASH",
            "CARD",
            "UPI"});
            this.cmbPaymentMode.Location = new System.Drawing.Point(646, 481);
            this.cmbPaymentMode.Name = "cmbPaymentMode";
            this.cmbPaymentMode.Size = new System.Drawing.Size(223, 27);
            this.cmbPaymentMode.TabIndex = 34;
            // 
            // txtPaid
            // 
            this.txtPaid.BackColor = System.Drawing.SystemColors.Window;
            this.txtPaid.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPaid.Location = new System.Drawing.Point(645, 448);
            this.txtPaid.MaxLength = 30;
            this.txtPaid.Name = "txtPaid";
            this.txtPaid.Size = new System.Drawing.Size(224, 27);
            this.txtPaid.TabIndex = 33;
            this.txtPaid.TabStop = false;
            this.txtPaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(524, 450);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 21);
            this.label6.TabIndex = 32;
            this.label6.Text = "Paid Amount :-";
            // 
            // txtInvoiceNo
            // 
            this.txtInvoiceNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtInvoiceNo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtInvoiceNo.Location = new System.Drawing.Point(396, 10);
            this.txtInvoiceNo.MaxLength = 30;
            this.txtInvoiceNo.Name = "txtInvoiceNo";
            this.txtInvoiceNo.ReadOnly = true;
            this.txtInvoiceNo.Size = new System.Drawing.Size(71, 27);
            this.txtInvoiceNo.TabIndex = 31;
            this.txtInvoiceNo.TabStop = false;
            this.txtInvoiceNo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(156, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(97, 21);
            this.label5.TabIndex = 30;
            this.label5.Text = "Invoice No :-";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.txtNoOfDays);
            this.panel2.Controls.Add(this.cmbPanchkarma);
            this.panel2.Controls.Add(this.dtpDate);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txtRatePerDay);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.CMDAddInGrid);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(473, 12);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(410, 196);
            this.panel2.TabIndex = 0;
            // 
            // txtNoOfDays
            // 
            this.txtNoOfDays.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfDays.Location = new System.Drawing.Point(172, 83);
            this.txtNoOfDays.MaxLength = 30;
            this.txtNoOfDays.Name = "txtNoOfDays";
            this.txtNoOfDays.Size = new System.Drawing.Size(224, 27);
            this.txtNoOfDays.TabIndex = 18;
            this.txtNoOfDays.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNoOfDays.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNoOfDays_KeyPress);
            // 
            // cmbPanchkarma
            // 
            this.cmbPanchkarma.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbPanchkarma.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbPanchkarma.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPanchkarma.FormattingEnabled = true;
            this.cmbPanchkarma.Location = new System.Drawing.Point(171, 9);
            this.cmbPanchkarma.Name = "cmbPanchkarma";
            this.cmbPanchkarma.Size = new System.Drawing.Size(225, 29);
            this.cmbPanchkarma.TabIndex = 17;
            this.cmbPanchkarma.SelectionChangeCommitted += new System.EventHandler(this.cmbPanchkarma_SelectionChangeCommitted);
            this.cmbPanchkarma.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbPanchkarma_KeyDown);
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(172, 119);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(224, 27);
            this.dtpDate.TabIndex = 28;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(5, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(166, 21);
            this.label2.TabIndex = 18;
            this.label2.Text = "Panchkarma Therapy:-";
            // 
            // txtRatePerDay
            // 
            this.txtRatePerDay.BackColor = System.Drawing.SystemColors.Window;
            this.txtRatePerDay.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRatePerDay.Location = new System.Drawing.Point(172, 47);
            this.txtRatePerDay.MaxLength = 30;
            this.txtRatePerDay.Name = "txtRatePerDay";
            this.txtRatePerDay.ReadOnly = true;
            this.txtRatePerDay.Size = new System.Drawing.Size(224, 27);
            this.txtRatePerDay.TabIndex = 25;
            this.txtRatePerDay.TabStop = false;
            this.txtRatePerDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtRatePerDay.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRatePerDay_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(55, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 21);
            this.label1.TabIndex = 20;
            this.label1.Text = "Rate(Per/Day):-";
            // 
            // CMDAddInGrid
            // 
            this.CMDAddInGrid.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CMDAddInGrid.Location = new System.Drawing.Point(172, 150);
            this.CMDAddInGrid.Name = "CMDAddInGrid";
            this.CMDAddInGrid.Size = new System.Drawing.Size(224, 38);
            this.CMDAddInGrid.TabIndex = 19;
            this.CMDAddInGrid.Text = "Add In Grid";
            this.CMDAddInGrid.UseVisualStyleBackColor = true;
            this.CMDAddInGrid.Click += new System.EventHandler(this.CMDAddInGrid_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(77, 85);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 21);
            this.label3.TabIndex = 22;
            this.label3.Text = "No of Days:-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(115, 121);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 21);
            this.label4.TabIndex = 24;
            this.label4.Text = "Date:-";
            // 
            // CmdSave
            // 
            this.CmdSave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CmdSave.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmdSave.Location = new System.Drawing.Point(757, 521);
            this.CmdSave.Name = "CmdSave";
            this.CmdSave.Size = new System.Drawing.Size(124, 29);
            this.CmdSave.TabIndex = 29;
            this.CmdSave.Text = "Save";
            this.CmdSave.UseVisualStyleBackColor = true;
            this.CmdSave.Click += new System.EventHandler(this.CmdSave_Click);
            // 
            // cmdclose
            // 
            this.cmdclose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdclose.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdclose.Location = new System.Drawing.Point(623, 521);
            this.cmdclose.Name = "cmdclose";
            this.cmdclose.Size = new System.Drawing.Size(124, 29);
            this.cmdclose.TabIndex = 27;
            this.cmdclose.Text = "E&xit";
            this.cmdclose.UseVisualStyleBackColor = true;
            this.cmdclose.Click += new System.EventHandler(this.cmdclose_Click);
            // 
            // grdPanchkarmaDetail
            // 
            this.grdPanchkarmaDetail.AllowUserToAddRows = false;
            this.grdPanchkarmaDetail.BackgroundColor = System.Drawing.Color.LightBlue;
            this.grdPanchkarmaDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grdPanchkarmaDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SNO,
            this.TherapyID,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.grdPanchkarmaDetail.Location = new System.Drawing.Point(156, 214);
            this.grdPanchkarmaDetail.Name = "grdPanchkarmaDetail";
            this.grdPanchkarmaDetail.RowHeadersVisible = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Azure;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Navy;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.LightSalmon;
            this.grdPanchkarmaDetail.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.grdPanchkarmaDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grdPanchkarmaDetail.Size = new System.Drawing.Size(713, 195);
            this.grdPanchkarmaDetail.TabIndex = 26;
            this.grdPanchkarmaDetail.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.grdPanchkarmaDetail_CellValueChanged);
            this.grdPanchkarmaDetail.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.grdPanchkarmaDetail_EditingControlShowing);
            this.grdPanchkarmaDetail.KeyDown += new System.Windows.Forms.KeyEventHandler(this.grdPanchkarmaDetail_KeyDown);
            // 
            // SNO
            // 
            this.SNO.HeaderText = "S.L";
            this.SNO.Name = "SNO";
            this.SNO.ReadOnly = true;
            // 
            // TherapyID
            // 
            this.TherapyID.HeaderText = "Theraapy ID";
            this.TherapyID.Name = "TherapyID";
            this.TherapyID.Visible = false;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Therapy Name";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 250;
            // 
            // Column3
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle1;
            this.Column3.HeaderText = "Rate";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            // 
            // Column4
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Column4.DefaultCellStyle = dataGridViewCellStyle2;
            this.Column4.HeaderText = "Days";
            this.Column4.Name = "Column4";
            this.Column4.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Column5
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.Column5.DefaultCellStyle = dataGridViewCellStyle3;
            this.Column5.HeaderText = "Amount";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 150;
            // 
            // cmdshowDet
            // 
            this.cmdshowDet.BackColor = System.Drawing.Color.LemonChiffon;
            this.cmdshowDet.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdshowDet.Location = new System.Drawing.Point(156, 39);
            this.cmdshowDet.Name = "cmdshowDet";
            this.cmdshowDet.Size = new System.Drawing.Size(311, 169);
            this.cmdshowDet.TabIndex = 16;
            this.cmdshowDet.TextAlign = System.Drawing.ContentAlignment.TopLeft;
            this.cmdshowDet.UseVisualStyleBackColor = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cmdAddnewPatient);
            this.groupBox1.Controls.Add(this.lstpatient);
            this.groupBox1.Controls.Add(this.txtsearch);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(147, 552);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            // 
            // cmdAddnewPatient
            // 
            this.cmdAddnewPatient.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cmdAddnewPatient.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdAddnewPatient.Location = new System.Drawing.Point(6, 44);
            this.cmdAddnewPatient.Name = "cmdAddnewPatient";
            this.cmdAddnewPatient.Size = new System.Drawing.Size(135, 29);
            this.cmdAddnewPatient.TabIndex = 39;
            this.cmdAddnewPatient.Text = "Add Patient";
            this.cmdAddnewPatient.UseVisualStyleBackColor = true;
            this.cmdAddnewPatient.Click += new System.EventHandler(this.cmdAddnewPatient_Click);
            // 
            // lstpatient
            // 
            this.lstpatient.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstpatient.FormattingEnabled = true;
            this.lstpatient.ItemHeight = 19;
            this.lstpatient.Location = new System.Drawing.Point(6, 76);
            this.lstpatient.Name = "lstpatient";
            this.lstpatient.Size = new System.Drawing.Size(136, 460);
            this.lstpatient.TabIndex = 1;
            this.lstpatient.Click += new System.EventHandler(this.lstpatient_Click);
            // 
            // txtsearch
            // 
            this.txtsearch.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearch.Location = new System.Drawing.Point(6, 11);
            this.txtsearch.MaxLength = 30;
            this.txtsearch.Name = "txtsearch";
            this.txtsearch.Size = new System.Drawing.Size(136, 27);
            this.txtsearch.TabIndex = 40;
            this.txtsearch.TextChanged += new System.EventHandler(this.txtsearch_TextChanged);
            // 
            // txtTotal
            // 
            this.txtTotal.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotal.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(645, 415);
            this.txtTotal.MaxLength = 30;
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.Size = new System.Drawing.Size(224, 27);
            this.txtTotal.TabIndex = 41;
            this.txtTotal.TabStop = false;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(524, 417);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(118, 21);
            this.label8.TabIndex = 40;
            this.label8.Text = "Total Amount :-";
            // 
            // frmRegPatient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.ClientSize = new System.Drawing.Size(916, 581);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.InfoText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmRegPatient";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "NinRegPatient";
            this.Load += new System.EventHandler(this.frmRegPatient_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grdPanchkarmaDetail)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtsearch;
        private System.Windows.Forms.ListBox lstpatient;
        private System.Windows.Forms.Button cmdshowDet;
        private System.Windows.Forms.ComboBox cmbPanchkarma;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRatePerDay;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNoOfDays;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button CMDAddInGrid;
        internal System.Windows.Forms.DataGridView grdPanchkarmaDetail;
        private System.Windows.Forms.Button cmdclose;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Button CmdSave;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtInvoiceNo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtPaid;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbPaymentMode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button cmdEdit;
        private System.Windows.Forms.Button cmdClear;
        private System.Windows.Forms.Button cmdReprint;
        private System.Windows.Forms.DataGridViewTextBoxColumn SNO;
        private System.Windows.Forms.DataGridViewTextBoxColumn TherapyID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.Button cmdAddnewPatient;
        private System.Windows.Forms.ComboBox cmbINVSec;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label label8;

    }
}