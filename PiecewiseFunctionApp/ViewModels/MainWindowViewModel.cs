using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia;
using Avalonia.Media;
using System.Collections.ObjectModel;
using PiecewiseFunctionApp.Models;
using System;

namespace PiecewiseFunctionApp.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private int pageIndex; // 0..3

    public FunctionViewModel Function { get; } = new();
    public ObservableCollection<FunctionSampleRow> Samples { get; set; } = new ObservableCollection<FunctionSampleRow>();

    public bool IsPage1 => PageIndex == 0;
    public bool IsPage2 => PageIndex == 1;
    public bool IsPage3 => PageIndex == 2;
    public bool IsPage4 => PageIndex == 3;

    public bool CanGoBack => PageIndex > 0;
    public bool CanGoNext => true;

    public string NextCaption => PageIndex < 3 ? "Далее" : "Готово";
    public string BackCaption => "Назад";

    public MainWindowViewModel()
    {
        Console.WriteLine("MainWindowViewModel: Инициализация...");
        Samples = Function.GetSamples();
        Console.WriteLine(Samples.Count);
    }

    partial void OnPageIndexChanged(int value)
    {
        OnPropertyChanged(nameof(IsPage1));
        OnPropertyChanged(nameof(IsPage2));
        OnPropertyChanged(nameof(IsPage3));
        OnPropertyChanged(nameof(IsPage4));
        OnPropertyChanged(nameof(CanGoBack));
        OnPropertyChanged(nameof(CanGoNext));
        OnPropertyChanged(nameof(NextCaption));
    }

    [RelayCommand]
    private void Back()
    {
        if (PageIndex > 0) PageIndex--;
    }

    [RelayCommand]
    private void Next()
    {
        if (PageIndex < 3)
        {
            PageIndex++;
            return;
        }

        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
