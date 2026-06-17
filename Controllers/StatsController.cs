using Microsoft.AspNetCore.Mvc;
using Shortly.Application.DTOs;
using Shortly.Application.Interfaces;

namespace Shortly.Controllers;

[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly ILinkService _linkService;

    public StatsController(ILinkService linkService)
    {
        _linkService = linkService;
    }

    [HttpGet]
    [Produces("application/json", "application/xml")]
    public async Task<IActionResult> GetStats()
    {
        var links = await _linkService.GetAllLinks();
        var totalLinks = links.Count;
        var totalClicks = links.Sum(l => l.Clicks);

        var stats = new StatsResponse
        {
            TotalLinks = totalLinks,
            TotalClicks = totalClicks
        };

        return Ok(stats);
    }
}
