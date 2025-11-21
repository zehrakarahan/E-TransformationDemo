
using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Infrastructure.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Domain.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice> GetByIdAsync(int id);
        Task<IEnumerable<Invoice?>> GetAllAsync();
        Task<Invoice> AddAsync(Invoice product);
        Task<Invoice> UpdateAsync(Invoice product);
        Task DeleteAsync(int id);

        Task<Invoice?> GetByFilterAsync(Expression<Func<Invoice, bool>> filter);
    }
}
