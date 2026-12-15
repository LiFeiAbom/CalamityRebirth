using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>太阳精灵：跟随玩家头顶，并以原版热射线攻击七百像素内的目标。</summary>
    internal sealed class SolarPixie : ModProjectile
    {
        /// <summary>注册可牺牲和可指定目标的召唤物标记。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }
        /// <summary>设置占用一个仆从栏位的悬浮召唤物面板。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 50;
            Projectile.height = 50;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.timeLeft *= 5;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }
        /// <summary>维持头顶位置、光源、召唤增益与五十帧攻击节拍。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            player.AddBuff(ModContent.BuffType<SolarSpirit>(), 3600);
            if (player.HasBuff(ModContent.BuffType<SolarSpirit>()))
                Projectile.timeLeft = 2;
            Projectile.Center = player.Center + Vector2.UnitY * (player.gfxOffY - 60f);
            if (player.gravDir == -1f)
            {
                // 反重力时把贴图移到玩家头顶的相对另一侧，并整体翻转以保持视觉朝向正确。
                Projectile.position.Y += 120f;
                Projectile.rotation = MathHelper.Pi;
            }
            else
            {
                Projectile.rotation = 0f;
            }
            Projectile.position.X = (int)Projectile.position.X;
            Projectile.position.Y = (int)Projectile.position.Y;
            Projectile.scale = (Main.mouseTextColor / 200f - 0.35f) * 0.2f + 0.95f;
            Lighting.AddLight(Projectile.Center, 0.25f, 0.25f, 0f);
            ProjUtil.RefreshMinionDamage(Projectile, player);
            if (Projectile.localAI[0] == 0f)
            {
                for (int i = 0; i < 25; i++)
                {
                    int dust = Dust.NewDust(Projectile.position + Vector2.UnitY * 16f
                        , Projectile.width, Projectile.height - 16, DustID.SolarFlare
                        , 0f, 0f, 0, default, 1f);
                    Main.dust[dust].velocity *= 2f;
                    Main.dust[dust].scale *= 1.15f;
                }
                Projectile.localAI[0] = 1f;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                return;
            }
            if (!ProjUtil.TryFindMinionTarget(Projectile, player, 700f, true
                , out Vector2 target, out _))
                return;
            Vector2 velocity = (target - Projectile.Center).SafeNormalize(Vector2.Zero) * 30f;
            int beam = Projectile.NewProjectile(Projectile.GetSource_FromThis()
                , Projectile.Center, velocity, ProjectileID.HeatRay
                , Projectile.damage, Projectile.knockBack, Projectile.owner);
            if (Main.projectile.IndexInRange(beam))
            {
                Main.projectile[beam].minion = true;
                Main.projectile[beam].DamageType = DamageClass.Summon;
            }
            Projectile.ai[0] = 50f;
        }
        /// <summary>使用固定发光颜色绘制太阳精灵。</summary>
        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 200);
        /// <summary>精灵本体不造成接触伤害。</summary>
        public override bool? CanDamage() => false;
    }
}
