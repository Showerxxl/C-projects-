using Microsoft.AspNetCore.Mvc;
using OrdersService.Application.Interfaces;
using OrdersService.Controllers.Models;

namespace OrdersService.Controllers
{
  [ApiController]
  [Route("")]
  public class OrderController : ControllerBase
  {
    private readonly IOrderService _orderService;
    private readonly ILogger<OrderController> _logger;

    public OrderController(IOrderService orderService, ILogger<OrderController> logger)
    {
      _orderService = orderService;
      _logger = logger;
    }

    [HttpPost("create")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> CreateOrder([FromBody] CreateOrderQueryApi query)
    {
      try
      {
        var request = new OrdersQueryApi
        {
          TaskId = Guid.NewGuid(),
          UserId = query.UserId,
          Amount = query.Amount,
          Description = query.Description,
          Type = query.Type
        };
        await _orderService.CreateOrder(request);
        return StatusCode(201);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error creating order");
        return BadRequest(new { error = ex.Message });
      }
    }

    [HttpGet("get-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> GetAll()
    {
      try
      {
        var result = await _orderService.GetAllOrders();
        return Ok(result);
      }
      catch (Exception ex)
      {
        _logger.LogError(ex, "Error getting all orders");
        return BadRequest(new { error = ex.Message });
      }
    }

    [HttpGet("get/{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetOrder([FromRoute] Guid taskId)
    {
      try
      {
        Console.WriteLine($"[DEBUG] taskId из роута: {taskId}");
        var result = await _orderService.GetOrder(taskId);
        if (result == null)
        {
          Console.WriteLine($"[DEBUG] Заказ с taskId {taskId} не найден");
          return NotFound();
        }
        Console.WriteLine($"[DEBUG] Найден заказ: {result.TaskId}");
        return Ok(result);
      }
      catch (Exception ex)
      {
        Console.WriteLine($"[DEBUG] Ошибка: {ex.Message}");
        _logger.LogError(ex, "Ошибка при получении заказа");
        return BadRequest(new { error = ex.Message });
      }
    }
  }
}
