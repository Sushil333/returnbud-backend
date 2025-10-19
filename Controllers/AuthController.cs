using Google.Apis.Auth;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using ReturnBud.Data;
using ReturnBud.DTOs;
using ReturnBud.Models;
using ReturnBud.Services;
using System.Data;
using System.Numerics;

namespace ReturnBud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JwtService _jwt;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, JwtService jwt, IConfiguration config)
        {
            _db = db; _jwt = jwt; _config = config;
        }

        [HttpPost("google")]
        public async Task<IActionResult> GoogleLogin([FromBody] OAuthLoginRequest req)
        {
            try
            {
                var payload = await GoogleJsonWebSignature.ValidateAsync(req.ProviderToken,
                    new GoogleJsonWebSignature.ValidationSettings()
                    {
                        Audience = new[] { _config["Authentication:Google:ClientId"] }
                    });


                if (payload == null || string.IsNullOrWhiteSpace(payload.Email))
                    return Unauthorized(new CommonRes<string>()
                    {
                        Status = false,
                        Message = "Invalid Google token",
                        Data = "Invalid Google token"
                    });

                var user = await _db.Users.Where(x => x.Email == req.Email).FirstOrDefaultAsync();
                if (user is null)
                {
                    user = new User()
                    {
                        Email = req.Email,
                        FirstName = req.FirstName,
                        LastName = req.LastName,
                        CreatedAt = DateTime.UtcNow,
                        ModifiedAt = DateTime.UtcNow
                    };

                    _db.Users.Add(user);
                    await _db.SaveChangesAsync();
                }

                var token = _jwt.GenerateToken(user);

                return Ok(new CommonRes<string>()
                {
                    Status = true,
                    Message = "Success",
                    Data = token
                });
            }
            catch (InvalidJwtException)
            {
                return Unauthorized(new CommonRes<string>()
                {
                    Status = false,
                    Message = "Invalid Google token",
                    Data = "Invalid Google token"
                });
            }
        }
    }
}
