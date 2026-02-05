using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Cracker.AssemblyScanner
{
    /// <summary>
    /// 程序集管理器（单例模式）
    /// </summary>
    public sealed class AssemblyManager
    {
        private static readonly Lazy<AssemblyManager> _instance =
            new Lazy<AssemblyManager>(() => new AssemblyManager());

        private AssemblyScanOptions _options = null!;
        private readonly List<Assembly> _assemblies = new List<Assembly>();
        private bool _isInitialized = false;

        public static AssemblyManager Instance => _instance.Value;

        private AssemblyManager() { }

        /// <summary>
        /// 初始化程序集管理器
        /// </summary>
        public void Initialize(Action<AssemblyScanOptions>? configure = null)
        {
            if (_isInitialized)
            {
                throw new InvalidOperationException("AssemblyManager has already been initialized.");
            }

            _options = new AssemblyScanOptions();
            configure?.Invoke(_options);

            LoadAssemblies();
            _isInitialized = true;
        }

        private void LoadAssemblies()
        {
            var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (var assembly in loadedAssemblies)
            {
                try
                {
                    if (ShouldIncludeAssembly(assembly))
                    {
                        _assemblies.Add(assembly);
                    }
                }
                catch (Exception ex)
                {
                    _options.OnAssemblyLoadError?.Invoke(assembly.FullName, ex);
                }
            }

            // 尝试加载未加载的程序集
            if (!string.IsNullOrEmpty(AppDomain.CurrentDomain.BaseDirectory))
            {
                LoadAssembliesFromDirectory(AppDomain.CurrentDomain.BaseDirectory);
            }
        }

        private void LoadAssembliesFromDirectory(string directoryPath)
        {
            try
            {
                var searchOption = _options.ScanSubdirectories
                    ? SearchOption.AllDirectories
                    : SearchOption.TopDirectoryOnly;

                var dllFiles = Directory.GetFiles(directoryPath, "*.dll", searchOption);
                var exeFiles = Directory.GetFiles(directoryPath, "*.exe", searchOption);
                var allFiles = dllFiles.Concat(exeFiles);

                foreach (var file in allFiles)
                {
                    try
                    {
                        var assemblyName = AssemblyName.GetAssemblyName(file);
                        var assembly = Assembly.Load(assemblyName);

                        if (!_assemblies.Any(a => a.FullName == assembly.FullName) &&
                            ShouldIncludeAssembly(assembly))
                        {
                            _assemblies.Add(assembly);
                        }
                    }
                    catch (Exception ex)
                    {
                        _options.OnAssemblyLoadError?.Invoke(file, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                _options.OnAssemblyLoadError?.Invoke(directoryPath, ex);
            }
        }

        private bool ShouldIncludeAssembly(Assembly assembly)
        {
            var assemblyName = assembly.GetName().Name;

            // 应用自定义过滤器
            if (_options.CustomFilter != null && !_options.CustomFilter(assembly))
            {
                return false;
            }

            // 检查是否在排除列表中
            if (_options.ExcludedAssemblies.Any(excluded =>
                assemblyName.Equals(excluded, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            // 如果不包含系统程序集
            if (!_options.IncludeSystemAssemblies && IsSystemAssembly(assemblyName))
            {
                return false;
            }

            // 如果指定了前缀，只包含匹配前缀的程序集
            if (_options.AssemblyPrefixes.Any())
            {
                return _options.AssemblyPrefixes.Any(prefix =>
                    assemblyName?.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) == true);
            }

            return true;
        }

        private bool IsSystemAssembly(string assemblyName)
        {
            return assemblyName.StartsWith("System.") ||
                   assemblyName.StartsWith("Microsoft.") ||
                   assemblyName.StartsWith("Windows.") ||
                   assemblyName.StartsWith("netstandard") ||
                   assemblyName.StartsWith("mscorlib");
        }

        /// <summary>
        /// 获取所有程序集
        /// </summary>
        public IEnumerable<Assembly> GetAssemblies()
        {
            EnsureInitialized();
            return _assemblies.AsReadOnly();
        }

        /// <summary>
        /// 根据名称获取程序集
        /// </summary>
        public Assembly GetAssembly(string name)
        {
            EnsureInitialized();
            return _assemblies.FirstOrDefault(a =>
                a.GetName().Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// 获取所有类型
        /// </summary>
        public IEnumerable<Type> GetAllTypes()
        {
            EnsureInitialized();
            var types = new List<Type>();

            foreach (var assembly in _assemblies)
            {
                try
                {
                    types.AddRange(assembly.GetTypes());
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types.AddRange(ex.Types.Where(t => t != null));
                }
                catch (Exception ex)
                {
                    _options.OnAssemblyLoadError?.Invoke(assembly.FullName, ex);
                }
            }

            return types;
        }

        private void EnsureInitialized()
        {
            if (!_isInitialized)
            {
                throw new InvalidOperationException(
                    "AssemblyManager has not been initialized. Call Initialize() first.");
            }
        }

        /// <summary>
        /// 判断是否已初始化
        /// </summary>
        public bool IsInitialized => _isInitialized;
    }
}