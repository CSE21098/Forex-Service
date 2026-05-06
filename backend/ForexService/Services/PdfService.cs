using ForexService.Models;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace ForexService.Services
{
    public static class PdfService
    {
        public static byte[] GenerateReceipt(Transaction t, string reference, string accountNumber)
        {
            using var ms = new MemoryStream();
            var writer = new PdfWriter(ms);
            var pdf = new PdfDocument(writer);
            var doc = new Document(pdf);

            var accent = new DeviceRgb(37, 99, 235);
            var light  = new DeviceRgb(239, 246, 255);
            var bold   = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);
            var regular = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);

            // Header
            doc.Add(new Paragraph("ForexService").SetFont(bold).SetFontSize(22).SetFontColor(accent));
            doc.Add(new Paragraph("Transaction Receipt").SetFont(regular).SetFontSize(13).SetFontColor(ColorConstants.DARK_GRAY));
            doc.Add(new LineSeparator(new SolidLine(1f)));
            doc.Add(new Paragraph("\n"));

            // Summary table
            var table = new Table(UnitValue.CreatePercentArray([40f, 60f])).UseAllAvailableWidth();
            AddRow(table, "Reference",       reference,                                          light, bold, regular);
            AddRow(table, "Status",          t.Status.ToString(),                                null,  bold, regular);
            AddRow(table, "Date",            t.CreatedAt.ToString("dd MMM yyyy HH:mm UTC"),      light, bold, regular);
            AddRow(table, "From Currency",   t.FromCurrency.Code,                                null,  bold, regular);
            AddRow(table, "To Currency",     t.ToCurrency.Code,                                  light, bold, regular);
            AddRow(table, "Amount Sent",     $"{t.FromCurrency.Symbol}{t.Amount:N2}",            null,  bold, regular);
            AddRow(table, "Fee",             $"{t.FromCurrency.Symbol}{t.Fee:N2}",               light, bold, regular);
            AddRow(table, "Rate Applied",    $"1 {t.FromCurrency.Code} = {t.RateApplied:N6} {t.ToCurrency.Code}", null, bold, regular);
            AddRow(table, "Amount Received", $"{t.ToCurrency.Symbol}{t.ConvertedAmount:N2}",     light, bold, regular);
            doc.Add(table);

            doc.Add(new Paragraph("\n"));
            doc.Add(new Paragraph("Recipient Details").SetFont(bold).SetFontSize(13).SetFontColor(accent));

            var rTable = new Table(UnitValue.CreatePercentArray([40f, 60f])).UseAllAvailableWidth();
            AddRow(rTable, "Account Holder", t.RecipientDetails.AccountHolderName, light, bold, regular);
            AddRow(rTable, "Bank Name",      t.RecipientDetails.BankName,          null,  bold, regular);
            AddRow(rTable, "Account Number", accountNumber,                         light, bold, regular);
            AddRow(rTable, "SWIFT / BIC / IFSC ",    t.RecipientDetails.SwiftCode,         null,  bold, regular);
            AddRow(rTable, "Country",        t.RecipientDetails.Country,           light, bold, regular);
            doc.Add(rTable);

            doc.Add(new Paragraph("\n\nThis is a system-generated receipt.")
                .SetFont(regular).SetFontSize(9).SetFontColor(ColorConstants.GRAY));

            doc.Close(); // flushes and closes pdf + writer too
            return ms.ToArray();
        }

        private static void AddRow(Table table, string label, string value,
            DeviceRgb? bg, PdfFont bold, PdfFont regular)
        {
            var labelCell = new Cell().Add(new Paragraph(label).SetFont(bold).SetFontSize(10));
            var valueCell = new Cell().Add(new Paragraph(value).SetFont(regular).SetFontSize(10));
            if (bg != null) { labelCell.SetBackgroundColor(bg); valueCell.SetBackgroundColor(bg); }
            table.AddCell(labelCell);
            table.AddCell(valueCell);
        }
    }
}
