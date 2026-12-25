
using FoodOrdering1.DTOs;
using FoodOrdering1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FoodOrdering1.Controllers
{
    [Route("food")]
    [ApiController]
    public class FoodController : ControllerBase
    {
        AppDbContext db;

        public FoodController(AppDbContext context)
        {
            db = context;
        }

        // Add Food API
        [HttpPost]
        public IActionResult AddFood([FromForm] FoodCreateDto food)
        {
            if (food.Image == null)
            {
                return BadRequest("Please upload an image.");
            }

            string folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "foodImages");

            Directory.CreateDirectory(folderPath);

            string fileName = Guid.NewGuid().ToString()
                + Path.GetExtension(food.Image.FileName);

            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                food.Image.CopyTo(stream);
            }

            Food newFood = new Food();

            newFood.Name = food.Name;
            newFood.Price = food.Price;
            newFood.Description = food.Description;
            newFood.ImageFilename = fileName;

            db.Foods.Add(newFood);
            db.SaveChanges();

            return Ok("Food added successfully.");
        }

        // Get Food Menu API
        [HttpGet("menu")]
        [AllowAnonymous]
        public IActionResult GetMenu()
        {
            var foods = db.Foods.ToList();

            return Ok(foods);
        }
        [HttpGet("test")]
        public IActionResult Test()
        {
            return Ok("FoodController is working.");
        }
    }
}
