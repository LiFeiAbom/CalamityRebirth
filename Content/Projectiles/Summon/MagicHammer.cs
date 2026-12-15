using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法帽随机释放的橙色追踪魔法锤，六次穿透后消失。</summary>
    internal sealed class MagicHammer : ModProjectile
    {
        /// <summary>出生后等待三十帧，再开始锁定目标和追踪。</summary>
        private int counter;
        /// <summary>注册四帧历史轨迹和召唤攻击标签。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 4;
            ProjectileID.Sets.TrailingMode[Type] = 0;
        }
        /// <summary>设置六次穿透、六帧本地免疫、三秒寿命与一次额外更新。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 60;
            Projectile.height = 60;
            Projectile.alpha = 255;
            Projectile.friendly = true;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.penetrate = 6;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.extraUpdates = 1;
            Projectile.ignoreWater = true;
            Projectile.usesLocalNPCImmunity = true;
            Projectile.localNPCHitCooldown = 6;
        }
        /// <summary>淡入旋转后锁定目标，并以零点二五转向率逐渐加速追踪。</summary>
        public override void AI()
        {
            Projectile.localAI[1] += 1f;
            if (Projectile.localAI[1] > 10f && Main.rand.NextBool(3))
                Projectile.alpha = System.Math.Max(50, Projectile.alpha - 5);
            Projectile.rotation += 0.075f;
            counter++;
            if (counter == 30)
                Projectile.netUpdate = true;
            else if (counter < 30)
                return;
            if (Projectile.localAI[0] > 0f)
                Projectile.localAI[0] -= 1f;
            NPC target = FindTarget();
            if (target is not null && Projectile.localAI[0] == 0f)
            {
                Projectile.ai[0] = target.whoAmI + 1f;
                Projectile.netUpdate = true;
            }
            if (Projectile.localAI[0] == 0f && Projectile.ai[0] == 0f)
                Projectile.localAI[0] = 30f;
            if (TryHome(target))
            {
                Vector2 toTarget = target.Center - Projectile.Center;
                float rotate = MathHelper.WrapAngle(toTarget.ToRotation()
                    - Projectile.velocity.ToRotation());
                Projectile.velocity = Projectile.velocity.RotatedBy(rotate * 0.25f);
            }
            float speed = Projectile.velocity.Length();
            Projectile.velocity = Projectile.velocity.SafeNormalize(Vector2.UnitX)
                * (speed + 0.0025f);
        }
        /// <summary>优先使用已锁定目标，其次读取指定目标或搜索范围内最近敌人。</summary>
        private NPC FindTarget()
        {
            if (Projectile.ai[0] != 0f)
            {
                int index = (int)(Projectile.ai[0] - 1f);
                if (Main.npc.IndexInRange(index))
                {
                    NPC locked = Main.npc[index];
                    if (locked.active && !locked.dontTakeDamage
                        && locked.immune[Projectile.owner] == 0
                        && Vector2.Distance(locked.Center, Projectile.Center)
                            < MagicHat.Range * 1.25f)
                        return locked;
                }
                Projectile.ai[0] = 0f;
                Projectile.netUpdate = true;
                return null;
            }
            Player player = Main.player[Projectile.owner];
            if (player.HasMinionAttackTargetNPC)
            {
                NPC selected = Main.npc[player.MinionAttackTargetNPC];
                if (selected.CanBeChasedBy(Projectile)
                    && Vector2.Distance(selected.Center, Projectile.Center)
                        < MagicHat.Range)
                    return selected;
                return null;
            }
            NPC closest = null;
            float distance = MagicHat.Range;
            Vector2 targetPosition = Projectile.Center;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float current = Vector2.Distance(npc.Center, targetPosition);
                if (current >= distance)
                    continue;
                distance = current;
                targetPosition = npc.Center;
                closest = npc;
            }
            return closest;
        }
        /// <summary>锁定目标必须仍可攻击、未处于本人命中免疫且位于扩大索敌范围内。</summary>
        private bool TryHome(NPC target)
        {
            return target is not null && target.active && !target.dontTakeDamage
                && target.immune[Projectile.owner] == 0
                && Vector2.Distance(target.Center, Projectile.Center)
                    < MagicHat.Range * 1.25f;
        }
        /// <summary>绘制四帧历史旋转残影和当前锤体。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            ProjUtil.DrawAfterimages(Projectile
                , ProjectileID.Sets.TrailingMode[Type], lightColor);
            return false;
        }
        /// <summary>以橙红发光通道绘制锤体。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(255, 56, 0, Projectile.alpha);
        /// <summary>消失时释放十枚冰蓝魔法尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-7f, 7f)
                    , Main.rand.NextFloat(-7f, 7f));
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.IceRod
                    , velocity.X, velocity.Y, 50, default, 1.2f);
                Main.dust[dust].noGravity = true;
            }
        }
    }
}
