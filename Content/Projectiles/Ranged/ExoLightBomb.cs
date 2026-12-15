using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>左键周期生成的光弹：飞向鼠标并围绕目标旋转，消散时生成三枚追踪火花。</summary>
    internal sealed class ExoLightBomb : ModProjectile
    {
        /// <summary>复用项目内已有透明贴图，实际外观完全由光效拖尾绘制。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>初始中心位置。</summary>
        private Vector2 initialCenter;
        /// <summary>鼠标世界坐标目标。</summary>
        private Vector2 destination;
        /// <summary>最大环绕半径。</summary>
        private const float MaxRadius = 90f;
        /// <summary>当前更新时序号。</summary>
        private float Time
        {
            get => Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }
        /// <summary>当前选择的尘埃类型。</summary>
        private int DustType
        {
            get => (int)Projectile.ai[1];
            set => Projectile.ai[1] = value;
        }
        /// <summary>环绕方向。</summary>
        private float YDirection
        {
            get => Projectile.localAI[1];
            set => Projectile.localAI[1] = value;
        }
        /// <summary>配置十五位置光效拖尾缓存。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.TrailingMode[Type] = 0;
            ProjectileID.Sets.TrailCacheLength[Type] = 15;
        }
        /// <summary>使用四十像素判定、一次穿透和三百帧寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 40;
            Projectile.height = 40;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.DamageType = DamageClass.Ranged;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 300;
            Projectile.alpha = 127;
        }
        /// <summary>同步环绕方向，保证多端圆周方向一致。</summary>
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(YDirection);
        }
        /// <summary>读取环绕方向。</summary>
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            YDirection = reader.ReadSingle();
        }
        /// <summary>
        /// 前九十帧从生成位置飞向鼠标位置，随后在九十至一百八十帧展开环绕并缩放，最后自行消散。
        /// </summary>
        public override void AI()
        {
            Lighting.AddLight(Projectile.Center, Color.DarkSlateGray.ToVector3());
            Projectile.alpha = (int)MathHelper.Lerp(255f, 127f
                , Utils.GetLerpValue(0f, 25f, Time, true));
            Projectile.scale = MathHelper.Lerp(0.001f, 1f
                , Utils.GetLerpValue(0f, 25f, Time, true));
            if (Projectile.localAI[0] == 0f)
            {
                initialCenter = Projectile.Center;
                destination = Main.MouseWorld;
                DustType = Main.rand.NextBool(2) ? 107 : 234;
                if (Main.rand.NextBool(4))
                    DustType = 269;
                Projectile.localAI[0] = 1f;
            }
            if (Time <= 90f)
            {
                Projectile.position = Vector2.Lerp(initialCenter, destination
                    , Time / 90f);
                Projectile.position.Y += (float)Math.Sin(Time / 90f
                    * MathHelper.TwoPi) * 75f;
            }
            else if (Time < 180f)
            {
                float radius = MaxRadius * Utils.GetLerpValue(90f, 115f, Time, true)
                    * Utils.GetLerpValue(180f, 165f, Time, true);
                radius *= 1f + (float)Math.Cos(Main.GlobalTimeWrappedHourly / 24f)
                    * 0.25f;
                if (radius < 5f)
                    radius = 5f;
                Projectile.Center = destination + ((Time - 90f) / 90f
                    * MathHelper.ToRadians(720f)
                    + (YDirection == -1f).ToInt() * MathHelper.Pi)
                    .ToRotationVector2() * radius;
            }
            else if (Time == 180f)
            {
                Projectile.Kill();
            }
            Projectile.rotation = Projectile.velocity.ToRotation()
                - MathHelper.PiOver2;
            Time++;
        }
        /// <summary>沿旋转边缘生成九粒彩色尘埃；保留目标版辅助绘制流程。</summary>
        private void GenerateRotationalDust()
        {
            for (int index = 0; index < 9; index++)
            {
                float angle = Time / 45f + index / 9f * MathHelper.TwoPi;
                Vector2 offset = angle.ToRotationVector2() * Projectile.Size
                    * 0.65f * Projectile.scale;
                Vector2 edgePosition = Projectile.Center
                    + offset.RotatedBy(Projectile.rotation);
                Dust dust = Dust.NewDustPerfect(edgePosition
                    + Main.rand.NextVector2Circular(4f, 4f), DustType);
                dust.velocity = Vector2.Zero;
                dust.noGravity = true;
                dust.scale = 0.65f;
            }
        }
        /// <summary>返回三色循环透明度。</summary>
        public override Color? GetAlpha(Color lightColor)
        {
            return ExoProjectileHelper.MulticolorLerp(Time / 60f % 1f
                , Color.PaleGreen, Color.Violet, Color.SlateGray)
                * Projectile.Opacity;
        }
        /// <summary>沿旧位置绘制双层光效。</summary>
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
                Color color = ExoProjectileHelper.MulticolorLerp(
                    MathHelper.Clamp(interpolation, 0f, 0.99f)
                    , Color.PaleGreen, Color.Violet, Color.SlateGray)
                    * Projectile.Opacity;
                color.A = 0;
                Vector2 drawPosition = Projectile.oldPos[index] + lightTexture.Size() * 0.5f
                    - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY);
                Color innerColor = color * 0.5f;
                float intensity = 0.9f + 0.15f * (float)Math.Cos(
                    Main.GlobalTimeWrappedHourly % 60f * MathHelper.TwoPi);
                intensity *= MathHelper.Lerp(0.15f, 1f
                    , 1f - index / (float)Projectile.oldPos.Length);
                float outerScale = 1.25f * intensity;
                float innerScale = 1.25f * intensity * 0.7f;
                color *= intensity * Projectile.scale;
                innerColor *= intensity * Projectile.scale;
                Main.spriteBatch.Draw(lightTexture, drawPosition, null, color, 0f
                    , lightTexture.Size() * 0.5f, outerScale * 0.6f
                    , SpriteEffects.None, 0);
                Main.spriteBatch.Draw(lightTexture, drawPosition, null, innerColor, 0f
                    , lightTexture.Size() * 0.5f, innerScale * 0.6f
                    , SpriteEffects.None, 0);
            }
            return false;
        }
        /// <summary>非客户端端销毁时生成三枚高速追踪火花。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            if (Main.netMode == NetmodeID.MultiplayerClient)
                return;
            for (int index = 0; index < 3; index++)
            {
                Projectile.NewProjectileDirect(Projectile.GetSource_FromThis()
                    , Projectile.Center, Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi)
                    * 16f, ModContent.ProjectileType<ExoSpark>(), Projectile.damage
                    , Projectile.knockBack * 0.3f, Projectile.owner);
            }
        }
        /// <summary>命中施加十八秒混合外神减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
            => ExoProjectileHelper.ApplyLightBombDebuffs(target);
    }
}
