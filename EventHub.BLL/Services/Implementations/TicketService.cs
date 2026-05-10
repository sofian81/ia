using EventHub.BLL.Models;
using EventHub.BLL.Services.Interfaces;
using EventHub.DAL.Repositories.Interfaces;
using EventHub.Domain.Entities;
using EventHub.Domain.Enums;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using EventHub.BLL.Services.Interfaces;

namespace EventHub.BLL.Services.Implementations
{
    public class TicketService : ITicketService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IQRCodeService _qrCodeService; // 👈 الوحشتكة بدأت هنا

        public TicketService(IUnitOfWork unitOfWork, IQRCodeService qrCodeService)
        {
            _unitOfWork = unitOfWork;
            _qrCodeService = qrCodeService;
        }

        public async Task<TicketPurchaseResult> PurchaseTicketAsync(string eventId, string participantId)
        {
            const int maxRetries = 3;
            for (var attempt = 1; attempt <= maxRetries; attempt++)
            {
                await _unitOfWork.BeginTransactionAsync();
                try
                {
                    // 1. التأكد إن اليوزر ملوش تذكرة قبل كدة
                    var alreadyBooked = await _unitOfWork.Tickets.HasParticipantPurchasedAsync(participantId, eventId);
                    if (alreadyBooked)
                        throw new InvalidOperationException("You already have a ticket for this event.");

                    // 2. جلب بيانات الإيفنت والمشارك (عشان الـ QR يحتاج الاسم)
                    var eventObj = await _unitOfWork.Events.GetByIdAsync(eventId);
                    var participant = await _unitOfWork.Users.GetByIdAsync(participantId); // 👈 جبنا المشارك

                    if (eventObj == null || participant == null)
                        throw new KeyNotFoundException("Event or Participant not found.");

                    // 3. شوية Validations على السريع
                    if (eventObj.Status != EventStatus.Approved)
                        throw new InvalidOperationException("Only approved events can be booked.");

                    if (eventObj.EventDate <= DateTime.UtcNow)
                        throw new InvalidOperationException("You can only book upcoming events.");

                    if (eventObj.AvailableTickets < 1)
                        throw new InvalidOperationException("No tickets are available for this event.");

                    // 4. تنفيذ عملية الخصم وإنشاء الطلب
                    eventObj.AvailableTickets -= 1;

                    var order = new Order
                    {
                        ParticipantId = participantId,
                        EventId = eventObj.Id,
                        TotalPrice = eventObj.Price
                    };

                    var ticket = new Ticket
                    {
                        Id = Guid.NewGuid().ToString(),
                        EventId = eventId,
                        ParticipantId = participantId,
                        OrderId = order.Id,
                        PurchasedAt = DateTime.UtcNow
                        // QrCode لسه هنولده حالا
                    };

                    // 5. 🎯 هنا الـ "بشتكة" الحقيقية: توليد الـ QR Code بالبيانات الفعلية
                    ticket.QrCode = _qrCodeService.GenerateQRCodeBase64(
                        ticket.Id, 
                        $"{participant.FirstName} {participant.LastName}", 
                        eventObj.Title
                    );

                    // 6. الحفظ النهائي في الداتابيز
                    await _unitOfWork.Orders.AddAsync(order);
                    await _unitOfWork.Tickets.AddAsync(ticket);
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitTransactionAsync();

                    return new TicketPurchaseResult
                    {
                        OrderId = order.Id,
                        EventId = eventObj.Id,
                        ParticipantId = participantId,
                        TotalPrice = order.TotalPrice,
                        RemainingAvailableTickets = eventObj.AvailableTickets,
                        TicketId = ticket.Id,
                        TicketQrCode = ticket.QrCode // كدة الـ Base64 هيرجع للـ React
                    };
                }
                catch (DbUpdateConcurrencyException) when (attempt < maxRetries)
                {
                    await _unitOfWork.RollbackTransactionAsync();
                }
                catch (DbUpdateException ex) when (IsUniqueViolation(ex))
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw new InvalidOperationException("You already have a ticket for this event.");
                }
                catch
                {
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }
            }

            throw new InvalidOperationException("Could not complete purchase due to concurrent bookings. Please try again.");
        }

        // --- باقي الميثودز زي ما هي بدون تغيير ---
        private static bool IsUniqueViolation(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sql)
                return sql.Number is 2627 or 2601;
            return ex.InnerException?.InnerException is SqlException nested &&
                   nested.Number is 2627 or 2601;
        }

        public async Task<Ticket?> GetTicketByIdAsync(string ticketId) => await _unitOfWork.Tickets.GetWithDetailsAsync(ticketId);
        public async Task<Ticket?> GetTicketByQrCodeAsync(string qrCode) => await _unitOfWork.Tickets.GetByQrCodeAsync(qrCode);
        public async Task<IEnumerable<Ticket>> GetTicketsByEventAsync(string eventId) => await _unitOfWork.Tickets.GetByEventAsync(eventId);
        public async Task<IEnumerable<Ticket>> GetTicketsByParticipantAsync(string participantId) => await _unitOfWork.Tickets.GetByParticipantAsync(participantId);
        public async Task<bool> HasParticipantPurchasedAsync(string participantId, string eventId) => await _unitOfWork.Tickets.HasParticipantPurchasedAsync(participantId, eventId);
    }
}