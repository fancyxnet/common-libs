using System;
using System.Collections.Generic;
using System.Reflection;

namespace Cracker.AssemblyScanner
{
    /// <summary>
    /// 程序集扫描配置
    /// </summary>
    public class AssemblyScanOptions
    {
        /// <summary>
        /// 程序集名称前缀列表（例如：["MyCompany.", "MyProject."]）
        /// </summary>
        public List<string> AssemblyPrefixes { get; set; } = new List<string>();

        /// <summary>
        /// 要排除的程序集名称列表
        /// </summary>
        public List<string> ExcludedAssemblies { get; set; } = new List<string>();

        /// <summary>
        /// 是否包含系统程序集（如System.*, Microsoft.*）
        /// </summary>
        public bool IncludeSystemAssemblies { get; set; } = false;

        /// <summary>
        /// 是否自动扫描子目录
        /// </summary>
        public bool ScanSubdirectories { get; set; } = true;

        /// <summary>
        /// 自定义过滤器委托
        /// </summary>
        public Func<Assembly, bool>? CustomFilter { get; set; }

        /// <summary>
        /// 程序集加载失败时的处理方式
        /// </summary>
        public Action<string, Exception>? OnAssemblyLoadError { get; set; }
    }
}
