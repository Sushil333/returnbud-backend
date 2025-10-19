using System.ComponentModel.DataAnnotations;

namespace ReturnBud.Models
{
    public class User
    {
        public int Id { get; set; }
        [Required, MaxLength(256)]
        public string Email { get; set; } = null!;
        [MaxLength(128)]
        public string? FirstName { get; set; }
        [MaxLength(128)]
        public string? LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ModifiedAt { get; set; }

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
