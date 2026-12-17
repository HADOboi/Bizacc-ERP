using ZatcaEaseOnboard.Invoice;
using ZatcaEaseOnboard.Properties;

namespace ZatcaEaseOnboard.Invoice
{
    public class InvoiceLine
    {
        List<Item> data = new List<Item>();
        public double totaltax = 0;
        public double totaldiscount = 0;
        public double totalzerotaxdiscount = 0;
        public double totalpayable = 0;
        public double totalnet = 0;
        public double totalzerotaxnet = 0;
        public string InstructionNote = "";

        public string _TxtTaxSubTotal_15 = @"<cac:TaxSubtotal>
            <cbc:TaxableAmount currencyID=""SAR"">{TAXABLEAMOUNT}</cbc:TaxableAmount>
            <cbc:TaxAmount currencyID=""SAR"">{TAXAMOUNT}</cbc:TaxAmount>
            <cac:TaxCategory>
                <cbc:ID schemeAgencyID=""6"" schemeID=""UN/ECE 5305"">S</cbc:ID>
                <cbc:Percent>15.00</cbc:Percent>
                <cac:TaxScheme>
                    <cbc:ID schemeAgencyID=""6"" schemeID=""UN/ECE 5153"">VAT</cbc:ID>
                </cac:TaxScheme>
            </cac:TaxCategory>
        </cac:TaxSubtotal>";

        public string _TxtTaxSubTotal_0 = @"<cac:TaxSubtotal>
            <cbc:TaxableAmount currencyID=""SAR"">{TAXABLEAMOUNT}</cbc:TaxableAmount>
            <cbc:TaxAmount currencyID=""SAR"">{TAXAMOUNT}</cbc:TaxAmount>
            <cac:TaxCategory>
                <cbc:ID>E</cbc:ID>
                <cbc:Percent>0.00</cbc:Percent>
                <cbc:TaxExemptionReasonCode>VATEX-SA-32</cbc:TaxExemptionReasonCode>
                <cbc:TaxExemptionReason>Export of Goods</cbc:TaxExemptionReason>
                <cac:TaxScheme>
                    <cbc:ID>VAT</cbc:ID>
                </cac:TaxScheme>
            </cac:TaxCategory>
        </cac:TaxSubtotal>";

        public string _TxtTaxSubTotal_Exp = @"<cac:TaxSubtotal>
            <cbc:TaxableAmount currencyID=""SAR"">{TAXABLEAMOUNT}</cbc:TaxableAmount>
            <cbc:TaxAmount currencyID=""SAR"">{TAXAMOUNT}</cbc:TaxAmount>
            <cac:TaxCategory>
                <cbc:ID>Z</cbc:ID>
                <cbc:Percent>0.00</cbc:Percent>
                <cbc:TaxExemptionReasonCode>VATEX-SA-32</cbc:TaxExemptionReasonCode>
                <cbc:TaxExemptionReason>Export of Goods</cbc:TaxExemptionReason>
                <cac:TaxScheme>
                    <cbc:ID>VAT</cbc:ID>
                </cac:TaxScheme>
            </cac:TaxCategory>
        </cac:TaxSubtotal>";

        public void addItem(Item item)
        {
            data.Add(item);
            populatedata();
        }
        public void addItem(string item_name, double unit_price, double quantity, double discount, double vat, double net)
        {
            Item item = new Item(item_name, unit_price, quantity, discount, vat, net);
            data.Add(item);
            populatedata();
        }
        private void populatedata()
        {
            totaltax = 0;
            totaldiscount = 0;
            totalpayable = 0;
            totalnet = 0;
            totalzerotaxdiscount = 0;
            totalzerotaxnet = 0;
            for (int i = 0; i < data.Count; i++)
            {
                Item item = data[i];
                totaltax += item.TaxAmount;
                totaldiscount += item.Discount;
                totalpayable += item.PayableAmount;
                totalnet += item.NetPrice;
                totalzerotaxdiscount += item.ZeroTaxDiscount;
                totalzerotaxnet = item.ZeroTaxNetPrice;
            }
        }
        public string getAllowanceXML()
        {
            string template = Resources.AllowanceLines + Environment.NewLine;
            string allowancelines = "";
            for (int i = 0; i < data.Count; i++)
            {
                Item item = data[i];
                string temp = template;
                temp = temp.Replace("{ID}", (i + 1).ToString());
                temp = temp.Replace("{ALAMOUNT}", RoundDecimal(decimal.Parse(item.Discount.ToString()), 2).ToString());

                if (i == 0)
                {
                    allowancelines += temp;
                }
                else
                {
                    allowancelines += "    " + temp;
                }

            }
            return allowancelines;
        }
        public static decimal RoundDecimal(decimal number, int decimalPlaces)
        {
            // Check if the specified decimal places is valid
            if (decimalPlaces < 0)
            {
                throw new ArgumentException("Decimal places cannot be negative.");
            }

            // Round the number to the specified decimal places
            decimal multiplier = (decimal)Math.Pow(10, decimalPlaces);
            decimal roundedValue = Math.Round(number * multiplier, MidpointRounding.AwayFromZero) / multiplier;

            return roundedValue;
        }
        public string getInvoiceLinesXML(bool isExport)
        {
            string template = Resources.InvoiceLines + Environment.NewLine;
            string invoicelines = "";
            for (int i = 0; i < data.Count; i++)
            {
                Item item = data[i];
                string temp = template;
                temp = temp.Replace("{ID}", (i + 1).ToString());
                temp = temp.Replace("{QTY}", item.Quantity.ToString());
                temp = temp.Replace("{LINEEXTENSIONAMOUNT}", RoundDecimal(decimal.Parse(item.NetPrice.ToString()), 2).ToString());
                temp = temp.Replace("{TAXTOTAL}", RoundDecimal(decimal.Parse(item.TaxAmount.ToString()), 2).ToString());
                temp = temp.Replace("{ROUNDAMOUNT}", RoundDecimal(decimal.Parse(item.PayableAmount.ToString()), 2).ToString());
                temp = temp.Replace("{ITEMNAME}", item.ItemName);
                temp = temp.Replace("{PRICEAMOUNT}", item.UnitPrice.ToString());
                temp = temp.Replace("{ITEMDISCOUNT}", RoundDecimal(decimal.Parse(item.Discount.ToString()), 2).ToString());
                temp = temp.Replace("{TAXCODE}", isExport ? "Z" : "S");
                temp = temp.Replace("{TAXPERC}", isExport ? "0.00" : "15.00");

                if (i == 0)
                {
                    invoicelines += temp;
                }
                else
                {
                    invoicelines += "    " + temp;
                }

            }
            return invoicelines;
        }
        public string getTaxXML(DateTime ActualDeliveryDate, DateTime LatestDeliveryDate,string PaymentMode, bool isExport)
        {
            double prepaid = 0;
            string template = Resources.Tax;
            template = template.Replace("{ALLOWANCELINES}", getAllowanceXML());
            template = template.Replace("{TAXSUBTOTAL}", isExport ? _TxtTaxSubTotal_Exp : _TxtTaxSubTotal_15);
            template = template.Replace("{PAYMENTCODE}",PaymentMode);
            template = template.Replace("{ACTUALDELIVERYDATE}", ActualDeliveryDate.ToString("yyyy-MM-dd"));
            template = template.Replace("{LATESTDELIVERYDATE}", LatestDeliveryDate.ToString("yyyy-MM-dd"));
            template = template.Replace("{TAXAMOUNT}", RoundDecimal(decimal.Parse(totaltax.ToString()), 2).ToString());
            template = template.Replace("{TAXABLEAMOUNT}", RoundDecimal(decimal.Parse(totalnet.ToString()), 2).ToString());
            template = template.Replace("{TOTAL}", RoundDecimal(decimal.Parse((totalnet - totaldiscount).ToString()), 2).ToString());
            template = template.Replace("{LINEEXTENSIONAMOUNT}", RoundDecimal(decimal.Parse(totalnet.ToString()), 2).ToString());
            template = template.Replace("{NET}", RoundDecimal(decimal.Parse((totalnet - totaldiscount + totaltax).ToString()), 2).ToString());
            template = template.Replace("{DISCOUNT}", RoundDecimal(decimal.Parse(totaldiscount.ToString()), 2).ToString());
            template = template.Replace("{PREPAIDAMOUNT}", RoundDecimal(decimal.Parse(prepaid.ToString()), 2).ToString());
            template = template.Replace("{PAYABLEAMOUNT}", RoundDecimal(decimal.Parse((totalnet + totaltax - totaldiscount).ToString()), 2).ToString());
            template = template.Replace("{INSTRUCTION NOTE}", this.InstructionNote);


            return template;
        }
    }
}
