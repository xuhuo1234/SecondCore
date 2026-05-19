using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// bool类型结果
    /// </summary>
    public class BResult
    {
        public BResult(bool isSuccessed)
        {
            IsSuccessed = isSuccessed;
        }
        public BResult(bool isSuccessed, string message) : this(isSuccessed)
        {
            Message = message;
        }
        public bool IsSuccessed { get; private set; }
        public string Id { get; set; }
        /// <summary>
        /// 消息信息【主要存储一些错误的消息】
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// Content[应对返回复杂对象]
        /// </summary>
        public object Content { get; set; }

        public static implicit operator bool(BResult result)
        {
            return result.IsSuccessed;
        }
        public static implicit operator BResult(bool d)
        {
            return new BResult(d);
        }
        public static implicit operator BResult(string errorMessage)
        {
            //有消息，则隐式转换成错误结果
            return new BResult(false, errorMessage);
        }
        public override string ToString()
        {
            return Message ?? string.Empty;
        }
    }
}
