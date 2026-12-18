using Microsoft.AspNetCore.Components;

namespace VeterinaryClinic.Client.Shared;

/// <summary>
/// Выводит список записей с поиском и управляет созданием, изменением и удалением
/// </summary>
/// <typeparam name="TItem">Тип записи, полученной от сервера</typeparam>
/// <typeparam name="TRequest">Тип контракта для сохранения</typeparam>
public partial class Registry<TItem, TRequest> : ApiComponent where TItem : class
{
    /// <summary>
    /// Относительный путь к ресурсу API
    /// </summary>
    [Parameter, EditorRequired] public string Resource { get; set; } = "";

    /// <summary>
    /// Заголовок раздела
    /// </summary>
    [Parameter, EditorRequired] public string Title { get; set; } = "";

    /// <summary>
    /// Подпись кнопки создания записи
    /// </summary>
    [Parameter, EditorRequired] public string AddLabel { get; set; } = "";

    /// <summary>
    /// Заголовки столбцов таблицы
    /// </summary>
    [Parameter, EditorRequired] public string[] Headers { get; set; } = [];

    /// <summary>
    /// Получает идентификатор строки для обращения к API
    /// </summary>
    [Parameter, EditorRequired] public Func<TItem, int> Id { get; set; } = default!;

    /// <summary>
    /// Преобразует запись в значения ячеек для поиска и отображения
    /// </summary>
    [Parameter, EditorRequired] public Func<TItem, string[]> Cells { get; set; } = default!;

    /// <summary>
    /// Заполняет форму выбранной записью или начальными значениями
    /// </summary>
    [Parameter, EditorRequired] public Action<TItem?> Prepare { get; set; } = default!;

    /// <summary>
    /// Создаёт контракт сохранения по текущим значениям полей
    /// </summary>
    [Parameter, EditorRequired] public Func<TRequest> Request { get; set; } = default!;

    /// <summary>
    /// Поля формы конкретного раздела
    /// </summary>
    [Parameter, EditorRequired] public RenderFragment Fields { get; set; } = default!;

    /// <summary>
    /// Загрузка справочников для связанных записей
    /// </summary>
    [Parameter] public Func<CancellationToken, Task>? LoadRelated { get; set; }

    /// <summary>
    /// Строки таблицы с идентификаторами записей
    /// </summary>
    private (int Id, string[] Values)[] _rows = [];

    /// <summary>
    /// Текст для поиска по всем столбцам
    /// </summary>
    private string _search = "";

    /// <summary>
    /// Идентификатор записи для изменения или удаления
    /// </summary>
    private int? _selected;

    /// <summary>
    /// Признак открытой формы ввода
    /// </summary>
    private bool _editing;

    /// <summary>
    /// Краткое описание записи, удаление которой требуется подтвердить
    /// </summary>
    private string? _deleting;

    /// <summary>
    /// Загружает данные при открытии раздела
    /// </summary>
    protected override Task OnInitializedAsync() => RunAsync(LoadAsync);

    /// <summary>
    /// Обновляет таблицу и связанные справочники
    /// </summary>
    /// <param name="token">Токен отмены запроса</param>
    private async Task LoadAsync(CancellationToken token)
    {
        if (LoadRelated is not null) await LoadRelated(token);
        var items = await Api.GetAsync<TItem[]>(Resource, token);
        _rows = items.OrderByDescending(Id).Select(x => (Id(x), Cells(x))).ToArray();
    }

    /// <summary>
    /// Открывает пустую форму или запрашивает актуальные данные записи
    /// </summary>
    /// <param name="id">Идентификатор записи или null при создании</param>
    private Task OpenAsync(int? id) => RunAsync(async token =>
    {
        var item = id.HasValue ? await Api.GetAsync<TItem>($"{Resource}/{id}", token) : null;
        Prepare(item);
        _selected = id;
        _editing = true;
    });

    /// <summary>
    /// Запрашивает подтверждение удаления выбранной строки
    /// </summary>
    /// <param name="id">Идентификатор записи</param>
    /// <param name="label">Описание удаляемой записи</param>
    private void ConfirmDelete(int id, string label)
    {
        Error = null;
        _selected = id;
        _deleting = label;
    }

    /// <summary>
    /// Закрывает форму и сбрасывает выбор строки
    /// </summary>
    private void Close()
    {
        Error = null;
        _selected = null;
        _editing = false;
        _deleting = null;
    }

    /// <summary>
    /// Отправляет подтверждённое изменение и обновляет список после успеха
    /// </summary>
    private Task SubmitAsync() => RunAsync(async token =>
    {
        if (_deleting is not null && _selected is int id)
            await Api.DeleteAsync(Resource, id, token);
        else if (_editing)
            await Api.SaveAsync(Resource, _selected, Request(), token);

        Close();
        _search = "";
        await LoadAsync(token);
    });
}
