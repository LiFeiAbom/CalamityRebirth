using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.OmegaBlue
{
    /// <summary>蓝色欧米茄护腿：通用输出与移动速度腿部。</summary>
    [AutoloadEquip(EquipType.Legs)]
    internal sealed class OmegaBlueLeggings : OmegaBlueArmorItem
    {
        /// <summary>设置 22 防御与 1 铂金 76 金 25 银购买价。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(22, Item.buyPrice(1, 76, 25, 0));
        }
        /// <summary>单件提供 16% 通用伤害、12% 通用暴击与 30% 移动速度。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.16f;
            player.GetCritChance(DamageClass.Generic) += 12;
            player.moveSpeed += 0.3f;
        }
        /// <summary>注册三版本配方。</summary>
        public override void AddRecipes()
        {
            AddOmegaBlueRecipes(4, 20, 2, 13, 6, 6, 3);
        }
    }
}
