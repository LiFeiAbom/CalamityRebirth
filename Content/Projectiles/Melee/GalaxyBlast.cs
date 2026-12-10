using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 灾厄之刃使用的隐形银河爆弹，飞行至敌人附近后转为四帧区域爆炸。
    /// </summary>
    internal sealed class GalaxyBlast : ModProjectile
    {
        /// <summary>使用透明贴图，弹幕本体完全由尘埃与爆炸帧表现。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary><c>ai[2]</c> 决定尘土与爆炸颜色。</summary>
        private int DustType => (int)Projectile.ai[2];
        /// <summary>把三个颜色分支映射到原版尘埃。</summary>
        private int UseDustID => DustType == 0 ? DustID.DungeonWater
            : DustType == 1 ? 235 : DustID.ShadowbeamStaff;
        /// <summary>注册四帧爆炸动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Type] = 4;
        }
        /// <summary>
        /// 配置高更新率、无限穿透的近战爆弹，并为每个 NPC 设置独立命中冷却。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 10;
            Projectile.height = 10;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            Projectile.penetrate = -1;
            Projectile.extraUpdates = 5;
            Projectile.tileCollide = false;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 10;
            Projectile.timeLeft = 600;
        }
        /// <summary>
        /// 飞行阶段生成拖尾并寻找六十像素内目标；接近后冻结速度、扩大判定并播放爆炸帧。
        /// </summary>
        public override void AI()
        {
            if (Projectile.ai[1] != -1f && Projectile.position.Y > Projectile.ai[1])
                Projectile.tileCollide = true;
            if (Projectile.position.HasNaNs())
            {
                Projectile.Kill();
                return;
            }
            bool insideTile = WorldGen.SolidTile(Framing.GetTileSafely(
                (int)Projectile.position.X / 16, (int)Projectile.position.Y / 16));
            Dust trail = Main.dust[Dust.NewDust(Projectile.position, Projectile.width
                , Projectile.height, UseDustID, 0f, 0f, 0, default, 1f)];
            trail.position = Projectile.Center;
            trail.velocity = Vector2.Zero;
            trail.noGravity = true;
            if (insideTile)
                trail.noLight = true;
            if (Projectile.ai[1] == -1f)
            {
                Projectile.ai[0] += 1f;
                Projectile.velocity = Vector2.Zero;
                Projectile.tileCollide = false;
                Projectile.penetrate = -1;
                Projectile.position = Projectile.Center;
                Projectile.width = Projectile.height = 140;
                Projectile.Center = Projectile.position;
                Projectile.alpha = System.Math.Max(0, Projectile.alpha - 10);
                if (++Projectile.frameCounter >= Projectile.MaxUpdates * 3)
                {
                    Projectile.frameCounter = 0;
                    Projectile.frame++;
                }
                if (Projectile.ai[0] >= Main.projFrames[Type] * Projectile.MaxUpdates * 3)
                    Projectile.Kill();
                return;
            }
            Projectile.alpha = 255;
            if (Projectile.numUpdates != 0)
                return;
            float homingRange = 60f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float distance = Projectile.Distance(npc.Center);
                if (distance >= homingRange
                    || !Collision.CanHitLine(Projectile.Center, 0, 0, npc.Center, 0, 0))
                    continue;
                homingRange = distance;
                Projectile.ai[0] = 0f;
                Projectile.ai[1] = -1f;
                Projectile.netUpdate = true;
            }
        }
        /// <summary>命中 NPC 时附加着火并立即转入爆炸消失流程。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 180);
            Projectile.Kill();
        }
        /// <summary>命中 PvP 玩家时附加相同着火并立即消失。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 180);
            Projectile.Kill();
        }
        /// <summary>消失时播放爆炸声并生成对应颜色的两轮尘土。</summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            bool insideTile = WorldGen.SolidTile(Framing.GetTileSafely(
                (int)Projectile.position.X / 16, (int)Projectile.position.Y / 16));
            for (int i = 0; i < 4; i++)
            {
                Dust.NewDust(Projectile.position, Projectile.width, Projectile.height
                    , UseDustID, 0f, 0f, 100, default, 1.5f);
            }
            for (int i = 0; i < 4; i++)
            {
                int dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, UseDustID, 0f, 0f, 0, default, 2.5f);
                Dust burst = Main.dust[dustIndex];
                burst.noGravity = true;
                burst.velocity *= 3f;
                burst.noLight = insideTile;
                dustIndex = Dust.NewDust(Projectile.position, Projectile.width
                    , Projectile.height, UseDustID, 0f, 0f, 100, default, 1.5f);
                Dust spray = Main.dust[dustIndex];
                spray.velocity *= 2f;
                spray.noGravity = true;
                spray.noLight = insideTile;
            }
        }
    }
}
