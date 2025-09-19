using System.Collections.Generic;
using System.Threading.Tasks;

using CPP.Data.Business.Generic;

namespace CPP.Backend.Services.Cache
{
    public interface ICacheService
    {
        Task<T> LoadAsync<T>(string key);

        Task<IReadOnlyList<LookupItem>> LoadAsync(string key);

        Task RefreshAsync(string key);
    }
}
