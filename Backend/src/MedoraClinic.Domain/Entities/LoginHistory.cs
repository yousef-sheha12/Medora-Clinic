using MedoraClinic.Domain.Common;

namespace MedoraClinic.Domain.Entities
{
    public class LoginHistory : BaseEntity
    {
        public int? UserId { get; set; }
        public User? User { get; set; }

        public string IpAddress { get; set; } = string.Empty;
        public string UserAgent { get; set; } = string.Empty;
        public DateTime LoggedInAt { get; set; } = DateTime.UtcNow;
        public bool Succeeded { get; set; }
    }
}
