namespace atACC.Common
{
    partial class OpeningCashView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OpeningCashView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHead = new atACCFramework.UserControls.atLabel();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.txtOpeningCash = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlDenominations = new System.Windows.Forms.Panel();
            this.lblDenominations = new atACCFramework.UserControls.atLabel();
            this.dgDenominations = new atACCFramework.UserControls.atGridView();
            this.coldnName = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colqty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAmount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindDenomination = new System.Windows.Forms.BindingSource(this.components);
            this.pnlFooter.SuspendLayout();
            this.pnlDenominations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDenominations)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenomination)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHead
            // 
            resources.ApplyResources(this.lblHead, "lblHead");
            this.lblHead.Editable = false;
            this.lblHead.Edited = false;
            this.lblHead.Name = "lblHead";
            this.lblHead.RequiredField = false;
            // 
            // pnlFooter
            // 
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Controls.Add(this.btnOK);
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnCancel
            // 
            resources.ApplyResources(this.btnCancel, "btnCancel");
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.UseVisualStyleBackColor = false;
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
            // txtOpeningCash
            // 
            resources.ApplyResources(this.txtOpeningCash, "txtOpeningCash");
            this.txtOpeningCash.BackColor = System.Drawing.SystemColors.Window;
            this.txtOpeningCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtOpeningCash.Format = null;
            this.txtOpeningCash.isAllowNegative = false;
            this.txtOpeningCash.isAllowSpecialChar = false;
            this.txtOpeningCash.isNumbersOnly = false;
            this.txtOpeningCash.isNumeric = true;
            this.txtOpeningCash.isReverseSign = false;
            this.txtOpeningCash.isTouchable = false;
            this.txtOpeningCash.Name = "txtOpeningCash";
            this.txtOpeningCash.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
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
            // pnlDenominations
            // 
            this.pnlDenominations.Controls.Add(this.lblDenominations);
            this.pnlDenominations.Controls.Add(this.dgDenominations);
            resources.ApplyResources(this.pnlDenominations, "pnlDenominations");
            this.pnlDenominations.Name = "pnlDenominations";
            // 
            // lblDenominations
            // 
            resources.ApplyResources(this.lblDenominations, "lblDenominations");
            this.lblDenominations.Editable = false;
            this.lblDenominations.Edited = false;
            this.lblDenominations.Name = "lblDenominations";
            this.lblDenominations.RequiredField = false;
            // 
            // dgDenominations
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDenominations.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgDenominations, "dgDenominations");
            this.dgDenominations.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDenominations.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDenominations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDenominations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.coldnName,
            this.colqty,
            this.colAmount});
            this.dgDenominations.EnableHeadersVisualStyles = false;
            this.dgDenominations.EnterKeyNavigation = false;
            this.dgDenominations.LastKey = System.Windows.Forms.Keys.None;
            this.dgDenominations.Name = "dgDenominations";
            this.dgDenominations.sGridID = null;
            this.dgDenominations.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDenominations_CellEndEdit);
            // 
            // coldnName
            // 
            this.coldnName.DataPropertyName = "FK_DenominationID";
            this.coldnName.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.coldnName.FillWeight = 136.898F;
            this.coldnName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.coldnName, "coldnName");
            this.coldnName.Name = "coldnName";
            // 
            // colqty
            // 
            this.colqty.DataPropertyName = "Qty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "N0";
            dataGridViewCellStyle3.NullValue = null;
            this.colqty.DefaultCellStyle = dataGridViewCellStyle3;
            this.colqty.FillWeight = 60.9137F;
            resources.ApplyResources(this.colqty, "colqty");
            this.colqty.Name = "colqty";
            // 
            // colAmount
            // 
            this.colAmount.DataPropertyName = "Amount";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colAmount.DefaultCellStyle = dataGridViewCellStyle4;
            this.colAmount.FillWeight = 102.1883F;
            resources.ApplyResources(this.colAmount, "colAmount");
            this.colAmount.Name = "colAmount";
            this.colAmount.ReadOnly = true;
            // 
            // OpeningCashView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlDenominations);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblHead);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.txtOpeningCash);
            this.Controls.Add(this.pnlFooter);
            this.Name = "OpeningCashView";
            this.Load += new System.EventHandler(this.OpeningCashView_Load);
            this.pnlFooter.ResumeLayout(false);
            this.pnlDenominations.ResumeLayout(false);
            this.pnlDenominations.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDenominations)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDenomination)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHead;
        private atACCFramework.UserControls.atPanel pnlFooter;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.TextBoxExt txtOpeningCash;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlDenominations;
        private atACCFramework.UserControls.atLabel lblDenominations;
        private atACCFramework.UserControls.atGridView dgDenominations;
        private System.Windows.Forms.DataGridViewComboBoxColumn coldnName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colqty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAmount;
        private System.Windows.Forms.BindingSource bindDenomination;
    }
}