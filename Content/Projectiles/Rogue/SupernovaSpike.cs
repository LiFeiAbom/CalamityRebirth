using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 超新星尖刺：十像素判定、三次穿透、三倍更新频率与原版钉子 AI；
    /// 逐帧淡入并循环推进六段十五步彩虹色，消失时喷发彩虹能量尘与当前色相火炬尘。
    /// </summary>
    internal sealed class SupernovaSpike : ModProjectile
    {
        /// <summary>每帧降低的透明度。</summary>
        private const int AlphaFadeStep = 10;
        /// <summary>每帧推进的彩虹色通道步长。</summary>
        private const byte RainbowStep = 15;
        /// <summary>确保外部盗贼全局弹幕标记只在首个 AI 帧写入一次。</summary>
        private bool rogueMarked;
        /// <summary>当前尖刺的满亮彩虹色。</summary>
        private Color currentColor = Color.Black;
        /// <summary>复用现有毒炸弹尖刺贴图。</summary>
        public override string Texture
            => "CalamityRebirth/Content/Projectiles/Rogue/BallisticPoisonBombSpike";
        /// <summary>
        /// 使用十像素判定、三次穿透、三倍更新频率与原版钉子 AI；
        /// 同一 NPC 使用五帧本地命中冷却并采用盗贼伤害类型。
        /// </summary>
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
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 5;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 首帧写入盗贼类型标记；每帧把透明度降低十直到零。
        /// 局部计时超过四后每帧生成一粒不移动的无重力彩虹尘，首次运行时从六种基色中随机起点，
        /// 随后推进十五步彩虹色相并以十分之一白色加二十分之一当前色照亮周围。
        /// </summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            Projectile.alpha -= AlphaFadeStep;
            if (Projectile.alpha < 0)
                Projectile.alpha = 0;
            Projectile.localAI[1] += 1f;
            if (Projectile.localAI[1] > 4f)
            {
                int dustType = ProjUtil.GetSupernovaDustType();
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, dustType, 0f, 0f, 100, default, 0.75f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 0f;
            }
            if (currentColor == Color.Black)
            {
                int startPhase = Main.rand.Next(6);
                Projectile.localAI[0] = startPhase;
                currentColor = GetStartingColor(startPhase);
            }
            AdvanceRainbow(ref currentColor, ref Projectile.localAI[0], RainbowStep);
            Vector3 compositeColor = 0.1f * Color.White.ToVector3()
                + 0.05f * currentColor.ToVector3();
            Lighting.AddLight(Projectile.Center, compositeColor);
        }
        /// <summary>命中 NPC 时施加完整的混合元素减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            BuffUtil.ApplyExoDebuffs(target);
        }
        /// <summary>PvP 命中玩家时施加相同的混合元素减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            BuffUtil.ApplyExoDebuffs(target);
        }
        /// <summary>尖刺始终以当前彩虹色满亮绘制。</summary>
        public override Color? GetAlpha(Color lightColor) => currentColor;
        /// <summary>返回六段彩虹循环对应的起始基色。</summary>
        /// <param name="startPoint">零至五的循环相位。</param>
        /// <returns>红、黄、绿、青、蓝或紫之一。</returns>
        private static Color GetStartingColor(int startPoint)
        {
            switch (startPoint)
            {
                case 1:
                    return new Color(255, 255, 0, 0);
                case 2:
                    return new Color(0, 255, 0, 0);
                case 3:
                    return new Color(0, 255, 255, 0);
                case 4:
                    return new Color(0, 0, 255, 0);
                case 5:
                    return new Color(255, 0, 255, 0);
                default:
                    return new Color(255, 0, 0, 0);
            }
        }
        /// <summary>
        /// 按红黄绿青蓝紫六段逐帧推进颜色通道：红转黄提升绿，黄转绿降低红，
        /// 绿转青提升蓝，青转蓝降低绿，蓝转紫提升红，紫转红降低蓝；达到边界后进入下一相位。
        /// </summary>
        /// <param name="color">正在推进的彩虹颜色。</param>
        /// <param name="phase">零至五的阶段索引，完成后循环回零。</param>
        /// <param name="step">每个更新节拍改变的通道数值。</param>
        private static void AdvanceRainbow(ref Color color, ref float phase, byte step)
        {
            switch (phase)
            {
                case 0f:
                    color.G = (byte)System.Math.Min(255, color.G + step);
                    if (color.G >= 255)
                        phase = 1f;
                    break;
                case 1f:
                    color.R = (byte)System.Math.Max(0, color.R - step);
                    if (color.R <= 0)
                        phase = 2f;
                    break;
                case 2f:
                    color.B = (byte)System.Math.Min(255, color.B + step);
                    if (color.B >= 255)
                        phase = 3f;
                    break;
                case 3f:
                    color.G = (byte)System.Math.Max(0, color.G - step);
                    if (color.G <= 0)
                        phase = 4f;
                    break;
                case 4f:
                    color.R = (byte)System.Math.Min(255, color.R + step);
                    if (color.R >= 255)
                        phase = 5f;
                    break;
                case 5f:
                    color.B = (byte)System.Math.Max(0, color.B - step);
                    if (color.B <= 0)
                        phase = 0f;
                    break;
                default:
                    phase = 0f;
                    color = new Color(255, 0, 0, 0);
                    break;
            }
        }
        /// <summary>
        /// 消失时把判定框原地扩为三十二像素，生成两粒扩散彩虹尘与两轮带当前红色通道的
        /// 彩色火炬尘，第一轮无重力且高速，第二轮有重力且速度较慢。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            Projectile.position = Projectile.Center;
            Projectile.width = 32;
            Projectile.height = 32;
            Projectile.position -= Projectile.Size * 0.5f;
            int dustType = ProjUtil.GetSupernovaDustType();
            Color sparkColor = new(Main.DiscoR, 203, 103);
            for (int index = 0; index < 2; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, dustType, 0f, 0f, 100, default, 1.2f);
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
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, sparkColor, 1.7f);
                Main.dust[dustIndex].noGravity = true;
                Main.dust[dustIndex].velocity *= 5f;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, DustID.Torch, 0f, 0f, 100, sparkColor, 1f);
                Main.dust[dustIndex].velocity *= 2f;
            }
        }
    }
}
