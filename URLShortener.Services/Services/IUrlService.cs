public interface IUrlService
{
    Task<string> CreateShortUrlAsync(string originalUrl);
    Task<string?> GetOriginalUrlAsync(string shortCode);
}
