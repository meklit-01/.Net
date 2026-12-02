using AddisEats.Api.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DeliveryController : ControllerBase
{
    private readonly DeliveryOptions _deliveryOptions;

    public DeliveryController(
        IOptions<DeliveryOptions> options)
    {
        _deliveryOptions = options.Value;
    }
    [Authorize]
    [HttpGet]
    public IActionResult GetDeliveryOptions()
    {
        return Ok(new
        {
            FreeAboveEtb = _deliveryOptions.FreeAboveEtb,
            DefaultFeeEtb = _deliveryOptions.DefaultFeeEtb
        });
    }
}
