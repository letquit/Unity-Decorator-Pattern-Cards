using System;
using UnityEngine;

namespace CardGame
{
    /// <summary>
    /// 卡牌装饰器基类。
    /// 实现了装饰器模式，允许动态地向卡牌添加职责（如Buff、特效）。
    /// 它既是一个卡牌（ICard），又持有一个卡牌引用。
    /// </summary>
    public abstract class CardDecorator : ICard
    {
        // 被装饰的卡牌对象
        protected ICard card;
        
        // 装饰器自身的数值（如增加的攻击力或生命值）
        protected readonly int value;

        /// <summary>
        /// 构造函数。
        /// </summary>
        /// <param name="value">装饰器提供的数值加成</param>
        protected CardDecorator(int value)
        {
            this.value = value;
        }

        /// <summary>
        /// 设置被装饰的卡牌。
        /// 包含递归逻辑，确保装饰器链条正确连接。
        /// </summary>
        /// <param name="card">要被装饰的卡牌</param>
        public void Decorate(ICard card)
        {
            // 防止自我引用：不能将一张卡装饰在它自己身上
            if (ReferenceEquals(this, card))
            {
                Debug.LogWarning("Cannot decorate self");
                return;
            }
            
            // 递归逻辑：
            // 如果当前装饰器已经包裹了另一个装饰器（即 this.card 是 CardDecorator），
            // 则将新的卡牌传递给内层的装饰器，直到找到最底层的 BattleCard。
            if (this.card is CardDecorator decorator)
            {
                decorator.Decorate(card);
            }
            else
            {
                // 如果当前装饰器是空的（或者是直接包裹 BattleCard），则直接赋值
                this.card = card;
            }
        }

        /// <summary>
        /// 执行卡牌效果。
        /// 默认逻辑：返回（被装饰卡牌的结果 + 当前装饰器的数值）。
        /// </summary>
        /// <returns>计算后的数值</returns>
        public virtual int Play()
        {
            Debug.Log("Playing Decorator card with value: " + value);
            // 使用 ?. 和 ?? 进行空值检查
            // 如果 card 不为空，返回 card.Play() + value
            // 如果 card 为空，仅返回 value
            return card?.Play() + value ?? value;
        }
    }

    /// <summary>
    /// 伤害修饰卡。
    /// 效果：将最终伤害翻倍。
    /// </summary>
    public class DamageDecorator : CardDecorator
    {
        public DamageDecorator(int value) : base(value) { }

        /// <summary>
        /// 重写 Play 方法，实现乘法逻辑。
        /// </summary>
        public override int Play()
        {
            Debug.Log("Doubling damage of decorated card");
            // 逻辑：(内部卡牌的结果) * 2
            // 如果内部没有卡牌，返回 0
            return card?.Play() * 2 ?? 0;
        }
    }
    
    /// <summary>
    /// 生命修饰卡。
    /// 效果：执行额外的治疗逻辑，并传递内部卡牌的效果。
    /// </summary>
    public class HealthDecorator : CardDecorator
    {
        public HealthDecorator(int value) : base(value) { }

        /// <summary>
        /// 重写 Play 方法，实现副作用逻辑（治疗）。
        /// </summary>
        public override int Play()
        {
            Debug.Log("Playing HealthDecorator card with value: " + value);
            HealPlayer(); // 先执行治疗
            return card?.Play() ?? 0; // 再返回内部卡牌的结果（如果有）
        }

        /// <summary>
        /// 具体的治疗逻辑（此处为占位符）。
        /// </summary>
        private void HealPlayer()
        {
            // 实际游戏中：GameManager.Instance.Heal(value);
        }
    }
}