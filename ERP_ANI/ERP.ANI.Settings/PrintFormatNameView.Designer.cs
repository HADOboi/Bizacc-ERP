namespace atACC.ANI.Settings
{
    partial class PrintFormatNameView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgPrintFormatName = new atACCFramework.UserControls.atGridView();
            this.Col_id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Col_FormatName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bindPrintFormat = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPrintFormatName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPrintFormat)).BeginInit();
            this.SuspendLayout();
            // 
            // dgPrintFormatName
            // 
            this.dgPrintFormatName.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgPrintFormatName.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgPrintFormatName.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgPrintFormatName.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPrintFormatName.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgPrintFormatName.ColumnHeadersHeight = 40;
            this.dgPrintFormatName.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgPrintFormatName.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Col_id,
            this.Col_FormatName});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgPrintFormatName.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgPrintFormatName.EnableHeadersVisualStyles = false;
            this.dgPrintFormatName.EnterKeyNavigation = false;
            this.dgPrintFormatName.LastKey = System.Windows.Forms.Keys.None;
            this.dgPrintFormatName.Location = new System.Drawing.Point(12, 44);
            this.dgPrintFormatName.Name = "dgPrintFormatName";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgPrintFormatName.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgPrintFormatName.sGridID = null;
            this.dgPrintFormatName.Size = new System.Drawing.Size(416, 424);
            this.dgPrintFormatName.TabIndex = 4;
            // 
            // Col_id
            // 
            this.Col_id.DataPropertyName = "id";
            this.Col_id.FillWeight = 50F;
            this.Col_id.HeaderText = "No";
            this.Col_id.Name = "Col_id";
            this.Col_id.ReadOnly = true;
            // 
            // Col_FormatName
            // 
            this.Col_FormatName.DataPropertyName = "FormatName";
            this.Col_FormatName.HeaderText = "Name";
            this.Col_FormatName.Name = "Col_FormatName";
            // 
            // PrintFormatNameView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 517);
            this.Controls.Add(this.dgPrintFormatName);
            this.Name = "PrintFormatNameView";
            this.NewRecord = true;
            this.Text = "Print Format Names";
            this.atOkClick += new atACCFramework.BaseClasses.OKClickEventHandler(this.PrintFormatNameView_atOkClick);
            this.Controls.SetChildIndex(this.dgPrintFormatName, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errProvider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgPrintFormatName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindPrintFormat)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atGridView dgPrintFormatName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Col_FormatName;
        private System.Windows.Forms.BindingSource bindPrintFormat;
    }
}