using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>荣耀光环：环绕玩家并消耗剩余仆从栏，栏位越多攻击越强、频率越高。</summary>
    internal sealed class RadiantResolutionAura : ModProjectile
    {
        /// <summary>光环固定索敌范围。</summary>
        public const float DistanceToCheck = 1600f;
        /// <summary>注册可牺牲和可指定目标的光环标记。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }
        /// <summary>设置环形召唤物的基础尺寸和生命周期。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 66;
            Projectile.height = 66;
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
        /// <summary>按分配栏位计算光环旋转、太阳伤害、出现间隔和火球齐射。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            Lighting.AddLight(Projectile.Center, 2f, 2f, 2f);
            player.AddBuff(ModContent.BuffType<RadiantResolutionBuff>(), 3600);
            if (player.HasBuff(ModContent.BuffType<RadiantResolutionBuff>()))
                Projectile.timeLeft = 2;
            ProjUtil.RefreshMinionDamage(Projectile, player);
            Projectile.minionSlots = Projectile.ai[0];
            Projectile.Center = player.Center - Vector2.UnitY * 16f;
            float allocatedSlots = Projectile.ai[0];
            Projectile.rotation += MathHelper.ToRadians(3f + allocatedSlots * 0.85f);
            float damageMultiplier = (float)System.Math.Log(allocatedSlots, 3d) + 1f;
            // 九栏以后把增长压到每栏百分之十，避免高栏位配置无限放大。
            if (damageMultiplier > 3f)
                damageMultiplier = (damageMultiplier - 3f) * 0.1f + 3f;
            int orbDamage = System.Math.Min((int)(Projectile.damage * damageMultiplier)
                , 10000);
            int orbDelay = System.Math.Max((int)(130d
                * System.Math.Pow(0.9d, allocatedSlots)), 7);
            Projectile.ai[1] += 1f;
            if (!ProjUtil.TryFindMinionTarget(Projectile, player, DistanceToCheck
                , false, out Vector2 target, out _))
                return;
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Projectile.ai[1] % 35f == 34f)
            {
                for (int i = 0; i < 2; i++)
                {
                    float angle = MathHelper.Lerp(-MathHelper.ToRadians(20f)
                        , MathHelper.ToRadians(20f), i / 2f);
                    Vector2 velocity = Projectile.DirectionTo(target)
                        .RotatedBy(angle) * 15f;
                    Projectile.NewProjectile(Projectile.GetSource_FromThis()
                        , Projectile.Center, velocity
                        , ModContent.ProjectileType<RadiantResolutionFire>()
                        , orbDamage / 2, Projectile.knockBack, Projectile.owner);
                }
            }
            if (Projectile.ai[1] % orbDelay != orbDelay - 1)
                return;
            Vector2 offset = Main.rand.NextVector2Unit()
                * Main.rand.NextFloat(100f, 360f);
            Projectile.NewProjectile(Projectile.GetSource_FromThis()
                , Projectile.Center + offset, Projectile.DirectionTo(target) * 2f
                , ModContent.ProjectileType<RadiantResolutionOrb>()
                , orbDamage, Projectile.knockBack * 4f, Projectile.owner);
            for (int i = 0; i < 3; i++)
            {
                float angle = MathHelper.Lerp(-MathHelper.ToRadians(30f)
                    , MathHelper.ToRadians(30f), i / 3f);
                Vector2 velocity = Projectile.DirectionTo(target)
                    .RotatedBy(angle) * 19f;
                Projectile.NewProjectile(Projectile.GetSource_FromThis()
                    , Projectile.Center, velocity
                    , ModContent.ProjectileType<RadiantResolutionFire>()
                    , orbDamage / 2, Projectile.knockBack, Projectile.owner);
            }
        }
        /// <summary>光环本体只负责生成攻击，不造成接触伤害。</summary>
        public override bool? CanDamage() => false;
        /// <summary>在基础绘制之后追加完整旋转光环层。</summary>
        public override void PostDraw(Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
            Main.spriteBatch.Draw(texture, Projectile.Center - Main.screenPosition, null
                , lightColor, Projectile.rotation + MathHelper.PiOver2
                , texture.Size() / 2f, 1f, SpriteEffects.None, 0f);
        }
    }
}
