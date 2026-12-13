using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者头饰：遗产版盗贼头部，提供高盗贼面板与额外潜行上限。</summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class ReaverCap : ReaverArmorItem
    {
        /// <summary>设置 22×22 判定和 10 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(22, 22, 10);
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
        /// <summary>点亮盗贼遗产套装并写入动态套装说明。</summary>
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().reaverRogueSet = true;
            player.setBonus = this.GetLocalization("SetBonus").Value;
        }
        /// <summary>提供三版兼容的盗贼伤害、暴击、弹速、移速和液体穿行。</summary>
        public override void UpdateEquip(Player player)
        {
            DamageUtil.ApplyRogueOffense(player, 0.15f, 5, 0.05f);
            player.moveSpeed += 0.20f;
            ApplyHeadProtection(player);
        }
        /// <summary>注册三版本 8 常青锭/德雷登锭配方。</summary>
        public override void AddRecipes()
        {
            AddReaverArmorRecipes(8, 8, 2);
        }
    }
}
