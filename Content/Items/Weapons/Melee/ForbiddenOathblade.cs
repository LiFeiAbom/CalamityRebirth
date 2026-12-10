using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 禁忌誓言之刃：困难模式近战剑，每次命中追加两倍武器伤害。
    /// </summary>
    internal sealed class ForbiddenOathblade : ModItem
    {
        /// <summary>追加伤害相对当前武器面板的倍率。</summary>
        private const float BonusDamageMultiplier = 2f;
        /// <summary>该链中每件武器只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用该武器链既定战斗面板，并采用现代粉色稀有度的二十金币价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 74;
            Item.height = 74;
            Item.damage = 110;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = Item.useTime = 25;
            Item.useTurn = false;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            RarityUtil.Apply(Item, ItemRarityID.Pink);
            Item.shoot = ModContent.ProjectileType<ExaltedOathBladeProj>();
            Item.shootSpeed = 10f;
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
        /// <summary>
        /// 把追加伤害合并进同一次 NPC 命中结算，避免二次 StrikeNPC 造成的联机同步与无敌帧问题。
        /// </summary>
        public override void ModifyHitNPC(Player player, NPC target
            , ref NPC.HitModifiers modifiers)
        {
            modifiers.FlatBonusDamage += GetBonusDamage(player);
        }
        /// <summary>
        /// PvP 同样把追加伤害合并进主命中，绝不直接清零目标无敌帧。
        /// </summary>
        public override void ModifyHitPvp(Player player, Player target
            , ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage.Flat += GetBonusDamage(player);
        }
        /// <summary>命中 NPC 后附加双火减益并播放暗影爆尘。</summary>
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 360);
            target.AddBuff(BuffID.OnFire, 720);
            PlayHitVisuals(target.Center, GetDustVelocity(target));
        }
        /// <summary>PvP 使用本工程暗影焰，并沿用同一套可见反馈。</summary>
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            ShadowflameII.ApplyToPlayer(target, 360);
            target.AddBuff(BuffID.OnFire, 720);
            PlayHitVisuals(target.Center, Vector2.UnitX * target.direction
                * target.velocity.Length());
        }
        /// <summary>
        /// 使用当前近战总伤害倍率换算两倍基础面板，追加值进入引擎命中修饰器后只同步一次。
        /// </summary>
        private int GetBonusDamage(Player player)
        {
            float damage = player.GetTotalDamage<MeleeDamageClass>()
                .ApplyTo(Item.damage * BonusDamageMultiplier);
            return (int)damage;
        }
        /// <summary>根据 NPC 朝向与速度生成尘埃跟随速度。</summary>
        private static Vector2 GetDustVelocity(NPC target)
        {
            return (target.rotation - MathHelper.Pi).ToRotationVector2()
                * target.velocity.Length();
        }
        /// <summary>
        /// 生成两层四十颗暗影尘土与二十颗横向余烬，并只由攻击者客户端播放声音。
        /// </summary>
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
        /// <summary>使用本工程的刃冠誓约剑、旧主誓约剑与恐惧之魂制作。</summary>
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BladecrestOathsword>()
                .AddIngredient<OldLordOathsword>()
                .AddIngredient(ItemID.SoulofFright, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
