using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using cursach.Models;
using cursach.Repositories;
using cursach.Services;

namespace cursach
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly JsonWordRepository _repository = new();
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
                CategoryComboBox.SelectedItem = selectedCategory != null && categories.Contains(selectedCategory)
                    ? selectedCategory
                    : categories[0];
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
                WordTextBlock.Text = "В категории нет слов";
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

            var isCorrect = _trainingService.CheckAnswer(answer);
            ResultTextBlock.Text = isCorrect ? "Правильно" : "Неправильно";
            SetOptionsEnabled(false);
            NextButton.IsEnabled = true;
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
            StatisticsTextBlock.Text = $"Верных ответов: {statistics.CorrectAnswers}\n" +
                                       $"Ошибок: {statistics.WrongAnswers}\n" +
                                       $"Всего ответов: {statistics.TotalAnswers}\n" +
                                       $"Процент правильных: {statistics.AccuracyPercent:F1}%";
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var category = CategoryComboBox.SelectedItem as string;
            var dialog = new AddWordWindow(GetCategories(), category);
            dialog.Owner = this;
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            if (_data.Words.Any(word => word.Category.Equals(dialog.Word.Category, StringComparison.OrdinalIgnoreCase)
                                        && word.Text.Equals(dialog.Word.Text, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Такое слово уже есть в выбранной категории.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _data.Words.Add(dialog.Word);
            _repository.Save(_data);
            RefreshCategories();
            CategoryComboBox.SelectedItem = dialog.Word.Category;
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var word = _trainingService.CurrentWord;
            if (word == null)
            {
                MessageBox.Show("Сначала выберите категорию со словами.", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new AddWordWindow(GetCategories(), word.Category, word);
            dialog.Owner = this;
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            var duplicate = _data.Words.Any(item => item != word
                && item.Category.Equals(dialog.Word.Category, StringComparison.OrdinalIgnoreCase)
                && item.Text.Equals(dialog.Word.Text, StringComparison.OrdinalIgnoreCase));
            if (duplicate)
            {
                MessageBox.Show("Такое слово уже есть в выбранной категории.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            word.Text = dialog.Word.Text;
            word.Translation = dialog.Word.Translation;
            word.Category = dialog.Word.Category;
            _repository.Save(_data);
            RefreshCategories();
            CategoryComboBox.SelectedItem = word.Category;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var word = _trainingService.CurrentWord;
            if (word == null)
            {
                return;
            }

            var result = MessageBox.Show($"Удалить слово \"{word.Text}\"?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            _data.Words.Remove(word);
            _repository.Save(_data);
            RefreshCategories();
        }

        private List<string> GetCategories()
        {
            return InitialData.Categories.Keys
                .Concat(_data.Words.Select(word => word.Category))
                .Where(category => !string.IsNullOrWhiteSpace(category))
                .Distinct()
                .ToList();
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Загрузить данные"
            };
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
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
                Filter = "JSON files (*.json)|*.json",
                Title = "Экспорт данных",
                FileName = "francais.json"
            };
            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                _repository.Export(dialog.FileName, _data);
                MessageBox.Show("Данные экспортированы.", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка экспорта", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}