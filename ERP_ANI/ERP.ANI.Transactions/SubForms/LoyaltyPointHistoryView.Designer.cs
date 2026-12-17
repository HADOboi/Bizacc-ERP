namespace atACC.ANI.Transactions
{
    partial class LoyaltyPointHistoryView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoyaltyPointHistoryView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.lblBalance = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.lblRedemption = new atACCFramework.UserControls.atNumericLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.lblTotPoints = new atACCFramework.UserControls.atNumericLabel();
            this.lblCurrencyCap = new atACCFramework.UserControls.atLabel();
            this.dgPoints = new atACCFramework.UserControls.atGridView();
            this.colVType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPreviousPoint = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCurrentPoint = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRedemption = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPointExpiryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Discount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.bindHistory = new System.Windows.Forms.BindingSource(this.components);
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPoints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Controls.Add(this.lblBalance);
            this.pnlFooter.Controls.Add(this.atLabel2);
            this.pnlFooter.Controls.Add(this.lblRedemption);
            this.pnlFooter.Controls.Add(this.atLabel1);
            this.pnlFooter.Controls.Add(this.lblTotPoints);
            this.pnlFooter.Controls.Add(this.lblCurrencyCap);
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
            // lblBalance
            // 
            resources.ApplyResources(this.lblBalance, "lblBalance");
            this.lblBalance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalance.ForeColor = System.Drawing.Color.Black;
            this.lblBalance.Format = "N2";
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.RequiredField = false;
            this.lblBalance.UseCompatibleTextRendering = true;
            this.lblBalance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // lblRedemption
            // 
            resources.ApplyResources(this.lblRedemption, "lblRedemption");
            this.lblRedemption.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRedemption.ForeColor = System.Drawing.Color.Black;
            this.lblRedemption.Format = "N2";
            this.lblRedemption.Name = "lblRedemption";
            this.lblRedemption.RequiredField = false;
            this.lblRedemption.UseCompatibleTextRendering = true;
            this.lblRedemption.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // lblTotPoints
            // 
            resources.ApplyResources(this.lblTotPoints, "lblTotPoints");
            this.lblTotPoints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotPoints.ForeColor = System.Drawing.Color.Black;
            this.lblTotPoints.Format = "N2";
            this.lblTotPoints.Name = "lblTotPoints";
            this.lblTotPoints.RequiredField = false;
            this.lblTotPoints.UseCompatibleTextRendering = true;
            this.lblTotPoints.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblCurrencyCap
            // 
            resources.ApplyResources(this.lblCurrencyCap, "lblCurrencyCap");
            this.lblCurrencyCap.Name = "lblCurrencyCap";
            this.lblCurrencyCap.RequiredField = false;
            // 
            // dgPoints
            // 
            resources.ApplyResources(this.dgPoints, "dgPoints");
            this.dgPoints.AllowUserToAddRows = false;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgPoints.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPoints.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgPoints.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVType,
            this.colVNo,
            this.colPreviousPoint,
            this.colCurrentPoint,
            this.colRedemption,
            this.colPointExpiryDate,
            this.Discount});
            this.dgPoints.EnableHeadersVisualStyles = false;
            this.dgPoints.EnterKeyNavigation = false;
            this.dgPoints.LastKey = System.Windows.Forms.Keys.None;
            this.dgPoints.Name = "dgPoints";
            // 
            // colVType
            // 
            this.colVType.DataPropertyName = "VType";
            this.colVType.FillWeight = 65.59033F;
            resources.ApplyResources(this.colVType, "colVType");
            this.colVType.Name = "colVType";
            this.colVType.ReadOnly = true;
            // 
            // colVNo
            // 
            this.colVNo.DataPropertyName = "VNo";
            this.colVNo.FillWeight = 88.83249F;
            resources.ApplyResources(this.colVNo, "colVNo");
            this.colVNo.Name = "colVNo";
            this.colVNo.ReadOnly = true;
            // 
            // colPreviousPoint
            // 
            this.colPreviousPoint.DataPropertyName = "PreviousPoint";
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.Format = "N2";
            dataGridViewCellStyle10.NullValue = null;
            this.colPreviousPoint.DefaultCellStyle = dataGridViewCellStyle10;
            this.colPreviousPoint.FillWeight = 98.61796F;
            resources.ApplyResources(this.colPreviousPoint, "colPreviousPoint");
            this.colPreviousPoint.Name = "colPreviousPoint";
            this.colPreviousPoint.ReadOnly = true;
            // 
            // colCurrentPoint
            // 
            this.colCurrentPoint.DataPropertyName = "Point";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle11.Format = "N2";
            dataGridViewCellStyle11.NullValue = null;
            this.colCurrentPoint.DefaultCellStyle = dataGridViewCellStyle11;
            this.colCurrentPoint.FillWeight = 93.67314F;
            resources.ApplyResources(this.colCurrentPoint, "colCurrentPoint");
            this.colCurrentPoint.Name = "colCurrentPoint";
            this.colCurrentPoint.ReadOnly = true;
            // 
            // colRedemption
            // 
            this.colRedemption.DataPropertyName = "Redemption";
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.Format = "N2";
            dataGridViewCellStyle12.NullValue = null;
            this.colRedemption.DefaultCellStyle = dataGridViewCellStyle12;
            this.colRedemption.FillWeight = 88.00961F;
            resources.ApplyResources(this.colRedemption, "colRedemption");
            this.colRedemption.Name = "colRedemption";
            this.colRedemption.ReadOnly = true;
            // 
            // colPointExpiryDate
            // 
            this.colPointExpiryDate.DataPropertyName = "PointExpiryDate";
            dataGridViewCellStyle13.Format = "d";
            dataGridViewCellStyle13.NullValue = null;
            this.colPointExpiryDate.DefaultCellStyle = dataGridViewCellStyle13;
            this.colPointExpiryDate.FillWeight = 132.6382F;
            resources.ApplyResources(this.colPointExpiryDate, "colPointExpiryDate");
            this.colPointExpiryDate.Name = "colPointExpiryDate";
            this.colPointExpiryDate.ReadOnly = true;
            // 
            // Discount
            // 
            this.Discount.DataPropertyName = "LoyaltyDiscount";
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle14.Format = "N2";
            dataGridViewCellStyle14.NullValue = null;
            this.Discount.DefaultCellStyle = dataGridViewCellStyle14;
            this.Discount.FillWeight = 132.6382F;
            resources.ApplyResources(this.Discount, "Discount");
            this.Discount.Name = "Discount";
            this.Discount.ReadOnly = true;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // bindHistory
            // 
            this.bindHistory.AllowNew = false;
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
            // LoyaltyPointHistoryView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.dgPoints);
            this.Controls.Add(this.pnlFooter);
            this.Name = "LoyaltyPointHistoryView";
            this.Load += new System.EventHandler(this.LoyaltyPointHistoryView_Load);
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgPoints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atGridView dgPoints;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.BindingSource bindHistory;
        private atACCFramework.UserControls.atLabel lblCurrencyCap;
        private atACCFramework.UserControls.atNumericLabel lblBalance;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atNumericLabel lblRedemption;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atNumericLabel lblTotPoints;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPreviousPoint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrentPoint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRedemption;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPointExpiryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Discount;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.atButton btnOK;
    }
}