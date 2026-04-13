using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo4_LearnDependencyInjection.Service
{
    public interface IDataService
    {
        Task<string> FetchDataAsync(string key);
    }
}
