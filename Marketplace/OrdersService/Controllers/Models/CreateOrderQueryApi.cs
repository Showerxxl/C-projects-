using OrdersService.Domain;

namespace OrdersService.Controllers.Models
{
  public sealed record CreateOrderQueryApi
  {
    public Guid UserId { get; init; }
    public int Amount { get; init; }
    public string Description { get; init; } = string.Empty;
    public StatusType Type { get; init; }
  }
}
