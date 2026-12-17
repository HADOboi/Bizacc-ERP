namespace atACC.HTL.Transactions.Sub_Forms
{
    partial class AllocateRoomAndHalls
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
            this.btnSeperator2 = new System.Windows.Forms.Button();
            this.lblHeading = new atACCFramework.UserControls.atLabel();
            this.btnClose = new System.Windows.Forms.Button();
            this.cmbRoomTypes = new atACCFramework.UserControls.ComboBoxExt();
            this.lblRoomTypes = new atACCFramework.UserControls.atLabel();
            this.txtNoOfRooms = new atACCFramework.UserControls.TextBoxExt();
            this.lblNoOfRoom = new atACCFramework.UserControls.atLabel();
            this.btnCancel = new atACCFramework.UserControls.atButton();
            this.btnOK = new atACCFramework.UserControls.atButton();
            this.cmbHallTypes = new atACCFramework.UserControls.ComboBoxExt();
            this.txtNoOfHalls = new atACCFramework.UserControls.TextBoxExt();
            this.lblHallTypes = new atACCFramework.UserControls.atLabel();
            this.lblNoOfHalls = new atACCFramework.UserControls.atLabel();
            this.SuspendLayout();
            // 
            // btnSeperator2
            // 
            this.btnSeperator2.BackColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderColor = System.Drawing.Color.LightGray;
            this.btnSeperator2.FlatAppearance.BorderSize = 0;
            this.btnSeperator2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeperator2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnSeperator2.Location = new System.Drawing.Point(1, 40);
            this.btnSeperator2.Name = "btnSeperator2";
            this.btnSeperator2.Size = new System.Drawing.Size(219, 1);
            this.btnSeperator2.TabIndex = 14;
            this.btnSeperator2.UseVisualStyleBackColor = false;
            // 
            // lblHeading
            // 
            this.lblHeading.AutoSize = true;
            this.lblHeading.Font = new System.Drawing.Font("Open Sans", 14.25F);
            this.lblHeading.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblHeading.Location = new System.Drawing.Point(10, 10);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.RequiredField = false;
            this.lblHeading.Size = new System.Drawing.Size(201, 26);
            this.lblHeading.TabIndex = 13;
            this.lblHeading.Text = "Allocate Room / Halls";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 14F);
            this.btnClose.ForeColor = System.Drawing.Color.DarkGray;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(361, 1);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(28, 34);
            this.btnClose.TabIndex = 15;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            this.btnClose.MouseEnter += new System.EventHandler(this.btnClose_MouseEnter);
            this.btnClose.MouseLeave += new System.EventHandler(this.btnClose_MouseLeave);
            // 
            // cmbRoomTypes
            // 
            this.cmbRoomTypes.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbRoomTypes.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbRoomTypes.DropDownHeight = 300;
            this.cmbRoomTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRoomTypes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRoomTypes.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbRoomTypes.FormattingEnabled = true;
            this.cmbRoomTypes.IntegralHeight = false;
            this.cmbRoomTypes.Location = new System.Drawing.Point(163, 60);
            this.cmbRoomTypes.Name = "cmbRoomTypes";
            this.cmbRoomTypes.Size = new System.Drawing.Size(200, 26);
            this.cmbRoomTypes.TabIndex = 0;
            // 
            // lblRoomTypes
            // 
            this.lblRoomTypes.AutoSize = true;
            this.lblRoomTypes.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRoomTypes.Location = new System.Drawing.Point(75, 63);
            this.lblRoomTypes.Name = "lblRoomTypes";
            this.lblRoomTypes.RequiredField = false;
            this.lblRoomTypes.Size = new System.Drawing.Size(82, 18);
            this.lblRoomTypes.TabIndex = 17;
            this.lblRoomTypes.Text = "Room Type :";
            // 
            // txtNoOfRooms
            // 
            this.txtNoOfRooms.BackColor = System.Drawing.SystemColors.Window;
            this.txtNoOfRooms.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoOfRooms.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfRooms.Format = null;
            this.txtNoOfRooms.isAllowNegative = false;
            this.txtNoOfRooms.isAllowSpecialChar = false;
            this.txtNoOfRooms.isNumbersOnly = true;
            this.txtNoOfRooms.isNumeric = false;
            this.txtNoOfRooms.isTouchable = false;
            this.txtNoOfRooms.Location = new System.Drawing.Point(163, 95);
            this.txtNoOfRooms.Name = "txtNoOfRooms";
            this.txtNoOfRooms.Size = new System.Drawing.Size(200, 18);
            this.txtNoOfRooms.TabIndex = 1;
            this.txtNoOfRooms.Text = "0";
            this.txtNoOfRooms.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtNoOfRooms.WaterMark = null;
            // 
            // lblNoOfRoom
            // 
            this.lblNoOfRoom.AutoSize = true;
            this.lblNoOfRoom.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfRoom.Location = new System.Drawing.Point(62, 95);
            this.lblNoOfRoom.Name = "lblNoOfRoom";
            this.lblNoOfRoom.RequiredField = false;
            this.lblNoOfRoom.Size = new System.Drawing.Size(95, 18);
            this.lblNoOfRoom.TabIndex = 19;
            this.lblNoOfRoom.Text = "No. of Rooms :";
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnCancel.Location = new System.Drawing.Point(285, 225);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(93, 35);
            this.btnCancel.TabIndex = 21;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnOK.FlatAppearance.BorderSize = 0;
            this.btnOK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOK.Font = new System.Drawing.Font("Open Sans SemiBold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnOK.Location = new System.Drawing.Point(188, 225);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(93, 35);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "&OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // cmbHallTypes
            // 
            this.cmbHallTypes.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cmbHallTypes.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cmbHallTypes.DropDownHeight = 300;
            this.cmbHallTypes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHallTypes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbHallTypes.Font = new System.Drawing.Font("Open Sans", 9.75F);
            this.cmbHallTypes.FormattingEnabled = true;
            this.cmbHallTypes.IntegralHeight = false;
            this.cmbHallTypes.Location = new System.Drawing.Point(163, 141);
            this.cmbHallTypes.Name = "cmbHallTypes";
            this.cmbHallTypes.Size = new System.Drawing.Size(200, 26);
            this.cmbHallTypes.TabIndex = 2;
            // 
            // txtNoOfHalls
            // 
            this.txtNoOfHalls.BackColor = System.Drawing.SystemColors.Window;
            this.txtNoOfHalls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoOfHalls.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNoOfHalls.Format = null;
            this.txtNoOfHalls.isAllowNegative = false;
            this.txtNoOfHalls.isAllowSpecialChar = false;
            this.txtNoOfHalls.isNumbersOnly = true;
            this.txtNoOfHalls.isNumeric = false;
            this.txtNoOfHalls.isTouchable = false;
            this.txtNoOfHalls.Location = new System.Drawing.Point(163, 175);
            this.txtNoOfHalls.Name = "txtNoOfHalls";
            this.txtNoOfHalls.Size = new System.Drawing.Size(200, 18);
            this.txtNoOfHalls.TabIndex = 3;
            this.txtNoOfHalls.Text = "0";
            this.txtNoOfHalls.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtNoOfHalls.WaterMark = null;
            // 
            // lblHallTypes
            // 
            this.lblHallTypes.AutoSize = true;
            this.lblHallTypes.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHallTypes.Location = new System.Drawing.Point(88, 144);
            this.lblHallTypes.Name = "lblHallTypes";
            this.lblHallTypes.RequiredField = false;
            this.lblHallTypes.Size = new System.Drawing.Size(69, 18);
            this.lblHallTypes.TabIndex = 24;
            this.lblHallTypes.Text = "Hall Type :";
            // 
            // lblNoOfHalls
            // 
            this.lblNoOfHalls.AutoSize = true;
            this.lblNoOfHalls.Font = new System.Drawing.Font("Open Sans", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNoOfHalls.Location = new System.Drawing.Point(75, 175);
            this.lblNoOfHalls.Name = "lblNoOfHalls";
            this.lblNoOfHalls.RequiredField = false;
            this.lblNoOfHalls.Size = new System.Drawing.Size(82, 18);
            this.lblNoOfHalls.TabIndex = 25;
            this.lblNoOfHalls.Text = "No. of Halls :";
            // 
            // AllocateRoomAndHalls
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 272);
            this.Controls.Add(this.lblNoOfHalls);
            this.Controls.Add(this.lblHallTypes);
            this.Controls.Add(this.txtNoOfHalls);
            this.Controls.Add(this.cmbHallTypes);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.lblNoOfRoom);
            this.Controls.Add(this.txtNoOfRooms);
            this.Controls.Add(this.lblRoomTypes);
            this.Controls.Add(this.cmbRoomTypes);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSeperator2);
            this.Controls.Add(this.lblHeading);
            this.Name = "AllocateRoomAndHalls";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AllocateRoomAndHalls";
            this.Load += new System.EventHandler(this.AllocateRoomAndHalls_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSeperator2;
        private atACCFramework.UserControls.atLabel lblHeading;
        private System.Windows.Forms.Button btnClose;
        private atACCFramework.UserControls.ComboBoxExt cmbRoomTypes;
        private atACCFramework.UserControls.atLabel lblRoomTypes;
        private atACCFramework.UserControls.TextBoxExt txtNoOfRooms;
        private atACCFramework.UserControls.atLabel lblNoOfRoom;
        private atACCFramework.UserControls.atButton btnCancel;
        private atACCFramework.UserControls.atButton btnOK;
        private atACCFramework.UserControls.ComboBoxExt cmbHallTypes;
        private atACCFramework.UserControls.TextBoxExt txtNoOfHalls;
        private atACCFramework.UserControls.atLabel lblHallTypes;
        private atACCFramework.UserControls.atLabel lblNoOfHalls;
    }
}