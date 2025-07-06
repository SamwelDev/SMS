using ComnetBillingApp.Shared.Models.Installation;
using ComnetBillingApp.Shared.Models;
using DinkToPdf;
using DinkToPdf.Contracts;

namespace ComnetBillingApp.Services
{

    public class PdfService
    {
        private readonly IConverter _converter;
        private readonly IWebHostEnvironment _env;

        public PdfService(IWebHostEnvironment env)
        {
            _converter = new SynchronizedConverter(new PdfTools());
            _env = env;
        }

        public byte[] GenerateInvoicePdf(Bill bill)
        {
            var logoPath = Path.Combine(_env.WebRootPath, "assets", "logo.jpg");
            string base64Logo = Convert.ToBase64String(File.ReadAllBytes(logoPath));

            var htmlContent = $@"
        <!DOCTYPE html>
        <html>
        <head>
            <meta charset='utf-8'>
            <style>
                body {{ font-family: Arial, sans-serif; margin: 2cm; }}
                .header {{ text-align: center; margin-bottom: 20px; border-bottom: 2px solid #003366; }}
                .logo {{ height: 80px; }}
                .invoice-info {{ display: flex; justify-content: space-between; margin: 20px 0; }}
                .bill-to {{ width: 60%; }}
                .details {{ width: 35%; }}
                table {{ width: 100%; border-collapse: collapse; margin: 20px 0; }}
                th, td {{ border: 1px solid #ddd; padding: 10px; text-align: left; }}
                th {{ background-color: #003366; color: white; }}
                .total-row {{ font-weight: bold; }}
                .footer {{ margin-top: 50px; font-size: 0.8em; text-align: center; color: #666; }}
                .payment-methods {{ margin-top: 30px; }}
            </style>
        </head>
        <body>
            <div class='header'>
                <img src='data:image/jpeg;base64,{base64Logo}' class='logo' />
                <h2>INSTALLATION SERVICE INVOICE</h2>
                <p>Reference: {bill.ReferenceNumber}</p>
            </div>

            <div class='invoice-info'>
                <div class='bill-to'>
                    <h4>Invoice To:</h4>
                    <p>
                        <strong>{bill.Customer?.Name}</strong><br>
                        Phone: {bill.Customer?.PrimaryPhone}<br>
                        {bill.Customer?.Address}
                    </p>
                </div>
                <div class='details'>
                    <p><strong>Invoice Date:</strong> {bill.RecordedDate:d}<br>
                    <strong>Due Date:</strong> {bill.DueDate:d}<br>
                    <strong>Payment Terms:</strong> {bill.PaymentMode?.Name}</p>
                </div>
            </div>

            <table>
                <thead>
                    <tr>
                        <th>Description</th>
                        <th>Amount (TZS)</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>{bill.Service?.Name} Installation</td>
                        <td>{bill.AmountDue:N0}</td>
                    </tr>
                    <tr class='total-row'>
                        <td>TOTAL DUE</td>
                        <td>{bill.AmountDue:N0}</td>
                    </tr>
                </tbody>
            </table>

            <div class='payment-methods'>
                <h4>Payment Methods:</h4>
                <ol>
                    <li><strong>M-Pesa:</strong> Paybill 123456, Account: {bill.ReferenceNumber}</li>
                    <li><strong>Mixx by yas:</strong> PayBill +255 716 614723</li>
                    <li><strong>Bank Transfer:</strong><br>
                        CRDB Bank<br>
                        Account Name: ComNet Ltd<br>
                        Account Number: 0123456789<br>
                        Reference: {bill.ReferenceNumber}
                    </li>
                </ol>
            </div>

            <div class='footer'>
                <p>Zanzibar Connections Company LTD | P.O.Box 3819 Zanzibar | info@cmnet.co.tz | +255 774 236173</p>
                <p>Thank you for choosing ComNet services</p>
            </div>
        </body>
        </html>";

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 20, Bottom = 20, Left = 20, Right = 20 }
                },
                Objects = {
                new ObjectSettings
                {
                    HtmlContent = htmlContent,
                    WebSettings = { DefaultEncoding = "utf-8" },
                    HeaderSettings = { FontSize = 9, Right = "Page [page] of [toPage]", Spacing = 5 }
                }
            }
            };

            return _converter.Convert(doc);
        }
    }
}
