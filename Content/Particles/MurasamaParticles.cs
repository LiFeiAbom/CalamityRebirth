using CalamityRebirth.Common.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Particles
{
    /// <summary>
    /// 鬼妖村正专用粒子系统，完整承载闪星、双贴图火花和加法线状火花。
    /// 该系统只服务村正斩击，不与禅心剑、冲刺或其他武器共享粒子池。
    /// </summary>
    internal static class MurasamaParticles
    {
        /// <summary>粒子上限，避免高攻速命中时绘制对象无限累积。</summary>
        private const int ParticleLimit = 4096;
        /// <summary>当前客户端粒子列表。</summary>
        private static List<MurasamaParticle> particles;
        /// <summary>闪星纹理。</summary>
        private static Asset<Texture2D> sparkleTexture;
        /// <summary>闪星背景辉光纹理。</summary>
        private static Asset<Texture2D> bloomTexture;
        /// <summary>普通火花纹理。</summary>
        private static Asset<Texture2D> starTexture;
        /// <summary>线状火花纹理。</summary>
        private static Asset<Texture2D> lineTexture;
        /// <summary>初始化粒子列表和四张本地纹理。</summary>
        internal static void Load()
        {
            particles = [];
            sparkleTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Particles/MurasamaSparkle");
            bloomTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Particles/MurasamaBloom");
            starTexture = ModContent.Request<Texture2D>("CalamityRebirth/Assets/Particles/StarProj");
            lineTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Particles/MurasamaLineBloom");
        }
        /// <summary>释放粒子与纹理引用。</summary>
        internal static void Unload()
        {
            particles = null;
            sparkleTexture = null;
            bloomTexture = null;
            starTexture = null;
            lineTexture = null;
        }
        /// <summary>切换世界时清空全部村正粒子。</summary>
        internal static void Clear() => particles?.Clear();
        /// <summary>统一累加位置和时间，再调用各粒子自身更新。</summary>
        internal static void Update()
        {
            if (Main.dedServ || particles == null)
                return;
            foreach (MurasamaParticle particle in particles)
            {
                particle.Position += particle.Velocity;
                particle.Time++;
                particle.Update();
            }
            particles.RemoveAll(particle => particle.Expired);
        }
        /// <summary>生成带独立辉光、旋转和加法混合的四向闪星。</summary>
        internal static void SpawnSparkle(Vector2 position, Vector2 velocity, Color color, Color bloom
            , float scale, int lifetime, float rotationSpeed = 0f, float bloomScale = 1f)
        {
            if (CanSpawn())
            {
                particles.Add(new MurasamaSparkleParticle(position, velocity, color, bloom, scale
                    , lifetime, rotationSpeed, bloomScale));
            }
        }
        /// <summary>生成普通 AlphaBlend 星形火花。</summary>
        internal static void SpawnAltSpark(Vector2 position, Vector2 velocity, bool affectedByGravity
            , int lifetime, float scale, Color color)
        {
            if (CanSpawn())
            {
                particles.Add(new MurasamaAltSparkParticle(position, velocity, affectedByGravity
                    , lifetime, scale, color));
            }
        }
        /// <summary>生成加法混合线状火花。</summary>
        internal static void SpawnLine(Vector2 position, Vector2 velocity, bool affectedByGravity
            , int lifetime, float scale, Color color)
        {
            if (CanSpawn())
            {
                particles.Add(new MurasamaLineParticle(position, velocity, affectedByGravity
                    , lifetime, scale, color));
            }
        }
        /// <summary>检查当前客户端、暂停状态和硬上限。</summary>
        private static bool CanSpawn()
        {
            return !Main.gamePaused && !Main.dedServ && particles != null
                && particles.Count < ParticleLimit;
        }
        /// <summary>先绘制 AlphaBlend 火花，再在独立批次绘制加法闪星和线状火花。</summary>
        internal static void Draw()
        {
            if (Main.dedServ || particles == null || particles.Count == 0)
                return;
            RasterizerState scissorRasterizer = Main.Rasterizer;
            scissorRasterizer.ScissorTestEnable = true;
            Main.instance.GraphicsDevice.ScissorRectangle =
                new Rectangle(0, 0, Main.screenWidth, Main.screenHeight);
            DrawBatch(BlendState.AlphaBlend, false, scissorRasterizer);
            DrawBatch(BlendState.Additive, true, scissorRasterizer);
        }
        /// <summary>按混合模式筛选粒子并使用对应纹理完成一次 SpriteBatch 批次。</summary>
        private static void DrawBatch(BlendState blendState, bool additive
            , RasterizerState scissorRasterizer)
        {
            using (Main.spriteBatch.Scope())
            {
                Main.spriteBatch.Begin(SpriteSortMode.Deferred, blendState, SamplerState.LinearClamp
                    , DepthStencilState.None, scissorRasterizer, null
                    , Main.GameViewMatrix.TransformationMatrix);
                foreach (MurasamaParticle particle in particles)
                {
                    if (particle.UseAdditiveBlend != additive)
                        continue;
                    particle.Draw(Main.spriteBatch, GetPrimaryTexture(particle));
                }
                Main.spriteBatch.End();
            }
        }
        /// <summary>按粒子类别返回对应纹理。</summary>
        internal static Texture2D GetPrimaryTexture(MurasamaParticle particle)
        {
            return particle switch
            {
                MurasamaSparkleParticle => sparkleTexture.Value,
                MurasamaLineParticle => lineTexture.Value,
                _ => starTexture.Value
            };
        }
        /// <summary>返回闪星专用背景辉光。</summary>
        internal static Texture2D GetBloomTexture() => bloomTexture.Value;
    }
    /// <summary>鬼妖村正粒子共用的位置、速度、寿命和生命进度基类。</summary>
    internal abstract class MurasamaParticle
    {
        /// <summary>世界坐标位置。</summary>
        public Vector2 Position;
        /// <summary>当前帧速度。</summary>
        public Vector2 Velocity;
        /// <summary>当前绘制颜色。</summary>
        public Color Color;
        /// <summary>已经存活的帧数。</summary>
        public int Time;
        /// <summary>粒子总寿命。</summary>
        public int Lifetime;
        /// <summary>绘制旋转角。</summary>
        public float Rotation;
        /// <summary>粒子整体缩放。</summary>
        public float Scale;
        /// <summary>是否使用加法混合。</summary>
        public abstract bool UseAdditiveBlend { get; }
        /// <summary>归一到 0 到 1 的生命进度。</summary>
        public float LifetimeCompletion => Lifetime > 0 ? Time / (float)Lifetime : 1f;
        /// <summary>寿命结束后由管理列表移除。</summary>
        public bool Expired => Time >= Lifetime;
        /// <summary>更新运动、颜色、旋转和动态光。</summary>
        public abstract void Update();
        /// <summary>使用管理器提供的纹理绘制粒子。</summary>
        public abstract void Draw(SpriteBatch spriteBatch, Texture2D texture);
    }
    /// <summary>四向闪星，使用固定透明度曲线、旋转和双层辉光绘制。</summary>
    internal sealed class MurasamaSparkleParticle : MurasamaParticle
    {
        /// <summary>闪星背景颜色。</summary>
        private readonly Color bloom;
        /// <summary>每帧旋转增量。</summary>
        private readonly float spin;
        /// <summary>背景辉光相对闪星的缩放。</summary>
        private readonly float bloomScale;
        /// <summary>当前正弦透明度。</summary>
        private float opacity;
        /// <summary>闪星统一使用加法混合。</summary>
        public override bool UseAdditiveBlend => true;
        /// <summary>保存闪星初始位置、速度、颜色、寿命和旋转参数。</summary>
        public MurasamaSparkleParticle(Vector2 position, Vector2 velocity, Color color
            , Color bloom, float scale, int lifetime, float rotationSpeed, float bloomScale)
        {
            Position = position;
            Velocity = velocity;
            Color = color;
            this.bloom = bloom;
            Scale = scale;
            Lifetime = lifetime;
            Rotation = Main.rand.NextFloat(MathHelper.TwoPi);
            spin = rotationSpeed;
            this.bloomScale = bloomScale;
        }
        /// <summary>按正弦曲线显现和淡出，并在横坐标速度换向时反转旋转。</summary>
        public override void Update()
        {
            opacity = MathF.Sin(LifetimeCompletion * MathHelper.Pi);
            Color lightColor = bloom * opacity;
            Lighting.AddLight(Position, lightColor.R / 255f, lightColor.G / 255f
                , lightColor.B / 255f);
            Velocity *= 0.95f;
            Rotation += spin * (Velocity.X > 0f ? 1f : -1f);
        }
        /// <summary>依次绘制背景辉光、45 度旋转副闪星和主闪星。</summary>
        public override void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            Texture2D bloomTexture = MurasamaParticles.GetBloomTexture();
            float properBloomSize = texture.Height / (float)bloomTexture.Height;
            spriteBatch.Draw(bloomTexture, Position - Main.screenPosition, null
                , bloom * opacity * 0.5f, 0f, bloomTexture.Size() * 0.5f
                , Scale * bloomScale * properBloomSize, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, Position - Main.screenPosition, null
                , Color * opacity * 0.5f, Rotation + MathHelper.PiOver4
                , texture.Size() * 0.5f, Scale * 0.75f, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, Position - Main.screenPosition, null
                , Color * opacity, Rotation, texture.Size() * 0.5f, Scale
                , SpriteEffects.None, 0f);
        }
    }
    /// <summary>普通星形火花，使用 AlphaBlend 和双层压缩绘制。</summary>
    internal sealed class MurasamaAltSparkParticle : MurasamaParticle
    {
        /// <summary>保留淡出起始颜色。</summary>
        private readonly Color initialColor;
        /// <summary>低速时是否开始受重力影响。</summary>
        private readonly bool affectedByGravity;
        /// <summary>普通火花不使用加法混合。</summary>
        public override bool UseAdditiveBlend => false;
        /// <summary>保存普通火花初始参数。</summary>
        public MurasamaAltSparkParticle(Vector2 position, Vector2 velocity
            , bool affectedByGravity, int lifetime, float scale, Color color)
        {
            Position = position;
            Velocity = velocity;
            this.affectedByGravity = affectedByGravity;
            Scale = scale;
            Lifetime = lifetime;
            Color = initialColor = color;
        }
        /// <summary>每帧缩小和减速，并按三次方曲线淡出。</summary>
        public override void Update()
        {
            Scale *= 0.95f;
            Color = Color.Lerp(initialColor, Color.Transparent
                , MathF.Pow(LifetimeCompletion, 3f));
            Velocity *= 0.95f;
            if (Velocity.Length() < 12f && affectedByGravity)
            {
                Velocity.X *= 0.94f;
                Velocity.Y += 0.25f;
            }
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;
        }
        /// <summary>绘制主星形和更窄的中心高光。</summary>
        public override void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            Vector2 scale = new Vector2(0.5f, 1.6f) * Scale;
            spriteBatch.Draw(texture, Position - Main.screenPosition, null, Color
                , Rotation, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, Position - Main.screenPosition, null, Color
                , Rotation, texture.Size() * 0.5f, scale * new Vector2(0.45f, 1f)
                , SpriteEffects.None, 0f);
        }
    }
    /// <summary>加法线状火花，行为与普通火花一致但使用独立长度纹理。</summary>
    internal sealed class MurasamaLineParticle : MurasamaParticle
    {
        /// <summary>保留淡出起始颜色。</summary>
        private readonly Color initialColor;
        /// <summary>低速时是否开始受重力影响。</summary>
        private readonly bool affectedByGravity;
        /// <summary>线状火花使用加法混合。</summary>
        public override bool UseAdditiveBlend => true;
        /// <summary>保存线状火花初始参数。</summary>
        public MurasamaLineParticle(Vector2 position, Vector2 velocity
            , bool affectedByGravity, int lifetime, float scale, Color color)
        {
            Position = position;
            Velocity = velocity;
            this.affectedByGravity = affectedByGravity;
            Scale = scale;
            Lifetime = lifetime;
            Color = initialColor = color;
        }
        /// <summary>每帧缩小和减速，并按三次方曲线淡出。</summary>
        public override void Update()
        {
            Scale *= 0.95f;
            Color = Color.Lerp(initialColor, Color.Transparent
                , MathF.Pow(LifetimeCompletion, 3f));
            Velocity *= 0.95f;
            if (Velocity.Length() < 12f && affectedByGravity)
            {
                Velocity.X *= 0.94f;
                Velocity.Y += 0.25f;
            }
            Rotation = Velocity.ToRotation() + MathHelper.PiOver2;
        }
        /// <summary>绘制主光线和更窄的中心高光。</summary>
        public override void Draw(SpriteBatch spriteBatch, Texture2D texture)
        {
            Vector2 scale = new Vector2(0.5f, 1.6f) * Scale;
            spriteBatch.Draw(texture, Position - Main.screenPosition, null, Color
                , Rotation, texture.Size() * 0.5f, scale, SpriteEffects.None, 0f);
            spriteBatch.Draw(texture, Position - Main.screenPosition, null, Color
                , Rotation, texture.Size() * 0.5f, scale * new Vector2(0.45f, 1f)
                , SpriteEffects.None, 0f);
        }
    }
}
