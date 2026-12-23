namespace Transactions.Application.Responses;

public class GenericListPagedResponse<T>
{
    public bool Success => Errors.Count == 0;
    public List<T> Data { get; set; } = [];
    public int Page { get; set; }
    public int QuantityData { get; set; }
    public int TotalData { get; set; }
    public int TotalPage { get; set; }
    public bool Previous => Page > 0;
    public bool Next => Page < TotalPage - 1;
    public List<string> Errors { get; set; } = [];
}