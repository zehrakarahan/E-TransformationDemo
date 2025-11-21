using E_TransformationDemo.Application.Data;
using E_TransformationDemo.Application.Dtos.Response;
using E_TransformationDemo.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Services
{
    public class MockService : IMockService
    {
        public MockInvoiceResponse? GetInvoiceStatus(string invoiceNumber, string taxNumber)
        {
            try
            {
                if (MockInvoiceData.Responses?.Any() != true)
                    return null;

                if (string.IsNullOrEmpty(invoiceNumber) || string.IsNullOrEmpty(taxNumber))
                    return null;

                return MockInvoiceData.Responses
                    .Where(x => x != null) 
                    .FirstOrDefault(x =>
                        x.InvoiceNumber == invoiceNumber &&
                        x.TaxNumber == taxNumber);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetInvoiceStatus: {ex.Message}");
                return null;
            }
        }
    }
}
