namespace OrderAccumulator.API.Models;

public sealed record OrderValidationResult(
    bool IsValid,
    bool IsAssetValid,
    string? Asset,
    string? ErrorMessage);
