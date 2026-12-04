using OrderAccumulator.API.Models;
using OrderAccumulator.API.Validators;

namespace OrderAccumulator.API.Services;

public sealed class OrderAccumulatorService : IOrderAccumulatorService
{
    private const decimal ExposureLimit = 1_000_000m;
    private static readonly string[] SupportedAssets = ["PETR4", "VALE3", "VIIA4"];

    private readonly Dictionary<string, decimal> _exposures = new(StringComparer.Ordinal);
    private readonly OrderValidator _validator;
    private readonly object _sync = new();

    public OrderAccumulatorService(OrderValidator validator)
    {
        _validator = validator;
    }

    public OrderProcessingResult ProcessOrder(OrderRequest? request)
    {
        var validation = _validator.Validate(request);

        lock (_sync)
        {
            if (!validation.IsValid)
            {
                var currentExposure = validation.IsAssetValid
                    ? _exposures.GetValueOrDefault(validation.Asset!)
                    : (decimal?)null;

                return new OrderProcessingResult(
                    OrderProcessingStatus.Invalid,
                    currentExposure,
                    validation.ErrorMessage);
            }

            var asset = validation.Asset!;
            var orderValue = request!.Quantidade!.Value * request.Preco!.Value;
            var impact = request.Lado == "C" ? orderValue : -orderValue;
            var current = _exposures.GetValueOrDefault(asset);
            var newExposure = current + impact;

            if (Math.Abs(newExposure) > ExposureLimit)
            {
                return new OrderProcessingResult(
                    OrderProcessingStatus.RejectedByLimit,
                    current,
                    "Limite de exposição financeira excedido.");
            }

            _exposures[asset] = newExposure;

            return new OrderProcessingResult(
                OrderProcessingStatus.Accepted,
                newExposure,
                null);
        }
    }

    public IReadOnlyDictionary<string, decimal> GetExposures()
    {
        lock (_sync)
        {
            return SupportedAssets.ToDictionary(
                asset => asset,
                asset => _exposures.GetValueOrDefault(asset));
        }
    }
}
