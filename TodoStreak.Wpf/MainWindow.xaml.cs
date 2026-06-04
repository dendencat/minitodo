using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TodoStreak.Core;

namespace TodoStreak.Wpf;

public partial class MainWindow : Window
{
    private readonly TodoAppService _app = new();

    public MainWindow()
    {
        InitializeComponent();
        ShowResult(_app.ProcessStartup(), fallbackMessage: "準備できました。");
        Refresh();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        AddCurrentInput();
    }

    private void TaskInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddCurrentInput();
        }
    }

    private void AddCurrentInput()
    {
        var result = _app.AddTask(TaskInput.Text);
        if (result.Success)
        {
            TaskInput.Clear();
        }

        ShowResult(result);
        Refresh();
    }

    private void CompleteTask(int index)
    {
        var result = _app.CompleteTask(index);
        ShowResult(result);
        Refresh();
    }

    private void Refresh()
    {
        StreakText.Text = _app.Data.CurrentStreak.ToString();
        FreezeText.Text = _app.Data.FreezeCount.ToString();
        RemainingText.Text = $"残り {_app.RemainingTaskSlots} 件";

        TaskListPanel.Children.Clear();
        if (_app.Data.Tasks.Count == 0)
        {
            TaskListPanel.Children.Add(new TextBlock
            {
                Text = "タスクはありません。",
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new Thickness(0, 16, 0, 0)
            });
            return;
        }

        for (var i = 0; i < _app.Data.Tasks.Count; i++)
        {
            TaskListPanel.Children.Add(CreateTaskRow(i, _app.Data.Tasks[i]));
        }
    }

    private UIElement CreateTaskRow(int index, string title)
    {
        var border = new Border
        {
            BorderBrush = System.Windows.Media.Brushes.LightGray,
            BorderThickness = new Thickness(0, 0, 0, 1),
            Padding = new Thickness(0, 12, 0, 12)
        };

        var grid = new Grid();
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var text = new TextBlock
        {
            Text = $"{index + 1}. {title}",
            FontSize = 16,
            Foreground = System.Windows.Media.Brushes.Black,
            VerticalAlignment = VerticalAlignment.Center,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 12, 0)
        };

        var button = new Button
        {
            Content = "完了",
            MinWidth = 72,
            Style = (Style)FindResource("SecondaryButton")
        };
        button.Click += (_, _) => CompleteTask(index);

        Grid.SetColumn(text, 0);
        Grid.SetColumn(button, 1);
        grid.Children.Add(text);
        grid.Children.Add(button);
        border.Child = grid;

        return border;
    }

    private void ShowResult(TodoOperationResult result, string fallbackMessage = "")
    {
        StatusText.Text = string.IsNullOrWhiteSpace(result.Message)
            ? fallbackMessage
            : result.Message;
    }
}
