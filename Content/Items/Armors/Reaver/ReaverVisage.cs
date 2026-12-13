using CalamityRebirth.Players;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者面罩：遗产版射手头部，提供高远程面板、省弹和追踪火箭入口。</summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class ReaverVisage : ReaverArmorItem
    {
        /// <summary>设置 24×28 判定和 13 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(24, 28, 13);
        }
        /// <summary>三件套要求胸甲与护胫均来自同一套装备。</summary>
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<ReaverScaleMail>()
                && legs.type == ModContent.ItemType<ReaverCuisses>();
        }
        /// <summary>套装期间绘制淡轮廓与残影。</summary>
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadowSubtle = true;
            player.armorEffectDrawOutlines = true;
        }
        /// <summary>点亮射手遗产套装并写入动态套装说明。</summary>
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().reaverRangedSet = true;
            player.setBonus = this.GetLocalization("SetBonus").Value;
        }
        /// <summary>提供远程伤害、暴击、20% 省弹、移速和液体穿行。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Ranged) += 0.15f;
            player.GetCritChance(DamageClass.Ranged) += 5f;
            player.ammoCost80 = true;
            player.moveSpeed += 0.10f;
            ApplyHeadProtection(player);
        }
        /// <summary>注册三版本 10 常青锭/德雷登锭配方。</summary>
        public override void AddRecipes()
        {
            AddReaverArmorRecipes(10, 8, 2);
        }
    }
}
