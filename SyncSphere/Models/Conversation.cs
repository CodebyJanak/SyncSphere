using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class Conversation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ConversationId { get; set; }

        [StringLength(200)]
        public string ConversationName { get; set; }

        public ConversationType ConversationType { get; set; }

        public DateTime CreatedAt { get; set; }

        public virtual ICollection<ConversationMember> Members { get; set; } = new HashSet<ConversationMember>();
        public virtual ICollection<Message> Messages { get; set; } = new HashSet<Message>();
    }
}
