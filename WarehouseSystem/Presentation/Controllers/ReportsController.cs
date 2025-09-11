using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using CsvHelper;
using System.Globalization;
using Application.Services.Interfaces;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using QuestPDF.Infrastructure;

namespace Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ISitesService _sitesService;
        private readonly IProductsService _productsService;
        private readonly IInventoryService _inventoryService;
        private readonly ITransactionsService _transactionsService;

        public ReportsController(ISitesService sitesService, IProductsService productsService, IInventoryService inventoryService, ITransactionsService transactionsService)
        {
            _sitesService = sitesService;
            _productsService = productsService;
            _inventoryService = inventoryService;
            _transactionsService = transactionsService;
        }

        [HttpGet("transactions")]
        [Authorize(Policy = Domain.Constants.Permissions.Reports.View)]
        public async Task<IActionResult> GetTransactionsReport(string format = "pdf")
        {
            var transactions = await _transactionsService.GetTransactionsHistoryAsync();

            if (format.ToLower() == "pdf")
            {
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Header()
                            .Text("Transactions Report")
                            .SemiBold().FontSize(36).FontColor(Colors.Blue.Medium);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(x =>
                            {
                                x.Spacing(20);

                                x.Item().Text("Transactions List:");
                                foreach (var transaction in transactions)
                                {
                                    x.Item().Text($"ID: {transaction.Id}, Type: {transaction.TransactionType}, Timestamp: {transaction.Timestamp}");
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                            });
                    });
                }).GeneratePdf();

                return File(pdf, "application/pdf", "transactions-report.pdf");
            }

            if (format.ToLower() == "csv")
            {
                using (var memoryStream = new MemoryStream())
                using (var writer = new StreamWriter(memoryStream))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(transactions);
                    writer.Flush();
                    return File(memoryStream.ToArray(), "text/csv", "transactions-report.csv");
                }
            }

            return BadRequest("Invalid format specified. Please use 'pdf' or 'csv'.");
        }

        [HttpGet("inventory")]
        [Authorize(Policy = Domain.Constants.Permissions.Reports.View)]
        public async Task<IActionResult> GetInventoryReport(string format = "pdf")
        {
            var items = await _inventoryService.GetAllItemsAsync();

            if (format.ToLower() == "pdf")
            {
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Header()
                            .Text("Inventory Report")
                            .SemiBold().FontSize(36).FontColor(Colors.Blue.Medium);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(x =>
                            {
                                x.Spacing(20);

                                x.Item().Text("Inventory Items:");
                                foreach (var item in items)
                                {
                                    x.Item().Text($"Product ID: {item.ProductId}, Quantity: {item.Quantity}, Site ID: {item.SiteId}");
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                            });
                    });
                }).GeneratePdf();

                return File(pdf, "application/pdf", "inventory-report.pdf");
            }

            if (format.ToLower() == "csv")
            {
                using (var memoryStream = new MemoryStream())
                using (var writer = new StreamWriter(memoryStream))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(items);
                    writer.Flush();
                    return File(memoryStream.ToArray(), "text/csv", "inventory-report.csv");
                }
            }

            return BadRequest("Invalid format specified. Please use 'pdf' or 'csv'.");
        }

        [HttpGet("products")]
        [Authorize(Policy = Domain.Constants.Permissions.Reports.View)]
        public async Task<IActionResult> GetProductsReport(string format = "pdf")
        {
            var products = await _productsService.List();

            if (format.ToLower() == "pdf")
            {
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(12));

                        page.Header()
                            .Text("Products Report")
                            .SemiBold().FontSize(36).FontColor(Colors.Blue.Medium);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(x =>
                            {
                                x.Spacing(20);

                                x.Item().Text("Products List:");
                                foreach (var product in products)
                                {
                                    x.Item().Text($"{product.Name} - {product.Price:C}");
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                            });
                    });
                }).GeneratePdf();

                return File(pdf, "application/pdf", "products-report.pdf");
            }

            if (format.ToLower() == "csv")
            {
                using (var memoryStream = new MemoryStream())
                using (var writer = new StreamWriter(memoryStream))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(products);
                    writer.Flush();
                    return File(memoryStream.ToArray(), "text/csv", "products-report.csv");
                }
            }

            return BadRequest("Invalid format specified. Please use 'pdf' or 'csv'.");
        }

        [HttpGet("sites")]
        [Authorize(Policy = Domain.Constants.Permissions.Reports.View)]
        public IActionResult GetSitesReport(string format = "pdf")
        {
            var sites = _sitesService.List();

            if (format.ToLower() == "pdf")
            {
                var pdf = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(20));

                        page.Header()
                            .Text("Sites Report")
                            .SemiBold().FontSize(36).FontColor(Colors.Blue.Medium);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(x =>
                            {
                                x.Spacing(20);

                                x.Item().Text("Sites List:");
                                foreach (var site in sites)
                                {
                                    x.Item().Text(site.Name);
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(x =>
                            {
                                x.Span("Page ");
                                x.CurrentPageNumber();
                            });
                    });
                }).GeneratePdf();

                return File(pdf, "application/pdf", "sites-report.pdf");
            }

            if (format.ToLower() == "csv")
            {
                using (var memoryStream = new MemoryStream())
                using (var writer = new StreamWriter(memoryStream))
                using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
                {
                    csv.WriteRecords(sites);
                    writer.Flush();
                    return File(memoryStream.ToArray(), "text/csv", "sites-report.csv");
                }
            }

            return BadRequest("Invalid format specified. Please use 'pdf' or 'csv'.");
        }
    }
}
