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
			System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
			this.dgProperties = new atACCFramework.UserControls.atGridView();
			this.col_fieldname = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.Value = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.cbControlName = new atACCFramework.UserControls.ComboBoxExt();
			this.btnClose = new atACCFramework.UserControls.atButton();
			this.atPanel1 = new atACCFramework.UserControls.atPanel();
			this.btnReset = new atACCFramework.UserControls.atButton();
			this.bindProperty = new System.Windows.Forms.BindingSource(this.components);
			((System.ComponentModel.ISupportInitialize)(this.dgProperties)).BeginInit();
			this.atPanel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.bindProperty)).BeginInit();
			this.SuspendLayout();
			// 
			// dgProperties
			// 
			this.dgProperties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
			dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(217)))), ((int)(((byte)(160)))));
			dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
			dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
			dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
			dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
			this.dgProperties.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
			this.dgProperties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgProperties.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_fieldname,
            this.Value});
			this.dgProperties.EnableHeadersVisualStyles = false;
			this.dgProperties.EnterKeyNavigation = false;
			this.dgProperties.LastKey = System.Windows.Forms.Keys.None;
			this.dgProperties.Location = new System.Drawing.Point(3, 32);
			this.dgProperties.Name = "dgProperties";
			this.dgProperties.Size = new System.Drawing.Size(282, 357);
			this.dgProperties.TabIndex = 0;
			this.dgProperties.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgProperties_CellEndEdit);
			// 
			// col_fieldname
			// 
			this.col_fieldname.DataPropertyName = "PropertyName";
			this.col_fieldname.HeaderText = "Property";
			this.col_fieldname.Name = "col_fieldname";
			this.col_fieldname.ReadOnly = true;
			// 
			// Value
			// 
			this.Value.DataPropertyName = "Value";
			this.Value.HeaderText = "Value";
			this.Value.Name = "Value";
			// 
			// cbControlName
			// 
			this.cbControlName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
			this.cbControlName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
			this.cbControlName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbControlName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.cbControlName.FormattingEnabled = true;
			this.cbControlName.Location = new System.Drawing.Point(3, 5);
			this.cbControlName.Name = "cbControlName";
			this.cbControlName.Size = new System.Drawing.Size(282, 21);
			this.cbControlName.TabIndex = 1;
			this.cbControlName.SelectedIndexChanged += new System.EventHandler(this.cbControlName_SelectedIndexChanged);
			// 
			// btnClose
			// 
			this.btnClose.BackColor = System.Drawing.Color.Transparent;
			this.btnClose.Location = new System.Drawing.Point(205, 3);
			this.btnClose.Name = "btnClose";
			this.btnClose.Size = new System.Drawing.Size(76, 26);
			this.btnClose.TabIndex = 3;
			this.btnClose.Text = "&Close";
			this.btnClose.UseVisualStyleBackColor = false;
			this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
			// 
			// atPanel1
			// 
			this.atPanel1.BackColor = System.Drawing.Color.Transparent;
			this.atPanel1.Controls.Add(this.btnReset);
			this.atPanel1.Controls.Add(this.btnClose);
			this.atPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.atPanel1.Location = new System.Drawing.Point(0, 395);
			this.atPanel1.Name = "atPanel1";
			this.atPanel1.Size = new System.Drawing.Size(289, 37);
			this.atPanel1.TabIndex = 4;
			// 
			// btnReset
			// 
			this.btnReset.BackColor = System.Drawing.Color.Transparent;
			this.btnReset.Location = new System.Drawing.Point(12, 3);
			this.btnReset.Name = "btnReset";
			this.btnReset.Size = new System.Drawing.Size(76, 26);
			this.btnReset.TabIndex = 5;
			this.btnReset.Text = "&Reset";
			this.btnReset.UseVisualStyleBackColor = false;
			this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
			// 
			// bindProperty
			// 
			this.bindProperty.AllowNew = false;
			// 
			// frmDesignForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(289, 432);
			this.Controls.Add(this.atPanel1);
			this.Controls.Add(this.cbControlName);
			this.Controls.Add(this.dgProperties);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			this.Name = "frmDesignForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Design Form";
			this.Load += new System.EventHandler(this.frmDesignForm_Load);
			((System.ComponentModel.ISupportInitialize)(this.dgProperties)).EndInit();
			this.atPanel1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.bindProperty)).EndInit();
			this.ResumeLayout(false);

        }

        #endregion

        private UserControls.atGridView dgProperties;
        private UserControls.ComboBoxExt cbControlName;
        private UserControls.atButton btnClose;
        private UserControls.atPanel atPanel1;
        private System.Windows.Forms.BindingSource bindProperty;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_fieldname;
        private System.Windows.Forms.DataGridViewTextBoxColumn Value;
        private UserControls.atButton btnReset;
    }
}