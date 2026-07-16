using System.Text.RegularExpressions;
using DeliveryApp.Api.Contracts;

namespace DeliveryApp.Api.Services;

/// <summary>
/// Форматные проверки городов и адресов, не требующие внешних сервисов.
/// Первая линия «защиты от дурака»: работают всегда, независимо от наличия ключа DaData.
/// </summary>
public static partial class AddressFormat
{
    [GeneratedRegex(@"^[А-Яа-яЁёA-Za-z][А-Яа-яЁёA-Za-z\s.\-]*$")]
    private static partial Regex CityRegex();

    [GeneratedRegex(@"[А-Яа-яЁёA-Za-z]")]
    private static partial Regex LetterRegex();

    [GeneratedRegex(@"\d")]
    private static partial Regex DigitRegex();

    public static IReadOnlyList<AddressCheckError> Validate(CreateOrderRequest request)
    {
        var errors = new List<AddressCheckError>();

        CheckCity(errors, nameof(request.SenderCity), request.SenderCity, "Город отправителя");
        CheckCity(errors, nameof(request.RecipientCity), request.RecipientCity, "Город получателя");
        CheckAddress(errors, nameof(request.SenderAddress), request.SenderAddress, "Адрес отправителя");
        CheckAddress(errors, nameof(request.RecipientAddress), request.RecipientAddress, "Адрес получателя");

        return errors;
    }

    private static void CheckCity(List<AddressCheckError> errors, string field, string value, string label)
    {
        var city = value.Trim();
        if (city.Length < 2 || !CityRegex().IsMatch(city))
        {
            errors.Add(new AddressCheckError(field,
                $"{label}: название города может содержать только буквы, пробелы и дефисы"));
        }
    }

    private static void CheckAddress(List<AddressCheckError> errors, string field, string value, string label)
    {
        var address = value.Trim();
        if (address.Length < 5 || !LetterRegex().IsMatch(address) || !DigitRegex().IsMatch(address))
        {
            errors.Add(new AddressCheckError(field,
                $"{label}: укажите улицу и номер дома, например «ул. Ленина, д. 10»"));
        }
    }
}
