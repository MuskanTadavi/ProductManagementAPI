using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.DTOs.Auth;
using ProductManagementAPI.DTOs.Seller;
using ProductManagementAPI.Interfaces;

namespace ProductManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IAdminService _adminService;

        public AdminController(
            IAuthService authService,
            IAdminService adminService)
        {
            _authService = authService;
            _adminService = adminService;
        }

       
        // Admin Login
       

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }

       
        // Create Seller
      

        [HttpPost("seller")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateSeller(
            CreateSellerDto dto)
        {
            var result = await _adminService.CreateSellerAsync(dto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

       
        // Seller List
        
        [HttpGet("sellers")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetSellers(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var result = await _adminService.GetSellersAsync(
                pageNumber,
                pageSize);

            return Ok(result);
        }
    }
}