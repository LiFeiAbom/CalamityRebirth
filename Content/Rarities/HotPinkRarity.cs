using Microsoft.Xna.Framework;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Rarities
{
    /// <summary>
    /// 现代 Hot Pink 开发者稀有度，使用纯洋红色作为基础名称颜色。
    /// 本类型不包含上游按物品注册的特殊绘制表，通用物品仅需静态颜色。
    /// </summary>
    public class HotPinkRarity : ModRarity
    {
        /// <summary>现代 Hot Pink 的标准文字颜色。</summary>
        public override Color RarityColor => new(255, 0, 255);
    }
}
