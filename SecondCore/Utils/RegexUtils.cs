using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SecondCore.Utils
{
    /// <summary>
    /// 正则检测
    /// </summary>
    public static class RegexUtils
    {
        public readonly static Regex ReInteger = new Regex(@"^\-?(0|([1-9]\d*))$");
        public readonly static Regex RePlusInteger = new Regex(@"^(([1-9]\d*)|0)$");
        public readonly static Regex ReDecimal = new Regex(@"^-?(([1-9]\d*\.\d+)|(0\.\d+)|([1-9]\d*)|(0))$");
        public readonly static Regex RePlusDecimal = new Regex(@"^(([1-9]\d*\.\d+)|(0\.\d+)|([1-9]\d*)|(0))$");
        public readonly static Regex ReEmail = new Regex(@"^[\w-]+(\.[\w-]+)*@[\w-]+(\.[\w-]+)+$");
        public readonly static Regex RePhone = new Regex(@"^(\d{3,4}-?)?\d{7,8}$");
        public readonly static Regex ReFax = new Regex(@"^(\d{3,4}-)?\d{7,8}$/");


        public static bool IsInteger(string match)
        {
            return ReInteger.IsMatch(match);
        }
        public static bool IsPlusInteger(string match)
        {
            return RePlusInteger.IsMatch(match);
        }
        public static bool IsDecimal(string match)
        {
            return ReDecimal.IsMatch(match);
        }
        public static bool IsPlusDecimal(string match)
        {
            return RePlusDecimal.IsMatch(match);
        }

        #region 输入中是否满足
        /// <summary>
        /// 是否满足整数的输入过程
        /// </summary>
        /// <param name="match"></param>
        /// <returns></returns>
        public static bool IsIntegerInputing(string match)
        {
            if (match == null)
                return false;
            if (match.Length == 1)
            {
                if ("-".Equals(match) || ReInteger.IsMatch(match))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return ReInteger.IsMatch(match);
        }
        public static bool IsPlusIntegerInputing(string match)
        {
            if (match == null)
                return false;
            return RePlusInteger.IsMatch(match);
        }
        public static bool IsDecimalInputing(string match)
        {
            if (match == null)
                return false;
            if (match.Length == 1)
            {
                if ("-".Equals(match) || ReDecimal.IsMatch(match))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return ReDecimal.IsMatch(match) || (match.Count(c => c == '.') == 1 && match.IndexOf('.') == match.Length - 1 && match.IndexOf("-.") < 0);//有一个小数点且在末尾
        }
        public static bool IsPlusDecimalInputing(string match)
        {
            if (match == null)
                return false;
            if (match.Length == 1)
            {//第一个位置不能为“.”
                if (".".Equals(match))
                    return false;
            }
            return RePlusDecimal.IsMatch(match) || (match.Count(c => c == '.') == 1 && match.IndexOf('.') == match.Length - 1);//有一个小数点且在末尾
        }
        #endregion
    }
}
