using E_TransformationDemo.Application.Dtos.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Interfaces
{
    public interface IMockService
    {
        MockInvoiceResponse GetInvoiceStatus(string invoiceNumber, string taxNumber);
    }
}
