using EventHub.BLL.Services.Interfaces;
using EventHub.DAL.Repositories.Interfaces;
using EventHub.Domain.Entities;

namespace EventHub.BLL.Services.Implementations
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<Order?> GetByIdAsync(string orderId, CancellationToken cancellationToken = default) =>
            _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId);

        public Task<IEnumerable<Order>> GetMyOrdersAsync(string participantId, CancellationToken cancellationToken = default) =>
            _unitOfWork.Orders.GetByParticipantAsync(participantId);

        public Task<IEnumerable<Order>> GetByEventAsync(string eventId, CancellationToken cancellationToken = default) =>
            _unitOfWork.Orders.GetByEventAsync(eventId);

        public async Task CancelOrderAsync(string orderId, string participantId, CancellationToken cancellationToken = default)
        {
            var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(orderId)
                ?? throw new KeyNotFoundException("Order not found.");

            if (order.ParticipantId != participantId)
                throw new UnauthorizedAccessException("You can only cancel your own orders.");

            // إرجاع التذاكر للـ Event
            var @event = await _unitOfWork.Events.GetByIdAsync(order.EventId)
                ?? throw new KeyNotFoundException("Event not found.");

            @event.AvailableTickets += order.Tickets.Count;
            _unitOfWork.Events.Update(@event);

            // حذف التذاكر والأوردر
            foreach (var ticket in order.Tickets)
                _unitOfWork.Tickets.Remove(ticket);

            _unitOfWork.Orders.Remove(order);
            await _unitOfWork.SaveChangesAsync();
    }    
    }
}
