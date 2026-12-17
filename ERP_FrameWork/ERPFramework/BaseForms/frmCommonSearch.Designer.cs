namespace atACCFramework.BaseClasses
{
    partial class frmCommonSearch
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCommonSearch));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtSearch = new atACCFramework.UserControls.TextBoxExt();
            this.imgSearch = new System.Windows.Forms.PictureBox();
            this.cbFields = new atACCFramework.UserControls.ComboBoxExt();
            this.dgSearch = new atACCFramework.UserControls.atGridView();
            this.col_iVersion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_cAction = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_CreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ModifiedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_ContextID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_LoginUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_LocationID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblCaption = new System.Windows.Forms.Label();
            this.bndSearch = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.imgSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSearch)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bndSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.Format = null;
            this.txtSearch.isAllowNegative = false;
            this.txtSearch.isAllowSpecialChar = false;
            this.txtSearch.isNumbersOnly = false;
            this.txtSearch.isNumeric = false;
            this.txtSearch.isReverseSign = false;
            this.txtSearch.isTouchable = false;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // imgSearch
            // 
            resources.ApplyResources(this.imgSearch, "imgSearch");
            this.imgSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.imgSearch.Name = "imgSearch";
            this.imgSearch.TabStop = false;
            this.imgSearch.Click += new System.EventHandler(this.imgSearch_Click);
            // 
            // cbFields
            // 
            this.cbFields.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbFields.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbFields.DropDownHeight = 300;
            this.cbFields.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbFields, "cbFields");
            this.cbFields.FormattingEnabled = true;
            this.cbFields.Name = "cbFields";
            // 
            // dgSearch
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgSearch.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgSearch, "dgSearch");
            this.dgSearch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSearch.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgSearch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgSearch.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_iVersion,
            this.col_cAction,
            this.col_CreatedDate,
            this.col_ModifiedDate,
            this.col_ContextID,
            this.col_LoginUserID,
            this.col_LocationID});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgSearch.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgSearch.EnableHeadersVisualStyles = false;
            this.dgSearch.EnterKeyNavigation = false;
            this.dgSearch.LastKey = System.Windows.Forms.Keys.None;
            this.dgSearch.Name = "dgSearch";
            this.dgSearch.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 8.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgSearch.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgSearch.sGridID = null;
            this.dgSearch.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgSearch_CellContentClick);
            this.dgSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgSearch_KeyDown);
            this.dgSearch.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.dgSearch_MouseDoubleClick);
            // 
            // col_iVersion
            // 
            this.col_iVersion.DataPropertyName = "iVersion";
            resources.ApplyResources(this.col_iVersion, "col_iVersion");
            this.col_iVersion.Name = "col_iVersion";
            this.col_iVersion.ReadOnly = true;
            // 
            // col_cAction
            // 
            this.col_cAction.DataPropertyName = "cAction";
            resources.ApplyResources(this.col_cAction, "col_cAction");
            this.col_cAction.Name = "col_cAction";
            this.col_cAction.ReadOnly = true;
            // 
            // col_CreatedDate
            // 
            this.col_CreatedDate.DataPropertyName = "CreatedDate";
            resources.ApplyResources(this.col_CreatedDate, "col_CreatedDate");
            this.col_CreatedDate.Name = "col_CreatedDate";
            this.col_CreatedDate.ReadOnly = true;
            // 
            // col_ModifiedDate
            // 
            this.col_ModifiedDate.DataPropertyName = "ModifiedDate";
            resources.ApplyResources(this.col_ModifiedDate, "col_ModifiedDate");
            this.col_ModifiedDate.Name = "col_ModifiedDate";
            this.col_ModifiedDate.ReadOnly = true;
            // 
            // col_ContextID
            // 
            this.col_ContextID.DataPropertyName = "ContextID";
            resources.ApplyResources(this.col_ContextID, "col_ContextID");
            this.col_ContextID.Name = "col_ContextID";
            this.col_ContextID.ReadOnly = true;
            // 
            // col_LoginUserID
            // 
            this.col_LoginUserID.DataPropertyName = "LoginUserID";
            resources.ApplyResources(this.col_LoginUserID, "col_LoginUserID");
            this.col_LoginUserID.Name = "col_LoginUserID";
            this.col_LoginUserID.ReadOnly = true;
            // 
            // col_LocationID
            // 
            this.col_LocationID.DataPropertyName = "LocationID";
            resources.ApplyResources(this.col_LocationID, "col_LocationID");
            this.col_LocationID.Name = "col_LocationID";
            this.col_LocationID.ReadOnly = true;
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.Transparent;
            this.pnlHeader.Controls.Add(this.btnClose);
            this.pnlHeader.Controls.Add(this.lblCaption);
            resources.ApplyResources(this.pnlHeader, "pnlHeader");
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseDown);
            this.pnlHeader.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseMove);
            this.pnlHeader.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlHeader_MouseUp);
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
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            // 
            // bndSearch
            // 
            this.bndSearch.AllowNew = false;
            // 
            // frmCommonSearch
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.imgSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.cbFields);
            this.Controls.Add(this.dgSearch);
            this.Name = "frmCommonSearch";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmCommonSearch_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmCommonSearch_FormClosed);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmCommonSearch_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmCommonSearch_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.imgSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSearch)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bndSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atGridView dgSearch;
        private System.Windows.Forms.BindingSource bndSearch;
        private atACCFramework.UserControls.ComboBoxExt cbFields;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_iVersion;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_cAction;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_CreatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ModifiedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_ContextID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_LoginUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_LocationID;
        private System.Windows.Forms.PictureBox imgSearch;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.TextBoxExt txtSearch;
    }
}