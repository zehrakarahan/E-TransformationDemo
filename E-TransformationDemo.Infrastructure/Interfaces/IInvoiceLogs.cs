using E_TransformationDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Infrastructure.Interfaces
{
    public interface IInvoiceLogs
    {
        Task<InvoiceStatusLog> GetByIdAsync(int id);
        Task<IEnumerable<InvoiceStatusLog?>> GetAllAsync();
        Task<InvoiceStatusLog> AddAsync(InvoiceStatusLog product);
        Task<InvoiceStatusLog> UpdateAsync(InvoiceStatusLog product);
        Task DeleteAsync(int id);

        Task<InvoiceStatusLog?> GetByFilterAsync(Expression<Func<InvoiceStatusLog, bool>> filter);
    }
}
