using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PiecewiseFunctionApp.ViewModels;

/// <summary>
/// "Оболочка" из 4 экранов (как в примере на скриншотах).
/// Важно для MVVM: навигация живёт здесь, а математика — в отдельной FunctionViewModel.
/// </summary>
public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty] private int pageIndex; // 0..3

    public FunctionViewModel Function { get; } = new();

    // Удобные флаги для View: никакой TabControl, просто показываем нужную панель.
    public bool IsPage1 => PageIndex == 0;
    public bool IsPage2 => PageIndex == 1;
    public bool IsPage3 => PageIndex == 2;
    public bool IsPage4 => PageIndex == 3;

    public bool CanGoBack => PageIndex > 0;
    public bool CanGoNext => true; // кнопка "Готово" тоже активна

    public string NextCaption => PageIndex < 3 ? "Далее" : "Готово";
    public string BackCaption => "Назад";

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

        // На последнем шаге — завершаем приложение.
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.Shutdown();
        }
    }
}
