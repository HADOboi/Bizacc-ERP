namespace atACC.ADM.Tools
{
    partial class SequenceConfugurationView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SequenceConfugurationView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbTransaction = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.atPanel1 = new atACCFramework.UserControls.atPanel();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.chkStatus = new atACCFramework.UserControls.atCheckBox();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.col_Type = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.col_Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtFormat = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.cmbResetOn = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.txtIncrementBy = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.txtStartNo = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.bindDtls = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            this.atPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtls)).BeginInit();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // cmbTransaction
            // 
            resources.ApplyResources(this.cmbTransaction, "cmbTransaction");
            this.cmbTransaction.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbTransaction.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbTransaction.DropDownHeight = 300;
            this.cmbTransaction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbTransaction, resources.GetString("cmbTransaction.Error"));
            this.cmbTransaction.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbTransaction, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbTransaction.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbTransaction, ((int)(resources.GetObject("cmbTransaction.IconPadding"))));
            this.cmbTransaction.Name = "cmbTransaction";
            this.cmbTransaction.SelectedIndexChanged += new System.EventHandler(this.cmbTransaction_SelectedIndexChanged);
            // 
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // atPanel1
            // 
            resources.ApplyResources(this.atPanel1, "atPanel1");
            this.atPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.atPanel1.Controls.Add(this.btnDown);
            this.atPanel1.Controls.Add(this.btnUp);
            this.atPanel1.Controls.Add(this.chkStatus);
            this.atPanel1.Controls.Add(this.dgDetails);
            this.atPanel1.Controls.Add(this.txtFormat);
            this.atPanel1.Controls.Add(this.atLabel5);
            this.atPanel1.Controls.Add(this.cmbResetOn);
            this.atPanel1.Controls.Add(this.atLabel4);
            this.atPanel1.Controls.Add(this.txtIncrementBy);
            this.atPanel1.Controls.Add(this.atLabel3);
            this.atPanel1.Controls.Add(this.txtStartNo);
            this.atPanel1.Controls.Add(this.atLabel2);
            this.atPanel1.Controls.Add(this.cmbTransaction);
            this.atPanel1.Controls.Add(this.atLabel1);
            this.errProvider.SetError(this.atPanel1, resources.GetString("atPanel1.Error"));
            this.errProvider.SetIconAlignment(this.atPanel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atPanel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atPanel1, ((int)(resources.GetObject("atPanel1.IconPadding"))));
            this.atPanel1.Name = "atPanel1";
            // 
            // btnDown
            // 
            resources.ApplyResources(this.btnDown, "btnDown");
            this.errProvider.SetError(this.btnDown, resources.GetString("btnDown.Error"));
            this.btnDown.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnDown.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnDown, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnDown.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnDown, ((int)(resources.GetObject("btnDown.IconPadding"))));
            this.btnDown.Name = "btnDown";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.Click += new System.EventHandler(this.btnDown_Click);
            // 
            // btnUp
            // 
            resources.ApplyResources(this.btnUp, "btnUp");
            this.btnUp.BackColor = System.Drawing.Color.Transparent;
            this.errProvider.SetError(this.btnUp, resources.GetString("btnUp.Error"));
            this.btnUp.FlatAppearance.BorderColor = System.Drawing.Color.Silver;
            this.btnUp.ForeColor = System.Drawing.Color.White;
            this.errProvider.SetIconAlignment(this.btnUp, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("btnUp.IconAlignment"))));
            this.errProvider.SetIconPadding(this.btnUp, ((int)(resources.GetObject("btnUp.IconPadding"))));
            this.btnUp.Name = "btnUp";
            this.btnUp.UseVisualStyleBackColor = false;
            this.btnUp.Click += new System.EventHandler(this.btnUp_Click);
            // 
            // chkStatus
            // 
            resources.ApplyResources(this.chkStatus, "chkStatus");
            this.errProvider.SetError(this.chkStatus, resources.GetString("chkStatus.Error"));
            this.errProvider.SetIconAlignment(this.chkStatus, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("chkStatus.IconAlignment"))));
            this.errProvider.SetIconPadding(this.chkStatus, ((int)(resources.GetObject("chkStatus.IconPadding"))));
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.UseVisualStyleBackColor = true;
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToResizeColumns = false;
            this.dgDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Type,
            this.col_Value});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgDetails, resources.GetString("dgDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgDetails, ((int)(resources.GetObject("dgDetails.IconPadding"))));
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgDetails.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_CellBeginEdit);
            // 
            // col_Type
            // 
            this.col_Type.DataPropertyName = "FK_Type";
            this.col_Type.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.col_Type.FillWeight = 118.7817F;
            this.col_Type.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.col_Type, "col_Type");
            this.col_Type.Name = "col_Type";
            // 
            // col_Value
            // 
            this.col_Value.DataPropertyName = "Value";
            this.col_Value.FillWeight = 81.21828F;
            resources.ApplyResources(this.col_Value, "col_Value");
            this.col_Value.Name = "col_Value";
            // 
            // txtFormat
            // 
            resources.ApplyResources(this.txtFormat, "txtFormat");
            this.txtFormat.BackColor = System.Drawing.SystemColors.Window;
            this.txtFormat.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtFormat, resources.GetString("txtFormat.Error"));
            this.txtFormat.Format = null;
            this.errProvider.SetIconAlignment(this.txtFormat, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtFormat.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtFormat, ((int)(resources.GetObject("txtFormat.IconPadding"))));
            this.txtFormat.isAllowNegative = false;
            this.txtFormat.isAllowSpecialChar = false;
            this.txtFormat.isNumeric = false;
            this.txtFormat.isTouchable = false;
            this.txtFormat.Name = "txtFormat";
            this.txtFormat.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel5
            // 
            resources.ApplyResources(this.atLabel5, "atLabel5");
            this.errProvider.SetError(this.atLabel5, resources.GetString("atLabel5.Error"));
            this.errProvider.SetIconAlignment(this.atLabel5, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel5.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel5, ((int)(resources.GetObject("atLabel5.IconPadding"))));
            this.atLabel5.Name = "atLabel5";
            this.atLabel5.RequiredField = false;
            // 
            // cmbResetOn
            // 
            resources.ApplyResources(this.cmbResetOn, "cmbResetOn");
            this.cmbResetOn.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbResetOn.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbResetOn.DropDownHeight = 300;
            this.cmbResetOn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.errProvider.SetError(this.cmbResetOn, resources.GetString("cmbResetOn.Error"));
            this.cmbResetOn.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbResetOn, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbResetOn.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbResetOn, ((int)(resources.GetObject("cmbResetOn.IconPadding"))));
            this.cmbResetOn.Name = "cmbResetOn";
            // 
            // atLabel4
            // 
            resources.ApplyResources(this.atLabel4, "atLabel4");
            this.errProvider.SetError(this.atLabel4, resources.GetString("atLabel4.Error"));
            this.errProvider.SetIconAlignment(this.atLabel4, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel4.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel4, ((int)(resources.GetObject("atLabel4.IconPadding"))));
            this.atLabel4.Name = "atLabel4";
            this.atLabel4.RequiredField = false;
            // 
            // txtIncrementBy
            // 
            resources.ApplyResources(this.txtIncrementBy, "txtIncrementBy");
            this.txtIncrementBy.BackColor = System.Drawing.SystemColors.Window;
            this.txtIncrementBy.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtIncrementBy, resources.GetString("txtIncrementBy.Error"));
            this.txtIncrementBy.Format = null;
            this.errProvider.SetIconAlignment(this.txtIncrementBy, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtIncrementBy.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtIncrementBy, ((int)(resources.GetObject("txtIncrementBy.IconPadding"))));
            this.txtIncrementBy.isAllowNegative = false;
            this.txtIncrementBy.isAllowSpecialChar = false;
            this.txtIncrementBy.isNumeric = false;
            this.txtIncrementBy.isTouchable = false;
            this.txtIncrementBy.Name = "txtIncrementBy";
            this.txtIncrementBy.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
            // 
            // txtStartNo
            // 
            resources.ApplyResources(this.txtStartNo, "txtStartNo");
            this.txtStartNo.BackColor = System.Drawing.SystemColors.Window;
            this.txtStartNo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtStartNo, resources.GetString("txtStartNo.Error"));
            this.txtStartNo.Format = null;
            this.errProvider.SetIconAlignment(this.txtStartNo, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtStartNo.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtStartNo, ((int)(resources.GetObject("txtStartNo.IconPadding"))));
            this.txtStartNo.isAllowNegative = false;
            this.txtStartNo.isAllowSpecialChar = false;
            this.txtStartNo.isNumeric = false;
            this.txtStartNo.isTouchable = false;
            this.txtStartNo.Name = "txtStartNo";
            this.txtStartNo.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // atLabel2
            // 
            resources.ApplyResources(this.atLabel2, "atLabel2");
            this.errProvider.SetError(this.atLabel2, resources.GetString("atLabel2.Error"));
            this.errProvider.SetIconAlignment(this.atLabel2, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel2.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel2, ((int)(resources.GetObject("atLabel2.IconPadding"))));
            this.atLabel2.Name = "atLabel2";
            this.atLabel2.RequiredField = false;
            // 
            // SequenceConfugurationView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.atPanel1);
            this.KeyPreview = true;
            this.Name = "SequenceConfugurationView";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.SequenceConfugurationView_atOkClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.SequenceConfugurationView_atValidate);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.SequenceConfugurationView_atInitialise);
            this.Controls.SetChildIndex(this.atPanel1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            this.atPanel1.ResumeLayout(false);
            this.atPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindDtls)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.ComboBoxExt cmbTransaction;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atPanel atPanel1;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.TextBoxExt txtFormat;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.ComboBoxExt cmbResetOn;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.TextBoxExt txtIncrementBy;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.TextBoxExt txtStartNo;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atCheckBox chkStatus;
        private System.Windows.Forms.BindingSource bindDtls;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.DataGridViewComboBoxColumn col_Type;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Value;
    }
}