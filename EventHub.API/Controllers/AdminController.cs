using EventHub.BLL.Services.Interfaces;
using EventHub.Domain.DTOs;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventHub.API.Controllers
{
    [Route("api/admin")]
    [ApiController]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("organizers/{id}/approve")]
        public async Task<IActionResult> ApproveOrganizer(string id)
        {
            try
            {
                await _adminService.ApproveOrganizerAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("organizers/{id}/reject")]
        public async Task<IActionResult> RejectOrganizer(string id)
        {
            try
            {
                await _adminService.RejectOrganizerAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("events/{id}/approve")]
        public async Task<IActionResult> ApproveEvent(string id)
        {
            try
            {
                await _adminService.ApproveEventAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("events/{id}/reject")]
        public async Task<IActionResult> RejectEvent(string id)
        {
            try
            {
                await _adminService.RejectEventAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("dashboard-stats")]
        public async Task<ActionResult<DashboardStatsDto>> GetDashboardStats()
        {
            try
            {
                var stats = await _adminService.GetDashboardStatsAsync();
                return Ok(stats);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("organizers/pending")]
        public async Task<ActionResult<IEnumerable<User>>> GetPendingOrganizers()
        {
            var organizers = await _adminService.GetPendingOrganizersAsync();
            return Ok(organizers);
        }
        [HttpGet("organizers")]
        public async Task<IActionResult> GetAllOrganizers()
        {
            var allUsers = await _adminService.GetPendingOrganizersAsync(); // إحنا هنعمل وحدة جديدة في الـ AdminService تنادي على الـ UserService
            return Ok(allUsers);
        }
        private readonly IAdminService _AdminService;
        private readonly IReviewService _reviewService; // 👈 زود السطر ده

        public AdminController(IAdminService adminService, IReviewService reviewService) // 👈 زودها هنا كمان
        {
            _adminService = adminService;
            _reviewService = reviewService; // 👈 وزود السطر ده
        }
        [HttpDelete("reviews/{id}")]
        public async Task<IActionResult> DeleteReview(string id)
        {
            var deleted = await _reviewService.DeleteReviewAsync(id);
            if (!deleted) return NotFound("التقييم غير موجود");
            return NoContent(); 
        }
        

    }
}
