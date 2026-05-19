using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace SecondCore.Components
{
    /// <summary>
    /// 字段值改变接口
    /// </summary>
    public interface IFieldValueChanged
    {
        void FieldChanged(ListBoxItem listBoxItem);
    }
}
