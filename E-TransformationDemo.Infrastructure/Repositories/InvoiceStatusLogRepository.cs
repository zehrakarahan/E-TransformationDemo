using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Infrastructure.Context;
using E_TransformationDemo.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Infrastructure.Repositories
{
    public class InvoiceStatusLogRepository : IInvoiceLogs
    {
        private readonly ApplicationDbContext _context;

        public InvoiceStatusLogRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InvoiceStatusLog> GetByIdAsync(int id)
        {
            return await _context.InvoiceStatusLogs.FindAsync(id) ?? new InvoiceStatusLog();
        }

        public async Task<IEnumerable<InvoiceStatusLog>> GetAllAsync()
        {
            return await _context.InvoiceStatusLogs.ToListAsync();
        }

        public async Task<InvoiceStatusLog> AddAsync(InvoiceStatusLog invoice)
        {
            await _context.InvoiceStatusLogs.AddAsync(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<InvoiceStatusLog> UpdateAsync(InvoiceStatusLog invoice)
        {
            _context.InvoiceStatusLogs.Update(invoice);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task DeleteAsync(int id)
        {
            var invoice = await GetByIdAsync(id);
            _context.InvoiceStatusLogs.Remove(invoice);
            await _context.SaveChangesAsync();
        }
        public async Task<InvoiceStatusLog?> GetByFilterAsync(Expression<Func<InvoiceStatusLog, bool>> filter)
        {
            return await _context.InvoiceStatusLogs.FirstOrDefaultAsync(filter);
        }
    }
}
