
using Logistics.Application.DTOs.DeliveryAssignments;
using Logistics.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Logistics.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryAssignmentsController : ControllerBase
    {
        private readonly IDeliveryAssignmentService _service;

        public DeliveryAssignmentsController(
            IDeliveryAssignmentService service)
        {
            _service = service;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateAssignment(
            CreateDeliveryAssignmentRequest request)
        {
            var result = await _service.CreateDeliveryAssignmentAsync(request);

            return CreatedAtAction(
                nameof(GetAssignment),
                new { id = result.Id },
                result);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAssignment(int id)
        {
            var result = await _service.GetDeliveryAssignmentByIdAsync(id);

            if (result == null)
                return NotFound("Assignment not found.");

            return Ok(result);
        }
        [Authorize(Roles = "Admin,Driver")]
        [HttpPatch("{shipmentId:int}/pickup")]
        public async Task<IActionResult> Pickup(int shipmentId)
        {
            await _service.UpdateToPickupAsync(shipmentId);

            return Ok("Shipment picked up successfully.");
        }
        [Authorize(Roles = "Admin,Driver")]
        [HttpPatch("{shipmentId:int}/transit")]
        public async Task<IActionResult> Transit(int shipmentId)
        {
            await _service.UpdateToInTransitAsync(shipmentId);

            return Ok("Shipment is now in transit.");
        }
        [Authorize(Roles = "Admin,Driver")]
        [HttpPatch("{shipmentId:int}/complete")]
        public async Task<IActionResult> Complete(int shipmentId)
        {
            await _service.CompleteDeliveryAsync(shipmentId);

            return Ok("Delivery completed successfully.");
        }
    }
}
