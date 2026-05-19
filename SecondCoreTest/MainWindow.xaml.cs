using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;
using Path = System.IO.Path;
using System.Collections.ObjectModel;
using SecondCore.Utils;
using SecondCore.Components;
using System.Runtime.CompilerServices;
using System.IO;
using Newtonsoft.Json;
using System.Security.Cryptography;

namespace SecondCoreTest
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string _hisFile = Path.Combine(GetHistoryFolder(), "cmds.his");

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            RecordManager = new HistoryRecordManager(_hisFile);
            this.Loaded += WinCommand_Loaded;
        }
        #region 路径计算
        /// <summary>
        /// 计算字符串的MD5哈希值，并转换为URL安全的Base64字符串
        /// </summary>
        /// <param name="input">输入字符串</param>
        /// <returns>URL安全的Base64编码MD5哈希字符串</returns>
        private static string CalculateMd5ToUrlBase64(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                throw new ArgumentNullException(nameof(input), "输入字符串不能为空");
            }

            // 创建MD5哈希算法实例
            using (MD5 md5 = MD5.Create())
            {
                // 将字符串转换为字节数组
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // 计算MD5哈希值
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // 将哈希字节数组转换为标准Base64字符串
                string base64String = Convert.ToBase64String(hashBytes);

                // 转换为URL安全的Base64字符串
                // 替换不安全字符：+ -> -, / -> _
                // 移除填充字符 =
                return base64String.Replace('+', '-').Replace('/', '_').TrimEnd('=');
            }
        }
        public static string GetHistoryFolder()
        {
            var fileSeed = typeof(MainWindow).Assembly.Location;
            string appId = CalculateMd5ToUrlBase64(fileSeed);
            var basePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
            if (!string.IsNullOrWhiteSpace(appId))
                basePath = Path.Combine(basePath, "SecondCore", appId);
            return basePath;
        }
        #endregion

        public HistoryRecordManager RecordManager { get; private set; }
        #region 事件相关
        private void WinCommand_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                HistoryRecords = new ObservableCollection<HistoryRecord>(RecordManager.Records);
                InitEngine();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            TxtCmd.Text = string.Empty;
        }
        protected override void OnPreviewKeyUp(KeyEventArgs e)
        {
            base.OnPreviewKeyUp(e);
            if (e.Key == Key.Enter)
            {
                var cmd = TxtCmd.Text;
                if (TxtCmd.IsFocused)
                {
                    //BindingExpression bindingExpr = TxtCmd.GetBindingExpression(TextBox.TextProperty);
                    //if (bindingExpr != null)
                    //{
                    //    bindingExpr.UpdateSource();
                    //}
                    ExeCmd(cmd);
                }
            }
        }

        /// <summary>
        /// 删除全部历史条目
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnDeleteAll_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var res = MessageBox.Show("是否清空全部历史记录？", "询问", MessageBoxButton.YesNo) == MessageBoxResult.Yes;

                if (!res)
                    return;
                RecordManager.RemoveAllRecord();
                HistoryRecords = null;
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// 历史条目点击
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HistoryItem_Click(object sender, MouseButtonEventArgs e)
        {
            try
            {
                //var item = HistoryList.SelectedItem as HistoryRecord;
                //if (item == null)
                //    return;
                var ui = e.OriginalSource as UIElement;
                if (ui == null)
                    return;
                var lbi = ui.FindVisualParent<ListBoxItem>();
                if (lbi == null)
                    return;
                var item = lbi.DataContext as HistoryRecord;
                if (item == null)
                    return;
                var containCmdItem = _engine.Handlers.ContainsKey(item.Name);
                if (!containCmdItem)
                {
                    MessageBox.Show("该历史记录未找到满足条件项，该记录失效");
                    RecordManager.RemoveRecord(item);
                    HistoryRecords = new ObservableCollection<HistoryRecord>(RecordManager.Records);
                    return;
                }
                RecordManager.AddRecord(item);
                //HistoryRecords = new ObservableCollection<HistoryRecord>(RecordManager.Records);
                ExeCmd(item.Name);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ItemDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var ui = e.OriginalSource as UIElement;
                if (ui == null)
                    return;
                var lbi = ui.FindVisualParent<ListBoxItem>();
                if (lbi == null)
                    return;
                var useRocord = lbi.DataContext as HistoryRecord;
                if (useRocord == null)
                    return;
                RecordManager.RemoveRecord(useRocord);
                HistoryRecords = new ObservableCollection<HistoryRecord>(RecordManager.Records);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        #endregion
        #region 命令相关
        private CommandEngine<ITestCommand> _engine;
        private void InitEngine()
        {
            if (_engine != null)
                return;
            _engine = TestCommand.Build("test");
        }
        private void ExeCmd(string cmdName)
        {
            try
            {

                var cmd = _engine[cmdName];
                if (cmd != null)
                {
                    RecordManager.AddRecord(new HistoryRecord() { Code = cmdName, Name = cmdName });
                    cmd?.Execute();
                    HistoryRecords = new ObservableCollection<HistoryRecord>(RecordManager.Records);
                }
                else
                {
                    MessageBox.Show("命令不存在");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        #endregion

        #region 绑定相关
        #region 通知接口实现
        public event PropertyChangedEventHandler PropertyChanged = (sender, e) => { };
        /// <summary>
        /// 提交变化属性
        /// </summary>
        /// <param name="propertyName"></param>
        public virtual void RaisePropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }



        private ObservableCollection<HistoryRecord> m_HistoryRecords;
        /// <summary>
        /// 历史记录值
        /// </summary>
        public ObservableCollection<HistoryRecord> HistoryRecords
        {
            get { return this.m_HistoryRecords; }
            set
            {
                this.m_HistoryRecords = value;
                RaisePropertyChanged(nameof(HistoryRecords));
            }
        }

        #endregion

        #endregion


    }

    #region 历史记录相关信息
    /// <summary>
    /// 历史记录
    /// </summary>
    public class HistoryRecord
    {
        /// <summary>
        /// 关联键值
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 使用次数
        /// </summary>
        public long TimeStamp { get; set; }
    }

    /// <summary>
    /// 历史记录管理器
    /// </summary>
    public class HistoryRecordManager
    {
        public HistoryRecordManager(string fileName)
        {
            FileName = fileName;
            m_Records = new List<HistoryRecord>();
            Records = new ReadOnlyCollection<HistoryRecord>(m_Records);
            m_Records.AddRange(GetRecords(FileName));
        }

        #region 属性相关
        private List<HistoryRecord> m_Records;
        /// <summary>
        /// 当前记录信息
        /// </summary>
        public ReadOnlyCollection<HistoryRecord> Records
        {
            get; private set;
        }
        /// <summary>
        /// 关联文件名称
        /// </summary>
        public string FileName { get; private set; }
        /// <summary>
        /// 最大历史值记录个数（保存时限定）
        /// </summary>
        public int MaxCount { get; set; } = 10;
        #endregion
        /// <summary>
        /// 移除记录
        /// </summary>
        /// <param name="r"></param>
        public void RemoveRecord(HistoryRecord r)
        {
            if (m_Records.Count > 0)
            {
                m_Records.RemoveAll(f => f.Name.Equals(r.Name));
            }
            SaveRecords(FileName, m_Records);
        }
        /// <summary>
        /// 移除所有记录
        /// </summary>
        public void RemoveAllRecord()
        {
            m_Records.Clear();
            SaveRecords(FileName, m_Records);
        }
        /// <summary>
        /// 增加记录信息
        /// </summary>
        /// <param name="record"></param>
        public void AddRecord(HistoryRecord record)
        {
            var tempRecord = m_Records.Find(hr => hr.Code == record.Code);
            if (tempRecord == null)
            {
                tempRecord = record;
                tempRecord.TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                m_Records.Add(record);
            }
            else
            {
                tempRecord.TimeStamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }
            SaveRecords(FileName, m_Records);
        }
        #region 读取写入历史值信息
        /// <summary>
        /// 加载历史记录
        /// </summary>
        /// <returns></returns>
        private List<HistoryRecord> GetRecords(string fileName)
        {
            List<HistoryRecord> result = new List<HistoryRecord>();

            var path = fileName;
            if (File.Exists(path))
            {
                string str = File.ReadAllText(path, Encoding.Default);
                result = JsonConvert.DeserializeObject<List<HistoryRecord>>(str);
            }

            return result ?? new List<HistoryRecord>();
        }
        /// <summary>
        /// 保存历史记录
        /// </summary>
        /// <param name="records"></param>
        private void SaveRecords(string fileName, List<HistoryRecord> records)
        {
            if (records == null)
                records = new List<HistoryRecord>();
            records = records.OrderByDescending(f => f.TimeStamp).Take(Math.Max(0, MaxCount)).ToList();
            var path = fileName;
            string saveData = JsonConvert.SerializeObject(records);
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }
            File.WriteAllText(path, saveData, Encoding.Default);
        }
        #endregion
    }
    #endregion
}
