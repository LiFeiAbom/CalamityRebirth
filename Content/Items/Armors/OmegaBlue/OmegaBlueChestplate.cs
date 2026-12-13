using CalamityRebirth.Players;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.OmegaBlue
{
    /// <summary>
    /// 蓝色欧米茄胸甲：通用输出与近战攻速胸部。
    /// 单件提供 18% 通用伤害、16% 通用暴击与 18% 近战攻速；
    /// 装备后远程武器有 25% 概率不消耗弹药，任意攻击施加深海重压，
    /// 并完全压制正面生命再生。
    /// </summary>
    [AutoloadEquip(EquipType.Body)]
    internal sealed class OmegaBlueChestplate : OmegaBlueArmorItem
    {
        /// <summary>远程武器不消耗弹药的概率。</summary>
        internal const float AmmoSaveChance = 0.25f;
        /// <summary>攻击施加的深海重压持续时间。</summary>
        internal const int CrushDuration = 240;
        /// <summary>设置 28 防御与 1 铂金 90 金购买价。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(28, Item.buyPrice(1, 90, 0, 0));
        }
        /// <summary>单件属性与胸甲标记；弹药节省、命中减益与禁再生由玩家结算读取该标记。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Generic) += 0.18f;
            player.GetCritChance(DamageClass.Generic) += 16;
            player.GetAttackSpeed(DamageClass.Melee) += 0.18f;
            player.GetModPlayer<CalamityRebirthPlayer>().omegaBlueChestplate = true;
        }
        /// <summary>注册三版本配方。</summary>
        public override void AddRecipes()
        {
            AddOmegaBlueRecipes(5, 25, 3, 16, 8, 8, 4);
        }
    }
}
