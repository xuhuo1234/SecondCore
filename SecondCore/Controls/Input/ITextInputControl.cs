using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SecondCore.Utils;

namespace SecondCore.Controls
{
    public interface ITextInputControl
    {
        bool InputControl(string fullText);
    }
    public enum TextInputMode
    {
        /// <summary>
        /// 不进行任何控制
        /// </summary>
        None,
        /// <summary>
        /// 自定义
        /// </summary>
        Custom,
        Integer,
        PlusInteger,
        Decimal,
        PlusDecimal,
    }
    #region 输入控制控件实现
    public class AccessInteger : ITextInputControl
    {
        public bool InputControl(string fullText)
        {
            if (fullText == null)
                return false;
            if (fullText.Length == 1)
            {
                if ("-".Equals(fullText) || RegexUtils.IsInteger(fullText))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return RegexUtils.IsInteger(fullText);
        }
    }
    public class AccessPlusInteger : ITextInputControl
    {
        public bool InputControl(string fullText)
        {
            return RegexUtils.IsPlusInteger(fullText);
        }
    }
    public class AccessDecimal : ITextInputControl
    {

        public bool InputControl(string fullText)
        {
            if (fullText.Length == 1)
            {
                if ("-".Equals(fullText) || RegexUtils.IsDecimal(fullText))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return RegexUtils.IsDecimal(fullText) || (fullText.Count(c => c == '.') == 1 && fullText.IndexOf('.') == fullText.Length - 1 && fullText.IndexOf("-.") < 0);//有一个小数点且在末尾
        }
    }
    public class AccessPlusDecimal : ITextInputControl
    {

        public bool InputControl(string fullText)
        {
            if (fullText.Length == 1)
            {
                if (".".Equals(fullText))
                    return false;
            }
            return RegexUtils.IsPlusDecimal(fullText) || (fullText.Count(c => c == '.') == 1 && fullText.IndexOf('.') == fullText.Length - 1);//有一个小数点且在末尾
        }
    }
    public class AccessRangeDecimal : ITextInputControl
    {
        public double MaxValue { set; get; }
        public double MinValue { set; get; }
        public bool InputControl(string fullText)
        {
            double value;
            if (double.TryParse(fullText, out value))
            {
                if (value >= MinValue && value <= MaxValue)
                    return true;
                else
                    return false;
            }
            else
            {
                return false;
            }
        }
    }
    #endregion
}
