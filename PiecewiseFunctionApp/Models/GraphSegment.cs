using Avalonia;
using System.Collections.Generic;

namespace PiecewiseFunctionApp.Models;

/// <summary>
/// Один непрерывный фрагмент графика (между разрывами).
/// Мы будем рисовать каждый фрагмент отдельно, чтобы не соединять линии через асимптоты/NaN.
/// </summary>
public sealed class GraphSegment
{
    public GraphSegment(IReadOnlyList<Point> points)
    {
        Points = points;
    }

    public IReadOnlyList<Point> Points { get; }
}


