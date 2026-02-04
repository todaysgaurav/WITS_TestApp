using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using WITS_TestApp.Common;
using WITS_TestApp.Data;
using WITS_TestApp.DTO;
using WITS_TestApp.Model;

namespace WITS_TestApp.Controllers
{
    [ApiController]
    [Route("api/username")]
    public class UsernameController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UsernameController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("validate")]
        public async Task<IActionResult> Validate([FromQuery] string username)
        {
            if (!UsernameValidator.IsValid(username))
            {
                return Ok(new ValidateUsernameResponse(
                    false, false, "Invalid username format"));
            }

            bool exists = await _db.Usernames
                .AnyAsync(x => x.Username == username);

            return Ok(new ValidateUsernameResponse(
                true, !exists, exists ? "Username already taken" : "Username available"));
        }

        // POST: api/username
        [HttpPost]
        public async Task<IActionResult> Register(RegisterUsernameRequest request)
        {
            if (!UsernameValidator.IsValid(request.Username))
                return BadRequest("Invalid username format");

            using var transaction = await _db.Database.BeginTransactionAsync();

            try
            {
                var existing = await _db.Usernames
                    .FirstOrDefaultAsync(x => x.Username == request.Username);

                if (existing != null)
                {
                    existing.Username = request.Username;
                    existing.CreatedAt = DateTime.UtcNow;
                }
                else
                {
                    Guid AccountId = new Guid();
                    _db.Usernames.Add(new UsernameEntity
                    {
                        AccountId = AccountId,
                        Username = request.Username,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await _db.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok("Username stored successfully");
            }
            catch (DbUpdateException)
            {
                await transaction.RollbackAsync();
                return Conflict("Username already exists");
            }
        }
    }

}
