using System.Globalization;

namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        

        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal subtotal = decimal.Parse(
               txtSubtotal.Text,
               NumberStyles.Currency);
            decimal discountPct = .25m;
            decimal discountAmt = subtotal * discountPct;
            decimal invoiceTotal = subtotal - discountAmt;

            
            discountAmt = Math.Round(discountAmt, 2);
            invoiceTotal = Math.Round(invoiceTotal, 2);
            txtTotal.Text = invoiceTotal.ToString("c2");
            txtSubtotal.Focus();
            txtDiscountAmt.Text = discountAmt.ToString("c2");
            txtTotal.Text = invoiceTotal.ToString("c2");

            

           
           


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}