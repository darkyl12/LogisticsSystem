using Logistics.Application.DTOs;
using Logistics.Application.DTOs.Auth;
using Logistics.Application.DTOs.Customers;
using Logistics.Application.DTOs.Drivers;
using Logistics.Application.Features.CustomerFolderService;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IDriverService _driverService;

        public AuthenticationController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IJwtTokenService jwtTokenService,IDriverService driverService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtTokenService = jwtTokenService;
            _driverService = driverService;

        }

        [HttpPost("register-driver")]
        public async Task<IActionResult> RegisterDriver(DriverRegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
                return BadRequest("Email already exists.");

            var user = new ApplicationUser
            {
                FullName = model.FirstName + " " + model.LastName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            var roleResult = await _userManager.AddToRoleAsync(user, "Driver");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return BadRequest(roleResult.Errors);
            }

            var driverRequest = new CreateDriverRequest
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                LicenseNumber = model.LicenseNumber,
                LicenseExpiryDate = model.LicenseExpiryDate
            };

            var driver = await _driverService.CreateDriverAsync(
                driverRequest,
                user.Id);

            return Ok(new
            {
                Message = "Driver registration successful.",
                UserId = user.Id,
                DriverId = driver.Id,
                Email = user.Email
            });
        }


        // REGISTER
        [HttpPost("registration")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingUser = await _userManager.FindByEmailAsync(model.Email);

            if (existingUser != null)
                return BadRequest("Email already exists.");

            var user = new ApplicationUser
            {
                FullName = model.FirstName + " " + model.LastName,
                Email = model.Email,
                UserName = model.Email
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return BadRequest(roleResult.Errors);
            }

            var customerRequest = new CreateCustomerRequest
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };

            var customer = await _customerService.CreateCustomerAsync(
                customerRequest,
                user.Id);

            return Ok(new
            {
                Message = "Registration successful.",
                UserId = user.Id,
                CustomerId = customer.Id,
                Email = user.Email
            });
        }

        // LOGIN
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user =
                await _userManager.FindByEmailAsync(model.Email);

            if (user == null)
                return Unauthorized("Invalid email or password.");

            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                model.Password,
                lockoutOnFailure: true);

            if (!result.Succeeded)
                return Unauthorized("Invalid email or password.");

            var token = await _jwtTokenService.GenerateTokenAsync(user.Id);

            return Ok(new
            {
                Message = "Login successful.",
                Token = token,
                UserId = user.Id,
                Email = user.Email
            });
        }
    }
}