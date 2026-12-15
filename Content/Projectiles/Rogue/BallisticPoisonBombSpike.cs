using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>毒弹爆炸生成的毒刺：使用 Nail 飞行行为，命中施加毒液并在消散时爆出毒尘。</summary>
    internal sealed class BallisticPoisonBombSpike : ModProjectile
    {
        /// <summary>使用十像素判定、三次穿透、两次额外更新和 Nail 的 AI Style 93。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.penetrate = 3;
            Projectile.extraUpdates = 2;
            Projectile.aiStyle = ProjAIStyleID.Nail;
            AIType = ProjectileID.NailFriendly;
        }
        /// <summary>每帧淡入十点透明度，飞行四个更新节拍后持续留下静止毒尘。</summary>
        public override void AI()
        {
            Projectile.alpha -= 10;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;
            Projectile.localAI[1] += 1f;
            if (Projectile.localAI[1] > 4f)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Demonite, 0f, 0f, 100, default, 0.75f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 0f;
            }
        }
        /// <summary>命中 NPC 施加二百四十帧毒液，并将命中免疫缩短至一帧。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.Venom, 240);
            target.immune[Projectile.owner] = 1;
        }
        /// <summary>PvP 命中施加二百四十帧毒液。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
            => target.AddBuff(BuffID.Venom, 240);
        /// <summary>消散时以三十二像素范围生成毒尘与火花尘。</summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = 32;
            Projectile.position -= Projectile.Size * 0.5f;
            for (int index = 0; index < 2; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Demonite, 0f, 0f, 100
                    , new Color(Main.DiscoR, 203, 103), 1.2f);
                Main.dust[dustIndex].velocity *= 3f;
                if (Main.rand.NextBool(2))
                {
                    Main.dust[dustIndex].scale = 0.5f;
                    Main.dust[dustIndex].fadeIn = 1f + Main.rand.Next(10) * 0.1f;
                }
            }
            for (int index = 0; index < 2; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100
                    , new Color(Main.DiscoR, 203, 103), 1.7f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 5f;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100
                    , new Color(Main.DiscoR, 203, 103), 1f);
                Main.dust[dustIndex].velocity *= 2f;
            }
        }
    }
}
