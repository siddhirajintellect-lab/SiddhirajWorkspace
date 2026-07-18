using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;

namespace WebAPIAuth.Entities
{
    public class RefreshToken
    {
        [Key]
        public Guid id { get; set;  }
        public string? name { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsRevoked { get; set; }

    }
}
