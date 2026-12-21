using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SyncSphere.Models
{
    public class Message
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int MessageId { get; set; }

        public int ConversationId { get; set; }

        public int SenderId { get; set; }

        [Required]
        [StringLength(4000)]
        public string MessageText { get; set; }

        public DateTime SentAt { get; set; }

        public bool IsEdited { get; set; }

        public virtual Conversation Conversation { get; set; }
        public virtual User Sender { get; set; }
    }
}
