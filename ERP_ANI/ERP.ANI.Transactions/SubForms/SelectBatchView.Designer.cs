namespace atACC.ANI.Transactions.SubForms
{
    partial class SelectBatchView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectBatchView));
            this.lstBatches = new atACCFramework.UserControls.atListView();
            this.hdrid = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrPrate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrSrate = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.hdrStock = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.lblPCodeName = new System.Windows.Forms.Label();
            this.txtItem = new atACCFramework.UserControls.TextBoxExt();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.SuspendLayout();
            // 
            // lstBatches
            // 
            resources.ApplyResources(this.lstBatches, "lstBatches");
            this.lstBatches.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.lstBatches.BackColor = System.Drawing.Color.White;
            this.lstBatches.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstBatches.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.hdrid,
            this.hdrPrate,
            this.hdrSrate,
            this.hdrStock});
            this.lstBatches.FullRowSelect = true;
            this.lstBatches.GridLines = true;
            this.lstBatches.HideSelection = false;
            this.lstBatches.Name = "lstBatches";
            this.lstBatches.ShowItemToolTips = true;
            this.lstBatches.UseCompatibleStateImageBehavior = false;
            this.lstBatches.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstBatches_MouseDoubleClick);
            // 
            // hdrid
            // 
            resources.ApplyResources(this.hdrid, "hdrid");
            // 
            // hdrPrate
            // 
            resources.ApplyResources(this.hdrPrate, "hdrPrate");
            // 
            // hdrSrate
            // 
            resources.ApplyResources(this.hdrSrate, "hdrSrate");
            // 
            // hdrStock
            // 
            resources.ApplyResources(this.hdrStock, "hdrStock");
            // 
            // lblPCodeName
            // 
            resources.ApplyResources(this.lblPCodeName, "lblPCodeName");
            this.lblPCodeName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.lblPCodeName.ForeColor = System.Drawing.Color.White;
            this.lblPCodeName.Name = "lblPCodeName";
            // 
            // txtItem
            // 
            resources.ApplyResources(this.txtItem, "txtItem");
            this.txtItem.BackColor = System.Drawing.SystemColors.Window;
            this.txtItem.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtItem.Format = null;
            this.txtItem.isAllowNegative = false;
            this.txtItem.isAllowSpecialChar = false;
            this.txtItem.isNumeric = false;
            this.txtItem.isTouchable = false;
            this.txtItem.Name = "txtItem";
            this.txtItem.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtItem.TextChanged += new System.EventHandler(this.txtItem_TextChanged);
            this.txtItem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtItem_KeyDown);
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
            // btnSeperator2
            // 
            resources.ApplyResources(this.btnSeperator2, "btnSeperator2");
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            resources.ApplyResources(this.lblHeading, "lblHeading");
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            // 
            // SelectBatchView
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Controls.Add(this.txtItem);
            this.Controls.Add(this.lblPCodeName);
            this.Controls.Add(this.lstBatches);
            this.KeyPreview = true;
            this.Name = "SelectBatchView";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.SelectBatchView_FormClosed);
            this.Shown += new System.EventHandler(this.SelectBatchView_Shown);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SelectBatchView_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private atACCFramework.UserControls.atListView lstBatches;
        private System.Windows.Forms.ColumnHeader hdrid;
        private System.Windows.Forms.ColumnHeader hdrPrate;
        private System.Windows.Forms.ColumnHeader hdrSrate;
        private System.Windows.Forms.Label lblPCodeName;
        private System.Windows.Forms.ColumnHeader hdrStock;
        private atACCFramework.UserControls.TextBoxExt txtItem;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
    }
}