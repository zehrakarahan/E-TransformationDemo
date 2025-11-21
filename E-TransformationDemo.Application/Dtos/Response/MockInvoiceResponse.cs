using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Dtos.Response
{
    public class MockInvoiceResponse
    {
        public string? InvoiceNumber { get; set; }
        public string? TaxNumber { get; set; }
        public string? ResponseCode { get; set; }
        public string? Message { get; set; }
    }
}
