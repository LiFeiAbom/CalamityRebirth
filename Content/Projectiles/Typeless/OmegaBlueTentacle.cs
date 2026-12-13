using CalamityRebirth.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Typeless
{
    /// <summary>
    /// 蓝色欧米茄触手：套装维持的六条环绕触手，序号 0～5 按 60° 均分一圈。
    /// 平时贴玩家环绕，周期性扑向 600 像素内敌怪，命中时按目标伤害换算吸血；
    /// 深渊疯狂期间索敌范围扩大到 900 像素、攻击必定暴击并追加狂乱位移与拖尾。
    /// </summary>
    internal sealed class OmegaBlueTentacle : ModProjectile
    {
        /// <summary>触手骨骼节点数量，0 号锚定玩家，5 号为头部。</summary>
        private const int SegmentCount = 6;
        /// <summary>是否已把分段位置初始化到出生点。</summary>
        private bool segmentsInitialized;
        /// <summary>触手六个骨骼节点。</summary>
        private readonly Vector2[] segments = new Vector2[SegmentCount];
        /// <summary>弹幕归属玩家。</summary>
        private Player Owner => Main.player[Projectile.owner];
        /// <summary>触及并穿透全部目标，使用高频局部无敌支持持续吸血。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 24;
            Projectile.height = 24;
            Projectile.timeLeft = 8;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.penetrate = -1;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
        }
        /// <summary>首次生成时把六个骨骼节点落在弹幕中心，避免第一帧从原点拉扯出长线。</summary>
        public override bool PreAI()
        {
            if (!segmentsInitialized)
            {
                segmentsInitialized = true;
                for (int i = 0; i < SegmentCount; i++)
                    segments[i] = Projectile.Center;
            }
            return true;
        }
        /// <summary>
        /// 主 AI：穿套装时每帧续期，头部在环绕点与扑击目标之间切换，
        /// 随后用中点松弛更新骨骼节点；疯狂期间追加一次位移与等距尘埃拖尾。
        /// </summary>
        public override void AI()
        {
            CalamityRebirthPlayer modPlayer = Owner.GetModPlayer<CalamityRebirthPlayer>();
            bool madness = modPlayer.omegaBlueMadness;
            if (Owner.active && modPlayer.omegaBlueSet)
                Projectile.timeLeft = 8;
            Vector2 playerVelocity = Owner.position - Owner.oldPosition;
            Projectile.position += playerVelocity;
            Projectile.ai[0]++;
            if (Projectile.ai[0] >= 0f)
                UpdateTentacleHead(playerVelocity, madness);
            UpdateTentacleSegments();
            if (!madness)
                return;
            if (Projectile.ai[0] != -1f)
                Projectile.ai[0]++;
            Projectile.position += Projectile.velocity;
            SpawnMadnessTrail();
        }
        /// <summary>
        /// 头部状态机：大于 0 时跟随环绕点，等于 0 时归位并重掷初速，
        /// 等于 -1 时快速归位，超过 120 时选定目标扑击并取负标记冲刺。
        /// </summary>
        private void UpdateTentacleHead(Vector2 playerVelocity, bool madness)
        {
            Vector2 home = Owner.Center + new Vector2(50f, 0f)
                .RotatedBy(MathHelper.ToRadians(60f) * Projectile.ai[1]);
            Vector2 distance = home - Projectile.Center;
            float range = distance.Length();
            distance.Normalize();
            if (Projectile.ai[0] == 0f)
            {
                if (range > 13f)
                {
                    Projectile.ai[0] = -1f;
                    if (range > 1300f)
                    {
                        Projectile.Kill();
                        return;
                    }
                }
                else
                {
                    if (madness)
                        Projectile.ai[0] = 120f;
                    Projectile.velocity.Normalize();
                    Projectile.velocity *= 3f + Main.rand.NextFloat(3f);
                    Projectile.netUpdate = true;
                }
            }
            else
            {
                distance /= 8f;
            }
            if (range > 120f)
            {
                Projectile.ai[0] = -1f;
                Projectile.netUpdate = true;
            }
            Projectile.velocity += distance;
            if (range > 30f)
                Projectile.velocity *= 0.96f;
            if (Projectile.ai[0] <= 120f)
                return;
            Projectile.ai[0] = 10 + Main.rand.Next(10);
            int target = FindTentacleTarget(madness ? 900f : 600f);
            if (target >= 0)
            {
                Projectile.velocity = Vector2.Normalize(Main.npc[target].Center - Projectile.Center) * 13f
                    + Main.npc[target].velocity / 2f - playerVelocity / 2f;
                Projectile.ai[0] *= -1f;
            }
            Projectile.netUpdate = true;
        }
        /// <summary>在指定半径内寻找最近的可追击目标，没有目标时返回 -1。</summary>
        private int FindTentacleTarget(float maxDistance)
        {
            int target = -1;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float npcDistance = Projectile.Distance(npc.Center);
                if (npcDistance >= maxDistance)
                    continue;
                maxDistance = npcDistance;
                target = npc.whoAmI;
            }
            return target;
        }
        /// <summary>骨骼节点松弛：0 号锚定玩家，1～4 取相邻节点中点，5 号跟随头部。</summary>
        private void UpdateTentacleSegments()
        {
            segments[0] = Owner.Center;
            for (int i = 1; i < SegmentCount - 1; i++)
                RelaxSegment(segments[i - 1], ref segments[i], segments[i + 1]);
            RelaxSegment(segments[4], ref segments[5], Projectile.Center + Projectile.velocity);
        }
        /// <summary>把节点移到前后两节点的中点，使触手呈平滑弧线。</summary>
        private static void RelaxSegment(Vector2 previous, ref Vector2 current, Vector2 next)
        {
            current = (previous + next) / 2f;
        }
        /// <summary>按本帧位移每 3 像素补一颗尘埃，避免高速移动时拖尾断线。</summary>
        private void SpawnMadnessTrail()
        {
            Vector2 dustPosition = Projectile.position + Projectile.velocity;
            Vector2 tickVelocity = dustPosition - Projectile.oldPosition;
            dustPosition += new Vector2(Projectile.width / 2f, 0f).RotatedBy(Projectile.rotation);
            dustPosition += new Vector2(Projectile.width / 2f - 4f, Projectile.height / 2f - 4f);
            const float spacing = 3f;
            int limit = (int)(tickVelocity.Length() / spacing);
            if (limit == 0)
            {
                Dust dust = Dust.NewDustPerfect(dustPosition, DustID.PurificationPowder
                    , Vector2.Zero, 100, Color.Transparent, 0.9f);
                dust.noGravity = true;
                dust.noLight = true;
                dust.fadeIn = 1f;
                return;
            }
            tickVelocity.Normalize();
            tickVelocity *= spacing;
            for (int i = 0; i <= limit; i++)
            {
                Dust dust = Dust.NewDustPerfect(dustPosition, DustID.PurificationPowder
                    , Vector2.Zero, 100, Color.Transparent, 0.9f);
                dust.noGravity = true;
                dust.noLight = true;
                dust.fadeIn = 1f;
                dust.position -= tickVelocity * i;
            }
        }
        /// <summary>深渊疯狂期间强制本次命中的 NPC 伤害暴击。</summary>
        public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
        {
            if (Owner.GetModPlayer<CalamityRebirthPlayer>().omegaBlueMadness)
                modifiers.SetCrit();
        }
        /// <summary>深渊疯狂期间 PvP 命中直接翻倍最终伤害，等价于必定暴击。</summary>
        public override void ModifyHitPlayer(Player target, ref Player.HurtModifiers modifiers)
        {
            if (Owner.GetModPlayer<CalamityRebirthPlayer>().omegaBlueMadness)
                modifiers.FinalDamage *= 2f;
        }
        /// <summary>
        /// 命中 NPC 时只在弹幕主人客户端结算吸血：
        /// 按目标基础伤害与弹幕伤害之比换算治疗量，扣减每秒吸血预算后生成原版治疗光球。
        /// 深渊疯狂期间命中必定暴击，返还一半预算以维持相同的吸血间隔。
        /// </summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (target.type == NPCID.TargetDummy || !target.canGhostHeal)
                return;
            TrySpawnLifestealOrb(target.damage);
        }
        /// <summary>命中 PvP 玩家时使用实际伤害执行同一套吸血换算。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            TrySpawnLifestealOrb(info.Damage);
        }
        /// <summary>按目标伤害比例生成治疗光球；预算不足或伤害为零时跳过。</summary>
        private void TrySpawnLifestealOrb(int targetDamage)
        {
            if (Projectile.owner != Main.myPlayer || Owner.lifeSteal <= 0f || Projectile.damage <= 0)
                return;
            int healAmount = 10 * targetDamage / Projectile.damage;
            if (healAmount <= 0)
                return;
            Owner.lifeSteal -= healAmount;
            if (Owner.GetModPlayer<CalamityRebirthPlayer>().omegaBlueMadness)
                Owner.lifeSteal += healAmount / 2;
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, Vector2.Zero
                , ProjectileID.SpiritHeal, 0, 0f, Projectile.owner, Projectile.owner, healAmount);
        }
        /// <summary>
        /// 自定义绘制：套用胸甲染料后依次绘制五段身体贴图与头部，再恢复默认绘制批次。
        /// 每节旋转到头部方向，使触手弯曲时仍保持连续。
        /// </summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend
                , Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null
                , Main.GameViewMatrix.TransformationMatrix);
            GameShaders.Armor.ApplySecondary(Owner.cBody, Owner, new DrawData?());
            Texture2D headTexture = Terraria.GameContent.TextureAssets.Projectile[Type].Value;
            Texture2D segmentTexture = GetSegmentTexture(0);
            for (int i = 0; i < SegmentCount - 1; i++)
            {
                if (i > 0)
                    segmentTexture = GetSegmentTexture(i);
                Projectile.rotation = (Projectile.Center - segments[i]).ToRotation();
                Main.spriteBatch.Draw(segmentTexture
                    , segments[i] - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY)
                    , segmentTexture.Bounds, Projectile.GetAlpha(lightColor), Projectile.rotation
                    , segmentTexture.Bounds.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            }
            Projectile.rotation = (Projectile.Center - segments[5]).ToRotation();
            Main.spriteBatch.Draw(headTexture
                , Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY)
                , headTexture.Bounds, Projectile.GetAlpha(lightColor), Projectile.rotation
                , headTexture.Bounds.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
            Main.spriteBatch.End();
            Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend
                , Main.DefaultSamplerState, DepthStencilState.None, Main.Rasterizer, null
                , Main.GameViewMatrix.TransformationMatrix);
            return false;
        }
        /// <summary>按序号取得第 1～5 段身体贴图，序号 0 对应第一段。</summary>
        private static Texture2D GetSegmentTexture(int index)
        {
            return ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Projectiles/Typeless/OmegaBlueTentacleSegment" + (index + 1)).Value;
        }
    }
}
