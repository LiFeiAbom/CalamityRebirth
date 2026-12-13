using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者护胫：五职业共用的通用伤害、暴击与移动速度。</summary>
    [AutoloadEquip(EquipType.Legs)]
    internal sealed class ReaverCuisses : ReaverArmorItem
    {
        /// <summary>设置 22×18 判定和 14 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(22, 18, 14);
        }
        /// <summary>提供 5% 通用伤害、5% 通用暴击和 12% 移速。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.05f;
            player.GetCritChance(DamageClass.Generic) += 5f;
            player.moveSpeed += 0.12f;
        }
        /// <summary>注册三版本 5 常青锭/德雷登锭配方。</summary>
        public override void AddRecipes()
        {
            AddReaverArmorRecipes(5, 4, 1);
        }
    }
}
