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
        private readonly AppDbContext dbContext;

        public OrdersController(AppDbContext context)
        {
            dbContext = context;
        }

        // 1. Place Order API
        [HttpPost]
        public IActionResult PlaceOrder([FromBody] PlaceOrderDto dto)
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

            int userId = int.Parse(uid);
            if (dbContext.Users.Find(userId) == null)
                return Unauthorized(ResultHelper.Failure<string>("User not found."));

            var order = new Order { Uid = userId, OrderDate = DateTime.Now };
            decimal totalAmount = 0;

            foreach (var item in dto.CartItems)
            {
                if (item == null)
                    return BadRequest(ResultHelper.Failure<string>("Invalid cart item."));

                int quantity = item.Qty ?? item.Quantity;
                if (quantity <= 0 || (item.Quantity != 0 && item.Quantity != quantity))
                    return BadRequest(ResultHelper.Failure<string>("Check the quantity."));

                var food = dbContext.Foods.Find(item.Fid);
                if (food == null || !food.Price.HasValue || food.Price <= 0)
                    return BadRequest(ResultHelper.Failure<string>("Invalid food id or price."));

                totalAmount += food.Price.Value * quantity;
                if (totalAmount > 99999999.99m)
                    return BadRequest(ResultHelper.Failure<string>("Order total is too large."));

                order.OrderDetails.Add(new OrderDetail
                {
                    Fid = food.Fid,
                    Quantity = quantity,
                    Price = food.Price
                });
            }

            // EF saves the order and its details together.
            order.TotalAmount = totalAmount;
            dbContext.Orders.Add(order);
            dbContext.SaveChanges();

            return Ok(ResultHelper.Success(new
            {
                Message = "Order placed successfully.",
                OrderId = order.Oid,
                TotalAmount = order.TotalAmount
            }));
        }

        // 2. Get Order History API
        [HttpGet]
        public IActionResult GetOrders()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized(
                    ResultHelper.Failure<string>("Invalid token"));
            }

            int userId = int.Parse(uid);

            var orders = dbContext.Orders
                .Where(o => o.Uid == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            var result = new List<object>();

            foreach (var order in orders)
            {
                var details = (
                    from od in dbContext.OrderDetails
                    join f in dbContext.Foods
                        on od.Fid equals f.Fid
                    where od.Oid == order.Oid
                    select new
                    {
                        od.Fid,
                        FoodName = f.Name,
                        od.Quantity,
                        od.Price
                    }
                ).ToList();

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
