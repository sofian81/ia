namespace EventHub.BLL.Services.Interfaces
{
    public interface IQRCodeService
    {
        string GenerateQRCodeBase64(string ticketId, string attendeeName, string eventTitle);
    }
}