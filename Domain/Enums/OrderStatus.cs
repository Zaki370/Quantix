// Domain/Enums/OrderStatus.cs
namespace Domain.Enums;

public enum OrderStatus
{
    Pending = 0,      // Wartet auf Zahlung
    Paid = 1,         // Bezahlt
    Processing = 2,   // In Bearbeitung
    Shipped = 3,      // Versendet
    Delivered = 4,    // Zugestellt
    Cancelled = 5,    // Storniert
    Refunded = 6      // Rückerstattet
}