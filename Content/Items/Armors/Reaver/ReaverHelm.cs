using CalamityRebirth.Players;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者战盔：遗产版近战头部，提供低防御和高常驻近战攻速。</summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class ReaverHelm : ReaverArmorItem
    {
        /// <summary>设置 28×30 判定和 12 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(28, 30, 12);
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
        /// <summary>点亮近战遗产套装并写入动态套装说明。</summary>
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().reaverMeleeSet = true;
            player.setBonus = this.GetLocalization("SetBonus").Value;
        }
        /// <summary>提供近战伤害、近战攻速、移速和液体穿行。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.05f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
            player.moveSpeed += 0.10f;
            ApplyHeadProtection(player);
        }
        /// <summary>注册三版本 8 常青锭/德雷登锭配方。</summary>
        public override void AddRecipes()
        {
            AddReaverArmorRecipes(8, 8, 2);
        }
    }
}
