using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SecondCore.Components
{
    public class BatchUpdateSourceOptions
    {
        public static readonly DependencyProperty BatchUpdateSourceProperty =
          DependencyProperty.RegisterAttached("BatchUpdateSource", typeof(BatchUpdateSource), typeof(BatchUpdateSourceOptions),
              new PropertyMetadata(null));

        #region 批量修读取
        public static BatchUpdateSource GetBatchUpdateSource(DependencyObject obj)
        {
            return obj.GetValue(BatchUpdateSourceProperty) as BatchUpdateSource;
        }

        public static void SetBatchUpdateSource(DependencyObject obj, BatchUpdateSource value)
        {
            obj.SetValue(BatchUpdateSourceProperty, value);
        }
        #endregion
    }
}
