using Microsoft.AspNetCore.Mvc;
using Shortly.Application.DTOs;
using Shortly.Application.Interfaces;

namespace Shortly.Controllers;

[ApiController]
[Route("api/urls")]
public class UrlsController : ControllerBase
{
    private readonly ILinkService _linkService;

    public UrlsController(ILinkService linkService)
    {
        _linkService = linkService;
    }

    [HttpPost]
    [Consumes("application/json", "application/xml")]
    [Produces("application/json", "application/xml")]
    public async Task<IActionResult> CreateUrl([FromBody] CreateUrlRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Hardcoding UserId = 1 since authentication is not required for the API delivery
        long userId = 1;
        var response = await _linkService.CreateLink(request.Url, userId);

        return CreatedAtAction(nameof(GetUrlById), new { id = response.Id }, response);
    }

    [HttpGet]
    [Produces("application/json", "application/xml")]
    public async Task<IActionResult> GetAllUrls()
    {
        var urls = await _linkService.GetAllLinks();
        return Ok(urls);
    }

    [HttpGet("{id}")]
    [Produces("application/json", "application/xml")]
    public async Task<IActionResult> GetUrlById(long id)
    {
        try
        {
            var url = await _linkService.GetLinkById(id);
            return Ok(url);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUrl(long id)
    {
        try
        {
            await _linkService.DeleteLink(id);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}
