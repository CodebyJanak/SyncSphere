using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class TeamMember
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TeamMemberId { get; set; }

        public int TeamId { get; set; }

        public int UserId { get; set; }

        public DateTime JoinedAt { get; set; }

        public virtual Team Team { get; set; }
        public virtual User User { get; set; }
    }
}
