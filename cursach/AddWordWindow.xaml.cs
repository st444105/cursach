using System.Windows;
using cursach.Models;

namespace cursach;

public partial class AddWordWindow : Window
{
    public Word Word { get; private set; } = new();

    public AddWordWindow(IEnumerable<string> categories, string? selectedCategory = null, Word? word = null)
    {
        InitializeComponent();
        CategoryComboBox.ItemsSource = categories.ToList();

        if (word != null)
        {
            TextBoxWord.Text = word.Text;
            TextBoxTranslation.Text = word.Translation;
            CategoryComboBox.SelectedItem = word.Category;
            CategoryComboBox.Text = word.Category;
            Title = "Изменить слово";
        }
        else
        {
            CategoryComboBox.SelectedItem = selectedCategory;
            CategoryComboBox.Text = selectedCategory ?? string.Empty;
            Title = "Добавить слово";
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var text = TextBoxWord.Text.Trim();
        var translation = TextBoxTranslation.Text.Trim();
        var category = (CategoryComboBox.SelectedItem as string ?? CategoryComboBox.Text).Trim();

        if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(translation) || string.IsNullOrWhiteSpace(category))
        {
            MessageBox.Show("Заполните слово, перевод и категорию.", "Проверка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Word = new Word
        {
            Text = text,
            Translation = translation,
            Category = category
        };
        DialogResult = true;
    }
}
