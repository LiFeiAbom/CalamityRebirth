using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>天狼星光束命中时生成的六芒星延时爆炸。</summary>
    internal sealed class SiriusExplosion : ModProjectile
    {
        /// <summary>使用链条内的七十二像素星形贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Projectiles/Summon/StarProj";
        /// <summary>登记为召唤物攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置纯视觉爆炸并允许死亡帧进行一次范围伤害。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 14;
            Projectile.height = 14;
            Projectile.alpha = 255;
            Projectile.penetrate = 1;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 900;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.friendly = true;
        }
        /// <summary>维护光束连线、旋转、淡入、星尘和六十帧后的范围伤害结算。</summary>
        public override void AI()
        {
            Color color = Main.hslToRgb(0.5f, 1f, Projectile.ai[0]);
            int sourceIndex = (int)Projectile.ai[1];
            if (sourceIndex < 0 || sourceIndex >= Main.maxProjectiles
                || !Main.projectile[sourceIndex].active)
                Projectile.ai[1] = -1f;
            else
            {
                DelegateMethods.v3_1 = color.ToVector3() * 0.5f;
                Utils.PlotTileLine(Projectile.Center, Main.projectile[sourceIndex].Center
                    , 8f, DelegateMethods.CastLight);
            }
            if (Projectile.localAI[0] == 0f)
            {
                Projectile.localAI[0] = Main.rand.NextFloat() * 0.8f + 0.8f;
                Projectile.direction = Main.rand.NextBool() ? 1 : -1;
            }
            Projectile.rotation = Projectile.localAI[1] / 40f
                * MathHelper.TwoPi * Projectile.direction;
            Projectile.alpha = System.Math.Max(0, Projectile.alpha - 8);
            if (Projectile.alpha == 0)
                Lighting.AddLight(Projectile.Center, color.ToVector3() * 0.5f);
            SpawnDust(color);
            Projectile.scale = Projectile.Opacity / 2f * Projectile.localAI[0];
            Projectile.velocity = Vector2.Zero;
            Projectile.localAI[1] += 1f;
            if (Projectile.localAI[1] >= 60f)
            {
                Projectile.Kill();
                return;
            }
        }
        /// <summary>生成旋转星芒、随机上浮星尘和对应的白色内层克隆尘。</summary>
        private void SpawnDust(Color color)
        {
            for (int axis = 0; axis < 2; axis++)
            {
                if (!Main.rand.NextBool(10))
                    continue;
                Vector2 direction = Vector2.UnitY.RotatedBy(axis * MathHelper.Pi)
                    .RotatedBy(Projectile.rotation);
                Dust shine = Main.dust[Dust.NewDust(Projectile.Center, 0, 0, DustID.RainbowMk2
                    , 0f, 0f, 225, color, 1.5f)];
                shine.noGravity = true;
                shine.noLight = true;
                shine.scale = Projectile.Opacity * Projectile.localAI[0];
                shine.position = Projectile.Center;
                shine.velocity = direction * 2.5f;
                Dust glow = Main.dust[Dust.NewDust(Projectile.Center, 0, 0, DustID.RainbowMk2
                    , 0f, 0f, 225, color, 1.5f)];
                glow.noGravity = true;
                glow.noLight = true;
                glow.scale = Projectile.Opacity * Projectile.localAI[0];
                glow.position = Projectile.Center;
                glow.velocity = Vector2.UnitY.RotatedBy(axis * MathHelper.Pi) * 2.5f;
            }
            if (!Main.rand.NextBool(10))
                return;
            float scale = 1f + Main.rand.NextFloat() * 2f;
            float fadeIn = 1f + Main.rand.NextFloat();
            Vector2 position = Projectile.Center + Main.rand.NextVector2Unit()
                * (20f + Main.rand.NextFloat() * 100f);
            Point tile = position.ToTileCoordinates();
            if (!WorldGen.InWorld(tile.X, tile.Y) || WorldGen.SolidTile(tile.X, tile.Y))
                return;
            Dust outer = Main.dust[Dust.NewDust(position, 0, 0, DustID.RainbowMk2
                , 0f, 0f, 127, color, 1f)];
            outer.noGravity = true;
            outer.position = position;
            outer.velocity = -Vector2.UnitY * scale
                * (Main.rand.NextFloat() * 0.9f + 1.6f);
            outer.fadeIn = fadeIn;
            outer.scale = 1f + Main.rand.NextFloat();
            outer.noLight = true;
            Dust inner = Dust.CloneDust(outer);
            inner.scale *= 0.65f;
            inner.fadeIn *= 0.65f;
            inner.color = Color.White;
        }
        /// <summary>绘制旋转星芒，并在生命前段连接命中光束。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Color ambient = Lighting.GetColor((Projectile.Center / 16f).ToPoint());
            Vector2 drawPosition = Projectile.Center - Main.screenPosition
                + Vector2.UnitY * Projectile.gfxOffY;
            Texture2D texture = TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame();
            Vector2 origin = frame.Size() / 2f;
            Color color = Main.hslToRgb(0.5f, 1f, Projectile.ai[0])
                .MultiplyRGBA(new Color(255, 255, 255, 0));
            Main.spriteBatch.Draw(texture, drawPosition, frame, color, Projectile.rotation
                , origin, Projectile.scale * 2f, SpriteEffects.None, 0f);
            Main.spriteBatch.Draw(texture, drawPosition, frame, color, 0f, origin
                , Projectile.scale * 2f, SpriteEffects.None, 0f);
            if (Projectile.ai[1] != -1f && Projectile.Opacity > 0.3f)
            {
                Vector2 toSource = Main.projectile[(int)Projectile.ai[1]].Center
                    - Projectile.Center;
                Vector2 drawScale = new(1f, toSource.Length() / texture.Height);
                float rotation = toSource.ToRotation() + MathHelper.PiOver2;
                float fade = MathHelper.Clamp(
                    MathHelper.Distance(30f, Projectile.localAI[1]) / 20f, 0f, 1f);
                if (fade > 0f)
                {
                    Main.spriteBatch.Draw(texture, drawPosition + toSource / 2f, frame
                        , color * fade, rotation, origin, drawScale, SpriteEffects.None, 0f);
                    Main.spriteBatch.Draw(texture, drawPosition + toSource / 2f, frame
                        , Projectile.GetAlpha(ambient) * fade, rotation, origin
                        , drawScale / 2f, SpriteEffects.None, 0f);
                }
            }
            return false;
        }
        /// <summary>死亡帧按六十像素范围结算一次召唤伤害并生成扩散星尘。</summary>
        public override void OnKill(int timeLeft)
        {
            Color color = Main.hslToRgb(0.5f, 1f, Projectile.ai[0]);
            color.A = 255;
            int count = Main.rand.Next(7, 13);
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = (Vector2.UnitY * -3f)
                    .RotatedBy(MathHelper.TwoPi * i / count) * 2.1f
                    * (0.8f + Main.rand.NextFloat() * 0.4f);
                int dust = Dust.NewDust(Projectile.Center, 0, 0, DustID.RainbowMk2
                    , 0f, 0f, 0, color, 1f);
                Main.dust[dust].position = Projectile.Center;
                Main.dust[dust].velocity = velocity;
                Main.dust[dust].noGravity = true;
                Main.dust[dust].scale = 2f;
                Main.dust[dust].fadeIn = Main.rand.NextFloat() * 2f;
                Dust inner = Dust.CloneDust(dust);
                inner.scale /= 2f;
                inner.fadeIn /= 2f;
                inner.color = Color.White;
            }
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = (Vector2.UnitY * -3f)
                    .RotatedBy(MathHelper.TwoPi * i / count) * 2.1f
                    * (0.8f + Main.rand.NextFloat() * 0.4f);
                velocity *= Main.rand.NextFloat() * 0.8f;
                int dust = Dust.NewDust(Projectile.Center, 0, 0, DustID.RainbowMk2
                    , 0f, 0f, 0, color, 1f);
                Main.dust[dust].position = Projectile.Center;
                Main.dust[dust].velocity = velocity;
                Main.dust[dust].noGravity = true;
                Main.dust[dust].scale = Main.rand.NextFloat();
                Main.dust[dust].fadeIn = Main.rand.NextFloat() * 2f;
                Dust inner = Dust.CloneDust(dust);
                inner.scale /= 2f;
                inner.fadeIn /= 2f;
                inner.color = Color.White;
            }
            if (Main.myPlayer != Projectile.owner)
                return;
            Projectile.friendly = true;
            int width = Projectile.width;
            int height = Projectile.height;
            int penetrate = Projectile.penetrate;
            Vector2 center = Projectile.Center;
            Projectile.width = Projectile.height = 60;
            Projectile.Center = center;
            Projectile.penetrate = -1;
            Projectile.maxPenetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.Damage();
            Projectile.penetrate = penetrate;
            Projectile.width = width;
            Projectile.height = height;
            Projectile.Center = center;
        }
        /// <summary>保持纯发光通道的透明颜色。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(255 - Projectile.alpha, 255 - Projectile.alpha
                , 255 - Projectile.alpha, 0);
        /// <summary>爆炸主体命中额外施加两秒夜灼。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "Nightwither", 120);
        }
    }
}
