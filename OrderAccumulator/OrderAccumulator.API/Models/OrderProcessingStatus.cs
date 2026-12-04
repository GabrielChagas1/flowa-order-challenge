namespace OrderAccumulator.API.Models;

public enum OrderProcessingStatus
{
    Accepted,
    RejectedByLimit,
    Invalid
}
