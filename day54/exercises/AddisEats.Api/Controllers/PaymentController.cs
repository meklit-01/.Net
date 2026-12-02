using AddisEats.Api.Services;
using Microsoft.AspNetCore.Mvc;


namespace AddisEats.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentProvider _paymentProvider;

    public PaymentController(IPaymentProvider paymentProvider)
    {
        _paymentProvider = paymentProvider;
    }

    [HttpGet]
    public IActionResult GetPaymentProvider()
    {
        return Ok(new
        {
            Provider = _paymentProvider.GetProviderName()
        });
    }
}