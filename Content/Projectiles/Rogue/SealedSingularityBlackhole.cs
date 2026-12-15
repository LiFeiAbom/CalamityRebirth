using System.IO;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Rogue
{
    /// <summary>
    /// 封印奇点黑洞：持续吸引附近敌怪，潜行形态拥有更大范围与更强吸力，
    /// 活动三百帧后逐渐萎缩并在达到最小缩放时消失。
    /// </summary>
    internal sealed class SealedSingularityBlackhole : ModProjectile, IStealthStrikeProjectile
    {
        /// <summary>记录黑洞是否由潜行打击生成，决定吸力参数与额外持续时间。</summary>
        public bool StealthStrike { get; set; }
        /// <summary>注册七帧循环动画。</summary>
        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 7;
        }
        /// <summary>使用八十八乘九十判定、友方盗贼伤害、无限穿透与五帧同类静态免疫。</summary>
        public override void SetDefaults()
        {
            Projectile.width = 88;
            Projectile.height = 90;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.tileCollide = false;
            Projectile.usesIDStaticNPCImmunity = true;
            Projectile.idStaticNPCHitCooldown = 5;
            Projectile.DamageType = DamageUtil.GetRogueDamageClass();
        }
        /// <summary>把潜行形态标志写入额外 AI 数据，确保各端使用相同吸力与持续时间。</summary>
        public override void SendExtraAI(BinaryWriter writer)
        {
            writer.Write(StealthStrike);
        }
        /// <summary>读取潜行形态标志，并同步当前已加载灾厄分支的潜行标记。</summary>
        public override void ReceiveExtraAI(BinaryReader reader)
        {
            StealthStrike = reader.ReadBoolean();
            if (StealthStrike)
                DamageUtil.MarkStealthStrike(Projectile);
        }
        /// <summary>
        /// 每五帧切换动画，并逐帧把可受牵引敌怪推向黑洞中心；
        /// 普通形态使用五百像素与零点一吸力，潜行形态使用一千像素与零点二五吸力。
        /// </summary>
        public override void AI()
        {
            if (Projectile.timeLeft % 5 == 0)
                Projectile.frame++;
            if (Projectile.frame >= Main.projFrames[Projectile.type])
                Projectile.frame = 0;
            float centerX = Projectile.Center.X;
            float centerY = Projectile.Center.Y;
            float maxDistance = StealthStrike ? 1000f : 500f;
            float pullPower = StealthStrike ? 0.25f : 0.1f;
            for (int index = 0; index < Main.maxNPCs; index++)
            {
                NPC npc = Main.npc[index];
                if (!npc.CanBeChasedBy(Projectile, false)
                    || !Collision.CanHit(Projectile.Center, 1, 1, npc.Center, 1, 1))
                    continue;
                if (!CalamityCompatUtil.ShouldAffectNPC(npc)
                    && !CalamityCompatUtil.IsSuperDummyNPC(npc))
                    continue;
                float extraDistance = (npc.width / 2) + (npc.height / 2);
                if (Vector2.Distance(npc.Center, Projectile.Center)
                    >= maxDistance + extraDistance)
                    continue;
                npc.velocity.X += npc.position.X < centerX ? pullPower : -pullPower;
                npc.velocity.Y += npc.position.Y < centerY ? pullPower : -pullPower;
            }
            Projectile.ai[0]++;
            if (Projectile.ai[0] > 300f)
            {
                Projectile.scale *= 0.95f;
                Projectile.Opacity *= 0.95f;
                Projectile.width = (int)(Projectile.width * Projectile.scale);
                Projectile.height = (int)(Projectile.height * Projectile.scale);
            }
            if (Projectile.scale <= 0.05f)
                Projectile.Kill();
        }
        /// <summary>PvP 命中玩家时施加三百帧原版失明效果。</summary>
        public override void OnHitPlayer(Player target, Player.HurtInfo info)
        {
            target.AddBuff(BuffID.Blackout, 300);
        }
    }
}
