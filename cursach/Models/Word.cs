namespace cursach.Models;

public class Word
{
    public string Text { get; set; } = string.Empty;
    public string Translation { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public bool IsLearned { get; set; }
}
