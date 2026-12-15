using CalamityRebirth.Utilities;
using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
namespace CalamityRebirth.Content.Projectiles.Ranged
{
    /// <summary>
    /// 光噬者弹幕族共用的减益、追踪目标、粘连和彩色插值逻辑。
    /// </summary>
    internal static class ExoProjectileHelper
    {
        /// <summary>施加旧版外神武器的完整 NPC 减益组。</summary>
        internal static void ApplyExoDebuffs(NPC target, float multiplier = 1f)
        {
            target.AddBuff(BuffID.Ichor, (int)(120 * multiplier));
            target.AddBuff(BuffID.CursedInferno, (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "ExoFreeze", (int)(30 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "HolyFlames", (int)(120 * multiplier));
            target.AddBuff(BuffID.Frostburn, (int)(120 * multiplier));
            target.AddBuff(BuffID.OnFire, (int)(120 * multiplier));
        }
        /// <summary>施加旧版外神武器的完整玩家减益组。</summary>
        internal static void ApplyExoDebuffs(Player target, float multiplier = 1f)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "ExoFreeze", (int)(30 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", (int)(120 * multiplier));
            CalamityCompatUtil.TryAddCalamityBuff(target, "HolyFlames", (int)(120 * multiplier));
            target.AddBuff(BuffID.CursedInferno, (int)(120 * multiplier));
            target.AddBuff(BuffID.Frostburn, (int)(120 * multiplier));
            target.AddBuff(BuffID.OnFire, (int)(120 * multiplier));
            target.AddBuff(BuffID.Ichor, (int)(120 * multiplier));
        }
        /// <summary>施加光弹爆炸的十八秒混合外神减益。</summary>
        internal static void ApplyLightBombDebuffs(NPC target)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "ExoFreeze", 30);
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", 180);
            CalamityCompatUtil.TryAddCalamityBuff(target, "HolyFlames", 180);
            target.AddBuff(BuffID.CursedInferno, 180);
            target.AddBuff(BuffID.Frostburn, 180);
            target.AddBuff(BuffID.OnFire, 180);
            target.AddBuff(BuffID.Ichor, 180);
        }
        /// <summary>施加追踪火花的六十帧灾厄减益和一百二十帧原版减益。</summary>
        internal static void ApplySparkDebuffs(NPC target)
        {
            CalamityCompatUtil.TryAddCalamityBuff(target, "BrimstoneFlames", 60);
            CalamityCompatUtil.TryAddCalamityBuff(target, "GlacialState", 60);
            CalamityCompatUtil.TryAddCalamityBuff(target, "Plague", 60);
            CalamityCompatUtil.TryAddCalamityBuff(target, "HolyFlames", 60);
            target.AddBuff(BuffID.CursedInferno, 120);
            target.AddBuff(BuffID.Frostburn, 120);
            target.AddBuff(BuffID.OnFire, 120);
            target.AddBuff(BuffID.Ichor, 120);
        }
        /// <summary>从指定位置查找最近的合法追踪目标，可按需求忽略方块并优先 Boss。</summary>
        internal static NPC FindClosestTarget(Vector2 origin, float maxDistance
            , bool ignoreTiles = true, bool bossPriority = false)
        {
            NPC closest = null;
            float distance = maxDistance;
            bool bossFound = false;
            foreach (NPC npc in Main.npc)
            {
                if (bossPriority && bossFound
                    && !(npc.boss || npc.type == NPCID.WallofFleshEye))
                    continue;
                if (!npc.CanBeChasedBy(null, false))
                    continue;
                float extraDistance = npc.width * 0.5f + npc.height * 0.5f;
                bool canHit = true;
                if (extraDistance < distance && !ignoreTiles)
                    canHit = Collision.CanHit(origin, 1, 1, npc.Center, 1, 1);
                float newDistance = Vector2.Distance(origin, npc.Center);
                if (newDistance >= distance + extraDistance || !canHit)
                    continue;
                distance = newDistance;
                closest = npc;
                if (bossPriority && (npc.boss || npc.type == NPCID.WallofFleshEye))
                    bossFound = true;
            }
            return closest;
        }
        /// <summary>保持弹幕中心不变并替换其碰撞矩形尺寸。</summary>
        internal static void ExpandHitbox(Projectile projectile, int width, int height)
        {
            projectile.position = projectile.Center;
            projectile.width = width;
            projectile.height = height;
            projectile.position -= projectile.Size * 0.5f;
        }
        /// <summary>执行旧版右键盘的粘连追随，并在附着目标失效或超时后销毁。</summary>
        internal static void StickyProjAI(Projectile projectile, int seconds)
        {
            if (projectile.ai[0] != 1f)
                return;
            projectile.tileCollide = false;
            projectile.localAI[0]++;
            bool spawnHitEffect = projectile.localAI[0] % 30f == 0f;
            int npcIndex = (int)projectile.ai[1];
            bool shouldKill = projectile.localAI[0] >= seconds * 60f
                || !Main.npc.IndexInRange(npcIndex);
            if (!shouldKill)
            {
                NPC npc = Main.npc[npcIndex];
                if (!npc.active || npc.dontTakeDamage)
                {
                    shouldKill = true;
                }
                else
                {
                    projectile.Center = npc.Center - projectile.velocity * 2f;
                    projectile.gfxOffY = npc.gfxOffY;
                    if (spawnHitEffect)
                        npc.HitEffect(0, 1f);
                }
            }
            if (shouldKill)
                projectile.Kill();
        }
        /// <summary>在命中时选择目标并把弹幕切换到粘连状态，同时限制同一目标上的最大弹幕数。</summary>
        internal static void ModifyHitNPCSticky(Projectile projectile, int maxStick)
        {
            Player owner = Main.player[projectile.owner];
            Rectangle myRect = new((int)projectile.position.X, (int)projectile.position.Y
                , projectile.width, projectile.height);
            if (projectile.owner != Main.myPlayer)
                return;
            for (int npcIndex = 0; npcIndex < Main.maxNPCs; npcIndex++)
            {
                NPC npc = Main.npc[npcIndex];
                bool validOwnerTarget = projectile.friendly
                    && (!npc.friendly
                        || (npc.type == NPCID.Guide && projectile.owner < Main.maxPlayers
                            && owner.killGuide)
                        || (npc.type == NPCID.Clothier && projectile.owner < Main.maxPlayers
                            && owner.killClothier));
                if (!npc.active || npc.dontTakeDamage || !validOwnerTarget
                    || (projectile.owner >= 0 && npc.immune[projectile.owner] != 0
                        && projectile.maxPenetrate != 1)
                    || (!npc.noTileCollide && projectile.ownerHitCheck))
                    continue;
                bool colliding;
                if (npc.type == NPCID.SolarCrawltipedeTail)
                {
                    Rectangle rect = npc.getRect();
                    rect.Inflate(8, 8);
                    colliding = projectile.Colliding(myRect, rect);
                }
                else
                {
                    colliding = projectile.Colliding(myRect, npc.getRect());
                }
                if (!colliding)
                    continue;
                if (npc.reflectsProjectiles && projectile.CanBeReflected())
                {
                    npc.ReflectProjectile(projectile);
                    return;
                }
                projectile.ai[0] = 1f;
                projectile.ai[1] = npcIndex;
                projectile.velocity = (npc.Center - projectile.Center) * 0.75f;
                projectile.netUpdate = true;
                Point[] attached = new Point[maxStick];
                int attachedCount = 0;
                for (int projIndex = 0; projIndex < Main.maxProjectiles; projIndex++)
                {
                    Projectile other = Main.projectile[projIndex];
                    if (projIndex == projectile.whoAmI || !other.active
                        || other.owner != Main.myPlayer || other.type != projectile.type
                        || other.ai[0] != 1f || other.ai[1] != npcIndex)
                        continue;
                    attached[attachedCount++] = new Point(projIndex, other.timeLeft);
                    if (attachedCount >= attached.Length)
                        break;
                }
                if (attachedCount < attached.Length)
                    continue;
                int oldest = 0;
                for (int index = 1; index < attached.Length; index++)
                {
                    if (attached[index].Y < attached[oldest].Y)
                        oldest = index;
                }
                Main.projectile[attached[oldest].X].Kill();
            }
        }
        /// <summary>按比例在颜色数组首尾循环插值。</summary>
        internal static Color MulticolorLerp(float amount, params Color[] colors)
        {
            if (colors is null || colors.Length == 0)
                return Color.Transparent;
            if (colors.Length == 1)
                return colors[0];
            amount -= (float)Math.Floor(amount);
            float scaled = amount * colors.Length;
            int index = (int)scaled;
            return Color.Lerp(colors[index % colors.Length]
                , colors[(index + 1) % colors.Length], scaled - index);
        }
    }
}
