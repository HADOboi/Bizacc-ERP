namespace atACC.HTL.UI
{
    partial class RoomHistoryView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblRoomNo = new atACCFramework.UserControls.atLabel();
            this.dg = new System.Windows.Forms.DataGridView();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.atLabel1 = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.colVoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colParticulars = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dg)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRoomNo
            // 
            this.lblRoomNo.BackColor = System.Drawing.Color.Transparent;
            this.lblRoomNo.Editable = false;
            this.lblRoomNo.Edited = false;
            this.lblRoomNo.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomNo.ForeColor = System.Drawing.Color.Black;
            this.lblRoomNo.Location = new System.Drawing.Point(176, 9);
            this.lblRoomNo.Name = "lblRoomNo";
            this.lblRoomNo.RequiredField = false;
            this.lblRoomNo.Size = new System.Drawing.Size(173, 29);
            this.lblRoomNo.TabIndex = 3;
            this.lblRoomNo.Text = "RoomNo";
            // 
            // dg
            // 
            this.dg.AllowUserToAddRows = false;
            this.dg.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dg.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.DarkBlue;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dg.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dg.ColumnHeadersHeight = 30;
            this.dg.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dg.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colVoucherDate,
            this.colTime,
            this.colType,
            this.colVoucherNo,
            this.colParticulars});
            this.dg.EnableHeadersVisualStyles = false;
            this.dg.Location = new System.Drawing.Point(12, 41);
            this.dg.Name = "dg";
            this.dg.RowHeadersVisible = false;
            this.dg.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dg.Size = new System.Drawing.Size(776, 397);
            this.dg.TabIndex = 4;
            // 
            // atLabel1
            // 
            this.atLabel1.BackColor = System.Drawing.Color.Transparent;
            this.atLabel1.Editable = false;
            this.atLabel1.Edited = false;
            this.atLabel1.Font = new System.Drawing.Font("Open Sans", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.atLabel1.ForeColor = System.Drawing.Color.Black;
            this.atLabel1.Location = new System.Drawing.Point(12, 9);
            this.atLabel1.Name = "atLabel1";
            this.atLabel1.RequiredField = false;
            this.atLabel1.Size = new System.Drawing.Size(159, 29);
            this.atLabel1.TabIndex = 5;
            this.atLabel1.Text = "Room History : ";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(769, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 14;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // colVoucherDate
            // 
            this.colVoucherDate.DataPropertyName = "VoucherDate";
            dataGridViewCellStyle2.Format = "dd-MM-yyyy";
            this.colVoucherDate.DefaultCellStyle = dataGridViewCellStyle2;
            this.colVoucherDate.HeaderText = "Date";
            this.colVoucherDate.Name = "colVoucherDate";
            // 
            // colTime
            // 
            this.colTime.DataPropertyName = "VoucherDate";
            dataGridViewCellStyle3.Format = "hh:mm tt";
            this.colTime.DefaultCellStyle = dataGridViewCellStyle3;
            this.colTime.HeaderText = "Time";
            this.colTime.Name = "colTime";
            // 
            // colType
            // 
            this.colType.DataPropertyName = "Type";
            this.colType.FillWeight = 200F;
            this.colType.HeaderText = "Action";
            this.colType.Name = "colType";
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "VoucherNo";
            this.colVoucherNo.FillWeight = 200F;
            this.colVoucherNo.HeaderText = "VoucherNo";
            this.colVoucherNo.Name = "colVoucherNo";
            // 
            // colParticulars
            // 
            this.colParticulars.DataPropertyName = "Particulars";
            this.colParticulars.FillWeight = 400F;
            this.colParticulars.HeaderText = "Particulars";
            this.colParticulars.Name = "colParticulars";
            // 
            // RoomHistoryView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.atLabel1);
            this.Controls.Add(this.dg);
            this.Controls.Add(this.lblRoomNo);
            this.Name = "RoomHistoryView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Room History";
            this.Load += new System.EventHandler(this.RoomHistoryView_Load);
            this.Shown += new System.EventHandler(this.RoomHistoryView_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dg)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private atACCFramework.UserControls.atLabel lblRoomNo;
        private System.Windows.Forms.DataGridView dg;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private atACCFramework.UserControls.atLabel atLabel1;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colParticulars;
    }
}