using E_TransformationDemo.Application.Dtos.Request;
using E_TransformationDemo.Application.Interfaces;
using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Infrastructure.Response;
using Microsoft.AspNetCore.Mvc;



namespace E_TransformationDemo.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
                _invoiceService = invoiceService;
        }

        [HttpPost("Check")]
        public async Task<IActionResult> InvoiceCheck([FromBody]InvoiceCheckRequest invoiceCheckRequest)
        {
            var productDto = await _invoiceService.InvoiceCheck(invoiceCheckRequest);
            return Ok(productDto);
        }

       
       
    }
}
