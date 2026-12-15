using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>海沫炸弹的投掷弹体：受重力和空气阻力影响，消失时结算范围爆炸并生成海沫泡。</summary>
    internal sealed class SeafoamBombProj : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>当前弹幕是否由潜行攻击生成。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>使用十四乘二十判定、一次穿透和二百四十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 240;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>按水平速度旋转并施加每帧零点一五重力与零点九九水平阻力。</summary>
        public override void AI()
        {
            Projectile.rotation += Projectile.velocity.X * 0.1f;
            Projectile.velocity.Y += 0.15f;
            Projectile.velocity.X *= 0.99f;
        }
        /// <summary>
        /// 爆炸按潜行状态扩大范围并结算一次范围伤害，普通生成一个海沫泡，潜行生成五个随机偏移的海沫泡。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = Projectile.height = StealthStrike ? 256 : 128;
            Projectile.position -= Projectile.Size * 0.5f;
            Projectile.maxPenetrate = -1;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            for (int index = 0; index < (StealthStrike ? 5 : 1); index++)
            {
                float posX = Projectile.Center.X
                    + (StealthStrike ? Main.rand.Next(-50, 51) : 0);
                float posY = Projectile.Center.Y
                    + (StealthStrike ? Main.rand.Next(-50, 51) : 0);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), posX, posY
                    , 0f, 0f, ModContent.ProjectileType<SeafoamBubble>()
                    , (int)(Projectile.damage * 0.4), 0f, Projectile.owner);
            }
            SpawnExplosionGores();
        }
        /// <summary>在客户端生成与原版爆炸一致的烟雾 Gore 云。</summary>
        private void SpawnExplosionGores()
        {
            if (Main.netMode == NetmodeID.Server)
                return;
            int goreCount = StealthStrike ? 6 : 3;
            Vector2 source = Projectile.Center - new Vector2(24f, 24f);
            for (int index = 0; index < goreCount; index++)
            {
                float velocityMult = 0.33f;
                if (index < goreCount / 3)
                    velocityMult = 0.66f;
                else if (index >= 2 * goreCount / 3)
                    velocityMult = 1f;
                SpawnGoreGroup(Projectile.GetSource_FromThis(), source, velocityMult);
            }
        }
        /// <summary>生成四枚带对角初始速度的烟雾 Gore。</summary>
        private static void SpawnGoreGroup(IEntitySource entitySource, Vector2 source
            , float velocityMult)
        {
            for (int index = 0; index < 4; index++)
            {
                int type = Main.rand.Next(61, 64);
                int goreIndex = Gore.NewGore(entitySource, source
                    , default, type, 1f);
                Gore gore = Main.gore[goreIndex];
                gore.velocity *= velocityMult;
                gore.velocity.X += index is 0 or 2 ? 1f : -1f;
                gore.velocity.Y += index < 2 ? 1f : -1f;
            }
        }
    }
}
