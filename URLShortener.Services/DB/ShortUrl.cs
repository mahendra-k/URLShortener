using System;
using System.Collections.Generic;
using System.Text;

namespace URLShortener.Services.DB
{
    public class ShortUrl
    {
        public long Id { get; set; }
        public string ShortCode { get; set; } = null!;
        public string OriginalUrl { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public long ClickCount { get; set; }
    }
}
