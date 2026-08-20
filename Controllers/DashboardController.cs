using Microsoft.AspNetCore.Mvc;
using DashboardContactsApi.Interfaces;

namespace DashboardContactsApi.Controllers;

[ApiController]
[Route("api/dashboard")]

public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    private readonly IDashboardService _dashboardService = dashboardService;

    /// <summary>
    /// Fetch Active user count using the given function
    /// </summary>
    /// <returns>int</returns>
    [HttpGet("users")]
    public async Task<IActionResult> GetActiveUserCount()
    {
        return Ok(await _dashboardService.GetActiveUserCount());
    }

    /// <summary>
    /// Fetch Organization count using the given function
    /// </summary>
    /// <returns>int</returns>
    [HttpGet("organizations")]
    public async Task<IActionResult> GetOrganizationCount()
    {
        return Ok(await _dashboardService.GetOrganizationCount());
    }
}