using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Xeroc
{
    /// <summary>克希洛克护胫：1.2 提供四职业暴击和高额移动速度。</summary>
    [AutoloadEquip(EquipType.Legs)]
    internal sealed class XerocCuisses : XerocArmorItem
    {
        /// <summary>设置 24 防御和 37 金 50 银购买价。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(24, Item.buyPrice(0, 37, 50, 0));
        }
        /// <summary>提供四职业暴击 +7% 与移动速度 +20%。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Melee) += 7f;
            player.GetCritChance(DamageClass.Ranged) += 7f;
            player.GetCritChance(DamageClass.Magic) += 7f;
            DamageUtil.ApplyRogueOffense(player, 0f, 7, 0f);
            player.moveSpeed += 0.20f;
        }
        /// <summary>注册三版本 11 枚融合材料配方。</summary>
        public override void AddRecipes()
        {
            AddXerocRecipes(11);
        }
    }
}
