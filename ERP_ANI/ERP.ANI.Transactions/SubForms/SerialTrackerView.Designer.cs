namespace atACC.ANI.Transactions
{
    partial class SerialTrackerView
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SerialTrackerView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle40 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle41 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle52 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle42 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle43 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle44 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle45 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle46 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle47 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle48 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle49 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle50 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle51 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.txtserialNumber = new atACCFramework.UserControls.TextBoxExt();
            this.btnShow = new atACCFramework.UserControls.atButton();
            this.errPrvdr = new System.Windows.Forms.ErrorProvider(this.components);
            this.pcSearch = new System.Windows.Forms.PictureBox();
            this.coltransaction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBatch = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerialNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSerialNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colInOut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCommon = new atACCFramework.UserControls.atPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).BeginInit();
            this.pnlCommon.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            dataGridViewCellStyle40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle40.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle40;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            dataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle41.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle41.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle41.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle41.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle41.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle41.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle41;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coltransaction,
            this.colVoucherNo,
            this.colVoucherDate,
            this.colDepo,
            this.colProductCode,
            this.colProductName,
            this.colBatch,
            this.colSerialNo1,
            this.colSerialNo2,
            this.colInOut});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle52.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle52;
            this.dgDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgDetails_MouseDoubleClick);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnOK);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnOK
            // 
            resources.ApplyResources(this.btnOK, "btnOK");
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Name = "btnOK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // txtserialNumber
            // 
            this.txtserialNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtserialNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtserialNumber, "txtserialNumber");
            this.txtserialNumber.Format = null;
            this.txtserialNumber.isAllowNegative = false;
            this.txtserialNumber.isAllowSpecialChar = false;
            this.txtserialNumber.isNumbersOnly = false;
            this.txtserialNumber.isNumeric = false;
            this.txtserialNumber.isTouchable = false;
            this.txtserialNumber.Name = "txtserialNumber";
            this.txtserialNumber.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtserialNumber.Enter += new System.EventHandler(this.txtserialNumber_Enter);
            this.txtserialNumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtserialNumber_KeyDown);
            // 
            // btnShow
            // 
            this.btnShow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnShow.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.btnShow, "btnShow");
            this.btnShow.ForeColor = System.Drawing.Color.White;
            this.btnShow.Name = "btnShow";
            this.btnShow.UseVisualStyleBackColor = false;
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);
            // 
            // errPrvdr
            // 
            this.errPrvdr.ContainerControl = this;
            // 
            // pcSearch
            // 
            resources.ApplyResources(this.pcSearch, "pcSearch");
            this.pcSearch.Name = "pcSearch";
            this.pcSearch.TabStop = false;
            // 
            // coltransaction
            // 
            this.coltransaction.DataPropertyName = "Trans";
            dataGridViewCellStyle42.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.coltransaction.DefaultCellStyle = dataGridViewCellStyle42;
            this.coltransaction.FillWeight = 90.17091F;
            resources.ApplyResources(this.coltransaction, "coltransaction");
            this.coltransaction.Name = "coltransaction";
            this.coltransaction.ReadOnly = true;
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "VoucherNo";
            dataGridViewCellStyle43.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colVoucherNo.DefaultCellStyle = dataGridViewCellStyle43;
            this.colVoucherNo.FillWeight = 66.83148F;
            resources.ApplyResources(this.colVoucherNo, "colVoucherNo");
            this.colVoucherNo.Name = "colVoucherNo";
            this.colVoucherNo.ReadOnly = true;
            // 
            // colVoucherDate
            // 
            this.colVoucherDate.DataPropertyName = "VoucherDate";
            dataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle44.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle44.Format = "g";
            dataGridViewCellStyle44.NullValue = null;
            this.colVoucherDate.DefaultCellStyle = dataGridViewCellStyle44;
            this.colVoucherDate.FillWeight = 52.80426F;
            resources.ApplyResources(this.colVoucherDate, "colVoucherDate");
            this.colVoucherDate.Name = "colVoucherDate";
            this.colVoucherDate.ReadOnly = true;
            // 
            // colDepo
            // 
            this.colDepo.DataPropertyName = "Depo";
            dataGridViewCellStyle45.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colDepo.DefaultCellStyle = dataGridViewCellStyle45;
            this.colDepo.FillWeight = 52.80426F;
            resources.ApplyResources(this.colDepo, "colDepo");
            this.colDepo.Name = "colDepo";
            this.colDepo.ReadOnly = true;
            // 
            // colProductCode
            // 
            this.colProductCode.DataPropertyName = "ProductCode";
            dataGridViewCellStyle46.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colProductCode.DefaultCellStyle = dataGridViewCellStyle46;
            this.colProductCode.FillWeight = 159.8985F;
            resources.ApplyResources(this.colProductCode, "colProductCode");
            this.colProductCode.Name = "colProductCode";
            this.colProductCode.ReadOnly = true;
            // 
            // colProductName
            // 
            this.colProductName.DataPropertyName = "ProductName";
            dataGridViewCellStyle47.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colProductName.DefaultCellStyle = dataGridViewCellStyle47;
            this.colProductName.FillWeight = 237.2603F;
            resources.ApplyResources(this.colProductName, "colProductName");
            this.colProductName.Name = "colProductName";
            this.colProductName.ReadOnly = true;
            // 
            // colBatch
            // 
            this.colBatch.DataPropertyName = "Batch";
            dataGridViewCellStyle48.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colBatch.DefaultCellStyle = dataGridViewCellStyle48;
            this.colBatch.FillWeight = 52.80426F;
            resources.ApplyResources(this.colBatch, "colBatch");
            this.colBatch.Name = "colBatch";
            this.colBatch.ReadOnly = true;
            // 
            // colSerialNo1
            // 
            this.colSerialNo1.DataPropertyName = "SerialNo1";
            dataGridViewCellStyle49.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colSerialNo1.DefaultCellStyle = dataGridViewCellStyle49;
            this.colSerialNo1.FillWeight = 91.29373F;
            resources.ApplyResources(this.colSerialNo1, "colSerialNo1");
            this.colSerialNo1.Name = "colSerialNo1";
            this.colSerialNo1.ReadOnly = true;
            // 
            // colSerialNo2
            // 
            this.colSerialNo2.DataPropertyName = "SerialNo2";
            dataGridViewCellStyle50.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colSerialNo2.DefaultCellStyle = dataGridViewCellStyle50;
            this.colSerialNo2.FillWeight = 96.13241F;
            resources.ApplyResources(this.colSerialNo2, "colSerialNo2");
            this.colSerialNo2.Name = "colSerialNo2";
            this.colSerialNo2.ReadOnly = true;
            // 
            // colInOut
            // 
            this.colInOut.DataPropertyName = "inout";
            dataGridViewCellStyle51.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.colInOut.DefaultCellStyle = dataGridViewCellStyle51;
            resources.ApplyResources(this.colInOut, "colInOut");
            this.colInOut.Name = "colInOut";
            this.colInOut.ReadOnly = true;
            // 
            // pnlCommon
            // 
            this.pnlCommon.BackColor = System.Drawing.SystemColors.Window;
            this.pnlCommon.Controls.Add(this.dgDetails);
            resources.ApplyResources(this.pnlCommon, "pnlCommon");
            this.pnlCommon.Name = "pnlCommon";
            // 
            // SerialTrackerView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlCommon);
            this.Controls.Add(this.pcSearch);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.txtserialNumber);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.btnClose);
            this.Name = "SerialTrackerView";
            this.Load += new System.EventHandler(this.SerialTrackerView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errPrvdr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcSearch)).EndInit();
            this.pnlCommon.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.TextBoxExt txtserialNumber;
        private atACCFramework.UserControls.atButton btnShow;
        private System.Windows.Forms.ErrorProvider errPrvdr;
        private System.Windows.Forms.PictureBox pcSearch;
        private System.Windows.Forms.DataGridViewTextBoxColumn coltransaction;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDepo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBatch;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerialNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSerialNo2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInOut;
        private atACCFramework.UserControls.atPanel pnlCommon;
    }
}