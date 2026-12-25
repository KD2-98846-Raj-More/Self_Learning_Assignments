
using FoodOrdering1.DTOs;
using FoodOrdering1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FoodOrdering1.Controllers
{
    [Route("order")]
    [ApiController]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        AppDbContext db;

        public OrdersController(AppDbContext context)
        {
            db = context;
        }

        // Place Order API
        [HttpPost]
        public IActionResult PlaceOrder(PlaceOrderDto order)
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized();
            }

            if (order.CartItems == null || order.CartItems.Count == 0)
            {
                return BadRequest("Cart is empty.");
            }

            decimal totalAmount = 0;

            List<Food> selectedFoods = new List<Food>();

            foreach (var item in order.CartItems)
            {
                if (item.Quantity <= 0)
                {
                    return BadRequest("Quantity must be greater than zero.");
                }

                var food = db.Foods.FirstOrDefault(
                    f => f.Fid == item.Fid);

                if (food == null)
                {
                    return BadRequest("Food ID " + item.Fid + " not found.");
                }

                selectedFoods.Add(food);

                totalAmount += food.Price.Value * item.Quantity;
            }

            Order newOrder = new Order();

            newOrder.Uid = int.Parse(uid);
            newOrder.TotalAmount = totalAmount;
            newOrder.OrderDate = DateTime.Now;

            db.Orders.Add(newOrder);
            db.SaveChanges();

            for (int i = 0; i < order.CartItems.Count; i++)
            {
                OrderDetail detail = new OrderDetail();

                detail.Oid = newOrder.Oid;
                detail.Fid = selectedFoods[i].Fid;
                detail.Quantity = order.CartItems[i].Quantity;
                detail.Price = selectedFoods[i].Price;

                db.OrderDetails.Add(detail);
            }

            db.SaveChanges();

            return Ok(new
            {
                message = "Order placed successfully.",
                orderId = newOrder.Oid,
                totalAmount = totalAmount
            });
        }

        // Get Orders API
        [HttpGet]
        public IActionResult GetOrders()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized();
            }

            int userId = int.Parse(uid);

            var orders = db.Orders
                .Where(o => o.Uid == userId)
                .Include(o => o.OrderDetails)
                .ThenInclude(od => od.FidNavigation)
                .Select(o => new
                {
                    orderId = o.Oid,
                    orderDate = o.OrderDate,
                    totalAmount = o.TotalAmount,

                    items = o.OrderDetails.Select(od => new
                    {
                        foodId = od.Fid,
                        foodName = od.FidNavigation.Name,
                        quantity = od.Quantity,
                        price = od.Price
                    })
                })
                .ToList();

            return Ok(orders);
        }
    }
}
