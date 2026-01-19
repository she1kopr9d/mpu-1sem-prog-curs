using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PiecewiseFunctionApp.Models;

namespace PiecewiseFunctionApp.ViewModels;

/// <summary>
/// ViewModel для вычисления кусочно заданной функции:
/// f(x) = sqrt(-x), x < -1
/// f(x) = exp(-1/x), -1 ≤ x < 1
/// f(x) = tan(x), x ≥ 1
///
/// Таблица:
///  - x ∈ [-100; 100], шаг 1
///
/// График:
///  - x ∈ [XFrom; XTo], шаг 0.005
///  - разрывы не соединяются
/// </summary>
public partial class FunctionViewModel : ViewModelBase
{
    // Диапазон для вычисления точек графика (может быть шире видимого)
    [ObservableProperty] private double xFrom = -5;
    [ObservableProperty] private double xTo = 5;

    // Видимый диапазон для отрисовки (используется для масштабирования/панорамирования)
    [ObservableProperty] private double yFrom = -5;
    [ObservableProperty] private double yTo = 5;

    // Таблица значений
    public ObservableCollection<FunctionSampleRow> Samples { get; } = new();

    // Сегменты графика
    [ObservableProperty]
    private ObservableCollection<GraphSegment> graphSegments = new();

    partial void OnXFromChanged(double value) => RecalculateGraph();
    partial void OnXToChanged(double value) => RecalculateGraph();
    partial void OnYFromChanged(double value) => RecalculateGraph();
    partial void OnYToChanged(double value) => RecalculateGraph();

    public FunctionViewModel()
    {
        RecalculateTable(); // Таблица заполняется один раз
        RecalculateGraph(); // График пересчитывается при изменении параметров
    }

    // ===============================
    // ТАБЛИЦА ЗНАЧЕНИЙ (статичная, заполняется один раз)
    // ===============================
    private void RecalculateTable()
    {
        // Очищаем и заполняем таблицу
        Samples.Clear();
        
        // x ∈ [-100; 100], шаг 1
        for (double x = -100; x <= 100; x += 1.0)
        {
            var (y, note) = Evaluate(x);

            Samples.Add(new FunctionSampleRow
            {
                X = x,
                Y = y,
                YText = FormatY(y),
                Note = note
            });
        }
        
        // Явно уведомляем об изменении коллекции
        OnPropertyChanged(nameof(Samples));
    }

    // ===============================
    // ГРАФИК (пересчитывается при изменении параметров)
    // ===============================
    private void RecalculateGraph()
    {
        var segments = new List<GraphSegment>();
        var currentSegment = new List<Point>();

        double? previousY = null;

        const double step = 0.005;
        int count = (int)Math.Ceiling((XTo - XFrom) / step);

        for (int i = 0; i <= count; i++)
        {
            double x = XFrom + i * step;
            if (x > XTo) x = XTo;

            var (y, _) = Evaluate(x);

            // Проверка на разрыв: NaN/Infinity или слишком большой скачок (асимптота)
            bool isBreak =
                !y.HasValue ||
                double.IsNaN(y.Value) ||
                double.IsInfinity(y.Value) ||
                (previousY.HasValue && Math.Abs(y.Value - previousY.Value) > (YTo - YFrom) * 10);

            if (isBreak)
            {
                if (currentSegment.Count >= 2)
                    segments.Add(new GraphSegment(currentSegment.ToArray()));

                currentSegment.Clear();
                previousY = null;
                continue;
            }

            // Добавляем точку (даже если она вне видимого диапазона Y — график сам обрежет при отрисовке)
            if (y.HasValue)
            {
                currentSegment.Add(new Point(x, y.Value));
                previousY = y.Value;
            }
        }

        if (currentSegment.Count >= 2)
            segments.Add(new GraphSegment(currentSegment.ToArray()));

        GraphSegments = new ObservableCollection<GraphSegment>(segments);
    }

    // ===============================
    // ВЫЧИСЛЕНИЕ ФУНКЦИИ
    // ===============================
    private static (double? y, string note) Evaluate(double x)
    {
        try
        {
            if (x < -1)
                return (Math.Sqrt(-x), "");

            if (x < 1)
            {
                if (x == 0)
                    return (double.NaN, "x = 0 — деление на ноль");

                return (Math.Exp(-1.0 / x), "");
            }

            return (Math.Tan(x), "");
        }
        catch (Exception ex)
        {
            return (double.NaN, ex.Message);
        }
    }

    private static string FormatY(double? y)
    {
        if (y == null) return "";
        if (double.IsNaN(y.Value)) return "NaN";
        if (double.IsPositiveInfinity(y.Value)) return "+∞";
        if (double.IsNegativeInfinity(y.Value)) return "−∞";

        return y.Value.ToString("0.###");
    }

    // ===============================
    // МАСШТАБИРОВАНИЕ
    // ===============================

    [RelayCommand]
    private void ZoomIn()
    {
        // Уменьшаем диапазон на 20% (приближаем)
        var xCenter = (XFrom + XTo) / 2;
        var xRange = XTo - XFrom;
        var newXRange = xRange * 0.8;
        XFrom = xCenter - newXRange / 2;
        XTo = xCenter + newXRange / 2;

        var yCenter = (YFrom + YTo) / 2;
        var yRange = YTo - YFrom;
        var newYRange = yRange * 0.8;
        YFrom = yCenter - newYRange / 2;
        YTo = yCenter + newYRange / 2;
    }

    [RelayCommand]
    private void ZoomOut()
    {
        // Увеличиваем диапазон на 25% (отдаляем)
        var xCenter = (XFrom + XTo) / 2;
        var xRange = XTo - XFrom;
        var newXRange = xRange * 1.25;
        XFrom = xCenter - newXRange / 2;
        XTo = xCenter + newXRange / 2;

        var yCenter = (YFrom + YTo) / 2;
        var yRange = YTo - YFrom;
        var newYRange = yRange * 1.25;
        YFrom = yCenter - newYRange / 2;
        YTo = yCenter + newYRange / 2;
    }
}