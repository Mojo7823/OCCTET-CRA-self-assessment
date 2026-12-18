using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exp.Infrastructure.Repositories.Squidex
{
    public interface ISquidexRepository
    {
        Task<T> PostGraphQLAsync<T>(string query);
        Task<(byte[] Content, string ContentType)> GetAsync(string endpoint);
    }
}
