using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Controls
{
    /// <summary>
    /// 提示信息选项
    /// </summary>
    public class ToolTipOptions
    {
        /// <summary>
        /// 具体的提示信息值
        /// </summary>
        public static readonly DependencyProperty TipDataProperty =
            DependencyProperty.RegisterAttached("TipData", typeof(object), typeof(ToolTipOptions), new PropertyMetadata("sdasdasdad"));
        public static object GetTipData(DependencyObject dp)
        {
            return dp.GetValue(TipDataProperty);
        }
        public static void SetTipData(DependencyObject dp, object value)
        {
            dp.SetValue(TipDataProperty, value);
        }


        #region 提示错误信息
        /// <summary>
        /// 具体的错误信息
        /// </summary>
        public static readonly DependencyProperty ErrorContentProperty =
            DependencyProperty.RegisterAttached("ErrorContent", typeof(object), typeof(ToolTipOptions), new PropertyMetadata(false, OnErrorContentChanged));
        public static object GetErrorContent(DependencyObject dp)
        {
            return dp.GetValue(ErrorContentProperty);
        }
        public static void SetErrorContent(DependencyObject dp, object value)
        {
            dp.SetValue(ErrorContentProperty, value);
        }

        /// <summary>
        /// 存在错误提示
        /// </summary>
        private static readonly DependencyPropertyKey HasErrorTipPropertyKey = DependencyProperty.RegisterAttachedReadOnly("HasErrorTip",
          typeof(bool), typeof(ToolTipOptions), new PropertyMetadata(false));
        public static bool GetHasErrorTip(DependencyObject obj)
        {
            //var content = GetErrorContent(obj)?.ToString();
            //return string.IsNullOrWhiteSpace(content);
            return (bool)obj.GetValue(HasErrorTipPropertyKey.DependencyProperty);
        }
        public static void OnErrorContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var newValue = e.NewValue?.ToString();
            d.SetValue(HasErrorTipPropertyKey, !string.IsNullOrWhiteSpace(newValue));
        }
        /// <summary>
        /// 具体的提示信息值
        /// </summary>
        public static readonly DependencyProperty InfoContentProperty =
            DependencyProperty.RegisterAttached("InfoContent", typeof(object), typeof(ToolTipOptions), new PropertyMetadata(false, OnInfoContentChanged));
        public static object GetInfoContent(DependencyObject dp)
        {
            return dp.GetValue(InfoContentProperty);
        }
        public static void SetInfoContent(DependencyObject dp, object value)
        {
            dp.SetValue(InfoContentProperty, value);
        }

        /// <summary>
        /// 存在信息提示
        /// </summary>
        private static readonly DependencyPropertyKey HasInfoTipPropertyKey = DependencyProperty.RegisterAttachedReadOnly("HasInfoTip",
          typeof(bool), typeof(ToolTipOptions), new PropertyMetadata(false));
        public static DependencyProperty HasInfoTipProperty = HasInfoTipPropertyKey.DependencyProperty;
        public static bool GetHasInfoTip(DependencyObject obj)
        {
            //var content = GetInfoContent(obj)?.ToString();
            //return string.IsNullOrWhiteSpace(content);
            return (bool)obj.GetValue(HasInfoTipPropertyKey.DependencyProperty);
        }
        public static void OnInfoContentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var newValue = e.NewValue?.ToString();
            d.SetValue(HasInfoTipPropertyKey, !string.IsNullOrWhiteSpace(newValue));
        }
        #endregion
    }

    /// <summary>
    /// 高级提示信息，暂时不用
    /// </summary>
    public class ToolTipAdvanceInfo:INotifyPropertyChanged
    {

        private string m_ErrorInfo;
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorInfo
        {
            get { return this.m_ErrorInfo; }
            set
            {
                this.m_ErrorInfo = value;
                RaisePropertyChanged(nameof(ErrorInfo));
                RaisePropertyChanged(nameof(HasError));
                RaisePropertyChanged(nameof(HasInfo));
            }
        }

        private string m_TipInfo;
        /// <summary>
        /// 提示信息
        /// </summary>
        public string TipInfo
        {
            get { return this.m_TipInfo; }
            set
            {
                this.m_TipInfo = value;
                RaisePropertyChanged(nameof(TipInfo));
                RaisePropertyChanged(nameof(HasTip));
                RaisePropertyChanged(nameof(HasInfo));
            }
        }

        public bool HasError
        {
            get
            {
                return string.IsNullOrWhiteSpace(ErrorInfo);
            }
        }
        public bool HasTip
        {
            get
            {
                return string.IsNullOrWhiteSpace(TipInfo);
            }
        }

        public bool HasInfo
        {
            get
            {
                return HasError||HasTip;
            }
        }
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
    }
}
