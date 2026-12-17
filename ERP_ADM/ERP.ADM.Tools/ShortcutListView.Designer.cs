namespace atACC.ADM.Tools
{
    partial class ShortcutListView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShortcutListView));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.dgShortcut = new atACCFramework.UserControls.atGridView();
            this.ColShortcut = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDescription = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlgridcontain = new atACCFramework.UserControls.atPanel();
            this.lblCategory = new atACCFramework.UserControls.atLabel();
            this.txtSearch = new atACCFramework.UserControls.TextBoxExt();
            this.cmbSearchCategory = new atACCFramework.UserControls.ComboBoxExt();
            this.btnClose = new atACCFramework.UserControls.atButton();
            this.btnClose1 = new System.Windows.Forms.Button();
            this.imgSearch = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgShortcut)).BeginInit();
            this.pnlgridcontain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.imgSearch)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // dgShortcut
            // 
            resources.ApplyResources(this.dgShortcut, "dgShortcut");
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgShortcut.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9.75F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgShortcut.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgShortcut.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColShortcut,
            this.ColDescription});
            this.dgShortcut.EnableHeadersVisualStyles = false;
            this.dgShortcut.EnterKeyNavigation = false;
            this.dgShortcut.LastKey = System.Windows.Forms.Keys.None;
            this.dgShortcut.Name = "dgShortcut";
            this.dgShortcut.ReadOnly = true;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dgShortcut.RowsDefaultCellStyle = dataGridViewCellStyle6;
            // 
            // ColShortcut
            // 
            this.ColShortcut.DataPropertyName = "Shortcut";
            resources.ApplyResources(this.ColShortcut, "ColShortcut");
            this.ColShortcut.Name = "ColShortcut";
            this.ColShortcut.ReadOnly = true;
            // 
            // ColDescription
            // 
            this.ColDescription.DataPropertyName = "Description";
            resources.ApplyResources(this.ColDescription, "ColDescription");
            this.ColDescription.Name = "ColDescription";
            this.ColDescription.ReadOnly = true;
            // 
            // pnlgridcontain
            // 
            resources.ApplyResources(this.pnlgridcontain, "pnlgridcontain");
            this.pnlgridcontain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlgridcontain.Controls.Add(this.dgShortcut);
            this.pnlgridcontain.Name = "pnlgridcontain";
            // 
            // lblCategory
            // 
            resources.ApplyResources(this.lblCategory, "lblCategory");
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.RequiredField = false;
            // 
            // txtSearch
            // 
            resources.ApplyResources(this.txtSearch, "txtSearch");
            this.txtSearch.BackColor = System.Drawing.SystemColors.Window;
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSearch.Format = null;
            this.txtSearch.isAllowNegative = false;
            this.txtSearch.isAllowSpecialChar = false;
            this.txtSearch.isNumbersOnly = false;
            this.txtSearch.isNumeric = false;
            this.txtSearch.isTouchable = false;
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.TabStop = false;
            this.txtSearch.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            this.txtSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyUp);
            // 
            // cmbSearchCategory
            // 
            resources.ApplyResources(this.cmbSearchCategory, "cmbSearchCategory");
            this.cmbSearchCategory.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbSearchCategory.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbSearchCategory.DropDownHeight = 300;
            this.cmbSearchCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSearchCategory.FormattingEnabled = true;
            this.cmbSearchCategory.Name = "cmbSearchCategory";
            this.cmbSearchCategory.SelectedIndexChanged += new System.EventHandler(this.cmbSearchCategory_SelectedIndexChanged);
            // 
            // btnClose
            // 
            resources.ApplyResources(this.btnClose, "btnClose");
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Name = "btnClose";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnClose1
            // 
            resources.ApplyResources(this.btnClose1, "btnClose1");
            this.btnClose1.FlatAppearance.BorderSize = 0;
            this.btnClose1.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose1.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose1.Name = "btnClose1";
            this.btnClose1.UseVisualStyleBackColor = true;
            this.btnClose1.Click += new System.EventHandler(this.btnClose1_Click);
            this.btnClose1.MouseEnter += new System.EventHandler(this.btnClose1_MouseEnter);
            this.btnClose1.MouseLeave += new System.EventHandler(this.btnClose1_MouseLeave);
            // 
            // imgSearch
            // 
            resources.ApplyResources(this.imgSearch, "imgSearch");
            this.imgSearch.Name = "imgSearch";
            this.imgSearch.TabStop = false;
            // 
            // ShortcutListView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.imgSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cmbSearchCategory);
            this.Controls.Add(this.pnlgridcontain);
            this.Controls.Add(this.lblHeading);
            this.Name = "ShortcutListView";
            this.Load += new System.EventHandler(this.ShortcutListView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ShortcutListView_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.dgShortcut)).EndInit();
            this.pnlgridcontain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.imgSearch)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblHeading;
        private atACCFramework.UserControls.atGridView dgShortcut;
        private atACCFramework.UserControls.atPanel pnlgridcontain;
        private atACCFramework.UserControls.atLabel lblCategory;
        private System.Windows.Forms.PictureBox imgSearch;
        private atACCFramework.UserControls.TextBoxExt txtSearch;
        private atACCFramework.UserControls.ComboBoxExt cmbSearchCategory;
        private atACCFramework.UserControls.atButton btnClose;
        private System.Windows.Forms.Button btnClose1;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColShortcut;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDescription;
    }
}