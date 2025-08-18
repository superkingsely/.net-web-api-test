using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Models;
using MyFirstApi.Services;

namespace MyFirstApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

       [HttpPost]
public async Task<IActionResult> Create(User user)
{
    try
    {
        var newUser = await _userService.AddUserAsync(user);
        return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error in Create User: {ex.Message}");
        Console.WriteLine(ex.StackTrace);
        return StatusCode(500, "An error occurred while creating the user.");
    }
}
    }
}
