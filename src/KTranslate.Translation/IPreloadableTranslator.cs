using System.Threading.Tasks;

namespace KTranslate.Translation
{
    public interface IPreloadableTranslator
    {
        Task<bool> IsLoadedAsync();

        Task LoadAsync();
    }
}
