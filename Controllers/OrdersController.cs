using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReturnBud.Data;
using ReturnBud.DTOs;
using ReturnBud.Models;
using ReturnBud.Services;

namespace ReturnBud.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public OrdersController(AppDbContext db, JwtService jwt, IConfiguration config)
        {
            _db = db; _config = config;
        }

        private int CurrentUserId => int.Parse(User.FindFirst("userId")!.Value);

        [HttpPost("PlaceOrder")]
        public async Task<IActionResult> Create([FromBody] PlaceOrderReq req)
        {
            try
            {
                var order = new Order()
                {
                    UserId = CurrentUserId,
                    FirstName = req.FirstName,
                    LastName = req.LastName,
                    Email = req.Email,
                    Phone = req.Phone,
                    Price = req.Price,
                    InvoiceNumber = req.InvoiceNumber,
                    ItemName = req.ItemName,
                    PickupAddress = req.PickupAddress,
                    PickupDate = Convert.ToDateTime(req.PickupDate),
                    PickupTime = req.PickupTime,
                    AdditionalNotes = req.AdditionalNotes,
                    Status = "PLACED"
                };

                _db.Orders.Add(order);
                await _db.SaveChangesAsync();

                return Ok(new CommonRes<string>()
                {
                    Status = true,
                    Message = "Success",
                    Data = $"OrderId: {order.Id.ToString()}"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonRes<string>()
                {
                    Status = false,
                    Message = "Internal Server Error!",
                    Data = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserOrders(int start = 0, int length = 50, string search = "")
        {
            try
            {
                var baseQuery = _db.Orders
                .AsNoTracking()
                .Where(x => x.UserId == CurrentUserId);

                if (!string.IsNullOrWhiteSpace(search.ToLower()))
                {
                    baseQuery = baseQuery.Where(g => g.ItemName.ToLower().StartsWith(search.ToLower()));
                }

                int totalRecords = await _db.Orders.CountAsync(g => g.UserId == CurrentUserId);
                int filteredRecords = await baseQuery.CountAsync();

                List<OrderResDto> orders = await baseQuery
                    .Where(x => x.UserId == CurrentUserId)
                    .OrderByDescending(fc => fc.Id)
                    .Skip(start)
                    .Take(length)
                    .IgnoreAutoIncludes()
                    .AsNoTracking()
                    .Select(x => new OrderResDto()
                    {
                        Id = x.Id,
                        UserId = x.UserId,
                        FirstName = x.FirstName,
                        LastName = x.LastName,
                        Email = x.Email,
                        Phone = x.Phone,
                        InvoiceNumber = x.InvoiceNumber,
                        ItemName = x.ItemName,
                        PickupAddress = x.PickupAddress,
                        PickupDate = x.PickupDate,
                        PickupTime = x.PickupTime,
                        AdditionalNotes = x.AdditionalNotes,
                        Status = x.Status,
                    }).ToListAsync();

                return Ok(new CommonRes<DataTableRes<OrderResDto>>
                {
                    Status = true,
                    Message = "Success",
                    Data = new DataTableRes<OrderResDto>()
                    {
                        Data = orders,
                        RecordsTotal = totalRecords,
                        RecordsFiltered = filteredRecords
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new CommonRes<string>()
                {
                    Status = false,
                    Message = "Internal Server Error!",
                    Data = ex.Message
                });
            }
        }

        // CREATE / UPDATE
        [AllowAnonymous]
        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null) return BadRequest("No file uploaded");

            using var stream = file.OpenReadStream();
            await S3Service.UploadFileAsync(file.FileName, stream);
            return Ok("File uploaded successfully");
        }

        // READ (list all files)
        [AllowAnonymous]
        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var files = await S3Service.ListFilesAsync();
            return Ok(files);
        }

        // READ (download a file)
        [AllowAnonymous]
        [HttpGet("download/{key}")]
        public async Task<IActionResult> Download(string key)
        {
            var stream = await S3Service.DownloadFileAsync(key);
            return File(stream, "application/octet-stream", key);
        }

        // DELETE
        [AllowAnonymous]
        [HttpDelete("delete/{key}")]
        public async Task<IActionResult> Delete(string key)
        {
            await S3Service.DeleteFileAsync(key);
            return Ok("File deleted successfully");
        }

        // DELETE
        [AllowAnonymous]
        [HttpGet("TestConn")]
        public async Task<IActionResult> TestConn()
        {
            return Ok(await S3Service.TestConnectionAsync());
        }
    }
}
