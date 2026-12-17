namespace atACCFramework.BaseClasses
{
    partial class frmDesignForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDesignForm));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblField = new System.Windows.Forms.Label();
            this.lblCaption = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlFooter = new atACCFramework.UserControls.atPanel();
            this.btnReset = new atACCFramework.UserControls.atButton();
            this.btnApply = new atACCFramework.UserControls.atButton();
            this.cbControlName = new atACCFramework.UserControls.ComboBoxExt();
            this.dgProperties = new atACCFramework.UserControls.atGridView();
            this.col_fieldname = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindProperty = new System.Windows.Forms.BindingSource(this.components);
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindProperty)).BeginInit();
            this.SuspendLayout();
            // 
            // lblField
            // 
            resources.ApplyResources(this.lblField, "lblField");
            this.lblField.Name = "lblField";
            // 
            // lblCaption
            // 
            resources.ApplyResources(this.lblCaption, "lblCaption");
            this.lblCaption.Name = "lblCaption";
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.SystemColors.Window;
            this.pnlFooter.Controls.Add(this.btnReset);
            this.pnlFooter.Controls.Add(this.btnApply);
            resources.ApplyResources(this.pnlFooter, "pnlFooter");
            this.pnlFooter.Name = "pnlFooter";
            // 
            // btnReset
            // 
            resources.ApplyResources(this.btnReset, "btnReset");
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnReset.FlatAppearance.BorderSize = 0;
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Name = "btnReset";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // btnApply
            // 
            resources.ApplyResources(this.btnApply, "btnApply");
            this.btnApply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnApply.FlatAppearance.BorderSize = 0;
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Name = "btnApply";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // cbControlName
            // 
            this.cbControlName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbControlName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbControlName.DropDownHeight = 300;
            this.cbControlName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            resources.ApplyResources(this.cbControlName, "cbControlName");
            this.cbControlName.FormattingEnabled = true;
            this.cbControlName.Name = "cbControlName";
            this.cbControlName.SelectedIndexChanged += new System.EventHandler(this.cbControlName_SelectedIndexChanged);
            // 
            // dgProperties
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgProperties.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgProperties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 8.25F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProperties.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgProperties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgProperties.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_fieldname,
            this.Value});
            this.dgProperties.EnableHeadersVisualStyles = false;
            this.dgProperties.EnterKeyNavigation = false;
            this.dgProperties.LastKey = System.Windows.Forms.Keys.None;
            resources.ApplyResources(this.dgProperties, "dgProperties");
            this.dgProperties.Name = "dgProperties";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 8.25F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgProperties.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgProperties.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProperties_CellEndEdit);
            // 
            // col_fieldname
            // 
            this.col_fieldname.DataPropertyName = "PropertyName";
            resources.ApplyResources(this.col_fieldname, "col_fieldname");
            this.col_fieldname.Name = "col_fieldname";
            this.col_fieldname.ReadOnly = true;
            // 
            // Value
            // 
            this.Value.DataPropertyName = "Value";
            resources.ApplyResources(this.Value, "Value");
            this.Value.Name = "Value";
            // 
            // bindProperty
            // 
            this.bindProperty.AllowNew = false;
            // 
            // frmDesignForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCaption);
            this.Controls.Add(this.lblField);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.cbControlName);
            this.Controls.Add(this.dgProperties);
            this.Name = "frmDesignForm";
            this.Load += new System.EventHandler(this.frmDesignForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.frmDesignForm_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmDesignForm_KeyDown);
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindProperty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControls.atGridView dgProperties;
        private UserControls.ComboBoxExt cbControlName;
        private UserControls.atPanel pnlFooter;
        private System.Windows.Forms.BindingSource bindProperty;
        private UserControls.atButton btnReset;
        private UserControls.atButton btnApply;
        private System.Windows.Forms.Label lblField;
        private System.Windows.Forms.Label lblCaption;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fieldname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Value;
    }
}