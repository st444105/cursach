using cursach.Models;

namespace cursach.Services;

public static class InitialData
{
    public static readonly IReadOnlyDictionary<string, (string Text, string Translation)[]> Categories =
        new Dictionary<string, (string Text, string Translation)[]>
        {
            ["Животные"] = new[]
            {
                ("chat", "кот"), ("chien", "собака"), ("cheval", "лошадь"),
                ("lapin", "кролик"), ("oiseau", "птица"), ("poisson", "рыба"), ("souris", "мышь")
            },
            ["Глаголы"] = new[]
            {
                ("manger", "есть"), ("dormir", "спать"), ("courir", "бегать"),
                ("lire", "читать"), ("parler", "говорить"), ("écrire", "писать"), ("écouter", "слушать")
            },
            ["Одежда"] = new[]
            {
                ("chemise", "рубашка"), ("pantalon", "брюки"), ("robe", "платье"),
                ("chaussure", "туфля"), ("manteau", "пальто"), ("chapeau", "шляпа"), ("jupe", "юбка")
            },
            ["Профессии"] = new[]
            {
                ("médecin", "врач"), ("professeur", "учитель"), ("avocat", "юрист"),
                ("ingénieur", "инженер"), ("artiste", "художник"), ("boulanger", "пекарь"), ("pilote", "пилот")
            },
            ["Цвета"] = new[]
            {
                ("rouge", "красный"), ("bleu", "синий"), ("vert", "зелёный"),
                ("jaune", "жёлтый"), ("noir", "чёрный"), ("blanc", "белый"), ("orange", "оранжевый")
            },
            ["Предметы дизайна"] = new[]
            {
                ("lumière", "свет"), ("forme", "форма"), ("texture", "текстура"),
                ("ombre", "тень"), ("ligne", "линия"), ("couleur", "цвет"), ("motif", "узор")
            }
        };

    public static AppData Create()
    {
        var data = new AppData();
        foreach (var category in Categories)
        {
            data.Words.AddRange(category.Value.Select(word => new Word
            {
                Text = word.Text,
                Translation = word.Translation,
                Category = category.Key
            }));
        }
        return data;
    }
}
