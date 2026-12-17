namespace RMS.Forms
{
    partial class MastersView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MastersView));
            this.pnlheader = new System.Windows.Forms.Panel();
            this.lbluser = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.flowpanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnFloorCreation = new System.Windows.Forms.Button();
            this.btnTable = new System.Windows.Forms.Button();
            this.btnWaiter = new System.Windows.Forms.Button();
            this.btnDeliveryman = new System.Windows.Forms.Button();
            this.btnModifiers = new System.Windows.Forms.Button();
            this.pnlheader.SuspendLayout();
            this.flowpanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlheader
            // 
            this.pnlheader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.pnlheader.Controls.Add(this.lbluser);
            this.pnlheader.Controls.Add(this.btnClose);
            this.pnlheader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlheader.Location = new System.Drawing.Point(0, 0);
            this.pnlheader.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlheader.Name = "pnlheader";
            this.pnlheader.Size = new System.Drawing.Size(218, 46);
            this.pnlheader.TabIndex = 144;
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.Font = new System.Drawing.Font("Open Sans", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbluser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lbluser.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbluser.Location = new System.Drawing.Point(12, 9);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(87, 26);
            this.lbluser.TabIndex = 133;
            this.lbluser.Text = "Masters";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(48)))), ((int)(((byte)(65)))));
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Transparent;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Crimson;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnClose.Location = new System.Drawing.Point(172, 3);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(43, 41);
            this.btnClose.TabIndex = 132;
            this.btnClose.TabStop = false;
            this.btnClose.Text = "x";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // flowpanel
            // 
            this.flowpanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowpanel.Controls.Add(this.btnFloorCreation);
            this.flowpanel.Controls.Add(this.btnTable);
            this.flowpanel.Controls.Add(this.btnWaiter);
            this.flowpanel.Controls.Add(this.btnDeliveryman);
            this.flowpanel.Controls.Add(this.btnModifiers);
            this.flowpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowpanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowpanel.Location = new System.Drawing.Point(0, 46);
            this.flowpanel.Name = "flowpanel";
            this.flowpanel.Size = new System.Drawing.Size(218, 263);
            this.flowpanel.TabIndex = 145;
            this.flowpanel.Paint += new System.Windows.Forms.PaintEventHandler(this.flowpanel_Paint);
            // 
            // btnFloorCreation
            // 
            this.btnFloorCreation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnFloorCreation.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnFloorCreation.FlatAppearance.BorderSize = 0;
            this.btnFloorCreation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFloorCreation.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnFloorCreation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnFloorCreation.Image = ((System.Drawing.Image)(resources.GetObject("btnFloorCreation.Image")));
            this.btnFloorCreation.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFloorCreation.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnFloorCreation.Location = new System.Drawing.Point(3, 3);
            this.btnFloorCreation.Name = "btnFloorCreation";
            this.btnFloorCreation.Size = new System.Drawing.Size(206, 42);
            this.btnFloorCreation.TabIndex = 4;
            this.btnFloorCreation.Text = "Floor";
            this.btnFloorCreation.UseVisualStyleBackColor = false;
            this.btnFloorCreation.Click += new System.EventHandler(this.btnFloorCreation_Click);
            // 
            // btnTable
            // 
            this.btnTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnTable.FlatAppearance.BorderSize = 0;
            this.btnTable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTable.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnTable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnTable.Image = ((System.Drawing.Image)(resources.GetObject("btnTable.Image")));
            this.btnTable.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTable.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnTable.Location = new System.Drawing.Point(3, 51);
            this.btnTable.Name = "btnTable";
            this.btnTable.Size = new System.Drawing.Size(206, 42);
            this.btnTable.TabIndex = 5;
            this.btnTable.Text = "Table";
            this.btnTable.UseVisualStyleBackColor = false;
            this.btnTable.Click += new System.EventHandler(this.btnTable_Click);
            // 
            // btnWaiter
            // 
            this.btnWaiter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnWaiter.FlatAppearance.BorderSize = 0;
            this.btnWaiter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWaiter.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnWaiter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnWaiter.Image = ((System.Drawing.Image)(resources.GetObject("btnWaiter.Image")));
            this.btnWaiter.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnWaiter.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnWaiter.Location = new System.Drawing.Point(3, 99);
            this.btnWaiter.Name = "btnWaiter";
            this.btnWaiter.Size = new System.Drawing.Size(206, 42);
            this.btnWaiter.TabIndex = 6;
            this.btnWaiter.Text = "Waiter";
            this.btnWaiter.UseVisualStyleBackColor = false;
            this.btnWaiter.Click += new System.EventHandler(this.btnWaiter_Click);
            // 
            // btnDeliveryman
            // 
            this.btnDeliveryman.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnDeliveryman.FlatAppearance.BorderSize = 0;
            this.btnDeliveryman.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeliveryman.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnDeliveryman.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnDeliveryman.Image = ((System.Drawing.Image)(resources.GetObject("btnDeliveryman.Image")));
            this.btnDeliveryman.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeliveryman.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnDeliveryman.Location = new System.Drawing.Point(3, 147);
            this.btnDeliveryman.Name = "btnDeliveryman";
            this.btnDeliveryman.Size = new System.Drawing.Size(206, 42);
            this.btnDeliveryman.TabIndex = 7;
            this.btnDeliveryman.Text = "Delivery Man";
            this.btnDeliveryman.UseVisualStyleBackColor = false;
            this.btnDeliveryman.Click += new System.EventHandler(this.btnDeliveryman_Click);
            // 
            // btnModifiers
            // 
            this.btnModifiers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(77)))), ((int)(((byte)(125)))));
            this.btnModifiers.FlatAppearance.BorderSize = 0;
            this.btnModifiers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifiers.Font = new System.Drawing.Font("Open Sans", 13F);
            this.btnModifiers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(245)))), ((int)(((byte)(188)))));
            this.btnModifiers.Image = ((System.Drawing.Image)(resources.GetObject("btnModifiers.Image")));
            this.btnModifiers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnModifiers.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.btnModifiers.Location = new System.Drawing.Point(3, 195);
            this.btnModifiers.Name = "btnModifiers";
            this.btnModifiers.Size = new System.Drawing.Size(206, 42);
            this.btnModifiers.TabIndex = 8;
            this.btnModifiers.Text = "Modifiers";
            this.btnModifiers.UseVisualStyleBackColor = false;
            this.btnModifiers.Click += new System.EventHandler(this.btnModifiers_Click);
            // 
            // MastersView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(218, 309);
            this.Controls.Add(this.flowpanel);
            this.Controls.Add(this.pnlheader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "MastersView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Masters ";
            this.pnlheader.ResumeLayout(false);
            this.pnlheader.PerformLayout();
            this.flowpanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlheader;
        private System.Windows.Forms.Label lbluser;
        public System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.FlowLayoutPanel flowpanel;
        private System.Windows.Forms.Button btnFloorCreation;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Button btnWaiter;
        private System.Windows.Forms.Button btnDeliveryman;
        private System.Windows.Forms.Button btnModifiers;
    }
}