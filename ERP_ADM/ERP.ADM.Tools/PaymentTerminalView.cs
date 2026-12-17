using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using atACC.Common.SubForms;
namespace atACC.ADM.Tools
{
    public partial class PaymentTerminalView : SearchFormBase2
    {
        atACCContextEntities db;
        PaymentTerminal entPaymentTerminal;
        public PaymentTerminalView()
        {
            InitializeComponent();
           
        }
        private void PaymentTerminalView_atInitialise()
        {
            db = atContext.CreateContext();
            entPaymentTerminal = new PaymentTerminal();
            txtname.Focus();
        }

        private void PaymentTerminalView_atNewClick(object source)
        {
            
            entPaymentTerminal = new PaymentTerminal();
            txtname.Focus();
        }

        private bool PaymentTerminalView_atValidate(object source)
        {
            if(txtname.Text.Trim()=="")
            {
                errProvider.SetError(txtname, "Name must be entered!");
                txtname.Focus();
                return false;
            }
            if (txtpaytmMid.Text.Trim() == "")
            {
                errProvider.SetError(txtpaytmMid, "Paytm MID must be entered!");
                txtpaytmMid.Focus();
                return false;
            }
            if (txtPaytmtid.Text.Trim() == "")
            {
                errProvider.SetError(txtPaytmtid, "Paytm TID must be entered!");
                txtPaytmtid.Focus();
                return false;
            }
            if (txtstagingkey.Text.Trim() == "")
            {
                errProvider.SetError(txtstagingkey, "Staging Key must be entered!");
                txtstagingkey.Focus();
                return false;
            }
            return true;
        }

        private bool PaymentTerminalView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entPaymentTerminal = new PaymentTerminal();
                }
                
                entPaymentTerminal.Name = txtname.Text;
                entPaymentTerminal.Description = txtDescription.Text;
                entPaymentTerminal.PaytmMID = txtpaytmMid.Text;
                entPaymentTerminal.PaytmTID = txtPaytmtid.Text;
                entPaymentTerminal.stagingKey = txtstagingkey.Text;
                if (NewRecord)
                {
                    db.PaymentTerminals.AddObject(entPaymentTerminal);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPaymentTerminal, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }

        private void PaymentTerminalView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var payterminals = db.PaymentTerminals.OrderBy(x => x.id)
                    .Select(x => new
                    {
                        id = x.id,
                        Name = x.Name,
                        Description = x.Description,
                        PaytmMID = x.PaytmMID,
                        PaytmTID = x.PaytmTID
                    }).ToList();
                e.SearchEntityList = payterminals;
            }
            catch(Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
            }
        }

        private bool PaymentTerminalView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            if (e.GetSelectedEntity() != null)
            {
                try
                {
                    NewClick();
                    var _terminal = new { id = 0, Name = "", Description = "", PaytmMID = "", PaytmTID = "" };
                    int selectedid = e.GetSelectedEntity().Cast(_terminal).id;
                    db = atContext.CreateContext();
                    entPaymentTerminal = db.PaymentTerminals.Where(x => x.id == selectedid).SingleOrDefault();
                    if (entPaymentTerminal != null)
                    {
                        txtname.Text = entPaymentTerminal.Name;
                        txtDescription.Text = entPaymentTerminal.Description;
                        txtpaytmMid.Text = entPaymentTerminal.PaytmMID;
                        txtPaytmtid.Text = entPaymentTerminal.PaytmTID;
                        txtstagingkey.Text = entPaymentTerminal.stagingKey;
                    }
                    
                }
                catch(Exception ex)
                {
                    ExceptionManager.Publish(ex);
                    atMessageBox.Show(ex, ENOperation.AfterSearch);
                    return false;
                }
            }
            return true;

        }

        private bool PaymentTerminalView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(entPaymentTerminal);
                db.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
            
        }

        private void PaymentTerminalView_atAfterDelete(object source)
        {
            NewClick();
        }
    }
}
