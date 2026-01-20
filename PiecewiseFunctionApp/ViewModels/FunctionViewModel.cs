using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PiecewiseFunctionApp.Models;

namespace PiecewiseFunctionApp.ViewModels;

public partial class FunctionViewModel : ViewModelBase
{
    [ObservableProperty] private double xFrom = -5;
    [ObservableProperty] private double xTo = 5;

    [ObservableProperty] private double yFrom = -5;
    [ObservableProperty] private double yTo = 5;


    public ObservableCollection<FunctionSampleRow> Samples { get; } = new();

    [ObservableProperty]
    private ObservableCollection<GraphSegment> graphSegments = new();

    [ObservableProperty]
    private ObservableCollection<Asymptote> asymptotes = new();

    partial void OnXFromChanged(double value) => RecalculateGraph();
    partial void OnXToChanged(double value) => RecalculateGraph();
    partial void OnYFromChanged(double value) => RecalculateGraph();
    partial void OnYToChanged(double value) => RecalculateGraph();

    public FunctionViewModel()
    {
        RecalculateTable();
        RecalculateGraph();
    }

    private void RecalculateTable()
    {
        Samples.Clear();

        for (double x = -100; x <= 100; x += 1.0)
        {
            var (y, note) = Evaluate(x);
            Samples.Add(new FunctionSampleRow(x, y, FormatY(y), note));
        }
    }

    public ObservableCollection<FunctionSampleRow> GetSamples()
    {
        ObservableCollection<FunctionSampleRow> _samples = new ObservableCollection<FunctionSampleRow>();
        for (double x = -100; x <= 100; x += 1.0)
        {
            var (y, note) = Evaluate(x);
            _samples.Add(new FunctionSampleRow(x, y, FormatY(y), note));
        }
        return _samples;
    }

    private void RecalculateGraph()
    {
        var segments = new List<GraphSegment>();
        var currentSegment = new List<Point>();
        var asymptotesList = new List<Asymptote>();

        double? previousY = null;
        const double step = 0.005;
        int count = (int)Math.Ceiling((XTo - XFrom) / step);
        double jumpThreshold = (YTo - YFrom) * 10;

        IBrush[] colors = new IBrush[]
        {
            Brushes.Blue,
            Brushes.Green,
            Brushes.Purple
        };

        Func<double, int> GetSegmentId = x =>
        {
            if (x < -1) return 0;
            if (x < 1) return 1;
            return 2;
        };

        int? currentSegmentId = null;

        for (int i = 0; i <= count; i++)
        {
            double x = XFrom + i * step;
            if (x > XTo) x = XTo;

            var (y, _) = Evaluate(x);
            int segId = GetSegmentId(x);

            bool isInvalid = !y.HasValue || double.IsNaN(y.Value) || double.IsInfinity(y.Value);
            bool isJump = previousY.HasValue && y.HasValue && Math.Abs(y.Value - previousY.Value) > jumpThreshold;

            if (isInvalid || isJump || (currentSegmentId.HasValue && segId != currentSegmentId.Value))
            {
                if (currentSegment.Count >= 2)
                    segments.Add(new GraphSegment(currentSegment.ToArray(), colors[currentSegmentId ?? 0]));

                currentSegment.Clear();

                if (isInvalid || isJump)
                    asymptotesList.Add(new Asymptote(x));

                previousY = null;
                currentSegmentId = segId;
                if (isInvalid)
                    continue;
            }

            currentSegment.Add(new Point(x, y.Value));
            previousY = y.Value;
            currentSegmentId = segId;
        }

        if (currentSegment.Count >= 2)
            segments.Add(new GraphSegment(currentSegment.ToArray(), colors[currentSegmentId ?? 0]));

        GraphSegments = new ObservableCollection<GraphSegment>(segments);
        Asymptotes = new ObservableCollection<Asymptote>(asymptotesList);
    }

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

    [RelayCommand]
    private void ZoomIn()
    {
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