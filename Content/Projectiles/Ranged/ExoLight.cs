using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>围绕右键主弹旋转的光弹，用光效贴图绘制荧光拖尾。</summary>
    internal sealed class ExoLight : ModProjectile
    {
        /// <summary>复用项目内已有透明贴图，实际外观完全由发光拖尾绘制。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>当前角速度。</summary>
        private float OffsetSpeed
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        /// <summary>当前环绕角度。</summary>
        private float OffsetRotation
        {
            get => Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }
        /// <summary>配置二十位置拖尾缓存。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.TrailCacheLength[Type] = 20;
        }
        /// <summary>使用十六像素判定、八帧本地免疫和一百八十帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 8;
            Projectile.timeLeft = 180;
        }
        /// <summary>首次更新随机环绕方向和速度，此后沿所属主弹中心运行。</summary>
        public override void AI()
        {
            if (Projectile.localAI[0] == 0f)
            {
                OffsetRotation = Main.rand.NextFloat(MathHelper.TwoPi);
                OffsetSpeed = Main.rand.NextFloat(MathHelper.ToRadians(2.5f)
                    , MathHelper.ToRadians(4f)) * Main.rand.NextBool(2).ToDirectionInt();
                Projectile.localAI[0] = 1f;
            }
            int ownerIndex = (int)Projectile.localAI[1];
            if (!Main.projectile.IndexInRange(ownerIndex))
            {
                Projectile.Kill();
                return;
            }
            Projectile owner = Main.projectile[ownerIndex];
            if (!owner.active || owner.type != ModContent.ProjectileType<ExoLightBurst>())
            {
                Projectile.Kill();
                return;
            }
            Projectile.Center = owner.Center + OffsetRotation.ToRotationVector2()
                * (float)Math.Cos(OffsetRotation * 0.3f) * owner.Size * 0.5f;
            Vector2 previous = Projectile.oldPos.Length > 1
                ? Projectile.oldPos[1] : Projectile.position - Projectile.velocity;
            Projectile.rotation = (Projectile.position - previous).ToRotation();
            OffsetRotation += OffsetSpeed;
        }
        /// <summary>沿全部旧位置绘制双层光效，颜色在浅绿与浅粉间循环。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D lightTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Projectiles/Ranged/PhotovisceratorLight").Value;
            for (int index = 0; index < Projectile.oldPos.Length; index++)
            {
                float interpolation = (float)Math.Cos(Projectile.timeLeft / 16f
                    + Main.GlobalTimeWrappedHourly / 20f
                    + index / (float)Projectile.oldPos.Length * MathHelper.Pi)
                    * 0.5f + 0.5f;
                Color color = Color.Lerp(Color.LightGreen, Color.LightPink
                    , interpolation) * 0.4f;
                color.A = 0;
                Vector2 drawPosition = Projectile.oldPos[index] + lightTexture.Size() * 0.5f
                    - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                Color innerColor = color * 0.5f;
                float intensity = 0.9f + 0.15f * (float)Math.Cos(
                    Main.GlobalTimeWrappedHourly % 60f * MathHelper.TwoPi);
                intensity *= MathHelper.Lerp(0.15f, 1f
                    , 1f - index / (float)Projectile.oldPos.Length);
                float outerScale = 1.65f * intensity;
                float innerScale = 1.65f * intensity * 0.7f;
                color *= intensity;
                innerColor *= intensity;
                Main.spriteBatch.Draw(lightTexture, drawPosition, null, color, 0f
                    , lightTexture.Size() * 0.5f, outerScale * 0.6f
                    , SpriteEffects.None, 0);
                Main.spriteBatch.Draw(lightTexture, drawPosition, null, innerColor, 0f
                    , lightTexture.Size() * 0.5f, innerScale * 0.6f
                    , SpriteEffects.None, 0);
            }
            return false;
        }
        /// <summary>NPC 命中施加双倍时长外神减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => ExoProjectileHelper.ApplyExoDebuffs(target, 2f);
        /// <summary>PvP 命中施加双倍时长外神减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
            => ExoProjectileHelper.ApplyExoDebuffs(target, 2f);
    }
}
