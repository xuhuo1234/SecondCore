using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Data
{
    /// <summary>
    /// 数据存储接口类
    /// </summary>
    public interface IDataStorage
    {
        /// <summary>
        /// 加载数据
        /// </summary>
        /// <returns></returns>
        string Load();
        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        bool Save(string data);
    }
    /// <summary>
    /// 文件存储方式
    /// </summary>
    public class FileSorage : IDataStorage
    {
        public FileSorage(string filePath)
        {
            FilePath = filePath;
        }
        /// <summary>
        /// 内部关联路径信息
        /// </summary>
        public string FilePath { get; private set; }
        /// <summary>
        /// 加载树
        /// </summary>
        /// <returns></returns>
        public string Load()
        {
            if (string.IsNullOrWhiteSpace(FilePath) || !File.Exists(FilePath))
            {
                return null;
            }
            return File.ReadAllText(FilePath);
        }

        /// <summary>
        /// 保存数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool Save(string data)
        {
            if (string.IsNullOrWhiteSpace(FilePath) || data == null)
            {
                return false;
            }
            var directory = Directory.GetParent(FilePath);
            if (!directory.Exists)
            {
                directory.Create();
            }
            File.WriteAllText(FilePath, data);
            return true;
        }
    }
}
