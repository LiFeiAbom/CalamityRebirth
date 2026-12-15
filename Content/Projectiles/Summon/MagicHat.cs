using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>光阴时流伞固定悬浮在玩家头顶的魔法帽，每五帧随机释放一件魔法工具。</summary>
    internal sealed class MagicHat : ModProjectile
    {
        /// <summary>魔法帽索敌和随机工具攻击使用的基础范围。</summary>
        public const float Range = 1500.0001f;
        /// <summary>缓存五类随机工具类型，避免生成逻辑每五帧重复分配数组。</summary>
        private static readonly int[] ToolTypes = new int[5];
        /// <summary>注册可牺牲、可指定目标以及历史轨迹数据。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
            ProjectileID.Sets.TrailCacheLength[Type] = 8;
            ProjectileID.Sets.TrailingMode[Type] = 1;
            ToolTypes[0] = ModContent.ProjectileType<MagicUmbrella>();
            ToolTypes[1] = ModContent.ProjectileType<MagicRifle>();
            ToolTypes[2] = ModContent.ProjectileType<MagicHammer>();
            ToolTypes[3] = ModContent.ProjectileType<MagicAxe>();
            ToolTypes[4] = ModContent.ProjectileType<MagicBird>();
        }
        /// <summary>设置五栏占用、超长初始寿命和不可接触伤害的召唤物状态。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 30;
            Projectile.height = 30;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 5f;
            Projectile.timeLeft = 18000;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.timeLeft *= 5;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }
        /// <summary>维持头顶位置、召唤增益、动态伤害和五帧随机工具攻击。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            player.AddBuff(ModContent.BuffType<MagicHatBuff>(), 3600);
            Projectile.Center = player.Center
                + Vector2.UnitY * (player.gfxOffY - 60f);
            if (player.gravDir == -1f)
            {
                Projectile.position.Y += 120f;
                Projectile.rotation = MathHelper.Pi;
            }
            else
            {
                Projectile.rotation = 0f;
            }
            Projectile.position.X = (int)Projectile.position.X;
            Projectile.position.Y = (int)Projectile.position.Y;
            float pulse = Main.mouseTextColor / 200f - 0.35f;
            pulse *= 0.2f;
            Projectile.scale = pulse + 0.95f;
            ProjUtil.RefreshMinionDamage(Projectile, player);
            SpawnInitialDust();
            if (Projectile.owner != Main.myPlayer || !TryFindEnemy(player))
                return;
            Projectile.ai[1] += 1f;
            if (Projectile.ai[1] % 5f != 0f)
                return;
            int amount = Main.rand.Next(1, 2);
            for (int i = 0; i < amount; i++)
            {
                Vector2 spawn = new(Projectile.oldPosition.X + Projectile.width / 2f
                    , Projectile.oldPosition.Y + Projectile.height / 2f);
                Vector2 velocity = new(Main.rand.NextFloat(-10f, 10f)
                    , Main.rand.NextFloat(-15f, -8f));
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), spawn, velocity
                    , Utils.SelectRandom(Main.rand, ToolTypes), Projectile.damage
                    , 0f, Projectile.owner);
            }
        }
        /// <summary>首帧生成五十枚骨火尘，形成礼帽登场效果。</summary>
        private void SpawnInitialDust()
        {
            if (Projectile.localAI[0] != 0f)
                return;
            for (int i = 0; i < 50; i++)
            {
                int dust = Dust.NewDust(new Vector2(Projectile.position.X
                    , Projectile.position.Y + 16f), Projectile.width
                    , Projectile.height - 16, DustID.BoneTorch, 0f, 0f, 0, default, 1f);
                Main.dust[dust].velocity *= 2f;
                Main.dust[dust].scale *= 1.15f;
            }
            Projectile.localAI[0] = 1f;
        }
        /// <summary>优先检测玩家指定目标，否则遍历 NPC 槽位寻找曼哈顿距离内的敌人。</summary>
        private bool TryFindEnemy(Player player)
        {
            if (player.HasMinionAttackTargetNPC)
            {
                NPC selected = Main.npc[player.MinionAttackTargetNPC];
                if (selected.CanBeChasedBy(Projectile))
                {
                    float distance = System.Math.Abs(Projectile.Center.X - selected.Center.X)
                        + System.Math.Abs(Projectile.Center.Y - selected.Center.Y);
                    if (distance < Range)
                        return true;
                }
            }
            else
            {
                for (int i = 0; i < Main.npc.Length; i++)
                {
                    NPC npc = Main.npc[i];
                    if (!npc.CanBeChasedBy(Projectile, true))
                        continue;
                    float distance = System.Math.Abs(Projectile.Center.X - npc.Center.X)
                        + System.Math.Abs(Projectile.Center.Y - npc.Center.Y);
                    if (distance < Range)
                        return true;
                }
            }
            return false;
        }
        /// <summary>帽子本体只负责释放工具，不直接造成接触伤害。</summary>
        public override bool? CanDamage() => false;
        /// <summary>使用固定灰白发光通道绘制帽子。</summary>
        public override Color? GetAlpha(Color lightColor) => new(200, 200, 200, 200);
    }
}
