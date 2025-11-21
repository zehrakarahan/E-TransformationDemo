using E_TransformationDemo.Application.Interfaces;
using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Domain.Interfaces;
using E_TransformationDemo.Infrastructure.Interfaces;
using E_TransformationDemo.Infrastructure.Repositories;
using E_TransformationDemo.Infrastructure.Response;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Services
{
    public class InvoiceStatusLogService : IInvoiceStatusLogService
    {
        private readonly IInvoiceLogs  _invoiceLogs;
        public InvoiceStatusLogService(IInvoiceLogs invoiceLogs)
        {
            _invoiceLogs = invoiceLogs;
          

        }
        public async Task<Result<InvoiceStatusLog>> AddAsync(InvoiceStatusLog invoiceLogs)
        {
            if (invoiceLogs == null)
                return new Result<InvoiceStatusLog>(
                    false, null,
                    "Invoice cannot be null.",
                    HttpStatusCode.NotFound.ToString(),
                    "ValidationError"
                );

            var added = await _invoiceLogs.AddAsync(invoiceLogs);

            if (added == null)
                return new Result<InvoiceStatusLog>(
                    false,
                    invoiceLogs,
                    "Failed to add invoice.",
                    HttpStatusCode.ExpectationFailed.ToString(),
                    "CreateError"
                );

            return new Result<InvoiceStatusLog>(
                true,
                added,
                "Invoice added successfully",
                HttpStatusCode.OK.ToString(),
                "Created"
            );
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var existing = await _invoiceLogs.GetByIdAsync(id);
            if (existing == null)
                return Result.Failure($"Invoice with ID {id} not found.");

            await _invoiceLogs.DeleteAsync(id);
            return Result.Success();
        }

        public async Task<IEnumerable<InvoiceStatusLog>> GetAllAsync()
        {
            var invoicesLogs = await _invoiceLogs.GetAllAsync();
            return invoicesLogs ?? Enumerable.Empty<InvoiceStatusLog>();
        }

        public async Task<Result<InvoiceStatusLog>> GetByIdAsync(int id)
        {
            var invoiceLogs = await _invoiceLogs.GetByIdAsync(id);
            if (invoiceLogs == null)
                return new Result<InvoiceStatusLog>(
                    false,
                    null,
                    $"Invoice with ID {id} not found.",
                    HttpStatusCode.NotFound.ToString(),
                    "NotFound"
                );

            return new Result<InvoiceStatusLog>(
                true,
                invoiceLogs,
                "Invoice retrieved successfully",
                 HttpStatusCode.OK.ToString(),
                "Success"
            );
        }



        public async Task<Result<InvoiceStatusLog>> UpdateAsync(InvoiceStatusLog invoice)
        {
            if (invoice == null)
                return new Result<InvoiceStatusLog>(false, null, "Invoice cannot be null.", HttpStatusCode.BadRequest.ToString(), "ValidationError"
                );

            var existing = await _invoiceLogs.GetByIdAsync(invoice.Id);
            if (existing == null)
                return new Result<InvoiceStatusLog>(
                    false, null, $"Invoice with ID {invoice.Id} not found.", HttpStatusCode.NotFound.ToString(),
                    "NotFound"
                );

            var updated = await _invoiceLogs.UpdateAsync(invoice);
            if (updated == null)
                return new Result<InvoiceStatusLog>(
                    false, invoice, "Failed to update invoice.", HttpStatusCode.OK.ToString(),
                    "UpdateError"
                );

            return new Result<InvoiceStatusLog>(
                true,
                updated,
                "Invoice updated successfully",
                HttpStatusCode.OK.ToString(),
                "Success"
            );
        }
    }
}
