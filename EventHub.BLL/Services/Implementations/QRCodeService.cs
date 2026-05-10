using QRCoder;
using EventHub.BLL.Services.Interfaces;
using System;

namespace EventHub.BLL.Services.Implementations
{
    public class QRCodeService : IQRCodeService
    {
        public string GenerateQRCodeBase64(string ticketId, string attendeeName, string eventTitle)
        {
            var payload = $"TicketId:{ticketId}|Attendee:{attendeeName}|Event:{eventTitle}";
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
            
            var qrCode = new PngByteQRCode(qrCodeData);
            byte[] qrBytes = qrCode.GetGraphic(20); 
            
            return Convert.ToBase64String(qrBytes);
        }
    }
}