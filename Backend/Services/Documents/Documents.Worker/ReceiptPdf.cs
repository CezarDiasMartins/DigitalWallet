using System.Globalization;
using Documents.Shared;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace Documents.Worker;

public static class ReceiptPdf
{
    public static byte[] Generate(GenerateReceipt receipt)
    {
        var culture = CultureInfo.GetCultureInfo("pt-BR");
        var type = receipt.Type == "E" ? "Entrada" : "Saída";
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.A5);
            page.Margin(32);
            page.DefaultTextStyle(style => style.FontSize(11).FontColor("#193349"));
            page.Header().Text("DIGITAL WALLET").Bold().FontColor("#087769");
            page.Content().PaddingVertical(25).Column(column =>
            {
                column.Spacing(12);
                column.Item().Text("Comprovante de movimentação").FontSize(19).Bold();
                column.Item().Background("#E9F6F3").Padding(16).Column(summary =>
                {
                    summary.Item().Text(type);
                    summary.Item().Text(receipt.Value.ToString("C", culture)).FontSize(24).Bold();
                });
                column.Item().Text(receipt.Title).SemiBold().FontSize(14);
                column.Item().Text($"Categoria: {receipt.Category}");
                column.Item().Text($"Transação: {receipt.TransactionId}");
                column.Item().Text($"Registro: {receipt.CreatedAt.ToUniversalTime():dd/MM/yyyy HH:mm:ss} UTC");
            });
            page.Footer().BorderTop(1).BorderColor("#CCDFDD").PaddingTop(10).Text("Digital Wallet").FontSize(9);
        })).GeneratePdf();
    }
}