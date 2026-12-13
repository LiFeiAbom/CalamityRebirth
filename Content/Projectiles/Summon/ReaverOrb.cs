using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Players;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>掠夺者宝珠：不占仆从栏，跟随玩家并周期性发射光束与孢子气团。</summary>
    internal sealed class ReaverOrb : ModProjectile
    {
        /// <summary>宝珠周围的叶绿初始尘团计时。</summary>
        private int dustTimer = 3;
        /// <summary>注册为可牺牲、可指定目标的召唤弹幕。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Projectile.type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Projectile.type] = true;
        }
        /// <summary>设置 48×50 宝珠、零仆从占用和召唤伤害类型。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 48;
            Projectile.height = 50;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minion = true;
            Projectile.minionSlots = 0f;
            Projectile.timeLeft = 18000;
            Projectile.alpha = 50;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.DamageType = DamageClass.Summon;
            Projectile.timeLeft *= 5;
        }
        /// <summary>维持头顶跟随、绿色照明和每 50 帧一次的光束/孢子攻击。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            if (!modPlayer.reaverSummonSet)
            {
                Projectile.Kill();
                return;
            }
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            if (player.HasBuff(ModContent.BuffType<ReaverSummonSetBuff>()))
                Projectile.timeLeft = 2;
            SpawnInitialDust();
            Lighting.AddLight(Projectile.Center, 0f
                , (255 - Projectile.alpha) / 255f, 0f);
            FollowOwner(player);
            if (Projectile.owner == Main.myPlayer)
                TryAttack();
        }
        /// <summary>出生后的前三帧释放大量叶绿尘。</summary>
        private void SpawnInitialDust()
        {
            dustTimer--;
            if (dustTimer < 0)
                return;
            for (int i = 0; i < 50; i++)
            {
                int index = Dust.NewDust(new Vector2(Projectile.position.X
                    , Projectile.position.Y + 16f), Projectile.width, Projectile.height - 16
                    , DustID.ChlorophyteWeapon, 0f, 0f, 0, default, 1f);
                Main.dust[index].velocity *= 2f;
                Main.dust[index].scale *= 1.15f;
            }
        }
        /// <summary>把宝珠平滑绑定到玩家头顶，并按重力方向翻转。</summary>
        private void FollowOwner(Player player)
        {
            Projectile.position.X = player.Center.X - Projectile.width / 2;
            Projectile.position.Y = player.Center.Y - Projectile.height / 2
                + player.gfxOffY - 60f;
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
        }
        /// <summary>在五十帧冷却结束后向视线内敌人派发一枚或四枚攻击标记。</summary>
        private void TryAttack()
        {
            if (Projectile.ai[0] > 0f)
            {
                Projectile.ai[0] -= 1f;
                return;
            }
            bool foundTarget = false;
            float closest = 1200f;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float distance = Vector2.Distance(Projectile.Center, npc.Center);
                if (distance >= closest
                    || !Collision.CanHitLine(Projectile.position, Projectile.width
                        , Projectile.height, npc.position, npc.width, npc.height))
                    continue;
                closest = distance;
                foundTarget = true;
            }
            if (!foundTarget)
                return;
            int attackCount = Main.zenithWorld ? 4 : 1;
            for (int i = 0; i < attackCount; i++)
            {
                int attack = Projectile.NewProjectile(Projectile.GetSource_FromThis()
                    , Projectile.Center, Vector2.Zero, ModContent.ProjectileType<ReaverOrbAttack>()
                    , Projectile.damage, 1.5f, Projectile.owner);
                if (!Main.projectile.IndexInRange(attack))
                    continue;
                Main.projectile[attack].minion = true;
                Main.projectile[attack].minionSlots = 0f;
            }
            int sporeCount = Main.rand.Next(6, 8);
            int[] sporeTypes =
            [
                ModContent.ProjectileType<ReaverSummonSpore>(),
                ModContent.ProjectileType<ReaverSummonSpore2>(),
                ModContent.ProjectileType<ReaverSummonSpore3>()
            ];
            float angleStep = MathHelper.TwoPi / sporeCount;
            float angleOffset = Main.rand.NextFloat(-MathHelper.Pi / 8f, MathHelper.Pi / 8f);
            for (int i = 0; i < sporeCount; i++)
            {
                float angle = i * angleStep + angleOffset
                    + Main.rand.NextFloat(-MathHelper.ToRadians(2f)
                        , MathHelper.ToRadians(1f));
                Vector2 velocity = angle.ToRotationVector2() * Main.rand.NextFloat(2f, 3f);
                int type = sporeTypes[Main.rand.Next(sporeTypes.Length)];
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center
                    , velocity, type, Projectile.damage, Projectile.knockBack, Projectile.owner);
            }
            SoundEngine.PlaySound(SoundID.Item77, Projectile.position);
            Projectile.ai[0] = 50f;
        }
        /// <summary>宝珠本体不直接接触伤害。</summary>
        public override bool? CanDamage()
        {
            return false;
        }
    }
}
