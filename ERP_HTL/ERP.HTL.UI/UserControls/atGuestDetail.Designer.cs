namespace atACC.HTL.UI.UserControls
{
    partial class atGuestDetail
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(atGuestDetail));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgDetails = new System.Windows.Forms.DataGridView();
            this.atgradPanel = new atACCFramework.UserControls.atGradientPanel();
            this.lblUsrCap = new System.Windows.Forms.Label();
            this.pnlMain = new atACCFramework.UserControls.atPanel();
            this.ColId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVoucherNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVoucherDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColGuest = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColContactPerson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColTelephone = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColMobile = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPreferences = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColArrivalDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColDepartureDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColNoofDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColActiveDays = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRoomType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAdult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColChild = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColOpeningBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCheckInGrandTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRMS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColRoomService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColLaundry = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColAdvance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColPayment = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).BeginInit();
            this.atgradPanel.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgDetails
            // 
            this.dgDetails.AllowUserToAddRows = false;
            this.dgDetails.AllowUserToDeleteRows = false;
            this.dgDetails.AllowUserToResizeColumns = false;
            this.dgDetails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Open Sans", 9F);
            this.dgDetails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            resources.ApplyResources(this.dgDetails, "dgDetails");
            this.dgDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgDetails.BackgroundColor = System.Drawing.Color.White;
            this.dgDetails.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ColId,
            this.colVoucherNo,
            this.ColVoucherDate,
            this.ColGuest,
            this.ColContactPerson,
            this.ColTelephone,
            this.ColMobile,
            this.ColVehicleNo,
            this.ColPreferences,
            this.ColArrivalDate,
            this.ColDepartureDate,
            this.ColNoofDays,
            this.ColActiveDays,
            this.ColRoomType,
            this.ColRoom,
            this.ColRate,
            this.ColAdult,
            this.ColChild,
            this.ColOpeningBalance,
            this.ColCheckInGrandTotal,
            this.ColRMS,
            this.ColRoomService,
            this.ColLaundry,
            this.ColAdvance,
            this.ColPayment,
            this.ColBalance});
            this.dgDetails.Name = "dgDetails";
            this.dgDetails.RowHeadersVisible = false;
            // 
            // atgradPanel
            // 
            this.atgradPanel.AllowMultiSelect = false;
            this.atgradPanel.Angle = 110F;
            this.atgradPanel.BackColor = System.Drawing.Color.SteelBlue;
            this.atgradPanel.BottomColor = System.Drawing.Color.SandyBrown;
            this.atgradPanel.Controls.Add(this.lblUsrCap);
            this.atgradPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            resources.ApplyResources(this.atgradPanel, "atgradPanel");
            this.atgradPanel.Name = "atgradPanel";
            this.atgradPanel.Selected = false;
            this.atgradPanel.TextAdjestmentHeight = 0;
            this.atgradPanel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.atgradPanel.TopColor = System.Drawing.Color.DarkViolet;
            // 
            // lblUsrCap
            // 
            resources.ApplyResources(this.lblUsrCap, "lblUsrCap");
            this.lblUsrCap.BackColor = System.Drawing.Color.Transparent;
            this.lblUsrCap.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblUsrCap.ForeColor = System.Drawing.Color.White;
            this.lblUsrCap.Name = "lblUsrCap";
            // 
            // pnlMain
            // 
            this.pnlMain.BackColor = System.Drawing.SystemColors.Window;
            this.pnlMain.Controls.Add(this.dgDetails);
            resources.ApplyResources(this.pnlMain, "pnlMain");
            this.pnlMain.Name = "pnlMain";
            // 
            // ColId
            // 
            this.ColId.DataPropertyName = "id";
            resources.ApplyResources(this.ColId, "ColId");
            this.ColId.Name = "ColId";
            // 
            // colVoucherNo
            // 
            this.colVoucherNo.DataPropertyName = "VoucherNo";
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Open Sans", 9F);
            this.colVoucherNo.DefaultCellStyle = dataGridViewCellStyle2;
            this.colVoucherNo.FillWeight = 80F;
            resources.ApplyResources(this.colVoucherNo, "colVoucherNo");
            this.colVoucherNo.Name = "colVoucherNo";
            this.colVoucherNo.ReadOnly = true;
            // 
            // ColVoucherDate
            // 
            this.ColVoucherDate.DataPropertyName = "VoucherDate";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Open Sans", 9F);
            this.ColVoucherDate.DefaultCellStyle = dataGridViewCellStyle3;
            this.ColVoucherDate.FillWeight = 80F;
            resources.ApplyResources(this.ColVoucherDate, "ColVoucherDate");
            this.ColVoucherDate.Name = "ColVoucherDate";
            this.ColVoucherDate.ReadOnly = true;
            // 
            // ColGuest
            // 
            this.ColGuest.DataPropertyName = "Guest";
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Open Sans", 9F);
            this.ColGuest.DefaultCellStyle = dataGridViewCellStyle4;
            this.ColGuest.FillWeight = 125F;
            resources.ApplyResources(this.ColGuest, "ColGuest");
            this.ColGuest.Name = "ColGuest";
            this.ColGuest.ReadOnly = true;
            // 
            // ColContactPerson
            // 
            this.ColContactPerson.DataPropertyName = "ContactPerson";
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Open Sans", 9F);
            this.ColContactPerson.DefaultCellStyle = dataGridViewCellStyle5;
            this.ColContactPerson.FillWeight = 125F;
            resources.ApplyResources(this.ColContactPerson, "ColContactPerson");
            this.ColContactPerson.Name = "ColContactPerson";
            this.ColContactPerson.ReadOnly = true;
            // 
            // ColTelephone
            // 
            this.ColTelephone.DataPropertyName = "Telephone";
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Open Sans", 9F);
            this.ColTelephone.DefaultCellStyle = dataGridViewCellStyle6;
            this.ColTelephone.FillWeight = 80F;
            resources.ApplyResources(this.ColTelephone, "ColTelephone");
            this.ColTelephone.Name = "ColTelephone";
            this.ColTelephone.ReadOnly = true;
            // 
            // ColMobile
            // 
            this.ColMobile.DataPropertyName = "Mobile";
            this.ColMobile.FillWeight = 80F;
            resources.ApplyResources(this.ColMobile, "ColMobile");
            this.ColMobile.Name = "ColMobile";
            this.ColMobile.ReadOnly = true;
            // 
            // ColVehicleNo
            // 
            this.ColVehicleNo.DataPropertyName = "VehicleNo";
            this.ColVehicleNo.FillWeight = 80F;
            resources.ApplyResources(this.ColVehicleNo, "ColVehicleNo");
            this.ColVehicleNo.Name = "ColVehicleNo";
            this.ColVehicleNo.ReadOnly = true;
            // 
            // ColPreferences
            // 
            this.ColPreferences.DataPropertyName = "Preferences";
            this.ColPreferences.FillWeight = 80F;
            resources.ApplyResources(this.ColPreferences, "ColPreferences");
            this.ColPreferences.Name = "ColPreferences";
            this.ColPreferences.ReadOnly = true;
            // 
            // ColArrivalDate
            // 
            this.ColArrivalDate.DataPropertyName = "ArrivalDate";
            this.ColArrivalDate.FillWeight = 80F;
            resources.ApplyResources(this.ColArrivalDate, "ColArrivalDate");
            this.ColArrivalDate.Name = "ColArrivalDate";
            this.ColArrivalDate.ReadOnly = true;
            // 
            // ColDepartureDate
            // 
            this.ColDepartureDate.DataPropertyName = "DepartureDate";
            this.ColDepartureDate.FillWeight = 80F;
            resources.ApplyResources(this.ColDepartureDate, "ColDepartureDate");
            this.ColDepartureDate.Name = "ColDepartureDate";
            this.ColDepartureDate.ReadOnly = true;
            // 
            // ColNoofDays
            // 
            this.ColNoofDays.DataPropertyName = "NoofDays";
            this.ColNoofDays.FillWeight = 50F;
            resources.ApplyResources(this.ColNoofDays, "ColNoofDays");
            this.ColNoofDays.Name = "ColNoofDays";
            this.ColNoofDays.ReadOnly = true;
            // 
            // ColActiveDays
            // 
            this.ColActiveDays.DataPropertyName = "ActiveDays";
            this.ColActiveDays.FillWeight = 50F;
            resources.ApplyResources(this.ColActiveDays, "ColActiveDays");
            this.ColActiveDays.Name = "ColActiveDays";
            this.ColActiveDays.ReadOnly = true;
            // 
            // ColRoomType
            // 
            this.ColRoomType.DataPropertyName = "RoomType";
            this.ColRoomType.FillWeight = 80F;
            resources.ApplyResources(this.ColRoomType, "ColRoomType");
            this.ColRoomType.Name = "ColRoomType";
            this.ColRoomType.ReadOnly = true;
            // 
            // ColRoom
            // 
            this.ColRoom.DataPropertyName = "Room";
            this.ColRoom.FillWeight = 50F;
            resources.ApplyResources(this.ColRoom, "ColRoom");
            this.ColRoom.Name = "ColRoom";
            this.ColRoom.ReadOnly = true;
            // 
            // ColRate
            // 
            this.ColRate.DataPropertyName = "Rate";
            this.ColRate.FillWeight = 80F;
            resources.ApplyResources(this.ColRate, "ColRate");
            this.ColRate.Name = "ColRate";
            this.ColRate.ReadOnly = true;
            // 
            // ColAdult
            // 
            this.ColAdult.DataPropertyName = "Adult";
            this.ColAdult.FillWeight = 50F;
            resources.ApplyResources(this.ColAdult, "ColAdult");
            this.ColAdult.Name = "ColAdult";
            this.ColAdult.ReadOnly = true;
            // 
            // ColChild
            // 
            this.ColChild.DataPropertyName = "Child";
            this.ColChild.FillWeight = 50F;
            resources.ApplyResources(this.ColChild, "ColChild");
            this.ColChild.Name = "ColChild";
            this.ColChild.ReadOnly = true;
            // 
            // ColOpeningBalance
            // 
            this.ColOpeningBalance.DataPropertyName = "OpeningBalance";
            this.ColOpeningBalance.FillWeight = 80F;
            resources.ApplyResources(this.ColOpeningBalance, "ColOpeningBalance");
            this.ColOpeningBalance.Name = "ColOpeningBalance";
            this.ColOpeningBalance.ReadOnly = true;
            // 
            // ColCheckInGrandTotal
            // 
            this.ColCheckInGrandTotal.DataPropertyName = "CheckInGrandTotal";
            this.ColCheckInGrandTotal.FillWeight = 80F;
            resources.ApplyResources(this.ColCheckInGrandTotal, "ColCheckInGrandTotal");
            this.ColCheckInGrandTotal.Name = "ColCheckInGrandTotal";
            this.ColCheckInGrandTotal.ReadOnly = true;
            // 
            // ColRMS
            // 
            this.ColRMS.DataPropertyName = "RMS";
            this.ColRMS.FillWeight = 80F;
            resources.ApplyResources(this.ColRMS, "ColRMS");
            this.ColRMS.Name = "ColRMS";
            this.ColRMS.ReadOnly = true;
            // 
            // ColRoomService
            // 
            this.ColRoomService.DataPropertyName = "RoomService";
            this.ColRoomService.FillWeight = 80F;
            resources.ApplyResources(this.ColRoomService, "ColRoomService");
            this.ColRoomService.Name = "ColRoomService";
            this.ColRoomService.ReadOnly = true;
            // 
            // ColLaundry
            // 
            this.ColLaundry.DataPropertyName = "Laundry";
            this.ColLaundry.FillWeight = 80F;
            resources.ApplyResources(this.ColLaundry, "ColLaundry");
            this.ColLaundry.Name = "ColLaundry";
            this.ColLaundry.ReadOnly = true;
            // 
            // ColAdvance
            // 
            this.ColAdvance.DataPropertyName = "Advance";
            this.ColAdvance.FillWeight = 80F;
            resources.ApplyResources(this.ColAdvance, "ColAdvance");
            this.ColAdvance.Name = "ColAdvance";
            this.ColAdvance.ReadOnly = true;
            // 
            // ColPayment
            // 
            this.ColPayment.DataPropertyName = "Payment";
            this.ColPayment.FillWeight = 80F;
            resources.ApplyResources(this.ColPayment, "ColPayment");
            this.ColPayment.Name = "ColPayment";
            this.ColPayment.ReadOnly = true;
            // 
            // ColBalance
            // 
            this.ColBalance.DataPropertyName = "Balance";
            this.ColBalance.FillWeight = 80F;
            resources.ApplyResources(this.ColBalance, "ColBalance");
            this.ColBalance.Name = "ColBalance";
            this.ColBalance.ReadOnly = true;
            // 
            // atGuestDetail
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.atgradPanel);
            this.Name = "atGuestDetail";
            this.Load += new System.EventHandler(this.atGuestDetail_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetails)).EndInit();
            this.atgradPanel.ResumeLayout(false);
            this.atgradPanel.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgDetails;
        private atACCFramework.UserControls.atGradientPanel atgradPanel;
        public System.Windows.Forms.Label lblUsrCap;
        private atACCFramework.UserControls.atPanel pnlMain;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVoucherNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVoucherDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColGuest;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColContactPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColTelephone;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColMobile;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPreferences;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColArrivalDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColDepartureDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColNoofDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColActiveDays;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRoomType;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAdult;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColChild;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColOpeningBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCheckInGrandTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRMS;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColRoomService;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColLaundry;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColAdvance;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColPayment;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColBalance;
    }
}