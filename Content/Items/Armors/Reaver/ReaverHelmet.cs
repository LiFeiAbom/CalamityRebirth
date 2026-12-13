using CalamityRebirth.Players;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者头盔：遗产版召唤头部，不提供仆从栏而专注鞭子与宝珠。</summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class ReaverHelmet : ReaverArmorItem
    {
        /// <summary>设置 22×22 判定和 7 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(22, 22, 7);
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
        /// <summary>点亮召唤遗产套装并写入动态套装说明。</summary>
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().reaverSummonSet = true;
            player.setBonus = this.GetLocalization("SetBonus").Value;
        }
        /// <summary>提供召唤伤害、50% 鞭速与范围以及液体穿行。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.05f;
            player.GetAttackSpeed(DamageClass.SummonMeleeSpeed) += 0.50f;
            player.whipRangeMultiplier += 0.50f;
            ApplyHeadProtection(player);
        }
        /// <summary>注册三版本 5 常青锭/德雷登锭配方。</summary>
        public override void AddRecipes()
        {
            AddReaverArmorRecipes(5, 4, 1);
        }
    }
}
