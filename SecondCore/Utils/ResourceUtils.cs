using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SecondCore.Utils
{
    /// <summary>
    /// 资源数据获取
    /// </summary>
    public class ResourceUtils
    {
        /// <summary>
        /// 获取资源文件中包含的字符串
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <param name="encoding"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetResourceText(Assembly assembly,string resourceName,Encoding encoding)
        {
            string result = string.Empty;
            using (Stream steam = assembly.GetManifestResourceStream(resourceName))
            {
                if (null == steam)
                {
                    return result;
                }
                TextReader tempReader = new StreamReader(steam, encoding);
                var str = tempReader.ReadToEnd();
                return str;
            }
        }
        /// <summary>
        /// 获取资源文件中，包含的字符串
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetResourceText(Assembly assembly, string resourceName)
        {
            return GetResourceText(assembly, resourceName, Encoding.UTF8);
        }
        /// <summary>
        /// 获取资源文件中包含的字符串，程序集为调用该方法的代码所在的程序集
        /// </summary>
        /// <param name="resourceName"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetResourceText(string resourceName)
        {
            var assembly = Assembly.GetCallingAssembly();
            return GetResourceText(assembly, resourceName, Encoding.UTF8);
        }

        /// <summary>
        /// 获取指定程序集，特定目录下的所有嵌入资源信息
        /// </summary>
        /// <param name="assembly"></param>
        /// <param name="folder"></param>
        /// <returns></returns>
        public static List<string> GetResourceNames(Assembly assembly, string folder)
        {
            List<string> result = new List<string>();
            var rootSource = $"{assembly.GetName().Name}.{folder}";
            var resourceNames = assembly.GetManifestResourceNames();
            if (resourceNames == null || resourceNames.Length == 0)
                return result;
            foreach (var resourceName in resourceNames)
            {
                try
                {
                    if (!resourceName.StartsWith(rootSource))
                        continue;
                    if (resourceName.Length < rootSource.Length)
                        continue;
                    result.Add(resourceName);
                }
                catch (Exception ex)
                {
                    Debug.Write(ex.Message);
                }
            }
            return result;
        }

        /// <summary>
        /// 资源文件名称；形如.filename.扩展名
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string GetResourceFileName(string name)
        {
            if (name == null)
                throw new ArgumentNullException(nameof(name));
            int preDotIndex = -1, nextDotIndex = -1;
            for (int i = 0; i < name.Length; i++)
            {
                if (name[i] == '.')
                {
                    preDotIndex = nextDotIndex;
                    nextDotIndex = i;
                }
            }
            if (preDotIndex > -1 && nextDotIndex > -1 && nextDotIndex > preDotIndex)
            {
                name = name.Substring(preDotIndex + 1, nextDotIndex - preDotIndex - 1);
            }
            return name;
        }
    }
}
