namespace atACC.ADM.Tools
{
    partial class CurrencyView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CurrencyView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmbSourceCountry = new atACCFramework.UserControls.ComboBoxExt();
            this.atLabel5 = new atACCFramework.UserControls.atLabel();
            this.txtISOCode = new atACCFramework.UserControls.TextBoxExt();
            this.txtSourceSymbol = new atACCFramework.UserControls.TextBoxExt();
            this.atLabel4 = new atACCFramework.UserControls.atLabel();
            this.atLabel3 = new atACCFramework.UserControls.atLabel();
            this.atLabel2 = new atACCFramework.UserControls.atLabel();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.txtSourceCurrency = new atACCFramework.UserControls.TextBoxExt();
            this.txtSorceFU = new atACCFramework.UserControls.TextBoxExt();
            this.dgDetails = new atACCFramework.UserControls.atGridView();
            this.Col_DestinationCountry = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.Col_ISOCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Currency = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_Change = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_ExRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindCurrency = new System.Windows.Forms.BindingSource(this.components);
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.pnlSourceCurrency = new atACCFramework.UserControls.atPanel();
            this.lblSourceCurrency = new atACCFramework.UserControls.atLabel();
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCurrency)).BeginInit();
            this.pnlMain.SuspendLayout();
            this.pnlSourceCurrency.SuspendLayout();
            this.SuspendLayout();
            // 
            // errProvider
            // 
            resources.ApplyResources(this.errProvider, "errProvider");
            // 
            // cmbSourceCountry
            // 
            resources.ApplyResources(this.cmbSourceCountry, "cmbSourceCountry");
            this.cmbSourceCountry.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSourceCountry.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSourceCountry.DropDownHeight = 300;
            this.errProvider.SetError(this.cmbSourceCountry, resources.GetString("cmbSourceCountry.Error"));
            this.cmbSourceCountry.FormattingEnabled = true;
            this.errProvider.SetIconAlignment(this.cmbSourceCountry, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("cmbSourceCountry.IconAlignment"))));
            this.errProvider.SetIconPadding(this.cmbSourceCountry, ((int)(resources.GetObject("cmbSourceCountry.IconPadding"))));
            this.cmbSourceCountry.Name = "cmbSourceCountry";
            this.cmbSourceCountry.SelectedValueChanged += new System.EventHandler(this.cmbSourceCountry_SelectedValueChanged);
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
            // txtISOCode
            // 
            resources.ApplyResources(this.txtISOCode, "txtISOCode");
            this.txtISOCode.BackColor = System.Drawing.SystemColors.Window;
            this.txtISOCode.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtISOCode, resources.GetString("txtISOCode.Error"));
            this.txtISOCode.Format = null;
            this.errProvider.SetIconAlignment(this.txtISOCode, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtISOCode.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtISOCode, ((int)(resources.GetObject("txtISOCode.IconPadding"))));
            this.txtISOCode.isAllowNegative = false;
            this.txtISOCode.isAllowSpecialChar = false;
            this.txtISOCode.isNumeric = false;
            this.txtISOCode.isTouchable = false;
            this.txtISOCode.Name = "txtISOCode";
            this.txtISOCode.ReadOnly = true;
            this.txtISOCode.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSourceSymbol
            // 
            resources.ApplyResources(this.txtSourceSymbol, "txtSourceSymbol");
            this.txtSourceSymbol.BackColor = System.Drawing.SystemColors.Window;
            this.txtSourceSymbol.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSourceSymbol, resources.GetString("txtSourceSymbol.Error"));
            this.txtSourceSymbol.Format = null;
            this.errProvider.SetIconAlignment(this.txtSourceSymbol, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSourceSymbol.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSourceSymbol, ((int)(resources.GetObject("txtSourceSymbol.IconPadding"))));
            this.txtSourceSymbol.isAllowNegative = false;
            this.txtSourceSymbol.isAllowSpecialChar = false;
            this.txtSourceSymbol.isNumeric = false;
            this.txtSourceSymbol.isTouchable = false;
            this.txtSourceSymbol.Name = "txtSourceSymbol";
            this.txtSourceSymbol.ReadOnly = true;
            this.txtSourceSymbol.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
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
            // atLabel3
            // 
            resources.ApplyResources(this.atLabel3, "atLabel3");
            this.errProvider.SetError(this.atLabel3, resources.GetString("atLabel3.Error"));
            this.errProvider.SetIconAlignment(this.atLabel3, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel3.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel3, ((int)(resources.GetObject("atLabel3.IconPadding"))));
            this.atLabel3.Name = "atLabel3";
            this.atLabel3.RequiredField = false;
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
            // atLabel1
            // 
            resources.ApplyResources(this.atLabel1, "atLabel1");
            this.errProvider.SetError(this.atLabel1, resources.GetString("atLabel1.Error"));
            this.errProvider.SetIconAlignment(this.atLabel1, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("atLabel1.IconAlignment"))));
            this.errProvider.SetIconPadding(this.atLabel1, ((int)(resources.GetObject("atLabel1.IconPadding"))));
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            // 
            // txtSourceCurrency
            // 
            resources.ApplyResources(this.txtSourceCurrency, "txtSourceCurrency");
            this.txtSourceCurrency.BackColor = System.Drawing.SystemColors.Window;
            this.txtSourceCurrency.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSourceCurrency, resources.GetString("txtSourceCurrency.Error"));
            this.txtSourceCurrency.Format = null;
            this.errProvider.SetIconAlignment(this.txtSourceCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSourceCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSourceCurrency, ((int)(resources.GetObject("txtSourceCurrency.IconPadding"))));
            this.txtSourceCurrency.isAllowNegative = false;
            this.txtSourceCurrency.isAllowSpecialChar = false;
            this.txtSourceCurrency.isNumeric = false;
            this.txtSourceCurrency.isTouchable = false;
            this.txtSourceCurrency.Name = "txtSourceCurrency";
            this.txtSourceCurrency.ReadOnly = true;
            this.txtSourceCurrency.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtSorceFU
            // 
            resources.ApplyResources(this.txtSorceFU, "txtSorceFU");
            this.txtSorceFU.BackColor = System.Drawing.SystemColors.Window;
            this.txtSorceFU.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.errProvider.SetError(this.txtSorceFU, resources.GetString("txtSorceFU.Error"));
            this.txtSorceFU.Format = null;
            this.errProvider.SetIconAlignment(this.txtSorceFU, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("txtSorceFU.IconAlignment"))));
            this.errProvider.SetIconPadding(this.txtSorceFU, ((int)(resources.GetObject("txtSorceFU.IconPadding"))));
            this.txtSorceFU.isAllowNegative = false;
            this.txtSorceFU.isAllowSpecialChar = false;
            this.txtSorceFU.isNumeric = false;
            this.txtSorceFU.isTouchable = false;
            this.txtSorceFU.Name = "txtSorceFU";
            this.txtSorceFU.ReadOnly = true;
            this.txtSorceFU.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // dgDetails
            // 
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgDetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_DestinationCountry,
            this.Col_ISOCode,
            this.Col_Currency,
            this.Col_Change,
            this.Col_ExRate});
            this.dgDetails.EnableHeadersVisualStyles = false;
            this.dgDetails.EnterKeyNavigation = false;
            this.errProvider.SetError(this.dgDetails, resources.GetString("dgDetails.Error"));
            this.errProvider.SetIconAlignment(this.dgDetails, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("dgDetails.IconAlignment"))));
            this.errProvider.SetIconPadding(this.dgDetails, ((int)(resources.GetObject("dgDetails.IconPadding"))));
            this.dgDetails.LastKey = System.Windows.Forms.Keys.None;
            this.dgDetails.Name = "dgDetails";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dgDetails.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgDetails.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgDetails_CellLeave);
            this.dgDetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgDetails_EditingControlShowing);
            this.dgDetails.RowValidating += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.dgDetails_RowValidating);
            // 
            // Col_DestinationCountry
            // 
            this.Col_DestinationCountry.DataPropertyName = "FK_DestinationCountryID";
            this.Col_DestinationCountry.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            this.Col_DestinationCountry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            resources.ApplyResources(this.Col_DestinationCountry, "Col_DestinationCountry");
            this.Col_DestinationCountry.Name = "Col_DestinationCountry";
            this.Col_DestinationCountry.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Col_DestinationCountry.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // Col_ISOCode
            // 
            this.Col_ISOCode.DataPropertyName = "Code";
            resources.ApplyResources(this.Col_ISOCode, "Col_ISOCode");
            this.Col_ISOCode.Name = "Col_ISOCode";
            this.Col_ISOCode.ReadOnly = true;
            // 
            // Col_Currency
            // 
            this.Col_Currency.DataPropertyName = "Name";
            resources.ApplyResources(this.Col_Currency, "Col_Currency");
            this.Col_Currency.Name = "Col_Currency";
            this.Col_Currency.ReadOnly = true;
            // 
            // Col_Change
            // 
            this.Col_Change.DataPropertyName = "Change";
            resources.ApplyResources(this.Col_Change, "Col_Change");
            this.Col_Change.Name = "Col_Change";
            this.Col_Change.ReadOnly = true;
            // 
            // Col_ExRate
            // 
            this.Col_ExRate.DataPropertyName = "ExRate";
            resources.ApplyResources(this.Col_ExRate, "Col_ExRate");
            this.Col_ExRate.Name = "Col_ExRate";
            // 
            // pnlMain
            // 
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.pnlSourceCurrency);
            this.pnlMain.Controls.Add(this.dgDetails);
            this.errProvider.SetError(this.pnlMain, resources.GetString("pnlMain.Error"));
            this.errProvider.SetIconAlignment(this.pnlMain, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlMain.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlMain, ((int)(resources.GetObject("pnlMain.IconPadding"))));
            this.pnlMain.Name = "pnlMain";
            // 
            // pnlSourceCurrency
            // 
            resources.ApplyResources(this.pnlSourceCurrency, "pnlSourceCurrency");
            this.pnlSourceCurrency.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSourceCurrency.Controls.Add(this.txtSorceFU);
            this.pnlSourceCurrency.Controls.Add(this.txtISOCode);
            this.pnlSourceCurrency.Controls.Add(this.atLabel2);
            this.pnlSourceCurrency.Controls.Add(this.lblSourceCurrency);
            this.pnlSourceCurrency.Controls.Add(this.atLabel1);
            this.pnlSourceCurrency.Controls.Add(this.cmbSourceCountry);
            this.pnlSourceCurrency.Controls.Add(this.atLabel3);
            this.pnlSourceCurrency.Controls.Add(this.atLabel5);
            this.pnlSourceCurrency.Controls.Add(this.txtSourceCurrency);
            this.pnlSourceCurrency.Controls.Add(this.atLabel4);
            this.pnlSourceCurrency.Controls.Add(this.txtSourceSymbol);
            this.errProvider.SetError(this.pnlSourceCurrency, resources.GetString("pnlSourceCurrency.Error"));
            this.errProvider.SetIconAlignment(this.pnlSourceCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("pnlSourceCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.pnlSourceCurrency, ((int)(resources.GetObject("pnlSourceCurrency.IconPadding"))));
            this.pnlSourceCurrency.Name = "pnlSourceCurrency";
            // 
            // lblSourceCurrency
            // 
            resources.ApplyResources(this.lblSourceCurrency, "lblSourceCurrency");
            this.errProvider.SetError(this.lblSourceCurrency, resources.GetString("lblSourceCurrency.Error"));
            this.errProvider.SetIconAlignment(this.lblSourceCurrency, ((System.Windows.Forms.ErrorIconAlignment)(resources.GetObject("lblSourceCurrency.IconAlignment"))));
            this.errProvider.SetIconPadding(this.lblSourceCurrency, ((int)(resources.GetObject("lblSourceCurrency.IconPadding"))));
            this.lblSourceCurrency.Name = "lblSourceCurrency";
            this.lblSourceCurrency.RequiredField = false;
            // 
            // CurrencyView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.pnlMain);
            this.Name = "CurrencyView";
            this.NewRecord = true;
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.CurrencyView_atOkClick);
            this.atCancelClick += new atACCFramework.BaseClasses.CancelClickEventHandler(this.CurrencyView_atCancelClick);
            this.atValidate += new atACCFramework.BaseClasses.ValidateOKClickHandler(this.CurrencyView_atValidate);
            this.atInitialise += new atACCFramework.BaseClasses.InitialiseEventHandler(this.CurrencyView_atInitialise);
            this.Controls.SetChildIndex(this.pnlMain, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindCurrency)).EndInit();
            this.pnlMain.ResumeLayout(false);
            this.pnlSourceCurrency.ResumeLayout(false);
            this.pnlSourceCurrency.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion
        private atACCFramework.UserControls.TextBoxExt txtSourceSymbol;
        private atACCFramework.UserControls.ComboBoxExt cmbSourceCountry;
        private atACCFramework.UserControls.TextBoxExt txtSourceCurrency;
        private atACCFramework.UserControls.atLabel atLabel4;
        private atACCFramework.UserControls.atLabel atLabel3;
        private atACCFramework.UserControls.atLabel atLabel2;
        private atACCFramework.UserControls.atLabel atLabel1;
        private atACCFramework.UserControls.atGridView dgDetails;
        private atACCFramework.UserControls.atLabel atLabel5;
        private atACCFramework.UserControls.TextBoxExt txtISOCode;
        private atACCFramework.UserControls.TextBoxExt txtSorceFU;
        private System.Windows.Forms.BindingSource bindCurrency;
        private System.Windows.Forms.DataGridViewComboBoxColumn Col_DestinationCountry;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ISOCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Currency;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_Change;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_ExRate;
        private atACCFramework.UserControls.atPanel pnlMain;
        private atACCFramework.UserControls.atLabel lblSourceCurrency;
        private atACCFramework.UserControls.atPanel pnlSourceCurrency;
    }
}