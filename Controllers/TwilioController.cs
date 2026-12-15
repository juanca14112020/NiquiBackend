using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Twilio.Rest.Api.V2010.Account;

namespace NiquiBackend.Controllers;

[ApiController]
[Route("api/twilio")]
[Authorize(Policy = "AnyAuthenticatedRole")]
public class TwilioController : ControllerBase
{
    private readonly ILogger<TwilioController> _logger;

    public TwilioController(ILogger<TwilioController> logger)
    {
        _logger = logger;
    }

    // Saldo actual de la cuenta de Twilio (usa las credenciales de TwilioClient.Init en Program.cs)
    [HttpGet("balance")]
    public async Task<IActionResult> GetBalance()
    {
        try
        {
            var result = await BalanceResource.FetchAsync();

            decimal? amount = decimal.TryParse(
                result.Balance,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture,
                out var parsed) ? parsed : null;

            return Ok(new { balance = amount, currency = result.Currency });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error consultando el saldo de Twilio");
            return StatusCode(502, new { message = "No se pudo consultar el saldo de Twilio." });
        }
    }
}
