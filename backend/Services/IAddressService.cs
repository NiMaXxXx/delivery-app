using DeliveryApp.Api.Contracts;

namespace DeliveryApp.Api.Services;

/// <summary>Ошибка проверки адресных полей заказа: имя поля + сообщение для пользователя.</summary>
public record AddressCheckError(string Field, string Message);

public interface IAddressService
{
    Task<IReadOnlyList<string>> SuggestCitiesAsync(string query, CancellationToken ct);

    Task<IReadOnlyList<string>> SuggestAddressesAsync(string city, string query, CancellationToken ct);

    /// <summary>Проверяет города и адреса заказа. Пустой список — все поля корректны.</summary>
    Task<IReadOnlyList<AddressCheckError>> ValidateAsync(CreateOrderRequest request, CancellationToken ct);
}
