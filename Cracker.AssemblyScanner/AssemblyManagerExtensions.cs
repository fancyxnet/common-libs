using System;
using System.Collections.Generic;
using System.Linq;

namespace Cracker.AssemblyScanner
{

    public static class AssemblyManagerExtensions
    {
        /// <summary>
        /// 获取实现了特定接口的类型
        /// </summary>
        public static IEnumerable<Type> GetTypesImplementing<TInterface>(this AssemblyManager manager)
        {
            var interfaceType = typeof(TInterface);
            return manager.GetAllTypes()
                .Where(type => interfaceType.IsAssignableFrom(type) &&
                              !type.IsInterface &&
                              !type.IsAbstract);
        }

        /// <summary>
        /// 获取继承自特定基类的类型
        /// </summary>
        public static IEnumerable<Type> GetTypesInheritingFrom<TBase>(this AssemblyManager manager)
            where TBase : class
        {
            var baseType = typeof(TBase);
            return manager.GetAllTypes()
                .Where(type => baseType.IsAssignableFrom(type) &&
                              type != baseType &&
                              !type.IsAbstract);
        }

        /// <summary>
        /// 获取标记了特定特性的类型
        /// </summary>
        public static IEnumerable<Type> GetTypesWithAttribute<TAttribute>(this AssemblyManager manager)
            where TAttribute : Attribute
        {
            return manager.GetAllTypes()
                .Where(type => type.IsDefined(typeof(TAttribute), false));
        }

        /// <summary>
        /// 获取单例实例（简化访问）
        /// </summary>
        public static AssemblyManager GetAssemblyManager()
        {
            return AssemblyManager.Instance;
        }
    }
}