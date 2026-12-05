using Microsoft.AspNetCore.Mvc;
using OrderAccumulator.API.Models;
using OrderAccumulator.API.Services;

namespace OrderAccumulator.API.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController : ControllerBase
{
    private readonly IOrderAccumulatorService _orderAccumulatorService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        IOrderAccumulatorService orderAccumulatorService,
        ILogger<OrdersController> logger)
    {
        _orderAccumulatorService = orderAccumulatorService;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OrderResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<OrderResponse> Post([FromBody] OrderRequest? request)
    {
        var result = _orderAccumulatorService.ProcessOrder(request);

        _logger.LogInformation(
            "Ordem processada. Status={Status} Ativo={Ativo} Sucesso={Sucesso}",
            result.Status,
            request?.Ativo,
            result.Success);

        var response = new OrderResponse
        {
            Sucesso = result.Success,
            ExposicaoAtual = result.Exposure,
            MsgErro = result.ErrorMessage
        };

        return result.Status == OrderProcessingStatus.Invalid
            ? BadRequest(response)
            : Ok(response);
    }

    [HttpGet("exposures")]
    [ProducesResponseType(typeof(IReadOnlyDictionary<string, decimal>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyDictionary<string, decimal>> GetExposures()
    {
        return Ok(_orderAccumulatorService.GetExposures());
    }
}
