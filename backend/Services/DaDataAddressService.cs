using System.Text.Json;
using System.Text.Json.Serialization;
using DeliveryApp.Api.Contracts;

namespace DeliveryApp.Api.Services;

/// <summary>
/// Проверка и подсказки городов/адресов через API подсказок DaData
/// (https://dadata.ru/api/suggest/address/). Ключ задается в конфигурации DaData:ApiKey.
/// При недоступности сервиса заказ не блокируется — остаются форматные проверки.
/// </summary>
public class DaDataAddressService(HttpClient http, ILogger<DaDataAddressService> logger) : IAddressService
{
    private const string SuggestUrl = "suggestions/api/4_1/rs/suggest/address";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public async Task<IReadOnlyList<string>> SuggestCitiesAsync(string query, CancellationToken ct)
    {
        var suggestions = await QuerySuggestionsAsync(new SuggestRequest
        {
            Query = query,
            Count = 7,
            FromBound = new Bound("city"),
            ToBound = new Bound("settlement"),
        }, ct) ?? [];

        return suggestions
            .Select(s => s.Data?.City ?? s.Data?.SettlementWithType ?? s.Value)
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .Select(v => v!)
            .Distinct()
            .ToList();
    }

    public async Task<IReadOnlyList<string>> SuggestAddressesAsync(string city, string query, CancellationToken ct)
    {
        var suggestions = await QuerySuggestionsAsync(new SuggestRequest
        {
            Query = query,
            Count = 7,
            Locations = [new Location { City = city }, new Location { Settlement = city }],
            FromBound = new Bound("street"),
            ToBound = new Bound("house"),
            RestrictValue = true,
        }, ct) ?? [];

        return suggestions.Select(s => s.Value).Distinct().ToList();
    }

    public async Task<IReadOnlyList<AddressCheckError>> ValidateAsync(CreateOrderRequest request, CancellationToken ct)
    {
        // Сначала дешевые форматные проверки — в DaData идем только с осмысленным вводом
        var errors = new List<AddressCheckError>(AddressFormat.Validate(request));

        if (!errors.Any(e => e.Field == nameof(request.SenderCity)))
        {
            await CheckCityExistsAsync(errors, nameof(request.SenderCity), request.SenderCity, "Город отправителя", ct);
        }
        if (!errors.Any(e => e.Field == nameof(request.RecipientCity)))
        {
            await CheckCityExistsAsync(errors, nameof(request.RecipientCity), request.RecipientCity, "Город получателя", ct);
        }
        if (errors.Count == 0)
        {
            await CheckAddressExistsAsync(errors, nameof(request.SenderAddress),
                request.SenderCity, request.SenderAddress, "Адрес отправителя", ct);
            await CheckAddressExistsAsync(errors, nameof(request.RecipientAddress),
                request.RecipientCity, request.RecipientAddress, "Адрес получателя", ct);
        }

        return errors;
    }

    private async Task CheckCityExistsAsync(
        List<AddressCheckError> errors, string field, string city, string label, CancellationToken ct)
    {
        var query = city.Trim();
        var suggestions = await QuerySuggestionsAsync(new SuggestRequest
        {
            Query = query,
            Count = 5,
            FromBound = new Bound("city"),
            ToBound = new Bound("settlement"),
        }, ct, failOpen: true);

        if (suggestions is null)
        {
            return; // DaData недоступна — не блокируем заказ
        }

        var found = suggestions.Any(s =>
            string.Equals(s.Data?.City, query, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(s.Data?.Settlement, query, StringComparison.OrdinalIgnoreCase));

        if (!found)
        {
            errors.Add(new AddressCheckError(field, $"{label}: город «{query}» не найден"));
        }
    }

    private async Task CheckAddressExistsAsync(
        List<AddressCheckError> errors, string field, string city, string address, string label, CancellationToken ct)
    {
        var suggestions = await QuerySuggestionsAsync(new SuggestRequest
        {
            Query = address.Trim(),
            Count = 5,
            Locations = [new Location { City = city.Trim() }, new Location { Settlement = city.Trim() }],
            FromBound = new Bound("street"),
            ToBound = new Bound("house"),
            RestrictValue = true,
        }, ct, failOpen: true);

        if (suggestions is null)
        {
            return; // DaData недоступна — не блокируем заказ
        }

        if (!suggestions.Any(s => !string.IsNullOrEmpty(s.Data?.House)))
        {
            errors.Add(new AddressCheckError(field,
                $"{label}: адрес не найден в этом городе, проверьте улицу и номер дома"));
        }
    }

    /// <summary>
    /// Запрос к DaData. При failOpen=true сетевые ошибки возвращают null (сервис недоступен),
    /// иначе — пустой список.
    /// </summary>
    private async Task<List<Suggestion>?> QuerySuggestionsAsync(
        SuggestRequest request, CancellationToken ct, bool failOpen = false)
    {
        try
        {
            var response = await http.PostAsJsonAsync(SuggestUrl, request, JsonOptions, ct);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<SuggestResponse>(JsonOptions, ct);
            return body?.Suggestions ?? [];
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            logger.LogWarning(ex, "Запрос к DaData не удался");
            return failOpen ? null : [];
        }
    }

    private class SuggestRequest
    {
        public required string Query { get; init; }
        public int Count { get; init; }
        public Bound? FromBound { get; init; }
        public Bound? ToBound { get; init; }
        public List<Location>? Locations { get; init; }
        public bool? RestrictValue { get; init; }
    }

    private record Bound(string Value);

    private class Location
    {
        public string? City { get; init; }
        public string? Settlement { get; init; }
    }

    private class SuggestResponse
    {
        public List<Suggestion>? Suggestions { get; init; }
    }

    private class Suggestion
    {
        public string Value { get; init; } = string.Empty;
        public SuggestionData? Data { get; init; }
    }

    private class SuggestionData
    {
        public string? City { get; init; }
        public string? Settlement { get; init; }
        public string? SettlementWithType { get; init; }
        public string? House { get; init; }
    }
}
