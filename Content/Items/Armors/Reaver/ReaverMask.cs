using CalamityRebirth.Players;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者面具：遗产版法师头部，提供魔力上限、减耗和孢子爆发入口。</summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class ReaverMask : ReaverArmorItem
    {
        /// <summary>设置 18×22 判定和 5 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(18, 22, 5);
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
        /// <summary>点亮法师遗产套装并写入动态套装说明。</summary>
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().reaverMageSet = true;
            player.setBonus = this.GetLocalization("SetBonus").Value;
        }
        /// <summary>提供魔法伤害、暴击、减耗、最大魔力、移速和液体穿行。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetCritChance(DamageClass.Magic) += 5f;
            player.manaCost *= 0.88f;
            player.statManaMax2 += 60;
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
