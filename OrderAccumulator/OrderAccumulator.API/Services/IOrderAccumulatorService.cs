using OrderAccumulator.API.Models;

namespace OrderAccumulator.API.Services;

public interface IOrderAccumulatorService
{
    OrderProcessingResult ProcessOrder(OrderRequest? request);
    IReadOnlyDictionary<string, decimal> GetExposures();
}
