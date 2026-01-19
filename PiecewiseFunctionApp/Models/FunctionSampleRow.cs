namespace PiecewiseFunctionApp.Models;

/// <summary>
/// Одна строка таблицы значений.
/// В учебных проектах удобно хранить и "сырой" double, и текст для вывода.
/// </summary>
public sealed class FunctionSampleRow
{
    public double X { get; init; }
    public double? Y { get; init; }

    /// <summary>
    /// Текст для таблицы: число или "NaN"/"∞".
    /// </summary>
    public string YText { get; init; } = "";

    /// <summary>
    /// Короткое объяснение, почему значение отсутствует (если отсутствует).
    /// </summary>
    public string Note { get; init; } = "";
}


