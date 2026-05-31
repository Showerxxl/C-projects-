using OrdersService.Application.Interfaces;
using OrdersService.Controllers.Models;
using OrdersService.Domain.Entities;
using OrdersService.Infrastructure.Repositories;
using System.Text.Json.Serialization;
using OrdersService.Domain;

namespace OrdersService.Application.Services
{
  public class OrderService : IOrderService
  {
    private readonly IOrderResultRepository _orderResultRepository;

    public OrderService(IOrderResultRepository orderResultRepository)
    {
      _orderResultRepository = orderResultRepository;
    }
    public async Task CreateOrder(OrdersQueryApi request)
    {
      var order = new OrderEntity
      {
        TaskId = request.TaskId,
        UserId = request.UserId,
        Amount = request.Amount,
        Description = request.Description,
        Type = StatusType.New
      };
      await _orderResultRepository.Add(order);
    }

    public async Task<List<OrderEntity>> GetAllOrders()
    {
      var list = await _orderResultRepository.GetOrders();
      if (list == null)
      {
        throw new Exception("Orders list is null");
      }
      return list;
    }

    public async Task<OrderEntity> GetOrder(Guid taskId)
    {
      var result = await _orderResultRepository.GetOrder(taskId);
      if (result == null)
      {
        throw new Exception($"Order with id {taskId} not found");
      }
      return result;
    }

    public async Task UpdateOrder(OrdersQueryApi request)
    {
      var current = await _orderResultRepository.GetOrder(request.TaskId);
      if (current == null)
      {
        throw new Exception($"Order with id {request.TaskId} not found");
      }
      var newOrder = new OrderEntity
      {
        TaskId = request.TaskId,
        Description = request.Description,
      };

      await _orderResultRepository.Update(newOrder);
    }
  }
}
