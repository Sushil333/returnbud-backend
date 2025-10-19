using System.ComponentModel.DataAnnotations;

namespace ReturnBud.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string InvoiceNumber { get; set; }
        public string ItemName { get; set; }
        public string ItemSize { get; set; }
        public string DropOffStore { get; set; }
        public string RefundDestination { get; set; }
        public double Price { get; set; }
        public string PickupAddress { get; set; }
        public DateTime PickupDate { get; set; }
        public string PickupTime { get; set; }
        public string? AdditionalNotes { get; set; }
        public string Status { get; set; }
        public User User { get; set; } = null!;
    }
}
