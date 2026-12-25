
using FoodOrdering1.DTOs;
using FoodOrdering1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace FoodOrdering1.Controllers
{
    [Route("user")]
    [ApiController]
    public class UserController : ControllerBase
    {
        AppDbContext db;

        public UserController(AppDbContext context)
        {
            db = context;
        }

        // Signup API
        [HttpPost("signup")]
        public IActionResult Signup(SignupDto user)
        {
            var existingUser = db.Users.FirstOrDefault(
                u => u.Email == user.Email);

            if (existingUser != null)
            {
                return BadRequest("Email already registered.");
            }

            User newUser = new User();

            newUser.Name = user.Name;
            newUser.Email = user.Email;
            newUser.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            newUser.Mobile = user.Mobile;

            db.Users.Add(newUser);
            db.SaveChanges();

            return Ok("Signup successful.");
        }

        // Signin API
        [HttpPost("signin")]
        public IActionResult Signin(SigninDto user)
        {
            var existingUser = db.Users.FirstOrDefault(
                u => u.Email == user.Email);

            if (existingUser == null)
            {
                return BadRequest("Invalid email or password.");
            }

            bool isValid = BCrypt.Net.BCrypt.Verify(
                user.Password, existingUser.Password);

            if (isValid == false)
            {
                return BadRequest("Invalid email or password.");
            }

            var claims = new[]
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    existingUser.Uid.ToString()),

                new Claim(
                    ClaimTypes.Email,
                    existingUser.Email!)
            };

            var configuration = HttpContext.RequestServices
                .GetRequiredService<IConfiguration>();

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["Jwt:Issuer"],
                audience: configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials
            );

            return Ok(new
            {
                message = "Signin successful.",
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }

        // Get User Profile API
        [HttpGet]
        [Authorize]
        public IActionResult GetUser()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            var existingUser = db.Users.FirstOrDefault(
                u => u.Uid.ToString() == uid);

            if (existingUser == null)
            {
                return NotFound("User not found.");
            }

            return Ok(new
            {
                name = existingUser.Name,
                email = existingUser.Email,
                mobile = existingUser.Mobile
            });
        }

        // Update Mobile API
        [HttpPut("mobile")]
        [Authorize]
        public IActionResult UpdateMobile(UpdateMobileDto user)
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized();
            }

            var existingUser = db.Users.FirstOrDefault(
                u => u.Uid.ToString() == uid);

            if (existingUser == null)
            {
                return NotFound("User not found.");
            }

            existingUser.Mobile = user.Mobile;

            db.SaveChanges();

            return Ok("Mobile number updated successfully.");
        }

        // Delete Account API
        [HttpDelete]
        [Authorize]
        public IActionResult DeleteAccount()
        {
            var uid = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (uid == null)
            {
                return Unauthorized();
            }

            var existingUser = db.Users.FirstOrDefault(
                u => u.Uid.ToString() == uid);

            if (existingUser == null)
            {
                return NotFound("User not found.");
            }

            var userOrders = db.Orders.Where(
                o => o.Uid == existingUser.Uid).ToList();

            var orderIds = userOrders.Select(
                o => o.Oid).ToList();

            var orderDetails = db.OrderDetails.Where(
                od => od.Oid != null &&
                orderIds.Contains(od.Oid.Value)).ToList();

            db.OrderDetails.RemoveRange(orderDetails);
            db.Orders.RemoveRange(userOrders);
            db.Users.Remove(existingUser);

            db.SaveChanges();

            return Ok("Account deleted successfully.");
        }

    }
}
