
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

using FoodOrdering.Models;
using FoodOrdering.DTOs;

namespace FoodOrdering.Controllers
{
    [Route("order")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrdersController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Place Order API
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(PlaceOrderDto dto)
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            if (dto.CartItems == null || !dto.CartItems.Any())
            {
                return BadRequest(
                    ResultHelper.Failure<string>("Cart is empty"));
            }

            if (dto.CartItems.Any(item => item.Quantity <= 0))
            {
                return BadRequest(
                    ResultHelper.Failure<string>(
                        "Quantity must be greater than zero"));
            }

            decimal totalAmount = 0;

            var order = new Order
            {
                Uid = int.Parse(uid),
                TotalAmount = 0,
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            foreach (var item in dto.CartItems)
            {
                var food = await _context.Foods
                    .FirstOrDefaultAsync(f => f.Fid == item.Fid);

                if (food == null)
                {
                    return BadRequest(
                        ResultHelper.Failure<string>(
                            "Food item not found: " + item.Fid));
                }

                totalAmount += (food.Price ?? 0) * item.Quantity;

                var detail = new OrderDetail
                {
                    Oid = order.Oid,
                    Fid = food.Fid,
                    Quantity = item.Quantity,
                    Price = food.Price
                };

                _context.OrderDetails.Add(detail);
            }

            order.TotalAmount = totalAmount;

            await _context.SaveChangesAsync();

            return Ok(ResultHelper.Success(new
            {
                Message = "Order placed successfully.",
                OrderId = order.Oid,
                TotalAmount = order.TotalAmount
            }));
        }

        // 2. Get Order History API
        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            int userId = int.Parse(uid);

            var orders = await _context.Orders
                .Where(o => o.Uid == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            var result = new List<object>();

            foreach (var order in orders)
            {
                var details = await (
                    from od in _context.OrderDetails
                    join f in _context.Foods
                        on od.Fid equals f.Fid
                    where od.Oid == order.Oid
                    select new
                    {
                        od.Fid,
                        FoodName = f.Name,
                        od.Quantity,
                        od.Price
                    }
                ).ToListAsync();

                result.Add(new
                {
                    order.Oid,
                    order.TotalAmount,
                    order.OrderDate,
                    Items = details
                });
            }

            return Ok(ResultHelper.Success(result));
        }
    }
}
