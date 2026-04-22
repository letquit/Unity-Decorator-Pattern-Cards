using UnityEngine;

namespace Utils
{
    /// <summary>
    /// 通用单例基类。
    /// 提供全局访问点、懒加载和自动创建功能。
    /// 适用于需要全局管理的系统（如 GameManager, AudioManager, CardManager）。
    /// </summary>
    /// <typeparam name="T">继承自 Component 的具体单例类型</typeparam>
    public class Singleton<T> : MonoBehaviour where T :Component
    {
        // 静态实例引用，存储单例对象
        protected static T instance;

        /// <summary>
        /// 检查实例是否已存在
        /// </summary>
        public static bool HasInstance => instance != null;

        /// <summary>
        /// 安全获取实例，如果不存在返回 null
        /// </summary>
        public static T TryGetInstance() => HasInstance ? instance : null;

        /// <summary>
        /// 获取当前实例的快捷方式（等同于 Instance）
        /// </summary>
        public static T Current => instance;

        /// <summary>
        /// 单例的核心访问点。
        /// 实现了懒加载和自动创建逻辑。
        /// </summary>
        public static T Instance
        {
            get
            {
                // 如果实例为空，尝试查找或创建
                if (instance == null)
                {
                    // 1. 尝试在场景中查找已存在的实例
                    instance = FindFirstObjectByType<T>();
                    
                    // 2. 如果场景中没有，自动创建一个新的 GameObject 并挂载组件
                    if (instance == null)
                    {
                        GameObject obj = new GameObject();
                        obj.name = typeof(T).Name + "AutoCreated"; // 命名以便调试
                        instance = obj.AddComponent<T>();
                    }
                }

                return instance;
            }
        }

        /// <summary>
        /// Unity Awake 生命周期方法。
        /// 在脚本实例被加载时调用，初始化单例。
        /// </summary>
        protected virtual void Awake() => InitializeSingleton();
        
        /// <summary>
        /// 初始化单例实例。
        /// 包含编辑器模式的安全检查。
        /// </summary>
        protected virtual void InitializeSingleton()
        {
            // 如果不是在游戏运行模式下（例如在编辑器预览中），则不执行初始化
            if (!Application.isPlaying)
            {
                return;
            }
            
            // 将当前对象赋值给静态实例
            instance = this as T;
        }
    }
}