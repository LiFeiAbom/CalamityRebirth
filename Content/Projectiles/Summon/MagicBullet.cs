using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法步枪发射的高速洋红魔法子弹。</summary>
    internal sealed class MagicBullet : ModProjectile
    {
        /// <summary>注册为召唤物攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置四点命中框、七次额外更新、单次穿透和十秒寿命。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 4;
            Projectile.height = 4;
            Projectile.light = 0.5f;
            Projectile.alpha = 255;
            Projectile.extraUpdates = 7;
            Projectile.scale = 1.18f;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.ignoreWater = true;
            Projectile.aiStyle = ProjAIStyleID.Arrow;
            AIType = ProjectileID.BulletHighVelocity;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
        }
        /// <summary>命中 NPC 时依次尝试双诅咒、灵液、死亡标记与两次护甲碎裂。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.BetsysCurse, 180);
            target.AddBuff(BuffID.Ichor, 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "MarkedforDeath", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "ArmorCrunch", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "ArmorCrunch", 180);
        }
        /// <summary>PvP 命中不添加双诅咒，只追加灵液、死亡标记与两次护甲碎裂。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Ichor, 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "MarkedforDeath", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "ArmorCrunch", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "ArmorCrunch", 180);
        }
        /// <summary>以洋红透明通道绘制细长子弹出射帧。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(189, 51, 164, Projectile.alpha);
        /// <summary>出生首帧不绘制，让淡入由原始弹体通道完成。</summary>
        public override bool PreDraw(ref Color lightColor) => Projectile.timeLeft < 600;
    }
}
