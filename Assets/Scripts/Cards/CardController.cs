using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CardGame
{
    /// <summary>
    /// 卡牌控制器。
    /// 负责卡牌的视觉表现、用户输入处理以及逻辑层的桥接。
    /// 这是表现层（View）与逻辑层（Model）的连接点。
    /// </summary>
    public class CardController : MonoBehaviour
    {
        // 卡牌的数据定义（ScriptableObject）。
        // [Required] 确保在编辑器中必须赋值，防止空引用。
        [SerializeField, Required] private CardDefinition definition;

        // 卡牌销毁/合成时播放的粒子特效预制体
        [SerializeField] private GameObject particleEffect;
        
        // 动画持续时间
        [SerializeField] private float duration = 0.5f;
        
        // 动画曲线：OutBack 会产生“先 overshoot 再回弹”的弹性效果，增加打击感
        [SerializeField] private Ease ease = Ease.OutBack;
        
        /// <summary>
        /// 逻辑层的卡牌引用。
        /// 这个属性持有一个纯 C# 类（如 BattleCard 或 Decorator），负责处理数值计算。
        /// </summary>
        public ICard Card { get; set; }

        /// <summary>
        /// 初始化：在物体唤醒时，根据配置数据通过工厂创建对应的逻辑卡牌。
        /// </summary>
        private void Awake() => Card = CardFactory.Create(definition);

        /// <summary>
        /// 鼠标点击事件：处理卡牌的选择与“装饰”交互。
        /// 这是一个状态机逻辑：
        /// 1. 如果没选牌 -> 选这张牌。
        /// 2. 如果选了牌 -> 尝试把选中的牌“装饰”到这张牌上。
        /// </summary>
        private void OnMouseDown()
        {
            // 情况 A：当前没有选中任何卡牌，将当前卡牌设为选中状态
            if (CardManager.Instance.SelectedCard == null)
            {
                CardManager.Instance.SelectedCard = this;
            }
            else
            {
                // 情况 B：已有选中卡牌，触发“装饰”逻辑
                // 例如：将“伤害加倍卡”（选中）附加到“火球术”（当前点击）上
                CardManager.Instance.Decorate(this);
                
                // 交互完成后，清除选中状态
                CardManager.Instance.SelectedCard = null;
            }
        }

        /// <summary>
        /// 移动动画：将卡牌平滑移动到指定位置。
        /// </summary>
        /// <param name="position">目标位置</param>
        public void MoveTo(Vector3 position)
        {
            // 使用 DOTween 进行移动，设置时长和曲线
            transform.DOMove(position, duration).SetEase(ease);
        }

        /// <summary>
        /// 移动并销毁：用于打出卡牌或合成卡牌。
        /// 移动到目标位置 -> 播放特效 -> 销毁本体。
        /// </summary>
        /// <param name="position">目标位置（通常是放置区或另一张卡的位置）</param>
        public void MoveToAndDestroy(Vector3 position)
        {
            transform.DOMove(position, duration).SetEase(ease).OnComplete(() =>
            {
                // 动画结束后执行：
                
                // 1. 在当前位置生成特效
                var vfx = Instantiate(particleEffect, transform.position, Quaternion.identity);
                
                // 2. 销毁卡牌本体
                Destroy(gameObject);
                
                // 3. 1秒后销毁特效，避免内存泄漏
                Destroy(vfx, 1f);
            });
        }
    }
}