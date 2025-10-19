using ReturnBud.Models;
using System.ComponentModel.DataAnnotations;

namespace ReturnBud.DTOs
{
    public class CommonRes<T>
    {
        public bool Status { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
    }

    public class OAuthLoginRequest
    {
        public string Email { get; set; } = null!;
        public string ProviderName { get; set; } = null!;
        public string ProviderToken { get; set; } = null!;
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }

    public class PlaceOrderReq
    {
        public int? Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string InvoiceNumber { get; set; }
        public string ItemName { get; set; }
        public string ItemSize { get; set; }
        public double Price { get; set; }
        public string DropOffStore { get; set; }
        public string RefundDestination { get; set; }
        public string PickupAddress { get; set; }
        public DateTime? PickupDate { get; set; }
        public string? PickupTime { get; set; }
        public string? AdditionalNotes { get; set; }
    }

    public class OrderResDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string InvoiceNumber { get; set; }
        public string ItemName { get; set; }
        public string ItemSize { get; set; }
        public double Price { get; set; }
        public string DropOffStore { get; set; }
        public string RefundDestination { get; set; }
        public string PickupAddress { get; set; }
        public DateTime? PickupDate { get; set; }
        public string? PickupTime { get; set; }
        public string? AdditionalNotes { get; set; }
        public string Status { get; set; }
    }

    public class DataTableRes<T>
    {
        public int RecordsTotal { get; set; }
        public int RecordsFiltered { get; set; }
        public List<T> Data { get; set; } = new List<T>();

        public static implicit operator DataTableRes<T>(DataTableRes<object> v)
        {
            throw new NotImplementedException();
        }
    }
}
