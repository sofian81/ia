namespace EventHub.BLL.Models
{
    // ده اللي الفرونت إند بيبعتهولك وهو بيشتري
    public class TicketPurchaseRequest
    {
        public string EventId { get; set; } = string.Empty;
        // بنشيل الـ ParticipantId من هنا لأنه غالباً بيتاخد من الـ Token بتاع اليوزر اللي عامل Login
    }

    // ده النتيجة اللي بترجع للفرونت إند بعد النجاح
    public sealed class TicketPurchaseResult
    {
        public string OrderId { get; set; } = string.Empty;
        public string EventId { get; set; } = string.Empty;
        public string ParticipantId { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public int RemainingAvailableTickets { get; set; }
        public string TicketId { get; set; } = string.Empty;

        // 🎯 الـ Base64 string بتاع الـ QR Code اللي هيترسم في React
        public string TicketQrCode { get; set; } = string.Empty; 
        
        // ممكن تزود دي كمان عشان الفرونت إند يعرض اسم الإيفنت فوراً
        public string EventTitle { get; set; } = string.Empty;
    }
}