using System.ComponentModel.DataAnnotations;

namespace DeliveryApp.Api.Contracts;

public class CreateOrderRequest
{
    [Required(ErrorMessage = "Город отправителя обязателен")]
    [MaxLength(200)]
    public string SenderCity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Адрес отправителя обязателен")]
    [MaxLength(500)]
    public string SenderAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Город получателя обязателен")]
    [MaxLength(200)]
    public string RecipientCity { get; set; } = string.Empty;

    [Required(ErrorMessage = "Адрес получателя обязателен")]
    [MaxLength(500)]
    public string RecipientAddress { get; set; } = string.Empty;

    [Required(ErrorMessage = "Вес груза обязателен")]
    [Range(0.001, 100000, ErrorMessage = "Вес должен быть от 0.001 до 100 000 кг")]
    public decimal? Weight { get; set; }

    [Required(ErrorMessage = "Дата забора груза обязательна")]
    public DateOnly? PickupDate { get; set; }
}
