using UnityEngine;

namespace CardGame
{
    /// <summary>
    /// 卡牌类型枚举。
    /// 定义了游戏中卡牌的基本分类，用于工厂模式中的类型判断。
    /// </summary>
    public enum CardType
    {
        Battle,  // 基础战斗卡（如普通攻击）
        Damage,  // 伤害修饰卡（如 Buff，增加伤害）
        Health   // 生命修饰卡（如 Buff，恢复生命）
    }
    
    /// <summary>
    /// 卡牌数据定义。
    /// 继承自 ScriptableObject，作为卡牌的配置数据资产。
    /// 策划可以在 Unity 编辑器中右键创建此类资源，并配置其属性。
    /// </summary>
    [CreateAssetMenu(fileName = "New Card", menuName = "Cards/CardDefinition")]
    public class CardDefinition : ScriptableObject
    {
        /// <summary>
        /// 卡牌的数值。
        /// 对于战斗卡是伤害值，对于修饰卡是加成值。
        /// </summary>
        public int value = 10;
        
        /// <summary>
        /// 卡牌的类型。
        /// 决定了工厂将创建哪种具体的逻辑类。
        /// </summary>
        public CardType type = CardType.Battle;
    }

    /// <summary>
    /// 卡牌工厂。
    /// 负责根据数据定义（CardDefinition）创建具体的卡牌逻辑对象（ICard）。
    /// 实现了工厂模式，解耦了数据配置与对象实例化。
    /// </summary>
    public static class CardFactory
    {
        /// <summary>
        /// 创建卡牌逻辑。
        /// 根据配置数据中的类型，实例化对应的 ICard 实现。
        /// </summary>
        /// <param name="definition">卡牌的数据配置</param>
        /// <returns>具体的卡牌逻辑对象</returns>
        public static ICard Create(CardDefinition definition)
        {
            // 使用 C# 8.0 switch 表达式进行模式匹配
            return definition.type switch
            {
                // 如果是战斗类型，创建基础战斗卡
                CardType.Battle => new BattleCard(definition.value),
                
                // 如果是伤害类型，创建伤害修饰器（Buff）
                CardType.Damage => new DamageDecorator(definition.value),
                
                // 如果是生命类型，创建生命修饰器（Buff）
                CardType.Health => new HealthDecorator(definition.value),
                
                // 默认情况返回 null（实际项目中建议抛出异常或返回默认卡）
                _ => null
            };
        }
    }
}