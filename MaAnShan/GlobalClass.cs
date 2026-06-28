using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaAnShan
{
    public class GlobalClass
    {
        private static GlobalClass _Instance = null;
        // 创建一个单例

        public static GlobalClass Instance
        {
            get
            {
                if (_Instance == null)
                {
                    _Instance = new GlobalClass();
                }
                return _Instance;
            }
        }
        // 当前用户信息
        public Employee currentemployee { get; set; }


    }
}
