using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>天狼星仆从，消耗剩余全部仆从栏并以栏位数量强化贯穿光束。</summary>
    internal sealed class SiriusMinion : ModProjectile
    {
        /// <summary>注册可牺牲和可指定目标的召唤物标记。</summary>
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.MinionSacrificable[Type] = true;
            ProjectileID.Sets.MinionTargettingFeature[Type] = true;
        }
        /// <summary>设置头顶悬浮召唤物的基础尺寸和生命周期。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 38;
            Projectile.height = 48;
            Projectile.netImportant = true;
            Projectile.friendly = true;
            Projectile.ignoreWater = true;
            Projectile.minionSlots = 1f;
            Projectile.timeLeft = 18000;
            Projectile.timeLeft *= 5;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.minion = true;
            Projectile.DamageType = DamageClass.Summon;
        }
        /// <summary>维持头顶位置、星辉光、召唤增益和三十帧光束攻击节拍。</summary>
        public override void AI()
        {
            Player player = Main.player[Projectile.owner];
            if (player.dead)
            {
                Projectile.Kill();
                return;
            }
            player.AddBuff(ModContent.BuffType<SiriusBuff>(), 3600);
            if (player.HasBuff(ModContent.BuffType<SiriusBuff>()))
                Projectile.timeLeft = 2;
            Projectile.minionSlots = Projectile.ai[0];
            Projectile.Center = player.Center + Vector2.UnitY * (player.gfxOffY - 60f);
            if (player.gravDir == -1f)
            {
                // 反重力时把贴图移到玩家头顶的相对另一侧，并整体翻转以保持视觉朝向正确。
                Projectile.position.Y += 120f;
                Projectile.rotation = MathHelper.Pi;
            }
            else
            {
                Projectile.rotation = 0f;
            }
            Projectile.position.X = (int)Projectile.position.X;
            Projectile.position.Y = (int)Projectile.position.Y;
            Projectile.scale = (Main.mouseTextColor / 200f - 0.35f) * 0.2f + 0.95f;
            Lighting.AddLight(Projectile.Center, 1f, 0.5f, 5f);
            ProjUtil.RefreshMinionDamage(Projectile, player);
            if (Projectile.localAI[0] == 0f)
            {
                for (int i = 0; i < 50; i++)
                {
                    int dust = Dust.NewDust(Projectile.position + Vector2.UnitY * 16f
                        , Projectile.width, Projectile.height - 16, DustID.PurificationPowder
                        , 0f, 0f, 0, default, 1f);
                    Main.dust[dust].velocity *= 2f;
                    Main.dust[dust].scale *= 1.15f;
                }
                Projectile.localAI[0] = 1f;
            }
            if (Projectile.owner != Main.myPlayer)
                return;
            if (Projectile.ai[1] > 0f)
            {
                Projectile.ai[1] -= 1f;
                return;
            }
            if (!TryFindTarget(player, out Vector2 target))
                return;
            Vector2 source = new(Projectile.Center.X - 4f, Projectile.Center.Y);
            Vector2 velocity = (target - Projectile.Center).SafeNormalize(Vector2.Zero) * 15f;
            float damageMultiplier = (float)System.Math.Log(Projectile.ai[0]
                , MathHelper.E) + 1f;
            int beam = Projectile.NewProjectile(Projectile.GetSource_FromThis(), source
                , velocity, ModContent.ProjectileType<SiriusBeam>()
                , (int)(Projectile.damage * damageMultiplier), Projectile.knockBack
                , Projectile.owner);
            if (Main.projectile.IndexInRange(beam))
                Main.projectile[beam].penetrate = (int)Projectile.ai[0];
            Projectile.ai[1] = 30f;
        }
        /// <summary>优先采用右键目标，否则搜索七千像素内最近的合法敌怪。</summary>
        private bool TryFindTarget(Player player, out Vector2 target)
        {
            target = Projectile.position;
            const float maxDistance = 7000f;
            if (player.HasMinionAttackTargetNPC)
            {
                NPC npc = Main.npc[player.MinionAttackTargetNPC];
                if (npc.CanBeChasedBy(Projectile)
                    && Vector2.Distance(npc.Center, Projectile.Center)
                        < maxDistance + npc.width / 2f + npc.height / 2f)
                {
                    target = npc.Center;
                    return true;
                }
            }
            bool found = false;
            float closest = maxDistance;
            foreach (NPC npc in Main.ActiveNPCs)
            {
                if (!npc.CanBeChasedBy(Projectile))
                    continue;
                float distance = Vector2.Distance(npc.Center, Projectile.Center);
                if (distance >= closest + npc.width / 2f + npc.height / 2f)
                    continue;
                closest = distance;
                target = npc.Center;
                found = true;
            }
            return found;
        }
        /// <summary>使用原版天狼星的固定发光绘制。</summary>
        public override Color? GetAlpha(Color lightColor) => new Color(200, 200, 200, 200);
        /// <summary>仆从本体不造成接触伤害。</summary>
        public override bool? CanDamage() => false;
    }
}
