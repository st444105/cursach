using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using cursach.Models;
using cursach.Repositories;
using cursach.Services;

namespace cursach;

public partial class MainWindow : Window
{
    private IWordRepository _repository = new JsonWordRepository();
    private readonly TrainingService _trainingService = new();
    private AppData _data;

    public MainWindow()
    {
        InitializeComponent();
        _data = _repository.Load();
        _repository.Save(_data);
        _trainingService.SetStatistics(_data.Statistics);
        RefreshCategories();
        Closed += (_, _) => _repository.Save(_data);
    }

    private void RefreshCategories()
    {
        var categories = InitialData.Categories.Keys
            .Concat(_data.Words.Select(word => word.Category))
            .Where(category => !string.IsNullOrWhiteSpace(category))
            .Distinct()
            .ToList();

        CategoryComboBox.ItemsSource = categories;
        if (categories.Count > 0)
        {
            var selectedCategory = CategoryComboBox.SelectedItem as string;
            var categoryToSelect = selectedCategory != null && categories.Contains(selectedCategory)
                ? selectedCategory
                : categories[0];
            CategoryComboBox.SelectedItem = categoryToSelect;
            ShowNextWord(categoryToSelect);
        }
        else
        {
            WordTextBlock.Text = "В категориях нет слов";
            SetOptions(null);
            SetOptionsEnabled(false);
        }
        UpdateStatistics();
    }

    private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is string category)
        {
            ShowNextWord(category);
        }
    }

    private void ShowNextWord(string category)
    {
        ResultTextBlock.Text = string.Empty;
        NextButton.IsEnabled = false;
        SetOptionsEnabled(true);

        var word = _trainingService.SelectNextWord(_data.Words, category);
        if (word == null)
        {
            var hasCategoryWords = _data.Words.Any(item => item.Category == category);
            var allLearned = hasCategoryWords && _data.Words
                .Where(item => item.Category == category)
                .All(item => item.IsLearned);
            WordTextBlock.Text = allLearned
                ? "Все слова категории изучены!"
                : "В категории нет слов";
            SetOptions(null);
            SetOptionsEnabled(false);
            return;
        }

        WordTextBlock.Text = word.Text;
        SetOptions(_trainingService.CurrentOptions);
    }

    private void SetOptions(List<string>? options)
    {
        Button[] buttons = { OptionButton1, OptionButton2, OptionButton3, OptionButton4 };
        for (var i = 0; i < buttons.Length; i++)
        {
            buttons[i].Content = options != null && i < options.Count ? options[i] : string.Empty;
        }
    }

    private void SetOptionsEnabled(bool enabled)
    {
        OptionButton1.IsEnabled = enabled;
        OptionButton2.IsEnabled = enabled;
        OptionButton3.IsEnabled = enabled;
        OptionButton4.IsEnabled = enabled;
    }

    private void OptionButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Content is not string answer)
        {
            return;
        }

        var isCorrect = _trainingService.CheckAnswer(answer, CategoryComboBox.SelectedItem as string ?? string.Empty);
        ResultTextBlock.Text = isCorrect ? "Правильно" : "Неправильно";
        if (CategoryComboBox.SelectedItem is string category
            && _data.Words.Where(word => word.Category == category).All(word => word.IsLearned))
        {
            WordTextBlock.Text = "Все слова категории изучены!";
            SetOptions(null);
            SetOptionsEnabled(false);
            NextButton.IsEnabled = false;
        }
        else
        {
            SetOptionsEnabled(false);
            NextButton.IsEnabled = true;
        }

        UpdateStatistics();
        _repository.Save(_data);
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is string category)
        {
            ShowNextWord(category);
        }
    }

    private void UpdateStatistics()
    {
        var statistics = _trainingService.Statistics;
        StatisticsTextBlock.Text = "Статистика по всем категориям:\n" +
                                   $"Верных ответов: {statistics.CorrectAnswers}\n" +
                                   $"Ошибок: {statistics.WrongAnswers}\n" +
                                   $"Всего ответов: {statistics.TotalAnswers}\n" +
                                   $"Процент правильных: {statistics.AccuracyPercent:F1}%";

        if (CategoryComboBox.SelectedItem is string category)
        {
            StatisticsTextBlock.Text += $"\n{category}: верно {statistics.GetCorrectAnswers(category)}, " +
                                        $"ошибок {statistics.GetWrongAnswers(category)}";
        }
    }

    private void ImportButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt|All files (*.*)|*.*",
            Title = "Загрузить данные"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            var extension = System.IO.Path.GetExtension(dialog.FileName);
            if (extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                _repository = new TxtWordRepository(dialog.FileName);
            }
            else
            {
                _repository = new JsonWordRepository(dialog.FileName);
            }

            _data = _repository.LoadFrom(dialog.FileName);
            _trainingService.SetStatistics(_data.Statistics);
            _repository.Save(_data);
            RefreshCategories();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка импорта", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "JSON files (*.json)|*.json|Text files (*.txt)|*.txt",
            Title = "Экспорт данных",
            FileName = "francais.json"
        };
        if (dialog.ShowDialog() != true)
        {
            return;
        }

        try
        {
            IWordRepository repository;
            var extension = System.IO.Path.GetExtension(dialog.FileName);
            if (extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                repository = new TxtWordRepository(dialog.FileName);
            }
            else
            {
                repository = new JsonWordRepository(dialog.FileName);
            }

            repository.Export(dialog.FileName, _data);
            RefreshCategories();
            MessageBox.Show("Данные экспортированы.", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка экспорта", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void WordEditorButton_Click(object sender, RoutedEventArgs e)
    {
        var editor = new WordEditorWindow(_data, _repository, GetCategories())
        {
            Owner = this
        };
        editor.ShowDialog();
        RefreshCategories();
    }

    private void ResetStatisticsButton_Click(object sender, RoutedEventArgs e)
    {
        var confirmation = MessageBox.Show(
            "Полностью сбросить статистику правильных и неправильных ответов?",
            "Сброс статистики",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        _data.Statistics = new Statistics();
        _trainingService.SetStatistics(_data.Statistics);
        _repository.Save(_data);
        UpdateStatistics();
        if (CategoryComboBox.SelectedItem is string category)
        {
            ShowNextWord(category);
        }
    }

    private void ResetCategoryButton_Click(object sender, RoutedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is not string category)
        {
            return;
        }

        var confirmation = MessageBox.Show(
            $"Изучить категорию \"{category}\" заново? Статистика этой категории будет очищена.",
            "Изучение категории заново",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        foreach (var word in _data.Words.Where(word => word.Category == category))
        {
            word.IsLearned = false;
        }

        _data.Statistics.ResetCategory(category);
        _trainingService.SetStatistics(_data.Statistics);
        _repository.Save(_data);
        UpdateStatistics();
        ShowNextWord(category);
    }

    private List<string> GetCategories()
    {
        return Services.InitialData.Categories.Keys
            .Concat(_data.Words.Select(word => word.Category))
            .Where(category => !string.IsNullOrWhiteSpace(category))
            .Distinct()
            .ToList();
    }
}