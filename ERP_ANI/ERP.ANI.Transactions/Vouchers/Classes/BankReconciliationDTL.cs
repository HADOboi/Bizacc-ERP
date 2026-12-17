using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
  public  class BankReconciliationDTL
    {
        private int id;

        public int Id
        {
            get { return id; }
            set { id = value; }
        }
        private string _chequeNo;

        public string ChequeNo
        {
            get { return _chequeNo; }
            set { _chequeNo = value; }
        }
        private string _PartyName;

        private DateTime? _chequedate;

        public DateTime? Chequedate
        {
            get { return _chequedate; }
            set { _chequedate = value; }
        }
        private decimal? _dcmAmount;

        public decimal? DcmAmount
        {
            get { return _dcmAmount; }
            set { _dcmAmount = value; }
        }
        private int? _istatus;

        public int? Istatus
        {
            get { return _istatus; }
            set { _istatus = value; }
        }
        private string _vouchertype;

        public string Vouchertype
        {
            get { return _vouchertype; }
            set { _vouchertype = value; }
        }
        private string _voucherno;

        public string Voucherno
        {
            get { return _voucherno; }
            set { _voucherno = value; }
        }
        private int? _isPrevioustatus;

        public int? IPreviousStatus
        {
            get { return _isPrevioustatus; }
            set { _isPrevioustatus = value; }
        }
        private DateTime? _ClearingDate;
        public DateTime? ClearingDate { get { return _ClearingDate;} set { _ClearingDate = value; }}
        private DateTime? _BouncedDate;
        public DateTime? BouncedDate { get { return _BouncedDate;} set { _BouncedDate = value; }}
        public string PartyName { get { return _PartyName; } set { _PartyName = value; } }

        private DateTime? _SubmittedDate;

        public DateTime? SubmittedDate { get { return _SubmittedDate; } set { _SubmittedDate = value; } }


        public bool isPOSPayment { get; set; }
        public bool isOtherTransaction { get; set; }
        public int? FK_MVInstrumentTypeID { get; set; }
        public DateTime? VoucherDate { get; set; }
        //public int Id { get  id; set  id = value; }
        //public string ChequeNo { get  _chequeNo; set  _chequeNo = value; }
        //public DateTime? Chequedate { get  _chequedate; set  _chequedate = value; }
        //public decimal? DcmAmount { get  _dcmAmount; set  _dcmAmount = value; }
        //public int? Istatus { get  _istatus; set => _istatus = value; }
        //public string Vouchertype { get  _vouchertype; set  _vouchertype = value; }
        //public string Voucherno { get => _voucherno; set => _voucherno = value; }
    }
}
