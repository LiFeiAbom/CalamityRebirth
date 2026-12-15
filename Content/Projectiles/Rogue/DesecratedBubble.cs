using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 亵渎之水生成的魔泡：先略微减速并淡入，初始阶段不能造成伤害；
    /// 之后在六百像素范围内追踪目标，潜行形态命中时施加灵液与诅咒狱火。
    /// </summary>
    internal sealed class DesecratedBubble : ModProjectile
    {
        /// <summary>
        /// 使用二十像素判定、一次穿透、一百二十帧寿命并关闭物块碰撞；
        /// 初始透明度为二百五十五，以逐帧递减方式淡入。
        /// </summary>
        public override void SetDefaults()
        {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.penetrate = 1;
            Projectile.alpha = 255;
            Projectile.timeLeft = 120;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>
        /// 每帧放大零点零零二；透明度为零时保持不变，高于五十时每帧减少二十，
        /// 其余区间保持当前透明度；
        /// 剩余时间超过一百帧时每帧把速度缩短至百分之九十九点五。
        /// 剩余时间不超过一百帧后清除起始延迟标记，并在所属玩家存活时追踪目标。
        /// </summary>
        public override void AI()
        {
            Projectile.scale += 0.002f;
            if (Projectile.alpha <= 0)
                Projectile.alpha = 0;
            else if (Projectile.alpha > 50)
                Projectile.alpha -= 20;
            if (Projectile.timeLeft <= 100)
                Projectile.ai[1] = 0f;
            else
                Projectile.velocity *= 0.995f;
            if (Main.player[Projectile.owner].active && !Main.player[Projectile.owner].dead
                && Projectile.ai[1] == 0f)
            {
                ProjUtil.HomeInNPCFirstTarget(Projectile, false, 600f, 8f, 20f);
            }
        }
        /// <summary>
        /// 消失时播放水泡音效，并生成五至八粒向中心汇聚的紫色魔泡尘。
        /// </summary>
        public override void OnKill(int timeLeft)
        {
            SoundEngine.PlaySound(SoundID.Item54, Projectile.position);
            int dustCount = Main.rand.Next(5, 9);
            for (int index = 0; index < dustCount; index++)
            {
                int dustIndex = Dust.NewDust(Projectile.Center, 0, 0
                    , DustID.BubbleBurst_Purple, 0f, 0f, 100, default, 1.4f);
                Main.dust[dustIndex].velocity *= 0.8f;
                Main.dust[dustIndex].position = Vector2.Lerp(Main.dust[dustIndex].position
                    , Projectile.Center, 0.5f);
                Main.dust[dustIndex].noGravity = true;
            }
        }
        /// <summary>潜行魔泡命中 NPC 时施加一百八十帧灵液与诅咒狱火。</summary>
        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (Projectile.ai[0] != 1f)
                return;
            target.AddBuff(BuffID.Ichor, 180);
            target.AddBuff(BuffID.CursedInferno, 180);
        }
        /// <summary>潜行魔泡命中 PvP 玩家时使用相同的一百八十帧减益组合。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            if (Projectile.ai[0] != 1f)
                return;
            target.AddBuff(BuffID.Ichor, 180);
            target.AddBuff(BuffID.CursedInferno, 180);
        }
        /// <summary>剩余时间不少于一百帧时禁止命中 NPC，之后恢复默认命中判断。</summary>
        public override bool? CanHitNPC(NPC target)
        {
            if (Projectile.timeLeft >= 100)
                return false;
            return null;
        }
        /// <summary>仅在剩余时间少于一百帧后允许命中 PvP 玩家。</summary>
        public override bool CanHitPvp(Player target) => Projectile.timeLeft < 100;
    }
}
