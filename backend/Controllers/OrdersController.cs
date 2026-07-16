using DeliveryApp.Api.Contracts;
using DeliveryApp.Api.Data;
using DeliveryApp.Api.Models;
using DeliveryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApp.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(AppDbContext db, IAddressService addressService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        var orders = await db.Orders
            .AsNoTracking()
            .OrderByDescending(o => o.Id)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        var order = await db.Orders.AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(CreateOrderRequest request, CancellationToken ct)
    {
        var addressErrors = await addressService.ValidateAsync(request, ct);
        if (addressErrors.Count > 0)
        {
            foreach (var error in addressErrors)
            {
                ModelState.AddModelError(error.Field, error.Message);
            }
            return ValidationProblem(ModelState);
        }

        var order = new Order
        {
            SenderCity = request.SenderCity.Trim(),
            SenderAddress = request.SenderAddress.Trim(),
            RecipientCity = request.RecipientCity.Trim(),
            RecipientAddress = request.RecipientAddress.Trim(),
            Weight = request.Weight!.Value,
            PickupDate = request.PickupDate!.Value,
            CreatedAt = DateTime.UtcNow
        };

        await using var transaction = await db.Database.BeginTransactionAsync();

        db.Orders.Add(order);
        await db.SaveChangesAsync();

        // Номер заказа генерируется на основе присвоенного базой идентификатора
        order.OrderNumber = $"ORD-{order.Id:D6}";
        await db.SaveChangesAsync();

        await transaction.CommitAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }
}
