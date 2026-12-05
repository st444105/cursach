using cursach.Models;

namespace cursach.Repositories;

public interface IWordRepository
{
    AppData Load();
    void Save(AppData data);
}
