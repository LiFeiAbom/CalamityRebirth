using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Xeroc
{
    /// <summary>克希洛克面具：1.2 五职业头部，提供宇宙伤害、仆从栏和火焰类免疫。</summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class XerocMask : XerocArmorItem
    {
        /// <summary>设置 20 防御和 50 金购买价。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(20, Item.buyPrice(0, 50, 0, 0));
        }
        /// <summary>三件套要求胸甲和护胫均为克希洛克部件。</summary>
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<XerocPlateMail>()
                && legs.type == ModContent.ItemType<XerocCuisses>();
        }
        /// <summary>套装期间绘制淡轮廓与残影。</summary>
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawShadow = true;
            player.armorEffectDrawOutlines = true;
        }
        /// <summary>点亮 1.2 克希洛克套装并显示低血阶段说明。</summary>
        public override void UpdateArmorSet(Player player)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().xerocSet = true;
            player.setBonus = this.GetLocalization("SetBonus").Value;
        }
        /// <summary>提供四职业伤害与暴击、召唤伤害、仆从栏及火焰类免疫。</summary>
        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Melee) += 0.10f;
            player.GetCritChance(DamageClass.Melee) += 10f;
            player.GetDamage(DamageClass.Ranged) += 0.10f;
            player.GetCritChance(DamageClass.Ranged) += 10f;
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetCritChance(DamageClass.Magic) += 10f;
            player.GetDamage(DamageClass.Summon) += 0.10f;
            DamageUtil.ApplyRogueOffense(player, 0.10f, 10, 0f);
            player.maxMinions += 3;
            player.lavaImmune = true;
            player.buffImmune[BuffID.OnFire] = true;
            player.buffImmune[BuffID.CursedInferno] = true;
            player.buffImmune[BuffID.Cursed] = true;
            player.buffImmune[BuffID.Chilled] = true;
        }
        /// <summary>注册三版本 9 枚融合材料配方。</summary>
        public override void AddRecipes()
        {
            AddXerocRecipes(9);
        }
    }
}
