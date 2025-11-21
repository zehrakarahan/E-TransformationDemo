using E_TransformationDemo.Application.Data;
using E_TransformationDemo.Application.Dtos.Request;
using E_TransformationDemo.Application.Dtos.Response;
using E_TransformationDemo.Application.Interfaces;
using E_TransformationDemo.Domain.Entities;
using E_TransformationDemo.Domain.Interfaces;
using E_TransformationDemo.Infrastructure.Response;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace E_TransformationDemo.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMemoryCache _cache;
        private readonly IMockService _mockService;
        private readonly IInvoiceStatusLogService _invoiceStatusLogService;
        public InvoiceService(IInvoiceRepository invoiceRepository, IMemoryCache cache,IMockService mockService,
            IInvoiceStatusLogService invoiceStatusLogService)
        {
           _invoiceRepository = invoiceRepository;
            _cache = cache;
            _mockService= mockService;
            _invoiceStatusLogService = invoiceStatusLogService;

        }

        public async Task<Result<MockInvoiceResponse>> InvoiceCheck(InvoiceCheckRequest invoiceCheckRequest)
        {
            var correlationId = Guid.NewGuid();
            if (invoiceCheckRequest != null)
            {
                var mockResponse = _mockService.GetInvoiceStatus(invoiceCheckRequest?.InvoiceNumber,invoiceCheckRequest?.TaxNumber);
                if (mockResponse == null)
                {
                    Console.WriteLine($"[CID:{correlationId}] Request: {JsonConvert.SerializeObject(invoiceCheckRequest)}");
                    var invoice = new InvoiceStatusLog
                    {
                        InvoiceNumber = invoiceCheckRequest.InvoiceNumber,
                        TaxNumber = invoiceCheckRequest.TaxNumber,
                        ResponseCode = "NOTFOUND",
                        ResponseMessage = "Fatura Bulunamadı.",
                        RequestTime = DateTime.Now
                    };
                    await _invoiceStatusLogService.AddAsync(invoice);
                    return new Result<MockInvoiceResponse>(false, mockResponse,
                    "İşlem başarılıdır.", HttpStatusCode.OK.ToString(),
                    "Succeed"
                    );
                }
                else
                {
                    var cacheKey = $"{invoiceCheckRequest.TaxNumber}-{invoiceCheckRequest.InvoiceNumber}";
                    var response = _cache.Get<InvoiceStatusLog>(cacheKey);
                    if (response != null && response.InvoiceNumber == invoiceCheckRequest.InvoiceNumber && response.TaxNumber==invoiceCheckRequest.TaxNumber)
                    {
                        Console.WriteLine($"[CID:{correlationId}] Request: {JsonConvert.SerializeObject(invoiceCheckRequest)}");
                        Console.WriteLine($"[CID:{correlationId}] Cache result: {response}");

                        return new Result<MockInvoiceResponse>(
                           false, mockResponse,
                           "Bu faturaya ait art arda 2 red cevabı alındı. Manuel inceleme gerekiyor.",
                           HttpStatusCode.BadRequest.ToString(),
                           "Blocked"
                       );
                    }
                    else
                    {

                        Console.WriteLine($"[CID:{correlationId}] Request: {JsonConvert.SerializeObject(invoiceCheckRequest)}");
                        Console.WriteLine($"[CID:{correlationId}] Cache result: {response}");
                        var invoice = new InvoiceStatusLog
                        {
                            InvoiceNumber = invoiceCheckRequest.InvoiceNumber,
                            TaxNumber = invoiceCheckRequest.TaxNumber,
                            ResponseCode = "SUCCEED",
                            ResponseMessage = "Fatura Eklendi.",
                            RequestTime = DateTime.Now
                        };
                        await _invoiceStatusLogService.AddAsync(invoice);
                        _cache.Set(cacheKey, invoice, TimeSpan.FromMinutes(1));
                        return new Result<MockInvoiceResponse>(false, mockResponse,
                        "İşlem başarılıdır.", HttpStatusCode.OK.ToString(),
                        "Succeed"
                        );
                    }
                }


            }
            return new Result<MockInvoiceResponse>(
                false, null,
                "İşlem Başarısızdır.",
                HttpStatusCode.InternalServerError.ToString(),
                "Rejected"
            );

        }
        public async Task<Result<Invoice>> AddAsync(Invoice invoice)
        {
            if (invoice == null)
                return new Result<Invoice>(
                    false,null,
                    "Invoice cannot be null.",
                    HttpStatusCode.NotFound.ToString(),
                    "ValidationError"
                );

            var added = await _invoiceRepository.AddAsync(invoice);

            if (added == null)
                return new Result<Invoice>(
                    false,
                    invoice,
                    "Failed to add invoice.",
                    HttpStatusCode.ExpectationFailed.ToString(),
                    "CreateError"
                );

            return new Result<Invoice>(
                true,
                added,
                "Invoice added successfully",
                HttpStatusCode.OK.ToString(),
                "Created"
            );
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var existing = await _invoiceRepository.GetByIdAsync(id);
            if (existing == null)
                return Result.Failure($"Invoice with ID {id} not found.");

            await _invoiceRepository.DeleteAsync(id);
            return Result.Success();
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            var invoices = await _invoiceRepository.GetAllAsync();
            return invoices ?? Enumerable.Empty<Invoice>();
        }

        public async Task<Result<Invoice>> GetByIdAsync(int id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
                return new Result<Invoice>(
                    false,
                    null,
                    $"Invoice with ID {id} not found.",
                    HttpStatusCode.NotFound.ToString(),
                    "NotFound"
                );

            return new Result<Invoice>(
                true,
                invoice,
                "Invoice retrieved successfully",
                 HttpStatusCode.OK.ToString(),
                "Success"
            );
        }



        public async Task<Result<Invoice>> UpdateAsync(Invoice invoice)
        {
            if (invoice == null)
                return new Result<Invoice>(false, null, "Invoice cannot be null.", HttpStatusCode.BadRequest.ToString(), "ValidationError"
                );

            var existing = await _invoiceRepository.GetByIdAsync(invoice.Id);
            if (existing == null)
                return new Result<Invoice>(
                    false, null, $"Invoice with ID {invoice.Id} not found.", HttpStatusCode.NotFound.ToString(),
                    "NotFound"
                );

            var updated = await _invoiceRepository.UpdateAsync(invoice);
            if (updated == null)
                return new Result<Invoice>(
                    false, invoice,"Failed to update invoice.",HttpStatusCode.OK.ToString(),
                    "UpdateError"
                );

            return new Result<Invoice>(
                true,
                updated,
                "Invoice updated successfully",
                HttpStatusCode.OK.ToString(),
                "Success"
            );
        }
    }
}
