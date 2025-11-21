using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Domain.Entities
{
    public class InvoiceStatusLog
    {
        public int Id { get; set; }
        public string? InvoiceNumber { get; set; }
        public string? TaxNumber { get; set; }
        public string? ResponseCode { get; set; }
        public string? ResponseMessage { get; set; }
        public DateTime RequestTime { get; set; }
    }
}
