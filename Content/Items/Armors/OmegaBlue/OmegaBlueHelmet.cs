using CalamityRebirth.Players;
using CalamityRebirth.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.OmegaBlue
{
    /// <summary>
    /// 蓝色欧米茄头盔：召唤与通用输出头部。
    /// 单件提供液体自由移动、12% 通用伤害、8% 通用暴击与 2 点最大仆从；
    /// 套装提供 50 点护甲穿透、10% 通用伤害与暴击，并维持环绕触手。
    /// </summary>
    [AutoloadEquip(EquipType.Head)]
    internal sealed class OmegaBlueHelmet : OmegaBlueArmorItem
    {
        /// <summary>深渊疯狂持续窗口：冷却前 300 帧，即 5 秒。</summary>
        internal const int MadnessWindowFrames = 300;
        /// <summary>深渊疯狂完整冷却：1800 帧，即 30 秒。</summary>
        internal const int MadnessCooldownFrames = 1800;
        /// <summary>设置 19 防御与 1 铂金 75 金购买价。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(19, Item.buyPrice(1, 75, 0, 0));
        }
        /// <summary>三件套要求胸甲与护腿均为蓝色欧米茄部件。</summary>
        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<OmegaBlueChestplate>()
                && legs.type == ModContent.ItemType<OmegaBlueLeggings>();
        }
        /// <summary>套装激活时绘制轮廓。</summary>
        public override void ArmorSetShadows(Player player)
        {
            player.armorEffectDrawOutlines = true;
        }
        /// <summary>
        /// 点亮套装标记并推进深渊疯狂冷却。
        /// 冷却只在完整穿着套装时递减；冷却归零瞬间爆发一圈净化粉提示技能就绪，
        /// 冷却高于 1500 的前 300 帧置位疯狂标记，使套装增伤翻倍并强化触手。
        /// </summary>
        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = this.GetLocalization("SetBonus")
                .Format(CalamityRebirthSystem.OmegaBlueKeyDisplay);
            player.GetArmorPenetration(DamageClass.Generic) += 50;
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            modPlayer.omegaBlueSet = true;
            if (modPlayer.omegaBlueCooldown > 0)
                AdvanceOmegaBlueCooldown(player, modPlayer);
            if (modPlayer.omegaBlueCooldown > MadnessCooldownFrames - MadnessWindowFrames)
                EnterOmegaBlueMadness(player, modPlayer);
        }
        /// <summary>冷却递减，并在最后一帧播放就绪爆发粒子。</summary>
        private static void AdvanceOmegaBlueCooldown(Player player, CalamityRebirthPlayer modPlayer)
        {
            if (modPlayer.omegaBlueCooldown == 1)
            {
                for (int i = 0; i < 66; i++)
                {
                    int dustIndex = Dust.NewDust(player.position, player.width, player.height
                        , DustID.PurificationPowder, 0f, 0f, 100, Color.Transparent, 2.6f);
                    Dust dust = Main.dust[dustIndex];
                    dust.noGravity = true;
                    dust.noLight = true;
                    dust.fadeIn = 1f;
                    dust.velocity *= 6.6f;
                }
            }
            modPlayer.omegaBlueCooldown--;
        }
        /// <summary>疯狂窗口内每帧置位标记并生成一圈向外扩散的净化粉。</summary>
        private static void EnterOmegaBlueMadness(Player player, CalamityRebirthPlayer modPlayer)
        {
            modPlayer.omegaBlueMadness = true;
            int dustIndex = Dust.NewDust(player.position, player.width, player.height
                , DustID.PurificationPowder, 0f, 0f, 100, Color.Transparent, 1.6f);
            Dust dust = Main.dust[dustIndex];
            dust.noGravity = true;
            dust.noLight = true;
            dust.fadeIn = 1f;
            dust.velocity *= 3f;
        }
        /// <summary>单件提供液体自由移动、通用伤害与暴击以及最大仆从。</summary>
        public override void UpdateEquip(Player player)
        {
            player.ignoreWater = true;
            player.GetDamage(DamageClass.Generic) += 0.12f;
            player.GetCritChance(DamageClass.Generic) += 8;
            player.maxMinions += 2;
        }
        /// <summary>注册三版本配方。</summary>
        public override void AddRecipes()
        {
            AddOmegaBlueRecipes(3, 15, 1, 11, 5, 5, 2);
        }
    }
}
