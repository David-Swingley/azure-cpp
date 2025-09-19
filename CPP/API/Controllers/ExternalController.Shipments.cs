using System;
using System.Threading.Tasks;

using CPP.API.Filters.Internal;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using QRCoder;

namespace CPP.API.Controllers
{
    public partial class ExternalController
    {
        [Route("shipments/confirmation/qr/{orderId}")]
        [HttpGet]
        public async Task<IActionResult> GenerateConfirmationCode(
            [FromRoute] long orderId,
            [FromQuery] int ppm = 3)
        {
            if (orderId < 1)
            {
                return BadRequest("Invalid order ID");
            }

            Guid? confirmationId = await _shipmentConfirmationService.GetConfirmationId(orderId);
            if (!confirmationId.HasValue)
            {
                return BadRequest("Invalid request");
            }

            byte[] imageData;

            using (QRCodeGenerator qrCodeGenerator = new())
            using (QRCodeData qrCodeData =
                   qrCodeGenerator.CreateQrCode(GetConfirmationUrl(Request, confirmationId.Value), QRCodeGenerator.ECCLevel.Q))
            using (PngByteQRCode qrCode = new(qrCodeData))
            {
                imageData = qrCode.GetGraphic(ppm);
            }

            return File(imageData, "image/png");
        }

        [Route("shipments/confirmation/{confirmationId}")]
        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [ValidateInternalHmacQuery]
        public async Task<IActionResult> ConfirmShipment(Guid confirmationId)
        {
            bool confirmed = await _shipmentConfirmationService.ConfirmShipment(confirmationId);

            return Redirect($"{_shipmentConfirmationOptions.RedirectUrl}?success={confirmed}");
        }

        private static string GetConfirmationUrl(HttpRequest request, Guid confirmationId)
        {
            ValidateInternalHmacQueryAttribute hmacQueryAttribute = new();
            var url = $"{request.Scheme}://{request.Host}/external/shipments/confirmation/{confirmationId}";

            
            return hmacQueryAttribute.AppendHmac(url, request.HttpContext.RequestServices);
        }
    }
}
