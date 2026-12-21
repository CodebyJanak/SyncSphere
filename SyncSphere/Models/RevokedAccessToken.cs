using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class RevokedAccessToken
    {
        [Key]
        [StringLength(64)]
        public string TokenHash { get; set; }

        [Index("IX_RevokedAccessTokens_ExpiresAtUtc")]
        public DateTime ExpiresAtUtc { get; set; }
    }
}
