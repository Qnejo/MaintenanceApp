using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace MaintenanceApp.Services
{
    public class QrService
    {
        public string GenerateQrCodeBase64(string data)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            var qrCodeBytes = qrCode.GetGraphic(20);
            return Convert.ToBase64String(qrCodeBytes);
        }

        public string GenerateEquipmentUrl(int equipmentId, string token)
        {
            // Формируем URL для доступа к оборудованию
            return $"https://yourapp.com/equipment/qr/{equipmentId}?token={token}";
        }

        public string GenerateUniqueToken()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 16);
        }
    }
}