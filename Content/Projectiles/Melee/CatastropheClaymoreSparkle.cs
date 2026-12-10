using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 灾变阔剑的短寿命火花弹幕，以 <c>ai[0]</c> 在霜焰、灵液和狱火三种形态间切换。
    /// </summary>
    internal sealed class CatastropheClaymoreSparkle : ModProjectile
    {
        /// <summary>当前火花形态：0 为狱火、1 为霜焰、2 为灵液。</summary>
        private ref float Variant => ref Projectile.ai[0];
        /// <summary>火花本体完全由尘埃表现，因此复用工程内的透明弹幕贴图。</summary>
        public override string Texture => "CalamityRebirth/Content/Projectiles/InvisibleProj";
        /// <summary>
        /// 配置单次穿透的近战火花；八十帧寿命与原行为一致。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 1;
            Projectile.timeLeft = 80;
        }
        /// <summary>
        /// 每帧围绕弹幕中心生成三颗对应颜色的无重力拖尾尘埃。
        /// </summary>
        public override void AI()
        {
            int dustType = GetDustType();
            for (int i = 0; i < 3; i++)
            {
                Dust trail = Dust.NewDustPerfect(Projectile.Center, dustType);
                trail.noGravity = true;
                trail.scale = 1.35f;
                trail.velocity = Projectile.velocity * 0.5f;
            }
        }
        /// <summary>命中 NPC 时施加当前火花形态对应的原版减益。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            ApplyVariantDebuff(target);
        }
        /// <summary>命中 PvP 玩家时施加与 NPC 路径完全相同的减益。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            ApplyVariantDebuff(target);
        }
        /// <summary>
        /// 消失时播放爆炸声，并按弹幕速度生成向外喷散的火花。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item14, Projectile.Center);
            int dustType = GetDustType();
            float effectiveVelocity = Projectile.velocity.Length() * Projectile.MaxUpdates;
            for (int i = 0; i < 60; i++)
            {
                Dust burst = Dust.NewDustPerfect(Projectile.Center, dustType);
                burst.noGravity = true;
                burst.scale = Main.rand.NextFloat(0.8f, 1.7f);
                burst.velocity = Vector2.UnitY.RotatedByRandom(MathHelper.Pi / 6f)
                    * Main.rand.NextFloat(-2.4f, -1.2f) * effectiveVelocity;
            }
        }
        /// <summary>把三种弹幕形态映射到对应的原版尘埃。</summary>
        private int GetDustType()
        {
            return Variant switch
            {
                1f => 56,
                2f => 57,
                _ => 73,
            };
        }
        /// <summary>按形态施加减益，NPC 与 PvP 玩家共用同一张形态表。</summary>
        private void ApplyVariantDebuff(NPC target)
        {
            switch (Variant)
            {
                case 1f:
                    target.AddBuff(BuffID.Frostburn2, 90);
                    break;
                case 2f:
                    target.AddBuff(BuffID.Ichor, 60);
                    break;
                default:
                    target.AddBuff(BuffID.OnFire3, 120);
                    break;
            }
        }
        /// <summary>玩家目标使用同一张形态表，避免 PvP 分支遗漏其中一种火花。</summary>
        private void ApplyVariantDebuff(Player target)
        {
            switch (Variant)
            {
                case 1f:
                    target.AddBuff(BuffID.Frostburn2, 90);
                    break;
                case 2f:
                    target.AddBuff(BuffID.Ichor, 60);
                    break;
                default:
                    target.AddBuff(BuffID.OnFire3, 120);
                    break;
            }
        }
    }
}
