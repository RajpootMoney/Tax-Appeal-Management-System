using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using TaxAppealPlatform.Application.DTOs;
using TaxAppealPlatform.Application.Services;
using TaxAppealPlatform.Infrastructure.Identity.Authorization;

namespace TaxAppealPlatform.Presentation.Controllers;

/// <summary>
/// Controller for tax appeal operations.
/// 
/// Clean Architecture: Controllers are thin - they only:
/// - Accept HTTP requests
/// - Validate input (via model binding and filters)
/// - Call application services
/// - Return HTTP responses
/// 
/// No business logic in controllers - all logic is in Application layer.
/// </summary>
[Authorize(Policy = Policies.CanViewAllAppeals)]
[Route("TaxAppeals")]
public class TaxAppealsController : Controller
{
    private readonly ITaxAppealService _taxAppealService;
    private readonly ILogger<TaxAppealsController> _logger;

    public TaxAppealsController(
        ITaxAppealService taxAppealService,
        ILogger<TaxAppealsController> logger)
    {
        _taxAppealService = taxAppealService;
        _logger = logger;
    }

    /// <summary>
    /// GET: TaxAppeals
    /// Displays list of tax appeals with pagination.
    /// </summary>
    [HttpGet("")]
    [HttpGet("Index")]
    [OutputCache(Duration = 300, VaryByQueryKeys = new[] { "status", "page" })]
    public async Task<IActionResult> Index(string? status = null, int page = 1, int pageSize = 20)
    {
        try
        {
            var statusFilter = status ?? "All";
            PagedResult<TaxAppealDto> appeals;

            if (statusFilter == "All" || string.IsNullOrEmpty(status))
            {
                appeals = await _taxAppealService.GetAllAppealsAsync(page, pageSize);
            }
            else
            {
                appeals = await _taxAppealService.GetAppealsByStatusAsync(statusFilter, page, pageSize);
            }

            return View(appeals);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading tax appeals");
            return View(new PagedResult<TaxAppealDto>
            {
                Items = Enumerable.Empty<TaxAppealDto>(),
                TotalCount = 0,
                PageNumber = 1,
                PageSize = 20
            });
        }
    }

    /// <summary>
    /// API endpoint for DataTable server-side processing.
    /// Supports sorting, filtering, pagination, and caching.
    /// </summary>
    [HttpGet("Api/DataTable")]
    [ResponseCache(Duration = 60, VaryByQueryKeys = new[] { "draw", "start", "length", "search", "order", "status" })]
    public async Task<IActionResult> DataTableApi([FromQuery] int draw = 1, [FromQuery] int start = 0, [FromQuery] int length = 25, [FromQuery] string? search = null, [FromQuery] string? status = null)
    {
        try
        {
            // Validate and set defaults
            if (length <= 0) length = 25;
            if (start < 0) start = 0;
            
            // Calculate page number from DataTable start/length
            var page = length > 0 ? (start / length) + 1 : 1;
            var pageSize = length;

            // Get status filter if provided
            var statusFilter = status;

            // Get search term (DataTables sends search[value] in query string)
            var searchTerm = Request.Query["search[value]"].ToString();

            PagedResult<TaxAppealDto> appeals;

            if (string.IsNullOrEmpty(statusFilter) || statusFilter == "All")
            {
                appeals = await _taxAppealService.GetAllAppealsAsync(page, pageSize);
            }
            else
            {
                appeals = await _taxAppealService.GetAppealsByStatusAsync(statusFilter, page, pageSize);
            }

            // Apply client-side search if provided (for simplicity, you can move this to server-side)
            var filteredItems = appeals.Items;
            if (!string.IsNullOrEmpty(searchTerm))
            {
                filteredItems = appeals.Items.Where(a =>
                    (a.PropertyAddress?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.CustomerName?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.AgentName?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (a.Status?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }

            // Apply sorting (simplified - you can enhance this)
            var orderColumn = Request.Query["order[0][column]"].ToString();
            var orderDir = Request.Query["order[0][dir]"].ToString();
            
            if (!string.IsNullOrEmpty(orderColumn) && int.TryParse(orderColumn, out int columnIndex))
            {
                var direction = string.IsNullOrEmpty(orderDir) ? "asc" : orderDir;

                filteredItems = columnIndex switch
                {
                    1 => direction == "asc" 
                        ? filteredItems.OrderBy(a => a.PropertyAddress).ToList()
                        : filteredItems.OrderByDescending(a => a.PropertyAddress).ToList(),
                    2 => direction == "asc"
                        ? filteredItems.OrderBy(a => a.CustomerName).ToList()
                        : filteredItems.OrderByDescending(a => a.CustomerName).ToList(),
                    3 => direction == "asc"
                        ? filteredItems.OrderBy(a => a.AgentName).ToList()
                        : filteredItems.OrderByDescending(a => a.AgentName).ToList(),
                    4 => direction == "asc"
                        ? filteredItems.OrderBy(a => a.TaxYear).ToList()
                        : filteredItems.OrderByDescending(a => a.TaxYear).ToList(),
                    5 => direction == "asc"
                        ? filteredItems.OrderBy(a => a.Status).ToList()
                        : filteredItems.OrderByDescending(a => a.Status).ToList(),
                    _ => filteredItems
                };
            }

            // Return DataTable-compatible response
            var filteredCount = filteredItems.Count();
            var response = new
            {
                draw = draw,
                recordsTotal = appeals.TotalCount,
                recordsFiltered = string.IsNullOrEmpty(searchTerm) ? appeals.TotalCount : filteredCount,
                data = filteredItems.Select(a => new object[]
                {
                    a.Id.ToString().Substring(0, Math.Min(8, a.Id.ToString().Length)) + "...",
                    a.PropertyAddress ?? "N/A",
                    a.CustomerName ?? "N/A",
                    a.AgentName ?? "N/A",
                    a.TaxYear,
                    a.Status,
                    a.OriginalTaxAmount.ToString("C"),
                    a.EstimatedSavings?.ToString("C") ?? "N/A",
                    a.FiledDate?.ToString("MM/dd/yyyy") ?? "N/A",
                    $"<a href='/TaxAppeals/Details/{a.Id}' class='btn btn-sm btn-info'><i class='bi bi-eye'></i> View</a>"
                }).ToList()
            };
            
            _logger.LogInformation("DataTable API response: Draw={Draw}, RecordsTotal={Total}, RecordsFiltered={Filtered}, DataCount={Count}", 
                draw, appeals.TotalCount, string.IsNullOrEmpty(searchTerm) ? appeals.TotalCount : filteredCount, filteredItems.Count());
            
            return Json(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DataTable API");
            return Json(new
            {
                draw = draw,
                recordsTotal = 0,
                recordsFiltered = 0,
                data = new List<object[]>(),
                error = "An error occurred while loading appeals."
            });
        }
    }

    /// <summary>
    /// GET: TaxAppeals/Details/5
    /// Shows details of a specific tax appeal.
    /// </summary>
    [HttpGet("Details/{id}")]
    [OutputCache(Duration = 600, VaryByQueryKeys = new[] { "id" })]
    public async Task<IActionResult> Details(Guid id)
    {
        var appeal = await _taxAppealService.GetTaxAppealByIdAsync(id);
        if (appeal == null)
        {
            return NotFound();
        }

        return View(appeal);
    }

    /// <summary>
    /// GET: TaxAppeals/Create
    /// Shows form to create a new tax appeal.
    /// </summary>
    [HttpGet("Create")]
    [Authorize(Policy = Policies.CanCreateAppeal)]
    public IActionResult Create()
    {
        return View();
    }

    /// <summary>
    /// POST: TaxAppeals/Create
    /// Creates and files a new tax appeal.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Policy = Policies.CanCreateAppeal)]
    public async Task<IActionResult> Create(FileTaxAppealRequest request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        try
        {
            var appeal = await _taxAppealService.FileTaxAppealAsync(request);
            return RedirectToAction(nameof(Details), new { id = appeal.Id });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating tax appeal");
            ModelState.AddModelError("", "An error occurred while creating the tax appeal.");
            return View(request);
        }
    }

    /// <summary>
    /// AJAX endpoint for searching appeals.
    /// Returns JSON for progressive enhancement.
    /// </summary>
    [HttpGet("Search")]
    public async Task<IActionResult> Search(string? status, int page = 1, int pageSize = 20)
    {
        try
        {
            var statusFilter = status ?? "Filed";
            var appeals = await _taxAppealService.GetAppealsByStatusAsync(statusFilter, page, pageSize);
            return Json(appeals);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching appeals");
            return Json(new { error = "An error occurred while searching appeals." });
        }
    }
}
