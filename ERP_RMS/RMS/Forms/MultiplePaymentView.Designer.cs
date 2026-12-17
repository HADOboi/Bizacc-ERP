
namespace RMS.Forms
{
    partial class MultiplePaymentView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MultiplePaymentView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlMain = new RMS.Controls.SkyPanel();
            this.dgDetail = new System.Windows.Forms.DataGridView();
            this.flowModes = new atACCFramework.UserControls.atFlowLayoutPanel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblChange = new atACCFramework.UserControls.atNumericLabel();
            this.label5 = new System.Windows.Forms.Label();
            this.lblBalance = new atACCFramework.UserControls.atNumericLabel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblPaid = new atACCFramework.UserControls.atNumericLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblBillAmount = new atACCFramework.UserControls.atNumericLabel();
            this.label4 = new System.Windows.Forms.Label();
            this.pnlCaption = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCashPay = new RMS.Controls.atPOSButton();
            this.btnCardPay = new RMS.Controls.atPOSButton();
            this.btnEWalletPay = new RMS.Controls.atPOSButton();
            this.btnOnlineBankingPay = new RMS.Controls.atPOSButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.bindPayments = new System.Windows.Forms.BindingSource(this.components);
            this.col_Mode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_InstrumentNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CardType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Remove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetail)).BeginInit();
            this.flowModes.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlCaption.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bindPayments)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMain.Controls.Add(this.dgDetail);
            this.pnlMain.Controls.Add(this.flowModes);
            this.pnlMain.Controls.Add(this.pnlHeader);
            this.pnlMain.Controls.Add(this.pnlCaption);
            this.pnlMain.Controls.Add(this.pnlFooter);
            this.pnlMain.Name = "pnlMain";
            // 
            // dgDetail
            // 
            resources.ApplyResources(this.dgDetail, "dgDetail");
            this.dgDetail.AllowUserToAddRows = false;
            this.dgDetail.AllowUserToDeleteRows = false;
            this.dgDetail.AllowUserToResizeRows = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.LightSkyBlue;
            this.dgDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgDetail.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Mode,
            this.col_InstrumentNo,
            this.col_CardType,
            this.colAmount,
            this.col_Remove});
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgDetail.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgDetail.EnableHeadersVisualStyles = false;
            this.dgDetail.Name = "dgDetail";
            this.dgDetail.RowHeadersVisible = false;
            this.dgDetail.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.dgDetail.RowTemplate.Height = 35;
            this.dgDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetail_CellContentClick);
            // 
            // flowModes
            // 
            resources.ApplyResources(this.flowModes, "flowModes");
            this.flowModes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.flowModes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowModes.Controls.Add(this.btnCashPay);
            this.flowModes.Controls.Add(this.btnCardPay);
            this.flowModes.Controls.Add(this.btnEWalletPay);
            this.flowModes.Controls.Add(this.btnOnlineBankingPay);
            this.flowModes.Name = "flowModes";
            // 
            // pnlHeader
            // 
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHeader.Controls.Add(this.lblChange);
            this.pnlHeader.Controls.Add(this.label5);
            this.pnlHeader.Controls.Add(this.lblBalance);
            this.pnlHeader.Controls.Add(this.label2);
            this.pnlHeader.Controls.Add(this.lblPaid);
            this.pnlHeader.Controls.Add(this.label1);
            this.pnlHeader.Controls.Add(this.lblBillAmount);
            this.pnlHeader.Controls.Add(this.label4);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // lblChange
            // 
            resources.ApplyResources(this.lblChange, "lblChange");
            this.lblChange.BackColor = System.Drawing.Color.White;
            this.lblChange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblChange.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblChange.Format = "N2";
            this.lblChange.Name = "lblChange";
            this.lblChange.RequiredField = false;
            this.lblChange.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Name = "label5";
            // 
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.lblBalance.BackColor = System.Drawing.Color.White;
            this.lblBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalance.ForeColor = System.Drawing.Color.Crimson;
            this.lblBalance.Format = "N2";
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            this.lblBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Name = "label2";
            // 
            // lblPaid
            // 
            resources.ApplyResources(this.lblPaid, "lblPaid");
            this.lblPaid.BackColor = System.Drawing.Color.White;
            this.lblPaid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPaid.ForeColor = System.Drawing.SystemColors.Highlight;
            this.lblPaid.Format = "N2";
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.RequiredField = false;
            this.lblPaid.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Name = "label1";
            // 
            // lblBillAmount
            // 
            resources.ApplyResources(this.lblBillAmount, "lblBillAmount");
            this.lblBillAmount.BackColor = System.Drawing.Color.White;
            this.lblBillAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBillAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lblBillAmount.Format = "N2";
            this.lblBillAmount.Name = "lblBillAmount";
            this.lblBillAmount.RequiredField = false;
            this.lblBillAmount.Value = new decimal(new int[] {
            0,
            0,
            0,
            131072});
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Name = "label4";
            // 
            // pnlCaption
            // 
            resources.ApplyResources(this.pnlCaption, "pnlCaption");
            this.pnlCaption.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.pnlCaption.Controls.Add(this.label3);
            this.pnlCaption.Name = "pnlCaption";
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Name = "label3";
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(254)))), ((int)(((byte)(254)))));
            this.pnlFooter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.DarkGray;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCashPay
            // 
            resources.ApplyResources(this.btnCashPay, "btnCashPay");
            this.btnCashPay.BackColor = System.Drawing.Color.DimGray;
            this.btnCashPay.FlatAppearance.BorderSize = 0;
            this.btnCashPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCashPay.Name = "btnCashPay";
            this.btnCashPay.UseVisualStyleBackColor = false;
            this.btnCashPay.Click += new System.EventHandler(this.btnCashPay_Click);
            // 
            // btnCardPay
            // 
            resources.ApplyResources(this.btnCardPay, "btnCardPay");
            this.btnCardPay.BackColor = System.Drawing.Color.DimGray;
            this.btnCardPay.FlatAppearance.BorderSize = 0;
            this.btnCardPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnCardPay.Name = "btnCardPay";
            this.btnCardPay.UseVisualStyleBackColor = false;
            this.btnCardPay.Click += new System.EventHandler(this.btnCardPay_Click);
            // 
            // btnEWalletPay
            // 
            resources.ApplyResources(this.btnEWalletPay, "btnEWalletPay");
            this.btnEWalletPay.BackColor = System.Drawing.Color.DimGray;
            this.btnEWalletPay.FlatAppearance.BorderSize = 0;
            this.btnEWalletPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnEWalletPay.Name = "btnEWalletPay";
            this.btnEWalletPay.UseVisualStyleBackColor = false;
            this.btnEWalletPay.Click += new System.EventHandler(this.btnEWalletPay_Click);
            // 
            // btnOnlineBankingPay
            // 
            resources.ApplyResources(this.btnOnlineBankingPay, "btnOnlineBankingPay");
            this.btnOnlineBankingPay.BackColor = System.Drawing.Color.DimGray;
            this.btnOnlineBankingPay.FlatAppearance.BorderSize = 0;
            this.btnOnlineBankingPay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnOnlineBankingPay.Name = "btnOnlineBankingPay";
            this.btnOnlineBankingPay.UseVisualStyleBackColor = false;
            this.btnOnlineBankingPay.Click += new System.EventHandler(this.btnOnlineBankingPay_Click);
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
            // col_Mode
            // 
            this.col_Mode.DataPropertyName = "Mode";
            this.col_Mode.FillWeight = 112.3096F;
            resources.ApplyResources(this.col_Mode, "col_Mode");
            this.col_Mode.Name = "col_Mode";
            this.col_Mode.ReadOnly = true;
            // 
            // col_InstrumentNo
            // 
            this.col_InstrumentNo.DataPropertyName = "InstrumentNo";
            this.col_InstrumentNo.FillWeight = 112.3096F;
            resources.ApplyResources(this.col_InstrumentNo, "col_InstrumentNo");
            this.col_InstrumentNo.Name = "col_InstrumentNo";
            this.col_InstrumentNo.ReadOnly = true;
            // 
            // col_CardType
            // 
            this.col_CardType.DataPropertyName = "CardType";
            this.col_CardType.FillWeight = 112.3096F;
            resources.ApplyResources(this.col_CardType, "col_CardType");
            this.col_CardType.Name = "col_CardType";
            this.col_CardType.ReadOnly = true;
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Payment";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle8;
            this.colAmount.FillWeight = 112.3096F;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // col_Remove
            // 
            this.col_Remove.DataPropertyName = "DeleteSign";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.col_Remove.DefaultCellStyle = dataGridViewCellStyle9;
            this.col_Remove.FillWeight = 50.76142F;
            this.col_Remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Remove, "col_Remove");
            this.col_Remove.Name = "col_Remove";
            // 
            // MultiplePaymentView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MultiplePaymentView";
            this.pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetail)).EndInit();
            this.flowModes.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCaption.ResumeLayout(false);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.bindPayments)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.SkyPanel pnlMain;
        private System.Windows.Forms.DataGridView dgDetail;
        private atACCFramework.UserControls.atFlowLayoutPanel flowModes;
        private System.Windows.Forms.Panel pnlHeader;
        private atACCFramework.UserControls.atNumericLabel lblChange;
        private System.Windows.Forms.Label label5;
        private atACCFramework.UserControls.atNumericLabel lblBalance;
        private System.Windows.Forms.Label label2;
        private atACCFramework.UserControls.atNumericLabel lblPaid;
        private System.Windows.Forms.Label label1;
        private atACCFramework.UserControls.atNumericLabel lblBillAmount;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnlCaption;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private Controls.atPOSButton btnCashPay;
        private Controls.atPOSButton btnCardPay;
        private Controls.atPOSButton btnEWalletPay;
        private Controls.atPOSButton btnOnlineBankingPay;
        private System.Windows.Forms.BindingSource bindPayments;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Mode;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_InstrumentNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CardType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.DataGridViewButtonColumn col_Remove;
    }
}