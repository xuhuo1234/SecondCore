using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SecondCore.Controls
{
    /// <summary>
    /// 文本输入控制控件
    /// </summary>
    public class TextInputControl
    {
        static TextInputControl()
        {
            InitDic();
        }
        #region 附加参数相关维护
        public static readonly DependencyProperty TextInputModeProperty = DependencyProperty.RegisterAttached("TextInputMode", typeof(TextInputMode), typeof(TextInputControl), new PropertyMetadata(TextInputMode.None, OnTextInputModeChanged));
        public static TextInputMode GetTextInputMode(DependencyObject dp)
        {
            return (TextInputMode)dp.GetValue(TextInputModeProperty);
        }
        public static void SetTextInputMode(DependencyObject dp, TextInputMode value)
        {
            dp.SetValue(TextInputModeProperty, value);
        }
        public static void OnTextInputModeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var inputMode = (TextInputMode)e.NewValue;
            UIElement uiElement = d as UIElement;
            if (uiElement == null)
                return;
            RevmoveBindingEvents(uiElement);
            if (inputMode != TextInputMode.None)
            {
                AddBindingEvents(uiElement);
            }
        }
        private static void AddBindingEvents(UIElement elelment)
        {
            DataObject.AddPastingHandler(elelment, new DataObjectPastingEventHandler(DataObjectPastingEventHandler));
            elelment.PreviewKeyDown += PreviewKeyDown;
            elelment.PreviewTextInput += PreviewTextInput;
            InputMethod.SetIsInputMethodEnabled(elelment, false);
            InputMethod.SetPreferredImeState(elelment, InputMethodState.Off);
        }
        private static void RevmoveBindingEvents(UIElement elelment)
        {
            DataObject.RemovePastingHandler(elelment, new DataObjectPastingEventHandler(DataObjectPastingEventHandler));
            elelment.PreviewKeyDown -= PreviewKeyDown;
            elelment.PreviewTextInput -= PreviewTextInput;
            InputMethod.SetIsInputMethodEnabled(elelment, true);
            InputMethod.SetPreferredImeState(elelment, InputMethodState.On);
        }
        public static readonly DependencyProperty TextControlProperty = DependencyProperty.RegisterAttached("TextControl", typeof(ITextInputControl), typeof(TextInputControl));
        public static ITextInputControl GetTextControl(DependencyObject dp)
        {
            return (ITextInputControl)dp.GetValue(TextControlProperty);
        }
        public static void SetTextControl(DependencyObject dp, ITextInputControl value)
        {
            dp.SetValue(TextControlProperty, value);
        }
        #endregion

        #region 内部绑定事件
        private static void DataObjectPastingEventHandler(object sender, DataObjectPastingEventArgs e)
        {
            e.CancelCommand();
        }
        private static void PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            var uiElement = sender as UIElement;
            if (uiElement == null)
                return;
            var textBox = uiElement as TextBox;
            if (uiElement is ComboBox combobox)
            {
                textBox = combobox.Template.FindName("PART_EditableTextBox", combobox) as TextBox;
            }
            if (textBox == null)
                return;
            string strOld = textBox.Text;
            string chaNew = e.Text;
            string strFull = strOld + chaNew;
            //12.这样的数字，在1和2中在插入点无法识别。不明原因的末尾小数点舍掉
            int charNum = 0;
            for (int i = 0; i < textBox.LineCount; i++)
            {
                charNum += textBox.GetLineLength(i);
            }
            if (charNum > strOld.Length)
            {
                if (strOld.IndexOf(".") == -1)
                {
                    strOld += string.Format(".");
                }
            }
            while (charNum > strOld.Length)
            {
                strOld += string.Format("0");
            }
            try
            {
                //末尾小数点抹掉时可能会出异常
                string strFront = strOld.Substring(0, textBox.SelectionStart);
                string strAfter = strOld.Substring(textBox.SelectionStart + textBox.SelectionLength);
                strFull = string.Format(strFront + chaNew + strAfter); //拼接新值
            }
            catch (ArgumentOutOfRangeException)
            {
            }
            catch (Exception)
            {

            }
            #region 加载验证
            var textControl = GetTextInputControlInner(uiElement);
            if (textControl != null)
            {
                e.Handled = !textControl.InputControl(strFull.Trim());
            }
            #endregion
        }
        private static void PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.ImeProcessed || e.Key == Key.Space)
                e.Handled = true;
        }
        private static readonly Dictionary<TextInputMode, ITextInputControl> m_DicControls = new Dictionary<TextInputMode, ITextInputControl>();
        private static void InitDic()
        {
            m_DicControls[TextInputMode.Integer] = new AccessInteger();
            m_DicControls[TextInputMode.PlusInteger] = new AccessPlusInteger();
            m_DicControls[TextInputMode.Decimal] = new AccessDecimal();
            m_DicControls[TextInputMode.PlusDecimal] = new AccessPlusDecimal();
        }
        private static ITextInputControl GetTextInputControlInner(DependencyObject dp)
        {
            var mode = GetTextInputMode(dp);
            if (mode == TextInputMode.None)
                return null;
            if (mode == TextInputMode.Custom)
                return GetTextControl(dp);
            m_DicControls.TryGetValue(mode, out ITextInputControl textControl);
            return textControl;
        }
        #endregion

    }
}
