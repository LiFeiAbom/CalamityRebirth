using CalamityRebirth.Content.Items.Weapons.Melee;
using CalamityRebirth.Content.Particles;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 鬼妖村正十四帧大型斩击，拥有三段独立有效帧、宽判定、刀光音效和本源命中粒子。
    /// </summary>
    internal sealed class MurasamaRebirthSlash : ModProjectile
    {
        /// <summary>第一段横向斩击的有效帧。</summary>
        private const int FirstSlashFrame = 10;
        /// <summary>第二段回斩的有效帧。</summary>
        private const int SecondSlashFrame = 0;
        /// <summary>第三段大型斩击的有效帧。</summary>
        private const int ThirdSlashFrame = 6;
        /// <summary>斩击音效。</summary>
        private static readonly SoundStyle SwingSound = new("CalamityRebirth/Sounds/Item/MurasamaSwing")
        {
            Volume = 0.2f
        };
        /// <summary>大型斩击音效。</summary>
        private static readonly SoundStyle BigSwingSound = new("CalamityRebirth/Sounds/Item/MurasamaBigSwing")
        {
            Volume = 0.25f
        };
        /// <summary>有机命中音效。</summary>
        private static readonly SoundStyle OrganicHitSound = new("CalamityRebirth/Sounds/Item/MurasamaHitOrganic")
        {
            Volume = 0.45f
        };
        /// <summary>无机命中音效。</summary>
        private static readonly SoundStyle InorganicHitSound = new("CalamityRebirth/Sounds/Item/MurasamaHitInorganic")
        {
            Volume = 0.55f
        };
        /// <summary>当前弹幕所属玩家。</summary>
        private Player Owner => Main.player[Projectile.owner];
        /// <summary>首帧初始化标记。</summary>
        private int time;
        /// <summary>当前是否位于可造成伤害的三段有效帧之一。</summary>
        private bool slashing;
        /// <summary>是否位于第一段斩击。</summary>
        private bool Slash1 => Projectile.frame == FirstSlashFrame;
        /// <summary>是否位于第二段回斩。</summary>
        private bool Slash2 => Projectile.frame == SecondSlashFrame;
        /// <summary>是否位于第三段大型斩击。</summary>
        private bool Slash3 => Projectile.frame == ThirdSlashFrame;
        /// <summary>注册十四帧纵向斩击动画。</summary>
        public override void SetStaticDefaults() => Main.projFrames[Type] = 14;
        /// <summary>创建 216 像素大型近战斩击并使用六帧静态 NPC 命中免疫。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 216;
            Projectile.height = 216;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 6;
            Projectile.frameCounter = 0;
            Projectile.alpha = 255;
        }
        /// <summary>前两帧保留隐藏，之后绘制对应帧刀光。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            if (Projectile.frameCounter <= 1)
                return false;
            Texture2D texture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Rectangle frame = texture.Frame(verticalFrames: Main.projFrames[Type], frameY: Projectile.frame);
            Vector2 origin = frame.Size() * 0.5f;
            SpriteEffects spriteEffects = Projectile.direction == 1
                ? SpriteEffects.None
                : SpriteEffects.FlipHorizontally;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition
                + Projectile.velocity * 0.3f + new Vector2(0f, -32f).RotatedBy(Projectile.rotation)
                , frame, Color.White, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0f);
            return false;
        }
        /// <summary>
        /// 推进十四帧动画，并在 10、0、6 三帧启用伤害。
        /// 引导保持期间持续朝向鼠标，松开左键、切换物品或失去控制后结束。
        /// </summary>
        public override void AI()
        {
            if (time == 0)
            {
                Projectile.scale = 2f;
                Projectile.frame = Main.zenithWorld ? ThirdSlashFrame : FirstSlashFrame;
                Projectile.alpha = 0;
                time++;
            }
            Player player = Main.player[Projectile.owner];
            if (Slash2)
            {
                SoundEngine.PlaySound(SwingSound with { Pitch = -0.1f }, Projectile.Center);
                slashing = true;
                Projectile.numHits = 0;
            }
            else if (Slash3)
            {
                SoundEngine.PlaySound(BigSwingSound, Projectile.Center);
                slashing = true;
                Projectile.numHits = 0;
            }
            else if (Slash1)
            {
                SoundEngine.PlaySound(SwingSound with { Pitch = -0.05f }, Projectile.Center);
                slashing = true;
                Projectile.numHits = 0;
            }
            else
            {
                slashing = false;
            }
            Projectile.frameCounter++;
            if (Projectile.frameCounter % 3 == 0)
                Projectile.frame = (Projectile.frame + 1) % Main.projFrames[Type];
            Vector2 lightOrigin = Projectile.Center + Projectile.velocity * 3f;
            Lighting.AddLight(lightOrigin, Color.Red.ToVector3() * (slashing ? 3.5f : 2f));
            Vector2 playerRotatedPoint = player.RotatedRelativePoint(player.MountedCenter, true);
            if (Main.myPlayer == Projectile.owner)
            {
                bool holdingItem = player.channel && !player.noItems && !player.CCed
                    && player.HeldItem.type == ModContent.ItemType<MurasamaNewEffect>();
                if (holdingItem)
                    HandleChannelMovement(player, playerRotatedPoint);
                else
                    Projectile.Kill();
            }
            if (slashing || Slash1)
            {
                float velocityAngle = Projectile.velocity.ToRotation();
                Projectile.rotation = velocityAngle
                    + (Projectile.direction == -1 ? 1f : 0f) * MathHelper.Pi;
            }
            float velocityAngle2 = Projectile.velocity.ToRotation();
            Projectile.direction = Math.Cos(velocityAngle2) > 0d ? 1 : -1;
            float offset = 80f * Projectile.scale;
            Projectile.Center = playerRotatedPoint
                + velocityAngle2.ToRotationVector2() * offset;
            player.ChangeDir(Projectile.direction);
            Projectile.timeLeft = 2;
            player.itemRotation = (Projectile.velocity * Projectile.direction).ToRotation();
            player.heldProj = Projectile.whoAmI;
            player.itemTime = 2;
            player.itemAnimation = 2;
        }
        /// <summary>持续引导时让斩击速度始终指向鼠标，并在速度变化时同步网络状态。</summary>
        private void HandleChannelMovement(Player player, Vector2 playerRotatedPoint)
        {
            Item activeItem = player.HeldItem;
            float speed = activeItem.shoot == Projectile.type
                ? activeItem.shootSpeed * Projectile.scale
                : 1f;
            Vector2 newVelocity = (Main.MouseWorld - playerRotatedPoint)
                .SafeNormalize(Vector2.UnitX * player.direction) * speed;
            if (slashing && Projectile.velocity != newVelocity)
                Projectile.netUpdate = true;
            Projectile.velocity = newVelocity;
        }
        /// <summary>按三段斩击分别扩张命中框，第三段使用最大范围。</summary>
        public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
            if (Slash3)
                hitbox.Inflate(130, 130);
            else if (Slash2 || Slash1)
                hitbox.Inflate(100, 100);
        }
        /// <summary>在 NPC 命中点复现三维闪星、线状火花与四类尘埃。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            PlayHitSound(target);
            SpawnImpactEffects(target.Center, target.width, target.height);
        }
        /// <summary>PvP 命中复用同一命中音与粒子密度。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            SoundEngine.PlaySound(OrganicHitSound with
            {
                Pitch = Slash2 ? -0.1f : Slash3 ? 0.1f : Slash1 ? -0.15f : 0f
            }, Projectile.Center);
            SpawnImpactEffects(target.Center, target.width, target.height);
        }
        /// <summary>依据 NPC 默认受击音选择有机或无机命中音效。</summary>
        private void PlayHitSound(NPC target)
        {
            SoundStyle sound = IsOrganic(target) ? OrganicHitSound : InorganicHitSound;
            float pitch = Slash2 ? -0.1f : Slash3 ? 0.1f : Slash1 ? -0.15f : 0f;
            SoundEngine.PlaySound(sound with { Pitch = pitch }, Projectile.Center);
        }
        /// <summary>用无机受击音集合以外的受击音判断命中音类别。</summary>
        private static bool IsOrganic(NPC target)
        {
            return (target.HitSound != SoundID.NPCHit4
                && target.HitSound != SoundID.NPCHit41
                && target.HitSound != SoundID.NPCHit2
                && target.HitSound != SoundID.NPCHit5
                && target.HitSound != SoundID.NPCHit11
                && target.HitSound != SoundID.NPCHit30
                && target.HitSound != SoundID.NPCHit34
                && target.HitSound != SoundID.NPCHit36
                && target.HitSound != SoundID.NPCHit42
                && target.HitSound != SoundID.NPCHit49
                && target.HitSound != SoundID.NPCHit52
                && target.HitSound != SoundID.NPCHit53
                && target.HitSound != SoundID.NPCHit54
                && target.HitSound != null);
        }
        /// <summary>生成闪星、交替线状火花和 12 至 25 枚随命中次数递减的尘埃。</summary>
        private void SpawnImpactEffects(Vector2 center, int width, int height)
        {
            for (int i = 0; i < 3; i++)
            {
                Color impactColor = Slash3
                    ? Main.rand.NextBool(3) ? Color.LightCoral : Color.White
                    : Main.rand.NextBool(4) ? Color.LightCoral : Color.Crimson;
                float impactScale = Main.rand.NextFloat(1f, 1.75f);
                if (Slash3)
                {
                    MurasamaParticles.SpawnSparkle(
                        center + Main.rand.NextVector2Circular(width * 0.75f, height * 0.75f),
                        Vector2.Zero, Color.White, Color.Red, impactScale * 1.2f, 8, 0f, 4.5f);
                }
                MurasamaParticles.SpawnSparkle(
                    center + Main.rand.NextVector2Circular(width * 0.75f, height * 0.75f),
                    Vector2.Zero, impactColor, Color.Red, impactScale, 8, 0f, 2.5f);
            }
            float sparkCount = MathHelper.Clamp(Slash3
                ? 18 - Projectile.numHits * 3
                : 5 - Projectile.numHits * 2, 0, 18);
            for (int i = 0; i < sparkCount; i++)
            {
                Vector2 direction = Projectile.velocity.RotatedBy(Slash2
                    ? -0.45f * Owner.direction
                    : Slash3 ? 0f : Slash1 ? 0.45f * Owner.direction : 0f)
                    .RotatedByRandom(0.35f) * Main.rand.NextFloat(0.5f, 1.8f);
                int lifetime = Main.rand.Next(23, 35);
                float scale = Main.rand.NextFloat(0.95f, 1.8f);
                Color color = Slash3
                    ? Main.rand.NextBool(3) ? Color.Red : Color.IndianRed
                    : Main.rand.NextBool() ? Color.Red : Color.Firebrick;
                Vector2 position = center
                    + Main.rand.NextVector2Circular(width * 0.5f, height * 0.5f)
                    + Projectile.velocity * 1.2f;
                if (Main.rand.NextBool())
                {
                    MurasamaParticles.SpawnAltSpark(position
                        , direction * (Slash3 ? 1f : 0.65f), false
                        , (int)(lifetime * (Slash3 ? 1.2f : 1f))
                        , scale * (Slash3 ? 1.4f : 1f), color);
                }
                else
                {
                    MurasamaParticles.SpawnLine(position
                        , direction * (Projectile.frame == 7 ? 1f : 0.65f), false
                        , (int)(lifetime * (Projectile.frame == 7 ? 1.2f : 1f))
                        , scale * (Projectile.frame == 7 ? 1.4f : 1f), color);
                }
            }
            float dustCount = MathHelper.Clamp(Slash3
                ? 25 - Projectile.numHits * 3
                : 12 - Projectile.numHits * 2, 0, 25);
            for (int i = 0; i <= dustCount; i++)
            {
                int dustType = Main.rand.NextBool(3)
                    ? 182
                    : Main.rand.NextBool() ? Slash3 ? 309 : 296 : 90;
                Dust dust = Dust.NewDustPerfect(
                    center + Main.rand.NextVector2Circular(width * 0.5f, height * 0.5f),
                    dustType, Projectile.velocity.RotatedBy(Slash2
                        ? -0.45f * Owner.direction
                        : Slash3 ? 0f : Slash1 ? 0.45f * Owner.direction : 0f)
                        .RotatedByRandom(0.55f) * Main.rand.NextFloat(0.3f, 1.1f));
                dust.scale = Main.rand.NextFloat(0.9f, 2.4f);
                dust.noGravity = true;
            }
        }
        /// <summary>刀光整体固定使用暗红色透明色。</summary>
        public override Color? GetAlpha(Color lightColor) => new Color(100, 0, 0, 0);
        /// <summary>只有三段有效帧允许命中。</summary>
        public override bool? CanDamage() => slashing ? null : false;
    }
}
