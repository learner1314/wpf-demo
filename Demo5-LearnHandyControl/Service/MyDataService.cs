using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo5_LearnHandyControl.Service
{
    public class MyDataService : IDataService
    {
        public async Task<string> FetchDataAsync(string key)
        {
            await Task.Delay(5000); // 模拟网络请求
            return $"[来自远程服务器] 结果: {key} OK";
        }
    }
}
