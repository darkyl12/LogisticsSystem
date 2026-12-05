using Logistics.Application.DTOs.Shipments;
using Logistics.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Logistics.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {

        private readonly IShipmentService _shipmentService;

        public ShipmentsController(IShipmentService shipmentService)
        {
            _shipmentService = shipmentService;
        }

        [Authorize(Roles = "Customer")]
        [HttpPost("CreateShipment")]
        public async Task<IActionResult> CreateShipment([FromBody]CreateShipmentRequest request)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userid == null)
            {
                return Unauthorized();
            }
            var result = await _shipmentService.CreateShipmentAsync(request,userid);
            return Ok(result);
        }
      
        [Authorize(Roles = "Customer")]
        [HttpGet("{trackingNumber}")]
        public async Task<IActionResult> GetShipment(string trackingNumber)
        {
            string? userId = null;

            if (User.IsInRole("Customer"))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId == null)
                    return Unauthorized();
            }

            var result = await _shipmentService
                .GetShipmentByTrackingNumberAsync(trackingNumber, userId);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
        [Authorize(Roles = "Admin,Driver")]
        [HttpPatch("{shipmentId:int}/status")]
        public async Task<IActionResult> UpdateShipmentStatus(int shipmentId, [FromBody] UpdateShipmentStatusRequest request)
        {
            var userid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && userid == null)
            {
                return Unauthorized();
            }
            await _shipmentService.UpdateShipmentStatusAsync(shipmentId, request, userid, isAdmin);
            return NoContent();
        }

        [Authorize(Roles = "Driver")]
        [HttpGet("my-assigned-shipments")]
        public async Task<IActionResult> GetMyAssignedShipments()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId == null)
                return Unauthorized();

            var result = await _shipmentService.GetDriverShipmentsAsync(userId);

            return Ok(result);
        }
        [Authorize(Roles = "Customer,Admin,Driver")]
        [HttpGet("{trackingNumber}/tracking-history")]
        public async Task<IActionResult> GetTrackingHistory(string trackingNumber)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var isAdmin = User.IsInRole("Admin");
            var isDriver = User.IsInRole("Driver");

            if (!isAdmin && userId == null)
                return Unauthorized();


            if (User.IsInRole("Customer"))
            {
                userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (userId == null)
                    return Unauthorized();
            }

            var result = await _shipmentService
                .GetTrackingHistoryAsync(trackingNumber, userId,isAdmin,isDriver);

            if (result == null || result.Count == 0)
                return NotFound();

            return Ok(result);
        }
    }
}
