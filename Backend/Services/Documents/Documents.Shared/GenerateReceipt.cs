namespace Documents.Shared;

public sealed record GenerateReceipt(int TransactionId, string Title, decimal Value, DateTime CreatedAt, string Category, string Type)
{
    public const string Queue = "generate-receipt";
}

public sealed record ReceiptGenerated(byte[] Pdf);