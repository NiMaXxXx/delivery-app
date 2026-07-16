using DeliveryApp.Api.Contracts;

namespace DeliveryApp.Api.Services;

/// <summary>
/// Запасной вариант без ключа DaData: подсказок нет, проверки — только форматные.
/// </summary>
public class OfflineAddressService : IAddressService
{
    public Task<IReadOnlyList<string>> SuggestCitiesAsync(string query, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<string>>([]);

    public Task<IReadOnlyList<string>> SuggestAddressesAsync(string city, string query, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<string>>([]);

    public Task<IReadOnlyList<AddressCheckError>> ValidateAsync(CreateOrderRequest request, CancellationToken ct) =>
        Task.FromResult(AddressFormat.Validate(request));
}
