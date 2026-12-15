using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Rarities
{
    /// <summary>
    /// 现代终局异彩稀有度：以三台外神机械的红、蓝、黄绿色循环显示终局武器名称颜色。
    /// </summary>
    internal sealed class ExoticRainbowRarity : ModRarity
    {
        /// <summary>三色循环的主红色基准。</summary>
        private static readonly Color RedColor = new(255, 107, 107);
        /// <summary>三色循环的蓝色基准。</summary>
        private static readonly Color BlueColor = new(125, 196, 225);
        /// <summary>三色循环的黄绿色基准。</summary>
        private static readonly Color GreenColor = new(211, 235, 108);
        /// <summary>按全局时间在三种外神机械颜色之间循环。</summary>
        public override Color RarityColor
        {
            get
            {
                float phase = Main.GlobalTimeWrappedHourly % 6f / 2f;
                if (phase < 1f)
                    return Color.Lerp(RedColor, BlueColor, phase);
                if (phase < 2f)
                    return Color.Lerp(BlueColor, GreenColor, phase - 1f);
                return Color.Lerp(GreenColor, RedColor, phase - 2f);
            }
        }
        /// <summary>终局异彩不随重铸上下移动。</summary>
        public override int GetPrefixedRarity(int offset, float valueMult) => Type;
    }
}
