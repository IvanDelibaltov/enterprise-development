using System.Text.Json;
using Microsoft.AspNetCore.Components;
using VeterinaryClinic.Client.Services;

namespace VeterinaryClinic.Client.Shared;

/// <summary>
/// Управляет состоянием запроса к API и отменяет его при уходе со страницы
/// </summary>
public abstract class ApiComponent : ComponentBase, IDisposable
{
    /// <summary>
    /// Источник отмены запросов компонента
    /// </summary>
    private readonly CancellationTokenSource _lifetime = new();

    /// <summary>
    /// Сервис доступа к данным клиники
    /// </summary>
    [Inject] protected ClinicApi Api { get; set; } = default!;

    /// <summary>
    /// Признак выполнения запроса
    /// </summary>
    protected bool Busy { get; private set; }

    /// <summary>
    /// Сообщение об ошибке последней операции
    /// </summary>
    protected string? Error { get; set; }

    /// <summary>
    /// Выполняет операцию и подготавливает сообщение при ошибке
    /// </summary>
    /// <param name="operation">Операция с поддержкой отмены</param>
    protected async Task RunAsync(Func<CancellationToken, Task> operation)
    {
        if (Busy) return;
        Busy = true;
        Error = null;
        try
        {
            await operation(_lifetime.Token);
        }
        catch (HttpRequestException ex)
        {
            Error = ex.StatusCode is null ? "Нет связи с сервером. Повторите запрос." : ex.Message;
        }
        catch (OperationCanceledException)
        {
            if (!_lifetime.IsCancellationRequested) Error = "Сервер не ответил вовремя.";
        }
        catch (JsonException)
        {
            Error = "Не удалось прочитать ответ сервера.";
        }
        finally
        {
            Busy = false;
        }
    }

    /// <summary>
    /// Отменяет незавершённые операции и освобождает источник отмены
    /// </summary>
    public void Dispose()
    {
        _lifetime.Cancel();
        _lifetime.Dispose();
        GC.SuppressFinalize(this);
    }
}
