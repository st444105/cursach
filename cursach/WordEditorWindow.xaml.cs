using System.Windows;
using System.Windows.Controls;
using cursach.Models;
using cursach.Repositories;

namespace cursach;

public partial class WordEditorWindow : Window
{
    private readonly AppData _data;
    private readonly JsonWordRepository _repository;
    private readonly List<string> _categories;

    public event EventHandler? WordsChanged;

    public WordEditorWindow(AppData data, JsonWordRepository repository, IEnumerable<string> categories)
    {
        InitializeComponent();
        _data = data;
        _repository = repository;
        _categories = categories.ToList();

        var filters = new List<string> { "Все категории" }.Concat(_categories).ToList();
        CategoryFilterComboBox.ItemsSource = filters;
        CategoryFilterComboBox.SelectedIndex = 0;
        RefreshWords();
    }

    private void CategoryFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RefreshWords();
    }

    private void RefreshWords()
    {
        var selectedCategory = CategoryFilterComboBox.SelectedItem as string;
        var categories = _categories
            .Concat(_data.Words.Select(word => word.Category))
            .Where(category => !string.IsNullOrWhiteSpace(category))
            .Distinct()
            .OrderBy(category => category)
            .ToList();

        CategoryFilterComboBox.ItemsSource = new List<string> { "Все категории" }.Concat(categories).ToList();
        CategoryFilterComboBox.SelectedItem = selectedCategory != null && categories.Contains(selectedCategory)
            ? selectedCategory
            : "Все категории";

        var filter = CategoryFilterComboBox.SelectedItem as string;
        var words = _data.Words
            .Where(word => filter == null || filter == "Все категории" || word.Category == filter)
            .OrderBy(word => word.Category)
            .ThenBy(word => word.Text)
            .ToList();
        WordsDataGrid.ItemsSource = words;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var selectedCategory = CategoryFilterComboBox.SelectedItem as string;
        if (selectedCategory == "Все категории")
        {
            selectedCategory = null;
        }

        var dialog = new AddWordWindow(_categories, selectedCategory);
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
        SaveAndRefresh();
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (WordsDataGrid.SelectedItem is not Word word)
        {
            MessageBox.Show("Выберите слово для изменения.", "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new AddWordWindow(_categories, word.Category, word);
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
        SaveAndRefresh();
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (WordsDataGrid.SelectedItem is not Word word)
        {
            MessageBox.Show("Выберите слово для удаления.", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var confirmation = MessageBox.Show(
            $"Удалить слово \"{word.Text}\" из категории \"{word.Category}\"?",
            "Удаление",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question,
            MessageBoxResult.No);

        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        _data.Words.Remove(word);
        SaveAndRefresh();
    }

    private void SaveAndRefresh()
    {
        _repository.Save(_data);
        RefreshWords();
        WordsChanged?.Invoke(this, EventArgs.Empty);
    }
}
