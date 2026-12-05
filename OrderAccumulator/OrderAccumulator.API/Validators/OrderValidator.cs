using OrderAccumulator.API.Models;

namespace OrderAccumulator.API.Validators;

public sealed class OrderValidator
{
    private static readonly HashSet<string> AllowedAssets =
        new(StringComparer.Ordinal) { "PETR4", "VALE3", "VIIA4" };

    private static readonly HashSet<string> AllowedSides =
        new(StringComparer.Ordinal) { "C", "V" };

    private const int MaxQuantityExclusive = 100_000;
    private const decimal MaxPriceExclusive = 1_000m;
    private const decimal PriceStep = 0.01m;

    public OrderValidationResult Validate(OrderRequest? request)
    {
        if (request is null)
        {
            return new OrderValidationResult(
                IsValid: false,
                IsAssetValid: false,
                Asset: null,
                ErrorMessage: "Corpo da requisição é obrigatório.");
        }

        var errors = new List<string>();
        var asset = request.Ativo?.Trim().ToUpperInvariant();
        var side = request.Lado;
        var quantity = request.Quantidade;
        var price = request.Preco;

        var isAssetValid = asset is not null && AllowedAssets.Contains(asset);

        if (string.IsNullOrWhiteSpace(asset))
        {
            errors.Add("Ativo é obrigatório.");
        }
        else if (!isAssetValid)
        {
            errors.Add("Ativo inválido. Valores permitidos: PETR4, VALE3 e VIIA4.");
        }

        if (string.IsNullOrWhiteSpace(side))
        {
            errors.Add("Lado é obrigatório.");
        }
        else if (!AllowedSides.Contains(side))
        {
            errors.Add("Lado inválido. Valores permitidos: C (compra) e V (venda).");
        }

        if (quantity is null)
        {
            errors.Add("Quantidade é obrigatória.");
        }
        else if (quantity <= 0 || quantity >= MaxQuantityExclusive)
        {
            errors.Add("Quantidade deve ser um número inteiro positivo menor que 100.000.");
        }

        if (price is null)
        {
            errors.Add("Preço é obrigatório.");
        }
        else
        {
            if (price <= 0 || price >= MaxPriceExclusive)
            {
                errors.Add("Preço deve ser um valor positivo menor que 1.000,00.");
            }

            if (price.Value % PriceStep != 0)
            {
                errors.Add("Preço deve ser múltiplo de 0,01.");
            }
        }

        var errorMessage = errors.Count == 0
            ? null
            : string.Join(" ", errors);

        return new OrderValidationResult(
            IsValid: errors.Count == 0,
            IsAssetValid: isAssetValid,
            Asset: isAssetValid ? asset : null,
            ErrorMessage: errorMessage);
    }
}
