using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Infrastructure.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Interfaces
{
    public interface IInvoiceStatusLogService
    {
        Task<Result<InvoiceStatusLog>> AddAsync(InvoiceStatusLog invoice);
        Task<Result> DeleteAsync(int id);
        Task<IEnumerable<InvoiceStatusLog>> GetAllAsync();
        Task<Result<InvoiceStatusLog>> GetByIdAsync(int id);
        Task<Result<InvoiceStatusLog>> UpdateAsync(InvoiceStatusLog invoice);
    }
}
