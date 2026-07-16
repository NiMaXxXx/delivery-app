using DeliveryApp.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliveryApp.Api.Controllers;

/// <summary>
/// Подсказки городов и адресов при вводе. Прокси к DaData, чтобы API-ключ
/// оставался на сервере. Без ключа возвращает пустые списки.
/// </summary>
[ApiController]
[Route("api/suggestions")]
public class SuggestionsController(IAddressService addressService) : ControllerBase
{
    [HttpGet("cities")]
    public async Task<ActionResult<IEnumerable<string>>> SuggestCities(
        [FromQuery] string query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
        {
            return Ok(Array.Empty<string>());
        }
        return Ok(await addressService.SuggestCitiesAsync(query.Trim(), ct));
    }

    [HttpGet("addresses")]
    public async Task<ActionResult<IEnumerable<string>>> SuggestAddresses(
        [FromQuery] string city, [FromQuery] string query, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(city) ||
            string.IsNullOrWhiteSpace(query) || query.Trim().Length < 3)
        {
            return Ok(Array.Empty<string>());
        }
        return Ok(await addressService.SuggestAddressesAsync(city.Trim(), query.Trim(), ct));
    }
}
