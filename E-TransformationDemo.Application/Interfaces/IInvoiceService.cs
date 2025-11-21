
using E_TransformationDemo.Application.Dtos.Request;
using E_TransformationDemo.Application.Dtos.Response;
using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Infrastructure.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<Result<Invoice>> AddAsync(Invoice invoice);
        Task<Result> DeleteAsync(int id);
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<Result<Invoice>> GetByIdAsync(int id);
        Task<Result<Invoice>> UpdateAsync(Invoice invoice);

        Task<Result<MockInvoiceResponse>> InvoiceCheck(InvoiceCheckRequest invoiceCheckRequest);
    }
}
