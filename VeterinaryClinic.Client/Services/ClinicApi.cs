using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VeterinaryClinic.Domain.Shared.Enums;

namespace VeterinaryClinic.Client.Services;

/// <summary>
/// Отправляет запросы к REST API ветеринарной клиники
/// </summary>
/// <param name="http">Клиент с базовым адресом API</param>
public sealed class ClinicApi(HttpClient http)
{
    /// <summary>
    /// Настройки обмена данными с сервером, который передаёт вид животного строкой
    /// </summary>
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter<AnimalType>() }
    };

    /// <summary>
    /// Получает данные по относительному адресу ресурса или аналитического запроса
    /// </summary>
    /// <typeparam name="T">Тип ответа</typeparam>
    /// <param name="path">Путь относительно базового адреса API</param>
    /// <param name="token">Токен отмены запроса</param>
    /// <returns>Данные из ответа сервера</returns>
    public async Task<T> GetAsync<T>(string path, CancellationToken token)
    {
        using var response = await http.GetAsync(path, token);
        await CheckResponseAsync(response, token);
        return await response.Content.ReadFromJsonAsync<T>(Json, token)
            ?? throw new JsonException("Сервер вернул пустой ответ");
    }

    /// <summary>
    /// Создаёт запись или обновляет её по идентификатору
    /// </summary>
    /// <typeparam name="T">Тип контракта сохранения</typeparam>
    /// <param name="resource">Название ресурса</param>
    /// <param name="id">Идентификатор записи или null при создании</param>
    /// <param name="request">Данные из формы</param>
    /// <param name="token">Токен отмены запроса</param>
    public async Task SaveAsync<T>(string resource, int? id, T request, CancellationToken token)
    {
        using var response = id.HasValue
            ? await http.PutAsJsonAsync($"{resource}/{id}", request, Json, token)
            : await http.PostAsJsonAsync(resource, request, Json, token);
        await CheckResponseAsync(response, token);
    }

    /// <summary>
    /// Удаляет запись по идентификатору
    /// </summary>
    /// <param name="resource">Название ресурса</param>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="token">Токен отмены запроса</param>
    public async Task DeleteAsync(string resource, int id, CancellationToken token)
    {
        using var response = await http.DeleteAsync($"{resource}/{id}", token);
        await CheckResponseAsync(response, token);
    }

    /// <summary>
    /// Извлекает описание ошибки из ответа в формате Problem Details
    /// </summary>
    /// <param name="response">Ответ API</param>
    /// <param name="token">Токен отмены запроса</param>
    /// <exception cref="HttpRequestException">Сервер отклонил запрос</exception>
    private static async Task CheckResponseAsync(HttpResponseMessage response, CancellationToken token)
    {
        if (response.IsSuccessStatusCode) return;

        var message = $"Ошибка сервера (HTTP {(int)response.StatusCode})";
        if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            var problem = await response.Content.ReadFromJsonAsync<JsonElement>(Json, token);
            if (problem.TryGetProperty("errors", out _))
                message = "Проверьте значения полей формы";
            else if (problem.TryGetProperty("title", out var title))
                message = title.GetString() ?? message;
        }
        throw new HttpRequestException(message, null, response.StatusCode);
    }
}
