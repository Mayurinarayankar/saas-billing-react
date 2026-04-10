namespace Saas_Billing_module_web_apis.Model
{
    public class Invoice
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public decimal Amount { get; set; }

        public string InvoiceNumber { get; set; }

        public DateTime Date { get; set; }
    }
}