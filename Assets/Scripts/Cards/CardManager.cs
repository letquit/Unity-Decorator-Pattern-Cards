using System;
using UnityEngine;
using Utils;

namespace CardGame
{
    /// <summary>
    /// 卡牌管理器。
    /// 全局单例，负责管理卡牌游戏的核心状态和交互逻辑。
    /// 主要职责是处理卡牌的“选中”与“装饰（附魔）”操作。
    /// </summary>
    public class CardManager : Singleton<CardManager>
    {
        /// <summary>
        /// 当前被玩家选中的卡牌控制器。
        /// 这是一个全局状态，用于判断玩家的下一步操作意图。
        /// </summary>
        public CardController SelectedCard;

        /// <summary>
        /// 装饰逻辑：将“选中的牌”（装饰者）附加到“点击的牌”（被装饰者）上。
        /// 例如：将“双倍伤害卡”附加到“火球术”上。
        /// </summary>
        /// <param name="clickedCard">被点击的目标卡牌（将接受 Buff）</param>
        public void Decorate(CardController clickedCard)
        {
            // 1. 防止自指：不能将一张卡附加到它自己身上
            if (SelectedCard == clickedCard) return;
            
            // 2. 类型检查：只有当“选中的牌”是一个装饰器（Buff 卡）时，才能执行装饰逻辑
            if (SelectedCard.Card is CardDecorator decorator)
            {
                Debug.Log("Decorating card");
                
                // 3. 逻辑绑定：
                // 调用装饰器的 Decorate 方法，将目标卡牌（clickedCard.Card）包裹进去。
                // 此时，decorator 内部持有了 clickedCard.Card 的引用。
                decorator.Decorate(clickedCard.Card);
                
                // 4. 核心注入：
                // 将目标卡牌的逻辑引用替换为装饰器。
                // 以后调用 clickedCard.Card.Play() 时，实际上是在调用 decorator.Play()，从而触发 Buff 效果。
                clickedCard.Card = decorator;
                
                // 5. 视觉反馈：
                // 选中的 Buff 牌飞向目标牌，播放特效并销毁，完成“附魔”过程。
                SelectedCard.MoveToAndDestroy(clickedCard.transform.position);
            }
            else
            {
                // 如果选中的是一张普通牌（如 BattleCard），它不能作为 Buff 施加给别人
                Debug.Log("Cannot decorate card");
            }
        }
    }
}