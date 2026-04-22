using UnityEngine;

namespace CardGame
{
    /// <summary>
    /// 放置区域。
    /// 代表战场上的一个区域（如“攻击目标区”或“弃牌堆”）。
    /// 当玩家点击此区域时，会打出当前选中的卡牌。
    /// </summary>
    public class DropZone : MonoBehaviour 
    {
        /// <summary>
        /// 鼠标点击事件：执行“打出卡牌”的逻辑。
        /// </summary>
        private void OnMouseDown()
        {
            // 1. 检查是否选中了卡牌
            // 如果没有选中卡牌，点击放置区没有任何反应
            if (CardManager.Instance.SelectedCard != null)
            {
                // 2. 视觉表现：
                // 让选中的卡牌飞向放置区，播放特效并销毁自身
                CardManager.Instance.SelectedCard.MoveToAndDestroy(transform.position);
                
                // 3. 逻辑结算：
                // 调用卡牌逻辑层的 Play() 方法。
                // 如果是装饰过的卡牌（如：伤害加倍 + 基础攻击），这里会返回计算后的最终数值
                var total = CardManager.Instance.SelectedCard.Card.Play();
                
                // 4. 调试输出：
                // 在实际游戏中，这里应该更新 UI 血条或分数板
                Debug.Log("Total: " + total);
            }
        }
    }
}