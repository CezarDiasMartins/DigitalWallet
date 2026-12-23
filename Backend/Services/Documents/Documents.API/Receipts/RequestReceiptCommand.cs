using Documents.Shared;
using MassTransit;
using MediatR;

namespace Documents.API.Receipts;

public sealed record RequestReceiptCommand(int TransactionId) : IRequest<byte[]>
{
    private sealed record Response<T>(T Data);
    private sealed record Transaction(int Id, string Title, decimal Value, int CategoryId, DateTime CreatedAt);
    private sealed record Category(string Name, string Type);

    public sealed class Handler(IHttpClientFactory clients, IRequestClient<GenerateReceipt> worker) : IRequestHandler<RequestReceiptCommand, byte[]>
    {
        public async Task<byte[]> Handle(RequestReceiptCommand request, CancellationToken cancellationToken)
        {
            var transaction = await GetAsync<Transaction>("Transactions", $"/api/transaction/{request.TransactionId}", cancellationToken);
            var category = await GetAsync<Category>("Categories", $"/api/category/{transaction.CategoryId}", cancellationToken);
            
            if (category.Type is not ("E" or "S") || string.IsNullOrWhiteSpace(category.Name) || transaction.Id != request.TransactionId)
                throw new HttpRequestException("Dados do comprovante inválidos.");

            var message = new GenerateReceipt(transaction.Id, transaction.Title, transaction.Value, transaction.CreatedAt, category.Name, category.Type);
            var response = await worker.GetResponse<ReceiptGenerated>(message, cancellationToken);
            
            return response.Message.Pdf;
        }

        private async Task<T> GetAsync<T>(string service, string path, CancellationToken cancellationToken) where T : class
        {
            using var client = clients.CreateClient(service);
            var result = await client.GetFromJsonAsync<Response<T>>(path, cancellationToken);
            return result?.Data ?? throw new HttpRequestException("Resposta inválida.");
        }
    }
}