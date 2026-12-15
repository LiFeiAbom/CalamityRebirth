using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>天狼星发射的无贴图贯穿光束。</summary>
    internal sealed class SiriusBeam : ModProjectile
    {
        /// <summary>复用工程通用隐形贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>登记为召唤物攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置高更新频率、长寿命和十帧本地命中冷却。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.minionSlots = 0f;
            Projectile.extraUpdates = 220;
            Projectile.timeLeft = 1000;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.tileCollide = false;
        }
        /// <summary>沿运动轨迹生成四枚无重力星尘。</summary>
        public override void AI()
        {
            Projectile.localAI[0] += 1f;
            if (Projectile.localAI[0] <= 3f)
                return;
            Projectile.alpha = 255;
            for (int i = 0; i < 4; i++)
            {
                Vector2 position = Projectile.position - Projectile.velocity * (i * 0.25f);
                int dust = Dust.NewDust(position, 1, 1, DustID.PurificationPowder
                    , 0f, 0f, 0, default, 1f);
                Main.dust[dust].position = position;
                Main.dust[dust].scale = Main.rand.Next(70, 110) * 0.013f;
                Main.dust[dust].velocity *= 0.2f;
                Main.dust[dust].noGravity = true;
            }
        }
        /// <summary>命中后施加五秒夜灼，并在命中位置生成星光爆炸。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "Nightwither", 300);
            float hue = Main.rgbToHsl(new Color(103, 203, Main.DiscoB)).X;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                , Vector2.Zero, ModContent.ProjectileType<SiriusExplosion>()
                , Projectile.damage, Projectile.knockBack, Projectile.owner
                , hue, Projectile.whoAmI);
        }
    }
}
