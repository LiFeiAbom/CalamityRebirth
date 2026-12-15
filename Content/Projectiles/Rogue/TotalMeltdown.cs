using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 终焉破灭者爆炸核心：一百二十乘一百二十二判定、十三帧动画，
    /// 每五帧推进一帧，命中 NPC 或 PvP 玩家时施加三百帧着火。
    /// </summary>
    internal sealed class TotalMeltdown : ModProjectile
    {
        /// <summary>确保外部灾厄全局弹幕只在首个 AI 帧写入一次盗贼类型标记。</summary>
        private bool rogueMarked;
        /// <summary>注册十三帧爆炸动画并标记为召唤类射击，供外部通用范围效果识别。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Projectile.type] = true;
            Main.projFrames[Projectile.type] = 13;
        }
        /// <summary>
        /// 使用一百二十乘一百二十二判定、无限穿透与六十五帧寿命，
        /// 并设置三十帧本地 NPC 命中冷却。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 120;
            Projectile.height = 122;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = Main.projFrames[Projectile.type] * 5;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 30;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>首帧写入盗贼类型标记，并在剩余寿命为五的倍数减一时推进一格动画。</summary>
        public override void AI()
        {
            if (!rogueMarked)
            {
                DamageUtil.MarkRogueProjectile(Projectile);
                rogueMarked = true;
            }
            if (Projectile.timeLeft % 5f == 4f)
                Projectile.frame++;
        }
        /// <summary>命中 NPC 时施加三百帧着火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
        /// <summary>PvP 命中同样施加三百帧着火。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.OnFire, 300);
        }
    }
}
