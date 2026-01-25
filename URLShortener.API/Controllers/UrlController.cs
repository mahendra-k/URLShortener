using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/url")]
public class UrlController : ControllerBase
{
    private readonly IUrlService _service;

    public UrlController(IUrlService service)
    {
        _service = service;
    }

    [HttpPost("shorten")]
    public async Task<IActionResult> Shorten([FromBody] string originalUrl)
    {
        var shortCode = await _service.CreateShortUrlAsync(originalUrl);
        return Ok(new { shortUrl = $"https://yourdomain.com/{shortCode}" });
    }

    [HttpGet("{shortCode}")]
    public async Task<IActionResult> RedirectToOriginal(string shortCode)
    {
        var originalUrl = await _service.GetOriginalUrlAsync(shortCode);
        if (originalUrl == null)
            return NotFound();

        return Redirect(originalUrl);
    }
}
