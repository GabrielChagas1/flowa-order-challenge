namespace OrderAccumulator.API.Models;

public sealed record OrderProcessingResult(
    OrderProcessingStatus Status,
    decimal? Exposure,
    string? ErrorMessage)
{
    public bool Success => Status == OrderProcessingStatus.Accepted;
}
