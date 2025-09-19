using System.Threading.Tasks;

namespace CPP.Frontend.Services.Cache
{
    public interface ICacheService
    {
        Task<T> LoadAsync<T>(string key);

        Task RefreshAsync(string key);
    }
}
