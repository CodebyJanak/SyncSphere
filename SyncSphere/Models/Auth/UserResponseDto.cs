using System;

namespace SyncSphere.Models.Auth
{
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string ProfileImage { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
