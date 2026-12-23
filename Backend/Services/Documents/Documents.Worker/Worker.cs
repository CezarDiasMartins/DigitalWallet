using Documents.Shared;
using MassTransit;

namespace Documents.Worker;

public sealed class Worker : IConsumer<GenerateReceipt>
{
    public Task Consume(ConsumeContext<GenerateReceipt> context)
    {
        var pdf = ReceiptPdf.Generate(context.Message);
        return context.RespondAsync(new ReceiptGenerated(pdf));
    }
}