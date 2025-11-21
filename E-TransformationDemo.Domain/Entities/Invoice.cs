using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Domain.Entities
{
    public class Invoice:BaseEntity
    {
        public string? InvoiceNumber { get; set; }

        public string? TaxNumber { get; set; }

        public string? ResponseCode { get; set; }

        public string? ResponseMessage { get; set; }
 
        public DateTime InvoiceDate { get; set; }

        public decimal TotalFee { get; set; }
    }
}
