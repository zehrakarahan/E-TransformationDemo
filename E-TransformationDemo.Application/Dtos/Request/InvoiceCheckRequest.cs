using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Dtos.Request
{
    public class InvoiceCheckRequest
    {
        public string? InvoiceNumber { get; set; }

        public string? TaxNumber { get; set; }
    }
}
