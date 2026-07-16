namespace DeliveryApp.Api.Models;

public class Order
{
    public int Id { get; set; }

    /// <summary>Автоматически генерируемый номер заказа, например "ORD-000001".</summary>
    public string OrderNumber { get; set; } = string.Empty;

    public string SenderCity { get; set; } = string.Empty;
    public string SenderAddress { get; set; } = string.Empty;
    public string RecipientCity { get; set; } = string.Empty;
    public string RecipientAddress { get; set; } = string.Empty;

    /// <summary>Вес груза в килограммах.</summary>
    public decimal Weight { get; set; }

    /// <summary>Дата забора груза.</summary>
    public DateOnly PickupDate { get; set; }

    public DateTime CreatedAt { get; set; }
}
