using CalamityRebirth.Content.Items.Weapons.Melee;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Melee
{
    /// <summary>
    /// 鬼妖村正持握控制器：待机时怀抱刀鞘并占用手持索引，斩击期间切换攻击贴图并驱动双臂姿势。
    /// 该弹幕不造成伤害；斩击存活时由斩击弹幕接管玩家手持状态。
    /// </summary>
    internal sealed class MurasamaRebirthHeld : ModProjectile
    {
        /// <summary>持握动画计时，用于行走摆动和后臂正弦动作。</summary>
        private ref float Time => ref Projectile.ai[0];
        /// <summary>当前弹幕所属玩家。</summary>
        private Player Owner => Main.player[Projectile.owner];
        /// <summary>当前世界的安全重力方向，向上重力时为 -1。</summary>
        private int SafeGravDir => Math.Sign(Owner.gravDir);
        /// <summary>玩家朝向与重力的合成方向。</summary>
        private int DirSign => Owner.direction * SafeGravDir;
        /// <summary>创建零伤害、无碰撞、不自动移动的视觉持握弹幕。</summary>
        public override void SetDefaults()
        {
            Projectile.width = Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.timeLeft = 300;
            Projectile.hide = true;
        }
        /// <summary>持握弹幕没有任何伤害判定。</summary>
        public override bool? CanDamage() => false;
        /// <summary>位置完全跟随玩家，不执行常规速度积分。</summary>
        public override bool ShouldUpdatePosition() => false;
        /// <summary>玩家死亡、失效或手持物品改变时立即销毁。</summary>
        public override bool PreAI()
        {
            if (Owner.HeldItem.type != ModContent.ItemType<MurasamaNewEffect>())
            {
                Projectile.Kill();
                return false;
            }
            int slashType = ModContent.ProjectileType<MurasamaRebirthSlash>();
            if (Owner.ownedProjectileCounts[slashType] > 0)
            {
                Projectile.hide = false;
                return true;
            }
            Projectile.hide = true;
            Owner.heldProj = Projectile.whoAmI;
            return true;
        }
        /// <summary>玩家死亡后销毁持握弹幕。</summary>
        public override void PostAI()
        {
            if (!Owner.active || Owner.dead)
                Projectile.Kill();
        }
        /// <summary>
        /// 根据斩击弹幕是否存在选择待机或攻击姿态，并把刀身稳定贴合在玩家中心附近。
        /// 正反重力、左右朝向、行走摆动和后臂正弦动作均保持独立结算。
        /// </summary>
        public override void AI()
        {
            Projectile.Center = Owner.Center + new Vector2(0f, 5f) * SafeGravDir;
            Projectile.timeLeft = 2;
            Projectile.scale = 0.7f;
            float heldRotationDegrees = Projectile.hide ? 70f : 110f;
            if (SafeGravDir == -1)
                heldRotationDegrees = 110f;
            if (Math.Abs(Owner.velocity.X) > 0f && Owner.velocity.Y == 0f)
                heldRotationDegrees += MathF.Sin(Time * MathHelper.ToRadians(35f));
            float frontArmDegrees = Projectile.hide ? 70f : 60f;
            if (SafeGravDir == -1)
                frontArmDegrees = Projectile.hide ? 60f : 70f;
            float backArmDegrees = Projectile.hide
                ? 110f
                : 110f + MathF.Sin(Time * MathHelper.ToRadians(45f)) * 50f;
            Projectile.rotation = MathHelper.ToRadians(heldRotationDegrees * DirSign * SafeGravDir);
            Owner.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full
                , MathHelper.ToRadians(frontArmDegrees) * -DirSign * SafeGravDir);
            Owner.SetCompositeArmBack(true, Player.CompositeArmStretchAmount.Full
                , MathHelper.ToRadians(backArmDegrees) * -DirSign * SafeGravDir);
            Time++;
        }
        /// <summary>根据待机或攻击状态选择两张持握贴图，并按朝向水平翻转。</summary>
        public override bool PreDraw(ref Color lightColor)
        {
            Texture2D texture = ModContent.Request<Texture2D>(Texture
                + (Projectile.hide ? string.Empty : "2")).Value;
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, null, lightColor
                , Projectile.rotation, texture.Size() * 0.5f, Projectile.scale
                , DirSign > 0 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0f);
            return false;
        }
    }
}
