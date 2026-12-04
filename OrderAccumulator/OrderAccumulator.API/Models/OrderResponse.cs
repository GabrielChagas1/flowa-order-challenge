using System.Text.Json.Serialization;

namespace OrderAccumulator.API.Models;

public sealed class OrderResponse
{
    [JsonPropertyName("sucesso")]
    public bool Sucesso { get; init; }

    [JsonPropertyName("exposicao_atual")]
    public decimal? ExposicaoAtual { get; init; }

    [JsonPropertyName("msg_erro")]
    public string? MsgErro { get; init; }
}
