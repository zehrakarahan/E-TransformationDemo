using E_TransformationDemo.Application.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Data
{
    public class MockInvoiceData
    {
        public static List<MockInvoiceResponse> Responses = new List<MockInvoiceResponse>
    {
            new MockInvoiceResponse
            {
                InvoiceNumber = "FAT20251411001",
                TaxNumber = "1234567890",
                ResponseCode = "APPROVED",
                Message = "Fatura onaylandı"
            },
            new MockInvoiceResponse
            {
                InvoiceNumber = "FAT20251411002",
                TaxNumber = "1234567890",
                ResponseCode = "REJECTED",
                Message = "Hatalı imza"
            },
              new MockInvoiceResponse
            {
                InvoiceNumber = "FAT20251411003",
                TaxNumber = "1234567890",
                ResponseCode = "APPROVED",
                Message = "Fatura Onaylandı"
            }
    };
    }
}
