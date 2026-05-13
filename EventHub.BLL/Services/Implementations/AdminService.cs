using EventHub.BLL.Services.Interfaces;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using EventHub.BLL.Models;
using EventHub.Domain.DTOs;

namespace EventHub.BLL.Services.Implementations
{
    public class AdminService : IAdminService
    {
        private readonly IUserService _userService;
        private readonly IEventService _eventService;

        public AdminService(IUserService userService, IEventService eventService)
        {
            _userService = userService;
            _eventService = eventService;
        }

        public async Task ApproveOrganizerAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found.");
            if (user.Status != AccountStatus.Pending)
                throw new InvalidOperationException("Only pending organizers can be accepted.");

            await _userService.ApproveOrganizerAsync(userId);
        }

        public async Task RejectOrganizerAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (user.Status != AccountStatus.Pending)
                throw new InvalidOperationException("Only pending organizers can be rejected.");

            await _userService.RejectOrganizerAsync(userId);
        }

        public async Task ApproveEventAsync(string eventId, CancellationToken cancellationToken = default)
        {
            var @event = await _eventService.GetEventByIdAsync(eventId);
            if (@event == null)
                throw new KeyNotFoundException("Event not found.");

            if (@event.Status != EventStatus.Pending)
                throw new InvalidOperationException("Only pending events can be approved.");

            await _eventService.ApproveEventAsync(eventId);
        }

        public async Task RejectEventAsync(string eventId, CancellationToken cancellationToken = default)
        {
            var @event = await _eventService.GetEventByIdAsync(eventId);
            if (@event == null)
                throw new KeyNotFoundException("Event not found.");

            if (@event.Status != EventStatus.Pending)
                throw new InvalidOperationException("Only pending events can be rejected.");
            await _eventService.RejectEventAsync(eventId);
        }    
       public async Task<DashboardStatsDto> GetDashboardStatsAsync()
                {
                    // بننادي على خدمات المستخدمين والإيفنتات عشان نعد الداتا
            var allUsers = await _userService.GetAllUsersAsync();
            var allEvents = await _eventService.GetAllEventsAsync();

                 return new DashboardStatsDto
                    {
                        TotalUsers = allUsers.Count(),
                        // تم التعديل لـ ApplyAs و EventOrganizer حسب ملف الـ User بتاعك
                        TotalOrganizers = allUsers.Count(u => u.ApplyAs == UserRole.EventOrganizer),
                        TotalEvents = allEvents.Count(),
                        PendingEvents = allEvents.Count(e => e.Status == EventStatus.Pending)
                    };
                }

       public async Task<IEnumerable<User>> GetPendingOrganizersAsync()
                {
            var allUsers = await _userService.GetAllUsersAsync();
             return allUsers.Where(u => u.ApplyAs == UserRole.EventOrganizer && u.Status == AccountStatus.Pending);
                }    

        public async Task<IEnumerable<User>> GetAllOrganizersAsync()
                {
                    return await _userService.GetAllOrganizersAsync();
                }
                        
    }
}
