# PiecewiseFunction — Avalonia (.NET 9) + MVVM (учебный пример)

Учебное приложение для курсовой: **таблица значений** и **график** кусочно заданной функции:

\[
f(x)=
\begin{cases}
\sqrt{-x}, & x < -1 \\
e^{-1/x}, & -1 \le x < 1 \\
\tan(x), & x \ge 1
\end{cases}
\]

## Как запустить

Из корня репозитория:

```bash
dotnet run --project PiecewiseFunctionApp/PiecewiseFunctionApp.csproj
```

## Структура проекта (главное)

- `PiecewiseFunctionApp/Views/MainWindow.axaml` — UI: панель параметров, `DataGrid`, график.
- `PiecewiseFunctionApp/ViewModels/MainWindowViewModel.cs` — MVVM-логика:
  - параметры диапазона и шага;
  - расчёт таблицы;
  - подготовка **сегментов** графика (с учётом разрывов).
- `PiecewiseFunctionApp/Controls/FunctionPlot.cs` — кастомный контрол рисования (оси + линии).
- `PiecewiseFunctionApp/Models/FunctionSampleRow.cs` — модель строки таблицы.
- `PiecewiseFunctionApp/Models/GraphSegment.cs` — один непрерывный фрагмент графика.

## Учебные заметки

- **MVVM**: ViewModel считает данные, View — только отображает, а рисование вынесено в отдельный `Control`.
- **Разрывы/асимптоты**: график строится не одной линией, а набором сегментов. Если `NaN/Infinity` или скачок слишком большой — сегмент завершается.
- **NaN/Infinity**: в таблице выводятся как `NaN`, `+∞`, `−∞`, чтобы студент видел причину разрывов.


