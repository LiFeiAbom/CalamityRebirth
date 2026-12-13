using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Xeroc
{
    /// <summary>克希洛克胸甲：1.2 提供大量生命、魔力与移动速度。</summary>
    [AutoloadEquip(EquipType.Body)]
    internal sealed class XerocPlateMail : XerocArmorItem
    {
        /// <summary>设置 27 防御和 42 金 50 银购买价。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(27, Item.buyPrice(0, 42, 50, 0));
        }
        /// <summary>提供 150 最大生命、80 最大魔力和 12% 移动速度。</summary>
        public override void UpdateEquip(Player player)
        {
            player.statLifeMax2 += 150;
            player.statManaMax2 += 80;
            player.moveSpeed += 0.12f;
        }
        /// <summary>注册三版本 15 枚融合材料配方。</summary>
        public override void AddRecipes()
        {
            AddXerocRecipes(15);
        }
    }
}
