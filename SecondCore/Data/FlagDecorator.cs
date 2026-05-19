using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 标记元素
    /// </summary>
    public class FlagDecorator<S,F>
    {
        public FlagDecorator(S source,F flag)
        {
            Source = source;
            Flag = flag;
        }
        public S Source { get; set; }
        public F Flag { get; set; }
    }

    /// <summary>
    /// IntFlag的标记对象
    /// </summary>
    /// <typeparam name="S"></typeparam>
    public class IntFlagDecorator<S>: FlagDecorator<S,int>
    {
        public IntFlagDecorator(S source, int flag):base(source,flag)
        {
        }
    }
}
