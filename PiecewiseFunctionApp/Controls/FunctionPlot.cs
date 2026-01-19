using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using PiecewiseFunctionApp.Models;

namespace PiecewiseFunctionApp.Controls;

/// <summary>
/// Учебный кастомный контрол для рисования графика.
/// Идея: ViewModel отдаёт "сегменты" (наборы точек без разрывов), а Control только рисует.
/// Поддерживает перетаскивание мышью для перемещения графика.
/// </summary>
public sealed class FunctionPlot : Control
{
    public static readonly StyledProperty<IReadOnlyList<GraphSegment>?> SegmentsProperty =
        AvaloniaProperty.Register<FunctionPlot, IReadOnlyList<GraphSegment>?>(nameof(Segments));

    public static readonly StyledProperty<double> XMinProperty =
        AvaloniaProperty.Register<FunctionPlot, double>(nameof(XMin), -5);

    public static readonly StyledProperty<double> XMaxProperty =
        AvaloniaProperty.Register<FunctionPlot, double>(nameof(XMax), 5);

    public static readonly StyledProperty<double> YMinProperty =
        AvaloniaProperty.Register<FunctionPlot, double>(nameof(YMin), -5);

    public static readonly StyledProperty<double> YMaxProperty =
        AvaloniaProperty.Register<FunctionPlot, double>(nameof(YMax), 5);

    // Состояние перетаскивания
    private Point? _dragStart;
    private double _dragStartXMin, _dragStartXMax, _dragStartYMin, _dragStartYMax;

    static FunctionPlot()
    {
        // Перерисовываемся при изменении любого из свойств.
        SegmentsProperty.Changed.AddClassHandler<FunctionPlot>((p, _) => p.InvalidateVisual());
        XMinProperty.Changed.AddClassHandler<FunctionPlot>((p, _) => p.InvalidateVisual());
        XMaxProperty.Changed.AddClassHandler<FunctionPlot>((p, _) => p.InvalidateVisual());
        YMinProperty.Changed.AddClassHandler<FunctionPlot>((p, _) => p.InvalidateVisual());
        YMaxProperty.Changed.AddClassHandler<FunctionPlot>((p, _) => p.InvalidateVisual());
    }

    public FunctionPlot()
    {
        // Включаем обработку мыши
        Cursor = new Cursor(StandardCursorType.Hand);
    }

    public IReadOnlyList<GraphSegment>? Segments
    {
        get => GetValue(SegmentsProperty);
        set => SetValue(SegmentsProperty, value);
    }

    public double XMin { get => GetValue(XMinProperty); set => SetValue(XMinProperty, value); }
    public double XMax { get => GetValue(XMaxProperty); set => SetValue(XMaxProperty, value); }
    public double YMin { get => GetValue(YMinProperty); set => SetValue(YMinProperty, value); }
    public double YMax { get => GetValue(YMaxProperty); set => SetValue(YMaxProperty, value); }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        var rect = Bounds;
        if (rect.Width <= 2 || rect.Height <= 2)
            return;

        // Фон
        context.FillRectangle(Brushes.White, rect);

        // Защита от "плохих" диапазонов.
        var xMin = XMin;
        var xMax = XMax;
        var yMin = YMin;
        var yMax = YMax;
        if (!(xMax > xMin) || !(yMax > yMin))
            return;

        // Поля для подписей осей.
        const double padLeft = 50;
        const double padBottom = 30;
        const double padTop = 10;
        const double padRight = 10;

        var plot = new Rect(
            rect.X + padLeft,
            rect.Y + padTop,
            Math.Max(1, rect.Width - padLeft - padRight),
            Math.Max(1, rect.Height - padTop - padBottom));

        // Рамка области графика.
        var borderPen = new Pen(Brushes.LightGray, 1);
        context.DrawRectangle(borderPen, plot);

        // Сетка — делаем лёгкую штриховую сетку по "красивым" шагам 1-2-5*10^k (используем видимый диапазон).
        DrawGrid(context, plot, XMin, XMax, YMin, YMax);

        // Преобразование "математика -> пиксели" относительно ВИДИМОЙ области (XMin/XMax, YMin/YMax).
        Point ToScreen(Point p)
        {
            // Используем XMin/XMax и YMin/YMax из свойств (видимый диапазон)
            var sx = plot.Left + (p.X - XMin) / (XMax - XMin) * plot.Width;
            var sy = plot.Bottom - (p.Y - YMin) / (YMax - YMin) * plot.Height;
            return new Point(sx, sy);
        }

        // Оси (если 0 попадает в видимый диапазон).
        var axisPen = new Pen(Brushes.Gray, 1);
        if (XMin <= 0 && 0 <= XMax)
        {
            var x0 = ToScreen(new Point(0, YMin)).X;
            context.DrawLine(axisPen, new Point(x0, plot.Top), new Point(x0, plot.Bottom));
        }
        if (YMin <= 0 && 0 <= YMax)
        {
            var y0 = ToScreen(new Point(XMin, 0)).Y;
            context.DrawLine(axisPen, new Point(plot.Left, y0), new Point(plot.Right, y0));
        }

        // Подписи диапазонов (видимый диапазон).
        DrawText(context, plot.Left, plot.Bottom + 6, $"{XMin:g}");
        DrawText(context, plot.Right - 30, plot.Bottom + 6, $"{XMax:g}");
        DrawText(context, plot.Left - 45, plot.Top, $"{YMax:g}");
        DrawText(context, plot.Left - 45, plot.Bottom - 16, $"{YMin:g}");

        // ОБРЕЗКА: рисуем только внутри области графика
        using (context.PushClip(plot))
        {
            // Сам график: каждый сегмент отдельно (так мы НЕ соединяем через разрывы).
            var linePen = new Pen(Brushes.DodgerBlue, 2);
            var segs = Segments;
            if (segs is null || segs.Count == 0)
                return;

            foreach (var seg in segs)
            {
                if (seg.Points.Count < 2)
                    continue;

                var geo = new StreamGeometry();
                using (var g = geo.Open())
                {
                    g.BeginFigure(ToScreen(seg.Points[0]), false);
                    for (var i = 1; i < seg.Points.Count; i++)
                        g.LineTo(ToScreen(seg.Points[i]));
                    g.EndFigure(false);
                }

                context.DrawGeometry(null, linePen, geo);
            }
        }
    }

    private static void DrawText(DrawingContext context, double x, double y, string text)
    {
        var ft = new FormattedText(
            text,
            CultureInfo.InvariantCulture,
            FlowDirection.LeftToRight,
            Typeface.Default,
            12,
            Brushes.Black);

        context.DrawText(ft, new Point(x, y));
    }
    
    private void DrawGrid(DrawingContext context, Rect plot, double xMin, double xMax, double yMin, double yMax)
    {
        var gridPen = new Pen(new SolidColorBrush(Color.FromArgb(40, 0, 0, 0)), 1)
        {
            DashStyle = new DashStyle(new double[] { 2, 4 }, 0)
        };

        // Используем видимый диапазон для сетки
        double xStep = NiceStep(XMax - XMin);
        for (double x = Math.Ceiling(XMin / xStep) * xStep; x <= XMax; x += xStep)
        {
            var sx = plot.Left + (x - XMin) / (XMax - XMin) * plot.Width;
            context.DrawLine(gridPen, new Point(sx, plot.Top), new Point(sx, plot.Bottom));
        }

        double yStep = NiceStep(YMax - YMin);
        for (double y = Math.Ceiling(YMin / yStep) * yStep; y <= YMax; y += yStep)
        {
            var sy = plot.Bottom - (y - YMin) / (YMax - YMin) * plot.Height;
            context.DrawLine(gridPen, new Point(plot.Left, sy), new Point(plot.Right, sy));
        }
    }

    // Подбираем шаг сетки по схеме 1-2-5 * 10^k
    private static double NiceStep(double span)
    {
        if (span <= 0 || double.IsNaN(span) || double.IsInfinity(span))
            return 1;

        var rough = span / 8;
        var pow = Math.Pow(10, Math.Floor(Math.Log10(rough)));
        var m = rough / pow;
        double step = m switch
        {
            < 2 => 1,
            < 5 => 2,
            _ => 5
        };
        return step * pow;
    }

    // ===============================
    // ПЕРЕТАСКИВАНИЕ МЫШЬЮ (PAN)
    // ===============================

    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        
        var point = e.GetPosition(this);
        var plotRect = GetPlotRect();
        
        // Начинаем перетаскивание только если клик внутри области графика
        if (plotRect.Contains(point))
        {
            _dragStart = point;
            _dragStartXMin = XMin;
            _dragStartXMax = XMax;
            _dragStartYMin = YMin;
            _dragStartYMax = YMax;
            e.Pointer.Capture(this);
            e.Handled = true;
        }
    }

    protected override void OnPointerMoved(PointerEventArgs e)
    {
        base.OnPointerMoved(e);

        if (_dragStart.HasValue && e.Pointer.Captured == this)
        {
            var currentPoint = e.GetPosition(this);
            var delta = currentPoint - _dragStart.Value;
            
            var plotRect = GetPlotRect();
            if (plotRect.Width > 0 && plotRect.Height > 0)
            {
                // Преобразуем смещение в пикселях в изменение диапазонов
                var xRange = _dragStartXMax - _dragStartXMin;
                var yRange = _dragStartYMax - _dragStartYMin;
                
                var dx = -delta.X / plotRect.Width * xRange; // минус, т.к. двигаем график в противоположную сторону
                var dy = delta.Y / plotRect.Height * yRange;  // плюс, т.к. Y инвертирован
                
                // Обновляем свойства напрямую (они привязаны к ViewModel через XAML)
                XMin = _dragStartXMin + dx;
                XMax = _dragStartXMax + dx;
                YMin = _dragStartYMin + dy;
                YMax = _dragStartYMax + dy;
            }
            
            e.Handled = true;
        }
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e)
    {
        base.OnPointerReleased(e);
        
        if (_dragStart.HasValue)
        {
            _dragStart = null;
            e.Pointer.Capture(null);
            e.Handled = true;
        }
    }

    protected override void OnPointerCaptureLost(PointerCaptureLostEventArgs e)
    {
        base.OnPointerCaptureLost(e);
        _dragStart = null;
    }

    // Вычисляет прямоугольник области графика (без подписей)
    private Rect GetPlotRect()
    {
        var rect = Bounds;
        if (rect.Width <= 2 || rect.Height <= 2)
            return default;

        const double padLeft = 50;
        const double padBottom = 30;
        const double padTop = 10;
        const double padRight = 10;

        return new Rect(
            rect.X + padLeft,
            rect.Y + padTop,
            Math.Max(1, rect.Width - padLeft - padRight),
            Math.Max(1, rect.Height - padTop - padBottom));
    }
}
