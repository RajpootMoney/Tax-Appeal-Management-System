using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using TaxAppealPlatform.Application.DTOs;
using TaxAppealPlatform.Application.Services;
using TaxAppealPlatform.Infrastructure.Identity.Authorization;

namespace TaxAppealPlatform.Presentation.Controllers;

/// <summary>
/// Controller for agent operations.
/// </summary>
[Authorize(Policy = Policies.CanManageAgents)]
[Route("Agents")]
public class AgentsController : Controller
{
    private readonly IAgentService _agentService;
    private readonly ILogger<AgentsController> _logger;

    public AgentsController(
        IAgentService agentService,
        ILogger<AgentsController> logger)
    {
        _agentService = agentService;
        _logger = logger;
    }

    /// <summary>
    /// GET: Agents/Dashboard/5
    /// Shows agent dashboard with statistics and recent appeals.
    /// </summary>
    [HttpGet("Dashboard/{agentId}")]
    [OutputCache(Duration = 300)] // Cache for 5 minutes
    public async Task<IActionResult> Dashboard(Guid agentId, int? year = null)
    {
        try
        {
            var query = new GetAgentDashboardQuery
            {
                AgentId = agentId,
                Year = year
            };

            var dashboard = await _agentService.GetAgentDashboardAsync(query);
            return View(dashboard);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading agent dashboard: {Error}", ex.Message);
            // Return to agents list on error
            return RedirectToAction(nameof(Index));
        }
    }

    /// <summary>
    /// GET: Agents
    /// Lists all active agents.
    /// </summary>
    [HttpGet]
    [OutputCache(Duration = 1800)] // Cache for 30 minutes (agent list changes infrequently)
    public async Task<IActionResult> Index()
    {
        try
        {
            var agents = await _agentService.GetActiveAgentsAsync();
            return View(agents);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading agents");
            // Return empty list instead of error page
            return View(Enumerable.Empty<AgentDto>());
        }
    }

    /// <summary>
    /// GET: Agents/Details/5
    /// Shows agent details.
    /// </summary>
    [HttpGet("Details/{id}")]
    [OutputCache(Duration = 600, VaryByQueryKeys = new[] { "id" })]
    public async Task<IActionResult> Details(Guid id)
    {
        var agent = await _agentService.GetAgentByIdAsync(id);
        if (agent == null)
        {
            return NotFound();
        }

        return View(agent);
    }

    /// <summary>
    /// GET: Agents/GetActiveAgents
    /// AJAX endpoint to get active agents (for dropdowns).
    /// </summary>
    [HttpGet("GetActiveAgents")]
    public async Task<IActionResult> GetActiveAgents()
    {
        try
        {
            var agents = await _agentService.GetActiveAgentsAsync();
            return Json(agents);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading active agents");
            return Json(new { error = "An error occurred while loading agents." });
        }
    }
}

