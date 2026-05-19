using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace SecondCore.Controls
{
    /// <summary>
    /// 行详情控制信息
    /// </summary>
    public class RowDetailControl: INotifyPropertyChanged
    {
        #region 说明
        /*
         *将其看成普通对象使用，整体替换形式。把这个对象等成一个原子属性 
         */
        #endregion
        #region 通知接口实现
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };
        /// <summary>
        /// 提交变化属性
        /// </summary>
        /// <param name="propertyName"></param>
        public virtual void RaisePropertyChanged([CallerMemberName]string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion


        private bool m_Visible;
        /// <summary>
        /// 控制Rowtail是否显示
        /// </summary>
        public bool Visible
        {
            get { return this.m_Visible; }
            set
            {
                this.m_Visible = value;
                RaisePropertyChanged(nameof(Visible));
            }
        }


        private object m_Flag;
        /// <summary>
        /// 标记
        /// </summary>
        public object Flag
        {
            get { return this.m_Flag; }
            set
            {
                this.m_Flag = value;
                Refresh();
                RaisePropertyChanged(nameof(Flag));
            }
        }
        public void Refresh()
        {
            OnTemplateSelectorChanged = new object();
        }
        private object m_OnTemplateSelectorChanged;
        /// <summary>
        /// 模板变化通知
        /// </summary>
        public object OnTemplateSelectorChanged
        {
            get { return this.m_OnTemplateSelectorChanged; }
            set
            {
                this.m_OnTemplateSelectorChanged = value;
                RaisePropertyChanged(nameof(OnTemplateSelectorChanged));
            }
        }
    }

    /// <summary>
    /// 行详情控制器数据对Checked数据转换，输入值必须是RowDetailControl
    /// </summary>
    public class RowDetailControlToCheckedConverter : IValueConverter
    {
        public static IValueConverter Instance = new RowDetailControlToCheckedConverter();

        public RowDetailControlToCheckedConverter()
        {
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var rowDetail = value as RowDetailControl;
            if(rowDetail==null)
            {
                return Binding.DoNothing;
            }
            var inputFlag = parameter?.ToString();
            return rowDetail.Visible && rowDetail.Flag?.ToString() == inputFlag;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            RowDetailControl newRowDetail = new RowDetailControl();
            newRowDetail.Visible = value is bool bValue && bValue;
            newRowDetail.Flag = parameter;
            return newRowDetail;
        }
    }
}
