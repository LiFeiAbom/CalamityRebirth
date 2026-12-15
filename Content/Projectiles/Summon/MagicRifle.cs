using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>魔法帽随机释放的紫色魔法步枪，按旧版九十计数循环发射魔法子弹。</summary>
    internal sealed class MagicRifle : ModProjectile
    {
        /// <summary>出生后等待三十帧，再开始执行完整的移动与射击逻辑。</summary>
        private int counter;
        /// <summary>注册为召唤物攻击弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionShot[Type] = true;
        }
        /// <summary>设置三秒寿命、无接触伤害和零仆从栏占用。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 180;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }
        /// <summary>执行防堆叠、往返、索敌、旋转和九十计数射击循环。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            ProjUtil.MinionAntiClump(Projectile);
            counter++;
            if (counter == 30)
                Projectile.netUpdate = true;
            else if (counter < 30)
                return;
            float homingRange = MagicHat.Range;
            Vector2 target = Projectile.position;
            bool foundTarget = false;
            if (player.HasMinionAttackTargetNPC)
            {
                NPC npc = Main.npc[player.MinionAttackTargetNPC];
                if (npc.CanBeChasedBy(Projectile))
                {
                    float extraDistance = npc.width / 2f + npc.height / 2f;
                    float distance = Vector2.Distance(npc.Center, Projectile.Center);
                    if (distance < homingRange + extraDistance)
                    {
                        homingRange = distance;
                        target = npc.Center;
                        foundTarget = true;
                    }
                }
            }
            if (!foundTarget)
            {
                for (int i = 0; i < Main.maxNPCs; i++)
                {
                    NPC npc = Main.npc[i];
                    if (!npc.CanBeChasedBy(Projectile))
                        continue;
                    float extraDistance = npc.width / 2f + npc.height / 2f;
                    float distance = Vector2.Distance(npc.Center, Projectile.Center);
                    if (!foundTarget && distance < homingRange + extraDistance)
                    {
                        homingRange = distance;
                        target = npc.Center;
                        foundTarget = true;
                    }
                }
            }
            float separationDistance = foundTarget ? 2600f : 1600f;
            if (Vector2.Distance(player.Center, Projectile.Center) > separationDistance)
            {
                Projectile.ai[0] = 1f;
                Projectile.netUpdate = true;
            }
            MoveProjectile(player, target, foundTarget);
            UpdateRotation(target, foundTarget);
            if (Projectile.ai[1] > 0f)
                Projectile.ai[1] += Main.rand.Next(1, 4);
            if (Projectile.ai[1] > 90f)
            {
                Projectile.ai[1] = 0f;
                Projectile.netUpdate = true;
            }
            if (Projectile.ai[0] != 0f || !foundTarget || Projectile.ai[1] != 0f
                || Projectile.owner != Main.myPlayer)
                return;
            Projectile.ai[1] += 1f;
            Vector2 velocity = (target - Projectile.Center)
                .SafeNormalize(Vector2.UnitX) * 6f;
            if (Main.rand.NextBool(6))
                SoundEngine.PlaySound(SoundID.Item20.WithVolumeScale(0.1f)
                    , Projectile.position);
            SoundEngine.PlaySound(SoundID.Item40, Projectile.position);
            Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                , velocity, ModContent.ProjectileType<MagicBullet>()
                , Projectile.damage, 0f, Projectile.owner);
            Projectile.netUpdate = true;
        }
        /// <summary>处理追击、过近后退、返航、远距离传送与被动悬浮。</summary>
        private void MoveProjectile(Player player, Vector2 target, bool foundTarget)
        {
            if (foundTarget && Projectile.ai[0] == 0f)
            {
                Vector2 toTarget = target - Projectile.Center;
                float distance = toTarget.Length();
                float speed = distance > 200f ? 18f : -9f;
                Projectile.velocity = (Projectile.velocity * 40f
                    + toTarget.SafeNormalize(Vector2.UnitX) * speed) / 41f;
                return;
            }
            bool returning = Projectile.ai[0] == 1f;
            Vector2 toPlayer = player.Center - Projectile.Center + new Vector2(0f, -120f);
            float playerDistance = toPlayer.Length();
            float playerSpeed = returning ? 30f : 12f;
            if (playerDistance < 200f && playerSpeed < 16f)
                playerSpeed = 16f;
            if (playerDistance < 600f && returning)
            {
                Projectile.ai[0] = 0f;
                Projectile.netUpdate = true;
            }
            if (playerDistance > 2000f)
            {
                Projectile.Center = player.Center;
                Projectile.netUpdate = true;
            }
            if (playerDistance > 70f)
            {
                Projectile.velocity = (Projectile.velocity * 40f
                    + toPlayer.SafeNormalize(Vector2.UnitY) * playerSpeed) / 41f;
            }
            else if (Projectile.velocity == Vector2.Zero)
            {
                Projectile.velocity = new Vector2(-0.15f, -0.05f);
            }
        }
        /// <summary>根据目标方向或当前速度更新枪口与翻转方向。</summary>
        private void UpdateRotation(Vector2 target, bool foundTarget)
        {
            Vector2 direction = foundTarget ? target - Projectile.Center : Projectile.velocity;
            Projectile.spriteDirection = Projectile.direction = direction.X > 0f ? 1 : -1;
            float offset = Projectile.spriteDirection == 1
                ? MathHelper.ToRadians(45f) : MathHelper.ToRadians(135f);
            Projectile.rotation = foundTarget
                ? Projectile.rotation.AngleTowards(direction.ToRotation() + offset, 0.1f)
                : direction.ToRotation() + offset;
        }
        /// <summary>以紫色发光通道绘制步枪。</summary>
        public override Color? GetAlpha(Color lightColor)
            => new(148, 0, 211, Projectile.alpha);
        /// <summary>步枪本体不造成接触伤害。</summary>
        public override bool? CanDamage() => false;
        /// <summary>消失时释放十枚虹彩魔法尘。</summary>
        public override void OnKill(int timeLeft)
        {
            for (int i = 0; i < 10; i++)
            {
                Vector2 velocity = new(Main.rand.NextFloat(-7f, 7f)
                    , Main.rand.NextFloat(-7f, 7f));
                int dust = Dust.NewDust(Projectile.Center, 1, 1, DustID.RainbowTorch
                    , velocity.X, velocity.Y, 160
                    , new Color(Main.DiscoR, Main.DiscoG, Main.DiscoB), 0.75f);
                Main.dust[dust].noGravity = true;
            }
        }
    }
}
