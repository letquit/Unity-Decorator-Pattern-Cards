using UnityEngine;

namespace CardGame
{
    /// <summary>
    /// 基础战斗卡。
    /// 实现了 ICard 接口，代表一张没有任何修饰效果的原始卡牌。
    /// 通常作为装饰器模式中的“被装饰者”或基础攻击手段。
    /// </summary>
    public class BattleCard : ICard
    {
        // 卡牌的数值（如伤害值）。
        // readonly 确保该字段在构造函数赋值后不可更改，保证了数据的不可变性。
        private readonly int value;
        
        /// <summary>
        /// 构造函数。
        /// 通过依赖注入的方式初始化卡牌的数值。
        /// </summary>
        /// <param name="value">卡牌的基础数值</param>
        public BattleCard(int value)
        {
            this.value = value;
        }
        
        /// <summary>
        /// 执行卡牌效果。
        /// 对于基础卡牌来说，就是直接返回其预设的数值。
        /// </summary>
        /// <returns>返回卡牌的基础数值</returns>
        public int Play()
        {
            Debug.Log($"Playing Battle card with value: {value}");
            return value;
        }
    }
}