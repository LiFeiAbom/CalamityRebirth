using CalamityRebirth.Players;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Utilities
{
    /// <summary>
    /// 通用弹幕辅助方法，供环境之刃及后续方舟链弹幕共用。
    /// </summary>
    internal static class ProjUtil
    {
        /// <summary>
        /// Checks whether a circular world-space hitbox intersects a rectangular entity hitbox.
        /// The center is clamped to the rectangle before distance comparison, preventing large
        /// targets from being missed by a corner-only approximation.
        /// </summary>
        /// <param name="center">World-space center of the circular hitbox.</param>
        /// <param name="radius">Radius of the circular hitbox in pixels.</param>
        /// <param name="targetHitbox">Current rectangular hitbox of the target.</param>
        /// <returns>True when the circle and rectangle overlap.</returns>
        public static bool CircularHitboxCollision(Vector2 center, float radius, Rectangle targetHitbox)
        {
            if (targetHitbox.Contains(center.ToPoint()))
                return true;
            float nearestX = MathHelper.Clamp(center.X, targetHitbox.Left, targetHitbox.Right);
            float nearestY = MathHelper.Clamp(center.Y, targetHitbox.Top, targetHitbox.Bottom);
            Vector2 nearestPoint = new(nearestX, nearestY);
            return Vector2.DistanceSquared(center, nearestPoint) <= radius * radius;
        }
        /// <summary>
        /// 沿速度反方向重复绘制纵向光束纹理，形成经典极星弹的短拖尾。
        /// 绘制次数由 localAI[0] 控制，每次逆速度方向偏移指定间距。
        /// </summary>
        /// <param name="projectile">需要绘制的光束弹幕。</param>
        /// <param name="length">拖尾衰减计算使用的最大长度。</param>
        /// <param name="spacer">相邻两层光束之间的像素间距。</param>
        public static void DrawBeam(Projectile projectile, float length, float spacer)
        {
            Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
            float widthOffset = (texture.Width - projectile.width) * 0.5f
                + projectile.width * 0.5f;
            Vector2 origin = new(widthOffset, projectile.height * 0.5f);
            Rectangle screenBounds = new((int)Main.screenPosition.X - 500
                , (int)Main.screenPosition.Y - 500, Main.screenWidth + 1000
                , Main.screenHeight + 1000);
            if (!projectile.Hitbox.Intersects(screenBounds))
                return;
            Vector2 drawPosition = projectile.position - Main.screenPosition + origin;
            drawPosition.Y += projectile.gfxOffY;
            Vector2 cumulativeOffset = Vector2.Zero;
            for (int i = 1; i <= (int)projectile.localAI[0]; i++)
            {
                cumulativeOffset += Vector2.Normalize(projectile.velocity) * spacer;
                Color color = projectile.GetAlpha(Color.White);
                color *= (length - i) / length;
                color.A = 0;
                Main.spriteBatch.Draw(texture, drawPosition - cumulativeOffset, null, color
                    , projectile.rotation + MathHelper.PiOver2, origin, projectile.scale
                    , SpriteEffects.None, 0f);
            }
        }
        /// <summary>
        /// 按历史位置绘制半透明残影，并在最后绘制当前弹幕本体。
        /// 历史位置数量由 ProjectileID.Sets.TrailCacheLength 控制。
        /// </summary>
        /// <param name="projectile">需要绘制的弹幕。</param>
        /// <param name="mode">残影模式；本系列使用零号模式。</param>
        /// <param name="lightColor">场景光照颜色；实际颜色由弹幕 GetAlpha 覆盖。</param>
        /// <param name="increment">历史位置的取样步长，至少为一。</param>
        public static void DrawAfterimages(Projectile projectile, int mode, Color lightColor
            , int increment = 1)
        {
            Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
            Rectangle frame = texture.Frame(1, Main.projFrames[projectile.type], 0, projectile.frame);
            Vector2 origin = frame.Size() / 2f;
            Vector2 centerOffset = projectile.Size / 2f;
            SpriteEffects effects = projectile.spriteDirection == -1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            int trailLength = ProjectileID.Sets.TrailCacheLength[projectile.type];
            Color alphaColor = projectile.GetAlpha(lightColor);
            bool validMode = true;
            switch (mode)
            {
                case 0:
                    for (int i = 0; i < trailLength; i++)
                    {
                        Vector2 drawPosition = projectile.oldPos[i] + centerOffset - Main.screenPosition
                            + new Vector2(0f, projectile.gfxOffY);
                        Color trailColor = alphaColor * ((trailLength - i) / (float)trailLength);
                        Main.spriteBatch.Draw(texture, drawPosition, frame, trailColor
                            , projectile.rotation, origin, projectile.scale, effects, 0f);
                    }
                    break;
                case 1:
                    int step = System.Math.Max(1, increment);
                    Color drawColor = alphaColor;
                    float colorDivisor = trailLength * 1.5f;
                    for (int i = 0; i < trailLength; i += step)
                    {
                        Vector2 drawPosition = projectile.oldPos[i] + centerOffset - Main.screenPosition
                            + new Vector2(0f, projectile.gfxOffY);
                        if (i > 0)
                            drawColor *= (trailLength - i) / colorDivisor;
                        Main.spriteBatch.Draw(texture, drawPosition, frame, drawColor
                            , projectile.rotation, origin, projectile.scale, effects, 0f);
                    }
                    break;
                case 2:
                    for (int i = 0; i < trailLength; i++)
                    {
                        Vector2 drawPosition = projectile.oldPos[i] + centerOffset - Main.screenPosition
                            + new Vector2(0f, projectile.gfxOffY);
                        Color trailColor = alphaColor * ((trailLength - i) / (float)trailLength);
                        SpriteEffects trailEffects = projectile.oldSpriteDirection[i] == -1
                            ? SpriteEffects.FlipHorizontally
                            : SpriteEffects.None;
                        Main.spriteBatch.Draw(texture, drawPosition, frame, trailColor
                            , projectile.oldRot[i], origin, projectile.scale, trailEffects, 0f);
                    }
                    break;
                default:
                    validMode = false;
                    break;
            }
            if (trailLength <= 0 || !validMode)
            {
                Vector2 bodyPosition = projectile.Center - Main.screenPosition
                    + new Vector2(0f, projectile.gfxOffY);
                Main.spriteBatch.Draw(texture, bodyPosition, frame, alphaColor
                    , projectile.rotation, origin, projectile.scale, effects, 0f);
            }
        }
        /// <summary>
        /// 按全部历史位置槽位从百分之百到约百分之五逐层线性衰减透明度并绘制中心化残影；
        /// 历史位置第一项与当前弹幕重合，因此不再额外绘制本体。
        /// </summary>
        /// <param name="projectile">需要绘制残影的弹幕。</param>
        /// <param name="lightColor">场景光照颜色，实际颜色由弹幕透明度与光照合成。</param>
        public static void DrawAllAfterimagesCentered(Projectile projectile, Color lightColor)
        {
            Texture2D texture = TextureAssets.Projectile[projectile.type].Value;
            int frameHeight = texture.Height / Main.projFrames[projectile.type];
            Rectangle frame = new(0, frameHeight * projectile.frame, texture.Width, frameHeight);
            Vector2 origin = frame.Size() / 2f;
            SpriteEffects effects = projectile.spriteDirection == -1
                ? SpriteEffects.FlipHorizontally
                : SpriteEffects.None;
            Vector2 centerOffset = projectile.Size / 2f;
            Color alphaColor = projectile.GetAlpha(lightColor);
            for (int index = 0; index < projectile.oldPos.Length; index++)
            {
                Vector2 drawPosition = projectile.oldPos[index] + centerOffset
                    - Main.screenPosition + new Vector2(0f, projectile.gfxOffY);
                Color trailColor = alphaColor
                    * ((float)(projectile.oldPos.Length - index) / projectile.oldPos.Length);
                Main.spriteBatch.Draw(texture, drawPosition, frame, trailColor
                    , projectile.rotation, origin, projectile.scale, effects, 0f);
            }
        }
        /// <summary>
        /// 让友方弹幕寻找指定半径内最近的合法敌人，并按惯性平滑转向。
        /// 追踪只计算速度方向，不直接修改弹幕伤害或速度上限。
        /// </summary>
        /// <param name="projectile">需要追踪的友方弹幕。</param>
        /// <param name="distance">最大搜索距离。</param>
        /// <param name="speed">期望追踪速度。</param>
        /// <param name="inertia">旧速度保留权重，数值越高转向越柔和。</param>
        /// <param name="ignoreTiles">是否忽略视线上的物块阻挡。</param>
        public static void HomeInNPC(Projectile projectile, float distance, float speed, float inertia
            , bool ignoreTiles = true)
        {
            NPC target = null;
            float bestDistance = distance;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(projectile))
                    continue;
                float currentDistance = Vector2.Distance(projectile.Center, npc.Center);
                if (currentDistance >= bestDistance)
                    continue;
                if (!ignoreTiles && !Collision.CanHitLine(projectile.Center, 1, 1, npc.Center, 1, 1))
                    continue;
                bestDistance = currentDistance;
                target = npc;
            }
            if (target is null)
                return;
            Vector2 desiredDirection = (target.Center - projectile.Center).SafeNormalize(Vector2.UnitY);
            projectile.velocity = (projectile.velocity * inertia + desiredDirection * speed) / (inertia + 1f);
        }
        /// <summary>
        /// 按 NPC 顺序选择首个可追踪目标，并把目标宽高的一半计入搜索半径；
        /// 需要物块视线时使用弹幕中心到目标中心的碰撞检测，命中后按惯性权重平滑转向。
        /// </summary>
        /// <param name="projectile">需要追踪的友方弹幕。</param>
        /// <param name="ignoreTiles">是否忽略物块对追踪视线的阻挡。</param>
        /// <param name="distance">搜索距离，实际判定还会附加目标宽高的一半。</param>
        /// <param name="speed">期望追踪速度。</param>
        /// <param name="inertia">旧速度保留权重，数值越高转向越柔和。</param>
        public static void HomeInNPCFirstTarget(Projectile projectile, bool ignoreTiles
            , float distance, float speed, float inertia)
        {
            Vector2 targetCenter = Vector2.Zero;
            bool foundTarget = false;
            for (int index = 0; index < Main.maxNPCs; index++)
            {
                NPC npc = Main.npc[index];
                if (!npc.CanBeChasedBy(projectile, false))
                    continue;
                float extraDistance = (npc.width / 2) + (npc.height / 2);
                bool canHit = true;
                if (extraDistance < distance && !ignoreTiles)
                {
                    canHit = Collision.CanHit(projectile.Center, 1, 1
                        , npc.Center, 1, 1);
                }
                if (Vector2.Distance(npc.Center, projectile.Center) >= distance + extraDistance
                    || !canHit)
                    continue;
                targetCenter = npc.Center;
                foundTarget = true;
                break;
            }
            if (!projectile.friendly)
                foundTarget = false;
            if (!foundTarget)
                return;
            Vector2 homingDirection = projectile.DirectionTo(targetCenter);
            if (homingDirection.HasNaNs())
                homingDirection = Vector2.UnitY;
            projectile.velocity = (projectile.velocity * inertia + homingDirection * speed)
                / (inertia + 1f);
        }
        /// <summary>
        /// 生成方舟武器“从天而降”弹幕的随机位置。
        /// 横向位置在玩家与鼠标瞄准方向之间随机散布，纵向固定在玩家上方六百像素，并按序号继续抬高。
        /// </summary>
        /// <param name="player">正在使用武器的玩家。</param>
        /// <param name="index">当前弹幕组序号，用于逐层抬高出生点。</param>
        /// <param name="horizontalJitter">是否追加正负二百像素的水平随机散布。</param>
        internal static Vector2 GetFallingProjectileSpawn(Player player, int index
            , bool horizontalJitter = true)
        {
            Vector2 spawn = new(
                player.position.X + player.width * 0.5f
                    + Main.rand.Next(201) * -player.direction
                    + (Main.MouseWorld.X - player.position.X),
                player.MountedCenter.Y - 600f);
            spawn.X = (spawn.X + player.Center.X) / 2f;
            if (horizontalJitter)
                spawn.X += Main.rand.Next(-200, 201);
            spawn.Y -= 100f * index;
            return spawn;
        }
        /// <summary>
        /// 按月亮领主、神明吞噬者和犽戎进度缩短元素仆从的本地命中冷却。
        /// 基础冷却为二十帧，最多可缩短十七帧。
        /// </summary>
        public static int GetMinionHitCooldown()
        {
            return 20 - (NPC.downedGolemBoss ? 5 : 0) - (NPC.downedMoonlord ? 5 : 0)
                - (CalamityCompatUtil.IsDevourerOfGodsDowned() ? 4 : 0)
                - (CalamityCompatUtil.IsYharonDowned() ? 3 : 0);
        }
        /// <summary>
        /// 按玩家当前召唤伤害重新结算一个持续存在的召唤弹幕。
        /// 生成时的投影伤害与召唤加算倍率只在首帧记录，后续装备变化按倍率比例刷新。
        /// </summary>
        /// <param name="projectile">正在更新的召唤弹幕。</param>
        /// <param name="player">弹幕所属玩家。</param>
        public static void RefreshMinionDamage(Projectile projectile, Player player)
        {
            // 通用与召唤加算倍率同时计入，但先扣除各自的一点基础值，避免重复应用职业倍率。
            float minionMultiplier = player.GetDamage(DamageClass.Generic).Additive
                + player.GetDamage(DamageClass.Summon).Additive - 1f;
            if (projectile.localAI[2] <= 0f)
            {
                projectile.originalDamage = projectile.damage;
                projectile.localAI[2] = MathHelper.Max(minionMultiplier, 0.0001f);
            }
            projectile.damage = (int)(projectile.originalDamage
                / projectile.localAI[2] * minionMultiplier);
        }
        /// <summary>保持弹幕中心不变，并按正方形边长重设临时命中框。</summary>
        /// <param name="projectile">需要扩展命中框的弹幕。</param>
        /// <param name="size">新的宽和高中，单位为像素。</param>
        public static void ExpandHitboxBy(Projectile projectile, int size)
        {
            Vector2 center = projectile.Center;
            projectile.width = projectile.height = size;
            projectile.Center = center;
        }
        /// <summary>
        /// 生成指定方向范围和速度范围内的随机二维单位向量速度。
        /// 方向分量来自左右对称区间，归一化后乘以随机速度；零向量会重新抽取。
        /// </summary>
        /// <param name="directionScale">X/Y 分量各自的对称取值范围。</param>
        /// <param name="speedLowerLimit">随机速度下限。</param>
        /// <param name="speedCap">随机速度上限。</param>
        /// <param name="speedMultiplier">附加到最终速度的倍率。</param>
        public static Vector2 RandomVelocity(float directionScale, float speedLowerLimit
            , float speedCap, float speedMultiplier = 0.1f)
        {
            Vector2 velocity = new(Main.rand.NextFloat(-directionScale, directionScale)
                , Main.rand.NextFloat(-directionScale, directionScale));
            while (velocity.X == 0f && velocity.Y == 0f)
            {
                velocity = new Vector2(Main.rand.NextFloat(-directionScale, directionScale)
                    , Main.rand.NextFloat(-directionScale, directionScale));
            }
            velocity.Normalize();
            return velocity * (Main.rand.NextFloat(speedLowerLimit, speedCap) * speedMultiplier);
        }
        /// <summary>
        /// 选择超新星系列使用的彩虹能量尘：先等概率选取青绿或骨火色，
        /// 再以四分之一概率替换为沙暴色，保留固定的二次随机判定顺序。
        /// </summary>
        /// <returns>本次能量或爆炸效果使用的尘类型。</returns>
        public static int GetSupernovaDustType()
        {
            int dustType = Main.rand.NextBool(2) ? DustID.Terra : DustID.BoneTorch;
            if (Main.rand.NextBool(4))
                dustType = DustID.Sandnado;
            return dustType;
        }
        /// <summary>
        /// 检测弹幕与实心方块的接触，并把速度压成轻微贴地状态。
        /// ignorePlatforms 为 true 时跳过平台和种植盆，stickToEverything 还会接受实心顶部家具。
        /// </summary>
        /// <param name="projectile">需要检测的弹幕。</param>
        /// <param name="ignorePlatforms">是否忽略平台和种植盆。</param>
        /// <param name="stickToEverything">是否接受实心顶部家具。</param>
        public static void StickToTiles(Projectile projectile, bool ignorePlatforms
            , bool stickToEverything)
        {
            int left = System.Math.Max((int)(projectile.position.X / 16f) - 1, 0);
            int right = System.Math.Min((int)((projectile.position.X + projectile.width) / 16f) + 2
                , Main.maxTilesX);
            int top = System.Math.Max((int)(projectile.position.Y / 16f) - 1, 0);
            int bottom = System.Math.Min((int)((projectile.position.Y + projectile.height) / 16f) + 2
                , Main.maxTilesY);
            for (int x = left; x < right; x++)
            {
                for (int y = top; y < bottom; y++)
                {
                    Tile tile = Main.tile[x, y];
                    bool platformCheck = !ignorePlatforms
                        || !TileID.Sets.Platforms[tile.TileType]
                            && tile.TileType != TileID.PlanterBox;
                    bool tableCheck = stickToEverything && Main.tileSolidTop[tile.TileType]
                        && tile.TileFrameY == 0;
                    if (!tile.HasUnactuatedTile || !platformCheck
                        || !Main.tileSolid[tile.TileType] && !tableCheck)
                        continue;
                    Rectangle tileHitbox = new(x * 16, y * 16, 16, 16);
                    if (!projectile.Hitbox.Intersects(tileHitbox))
                        continue;
                    projectile.velocity.X = 0f;
                    projectile.velocity.Y = -0.2f;
                }
            }
        }
        /// <summary>
        /// 优先读取玩家右键指定的仆从目标，否则搜索范围内最近的合法敌怪。
        /// requireLineOfSight 为 true 时只接受无方块阻挡的目标。
        /// </summary>
        public static bool TryFindMinionTarget(Projectile projectile, Player player, float range
            , bool requireLineOfSight, out Vector2 targetCenter, out float targetDistance)
        {
            targetCenter = Vector2.Zero;
            targetDistance = range;
            if (player.HasMinionAttackTargetNPC)
            {
                NPC selected = Main.npc[player.MinionAttackTargetNPC];
                if (selected.CanBeChasedBy(projectile)
                    && (!requireLineOfSight || Collision.CanHitLine(projectile.position
                        , projectile.width, projectile.height, selected.position
                        , selected.width, selected.height)))
                {
                    float distance = Vector2.Distance(selected.Center, projectile.Center);
                    if (distance < range)
                    {
                        targetCenter = selected.Center;
                        targetDistance = distance;
                        return true;
                    }
                }
            }
            bool found = false;
            for (int i = 0; i < Main.maxNPCs; i++)
            {
                NPC npc = Main.npc[i];
                if (!npc.CanBeChasedBy(projectile))
                    continue;
                if (requireLineOfSight && !Collision.CanHitLine(projectile.position
                    , projectile.width, projectile.height, npc.position, npc.width, npc.height))
                    continue;
                float distance = Vector2.Distance(npc.Center, projectile.Center);
                if (distance >= targetDistance)
                    continue;
                targetDistance = distance;
                targetCenter = npc.Center;
                found = true;
            }
            return found;
        }
        /// <summary>
        /// 把同主人、同类型且距离过近的召唤工具轻轻推开，避免多枚随机工具完全重叠。
        /// </summary>
        /// <param name="projectile">正在执行 AI 的召唤工具。</param>
        /// <param name="pushForce">每帧沿横纵轴施加的分离速度。</param>
        public static void MinionAntiClump(Projectile projectile, float pushForce = 0.05f)
        {
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile other = Main.projectile[i];
                if (!other.active || other.owner != projectile.owner || !other.minion
                    || other.type != projectile.type || i == projectile.whoAmI)
                    continue;
                float distance = System.Math.Abs(projectile.position.X - other.position.X)
                    + System.Math.Abs(projectile.position.Y - other.position.Y);
                if (distance >= projectile.width)
                    continue;
                projectile.velocity.X += projectile.position.X < other.position.X
                    ? -pushForce : pushForce;
                projectile.velocity.Y += projectile.position.Y < other.position.Y
                    ? -pushForce : pushForce;
            }
        }
        /// <summary>
        /// 执行旧版召唤工具的返回、追击、停顿与冲刺循环。
        /// 参数依次控制索敌半径、脱战返回距离、冲刺间隔、接近速度和返回偏移。
        /// </summary>
        /// <param name="projectile">正在更新的召唤工具。</param>
        /// <param name="range">索敌半径。</param>
        /// <param name="maxPlayerDist">无目标时强制返回玩家的距离。</param>
        /// <param name="extraMaxPlayerDist">有目标时允许的最大脱战距离。</param>
        /// <param name="safeDist">返回状态下允许结束返回的距离。</param>
        /// <param name="initialUpdates">非冲刺阶段的基础额外更新次数。</param>
        /// <param name="chargeDelayTime">冲刺结束后的停顿时长。</param>
        /// <param name="goToSpeed">接近目标时的速度。</param>
        /// <param name="goBackSpeed">距离目标过近时的后退速度。</param>
        /// <param name="returnOffset">返回玩家时相对玩家中心的偏移。</param>
        /// <param name="chargeCounterMax">两轮冲刺之间的最大计数。</param>
        /// <param name="chargeSpeed">冲刺速度。</param>
        /// <param name="tileVision">索敌时是否要求无遮挡视线。</param>
        /// <param name="ignoreTilesWhenCharging">冲刺阶段是否忽略方块碰撞。</param>
        /// <param name="updateDifference">冲刺停顿时相对基础额外更新增加的数量。</param>
        public static void ChargingMinionAI(Projectile projectile, float range
            , float maxPlayerDist, float extraMaxPlayerDist, float safeDist, int initialUpdates
            , float chargeDelayTime, float goToSpeed, float goBackSpeed, Vector2 returnOffset
            , float chargeCounterMax, float chargeSpeed, bool tileVision
            , bool ignoreTilesWhenCharging, int updateDifference = 1)
        {
            Player player = Main.player[projectile.owner];
            MinionAntiClump(projectile);
            bool chargeDelay = false;
            if (projectile.ai[0] == 2f)
            {
                projectile.ai[1] += 1f;
                projectile.extraUpdates = initialUpdates + updateDifference;
                if (projectile.ai[1] > chargeDelayTime)
                {
                    projectile.ai[1] = 1f;
                    projectile.ai[0] = 0f;
                    projectile.extraUpdates = initialUpdates;
                    projectile.numUpdates = 0;
                    projectile.netUpdate = true;
                }
                else
                {
                    chargeDelay = true;
                }
            }
            if (chargeDelay)
                return;
            float maxDist = range;
            Vector2 target = projectile.Center;
            bool foundTarget = false;
            if (player.HasMinionAttackTargetNPC)
            {
                NPC npc = Main.npc[player.MinionAttackTargetNPC];
                if (npc.CanBeChasedBy(projectile))
                {
                    float extraDistance = npc.width / 2f + npc.height / 2f;
                    float distance = Vector2.Distance(npc.Center, projectile.Center);
                    bool canHit = !tileVision || Collision.CanHitLine(projectile.Center
                        , 1, 1, npc.Center, 1, 1);
                    if (distance < maxDist + extraDistance && canHit)
                    {
                        maxDist = distance;
                        target = npc.Center;
                        foundTarget = true;
                    }
                }
            }
            if (!foundTarget)
            {
                foreach (NPC npc in Main.ActiveNPCs)
                {
                    if (!npc.CanBeChasedBy(projectile))
                        continue;
                    float extraDistance = npc.width / 2f + npc.height / 2f;
                    float distance = Vector2.Distance(npc.Center, projectile.Center);
                    bool canHit = !tileVision || Collision.CanHitLine(projectile.Center
                        , 1, 1, npc.Center, 1, 1);
                    if (distance < maxDist + extraDistance && canHit)
                    {
                        maxDist = distance;
                        target = npc.Center;
                        foundTarget = true;
                    }
                }
            }
            float forcedReturnDistance = foundTarget ? extraMaxPlayerDist : maxPlayerDist;
            if (Vector2.Distance(player.Center, projectile.Center) > forcedReturnDistance)
            {
                projectile.ai[0] = 1f;
                projectile.netUpdate = true;
            }
            if (foundTarget && projectile.ai[0] == 0f)
            {
                projectile.tileCollide = !ignoreTilesWhenCharging;
                Vector2 toTarget = target - projectile.Center;
                float targetDistance = toTarget.Length();
                toTarget = toTarget.SafeNormalize(Vector2.UnitY);
                float speed = targetDistance > 200f ? goToSpeed : -goBackSpeed;
                projectile.velocity = (projectile.velocity * 40f + toTarget * speed) / 41f;
            }
            else
            {
                projectile.tileCollide = false;
                bool returning = projectile.ai[0] == 1f;
                Vector2 toPlayer = player.Center - projectile.Center + returnOffset;
                float playerDistance = toPlayer.Length();
                float playerSpeed = returning ? 15f : 6f;
                if (playerDistance > 200f && playerSpeed < 8f)
                    playerSpeed = 8f;
                if (playerDistance < safeDist && returning
                    && !Collision.SolidCollision(projectile.position, projectile.width
                        , projectile.height))
                {
                    projectile.ai[0] = 0f;
                    projectile.netUpdate = true;
                }
                if (playerDistance > 2000f)
                {
                    projectile.Center = player.Center;
                    projectile.netUpdate = true;
                }
                if (playerDistance > 70f)
                {
                    toPlayer = toPlayer.SafeNormalize(Vector2.UnitY);
                    projectile.velocity = (projectile.velocity * 40f
                        + toPlayer * playerSpeed) / 41f;
                }
                else if (projectile.velocity == Vector2.Zero)
                {
                    projectile.velocity = new Vector2(-0.15f, -0.05f);
                }
            }
            if (projectile.ai[1] > 0f)
                projectile.ai[1] += Main.rand.Next(1, 4);
            if (projectile.ai[1] > chargeCounterMax)
            {
                projectile.ai[1] = 0f;
                projectile.netUpdate = true;
            }
            if (projectile.ai[0] == 0f && projectile.ai[1] == 0f
                && foundTarget && maxDist < 500f && Main.myPlayer == projectile.owner)
            {
                projectile.ai[1] += 1f;
                projectile.ai[0] = 2f;
                projectile.velocity = (target - projectile.Center)
                    .SafeNormalize(Vector2.UnitY) * chargeSpeed;
                projectile.netUpdate = true;
            }
        }
        /// <summary>用四十比一的平滑权重把仆从速度推向指定悬浮位置。</summary>
        public static void HoverMinion(Projectile projectile, Player player, Vector2 destination
            , float baseSpeed, float recallDistance)
        {
            Vector2 offset = destination - projectile.Center;
            float distance = offset.Length();
            if (distance > 2000f)
            {
                projectile.Center = player.Center;
                projectile.netUpdate = true;
                return;
            }
            float speed = baseSpeed;
            if (distance > recallDistance)
                speed = MathHelper.Max(speed, 12f);
            if (distance < 70f)
            {
                if (projectile.velocity == Vector2.Zero)
                    projectile.velocity = new Vector2(-0.18f, -0.08f);
                return;
            }
            offset.Normalize();
            offset *= speed;
            projectile.velocity = (projectile.velocity * 40f + offset) / 41f;
        }
        /// <summary>按固定节拍循环播放指定数量的弹幕动画帧。</summary>
        public static void AnimateProjectile(Projectile projectile, int frameCount
            , int ticksPerFrame)
        {
            projectile.frameCounter++;
            if (projectile.frameCounter > ticksPerFrame)
            {
                projectile.frame++;
                projectile.frameCounter = 0;
            }
            if (projectile.frame >= frameCount)
                projectile.frame = 0;
        }
        /// <summary>
        /// 更新机械蠕虫身体或尾节的父节点跟随、旋转、缩放、碰撞尺寸和逐渐显形。
        /// 玩家失效、死亡或仆从栏低于初始值时立即停止对应弹幕。
        /// </summary>
        public static void UpdateMechwormSegment(Projectile projectile, ModProjectile modProjectile
            , ref bool initialized, ref int initialMaxMinions, bool killWithoutParent)
        {
            if (!Main.player.IndexInRange(projectile.owner))
            {
                projectile.Kill();
                return;
            }
            Player player = Main.player[projectile.owner];
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            if (!initialized)
            {
                initialized = true;
                initialMaxMinions = player.maxMinions;
            }
            if (!player.active || player.dead || player.maxMinions < initialMaxMinions)
            {
                modPlayer.mWorm = false;
                projectile.active = false;
                return;
            }
            initialMaxMinions = System.Math.Max(initialMaxMinions, player.maxMinions);
            if (modPlayer.mWorm)
                projectile.timeLeft = 2;
            if ((int)Main.time % 120 == 0)
                projectile.netUpdate = true;
            int parent = (int)projectile.ai[0];
            if (!Main.projectile.IndexInRange(parent) || !Main.projectile[parent].active)
            {
                if (killWithoutParent)
                    projectile.Kill();
                return;
            }
            Projectile parentProjectile = Main.projectile[parent];
            float parentScale = MathHelper.Clamp(parentProjectile.scale, 0.1f, 50f);
            parentProjectile.localAI[0] = projectile.localAI[0] + 1f;
            Vector2 toParent = parentProjectile.Center - projectile.Center;
            if (toParent == Vector2.Zero)
                toParent = -Vector2.UnitY;
            projectile.rotation = toParent.ToRotation() + MathHelper.PiOver2;
            projectile.scale = parentScale;
            projectile.width = projectile.height = (int)(10f * projectile.scale);
            projectile.Center = parentProjectile.Center
                - toParent.SafeNormalize(Vector2.UnitY) * 16f * parentScale;
            projectile.spriteDirection = toParent.X > 0f ? 1 : -1;
            if (projectile.alpha > 0)
                projectile.alpha = System.Math.Max(0, projectile.alpha - 42);
        }
    }
}
