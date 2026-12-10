using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 崇高誓言之刃：发射三枚半伤害旋转飞刃并追加两倍武器伤害。
    /// </summary>
    internal sealed class ExaltedOathblade : ModItem
    {
        /// <summary>飞刃基础弹速，同时用于计算其四倍最大速度。</summary>
        internal const float ShootSpeed = 3f;
        /// <summary>追加伤害相对当前武器面板的倍率。</summary>
        private const float BonusDamageMultiplier = 2f;
        /// <summary>三枚飞刃相对准星方向的最大角度。</summary>
        private const int SpreadDegrees = 8;
        /// <summary>该链中每件武器只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用该武器链既定战斗面板，并采用现代黄色稀有度的六十金币价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 88;
            Item.height = 88;
            Item.damage = 150;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.useTurn = false;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 7.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            RarityUtil.Apply(Item, ItemRarityID.Yellow);
            Item.shoot = ModContent.ProjectileType<ExaltedOathBladeProj>();
            Item.shootSpeed = ShootSpeed;
        }
        /// <summary>
        /// 以准星方向为中心，向左、正中、向右发射三枚各继承一半伤害的飞刃。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int angle = -SpreadDegrees; angle <= SpreadDegrees; angle += SpreadDegrees)
            {
                Vector2 perturbedVelocity = velocity.RotatedBy(MathHelper.ToRadians(angle));
                Projectile.NewProjectile(source, position, perturbedVelocity, type, damage / 2
                    , knockback, player.whoAmI);
            }
            return false;
        }
        /// <summary>修正剑身挥砍位置并生成暗影束粉尘。</summary>
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            CRUtil.BetterSwing(player);
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height
                    , DustID.ShadowbeamStaff);
            }
        }
        /// <summary>把两倍当前武器面板伤害合并进同一次 NPC 命中。</summary>
        public override void ModifyHitNPC(Player player, NPC target
            , ref NPC.HitModifiers modifiers)
        {
            modifiers.FlatBonusDamage += GetBonusDamage(player);
        }
        /// <summary>把同样的追加值合并进主 PvP 命中，避免清空目标无敌帧。</summary>
        public override void ModifyHitPvp(Player player, Player target
            , ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage.Flat += GetBonusDamage(player);
        }
        /// <summary>命中 NPC 时附加双火减益并播放暗影爆尘。</summary>
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 450);
            target.AddBuff(BuffID.OnFire, 900);
            PlayHitVisuals(target.Center, GetDustVelocity(target));
        }
        /// <summary>PvP 使用本工程暗影焰并保持相同视觉反馈。</summary>
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            ShadowflameII.ApplyToPlayer(target, 450);
            target.AddBuff(BuffID.OnFire, 900);
            PlayHitVisuals(target.Center, Vector2.UnitX * target.direction
                * target.velocity.Length());
        }
        /// <summary>
        /// 读取包含装备与词缀修正的当前武器伤害，再乘追加倍率。
        /// </summary>
        private int GetBonusDamage(Player player)
        {
            return (int)(player.GetWeaponDamage(player.HeldItem) * BonusDamageMultiplier);
        }
        /// <summary>根据 NPC 朝向与速度生成尘埃跟随速度。</summary>
        private static Vector2 GetDustVelocity(NPC target)
        {
            return (target.rotation - MathHelper.PiOver2).ToRotationVector2()
                * target.velocity.Length();
        }
        /// <summary>生成与原行为一致的两层四十颗尘土和二十颗余烬。</summary>
        private static void PlayHitVisuals(Vector2 center, Vector2 dustVelocity)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item14, center);
            for (int i = 0; i < 40; i++)
            {
                int dustIndex = Dust.NewDust(center, 1, 1, DustID.ShadowbeamStaff
                    , 0f, 0f, 200, default, 1.7f);
                Dust big = Main.dust[dustIndex];
                big.position = center + Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi)
                    * Main.rand.NextFloat() * 24f;
                big.noGravity = true;
                big.velocity.Y -= 4.5f;
                big.velocity *= 3f;
                big.velocity += dustVelocity * Main.rand.NextFloat();
                dustIndex = Dust.NewDust(center, 1, 1, DustID.ShadowbeamStaff
                    , 0f, 0f, 100, default, 0.8f);
                Dust small = Main.dust[dustIndex];
                small.position = center + Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi)
                    * Main.rand.NextFloat() * 24f;
                small.noGravity = true;
                small.velocity.Y -= 3f;
                small.velocity *= 2f;
                small.fadeIn = 1f;
                small.color = Color.Crimson * 0.5f;
                small.velocity += dustVelocity * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(center, 1, 1, DustID.ShadowbeamStaff
                    , 0f, 0f, 0, default, 2f);
                Dust streak = Main.dust[dustIndex];
                streak.position = center + Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi)
                    .RotatedBy(dustVelocity.ToRotation()) * 24f;
                streak.noGravity = true;
                streak.velocity.Y -= 1.5f;
                streak.velocity *= 0.5f;
                streak.velocity += dustVelocity
                    * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }
        /// <summary>由禁忌誓言之刃与断裂英雄剑在秘银砧升阶。</summary>
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<ForbiddenOathblade>()
                .AddIngredient(ItemID.BrokenHeroSword)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
