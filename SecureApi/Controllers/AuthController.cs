using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SecureApi.Models;
using SecureApi.Services;

namespace SecureApi.Controllers
{
    [ApiController]
 [Route("[controller]")]
    public class AuthController : ControllerBase
    {
          private readonly IAuthRepository _authRepo;
        private readonly ILogger<AuthController> _logger;

        public AuthController(ILogger<AuthController> logger, IAuthRepository authRepo)
        {
            _logger = logger;
            _authRepo = authRepo;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(User user, string password)
        {
            if (await _authRepo.UserExists(user.Username))
                return BadRequest("Username already exists");

            var createdUser = await _authRepo.Register(user, password);
            return StatusCode(201);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(string username, string password)
        {
            var token = await _authRepo.Login(username, password);
            if (token == null)
                return Unauthorized();

            return Ok(new { token });
        }

   
   
    }
}