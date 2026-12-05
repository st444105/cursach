using cursach.Models;

namespace cursach.Services;

public static class InitialData
{
    public static readonly IReadOnlyDictionary<string, (string Text, string Translation)[]> Categories =
        new Dictionary<string, (string Text, string Translation)[]>
        {
            ["��������"] = new[]
            {
                ("chat", "���"), ("chien", "������"), ("cheval", "������"),
                ("lapin", "������"), ("oiseau", "�����"), ("poisson", "����"), ("souris", "����")
            },
            ["�������"] = new[]
            {
                ("manger", "����"), ("dormir", "�����"), ("courir", "������"),
                ("lire", "������"), ("parler", "��������"), ("?crire", "������"), ("?couter", "�������")
            },
            ["������"] = new[]
            {
                ("chemise", "�������"), ("pantalon", "�����"), ("robe", "������"),
                ("chaussure", "�����"), ("manteau", "������"), ("chapeau", "�����"), ("jupe", "����")
            },
            ["���������"] = new[]
            {
                ("m?decin", "����"), ("professeur", "�������"), ("avocat", "�����"),
                ("ing?nieur", "�������"), ("artiste", "��������"), ("boulanger", "������"), ("pilote", "�����")
            },
            ["�����"] = new[]
            {
                ("rouge", "�������"), ("bleu", "�����"), ("vert", "������"),
                ("jaune", "�����"), ("noir", "������"), ("blanc", "�����"), ("orange", "���������")
            },
            ["�������� �������"] = new[]
            {
                ("lumi?re", "����"), ("forme", "�����"), ("texture", "��������"),
                ("ombre", "����"), ("ligne", "�����"), ("couleur", "����"), ("motif", "����")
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
