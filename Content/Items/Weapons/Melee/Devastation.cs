using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 灾厄之刃：月后近战剑，发射银河爆弹并从上方召唤多组坠落弹幕。
    /// </summary>
    internal sealed class Devastation : ModItem
    {
        /// <summary>注册十一帧竖向物品动画并启用魂类描边。</summary>
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 11));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 保留该武器链的伤害与使用时间，并采用紫色稀有度与一铂金二十金币价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 72;
            Item.height = 72;
            Item.damage = 114;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.useTurn = false;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4.25f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            RarityUtil.Apply(Item, ItemRarityID.Purple);
            Item.shoot = ModContent.ProjectileType<GalaxyBlast>();
            Item.shootSpeed = 16f;
        }
        /// <summary>
        /// 发射一枚主弹以及三组、每组三枚半伤害坠落弹；所有弹幕均以实际发射玩家作为归属。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int colorVariant = Main.rand.Next(3);
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback
                , player.whoAmI, 0f, 0f, colorVariant);
            int projectileType = ModContent.ProjectileType<GalaxyBlast>();
            for (int i = 0; i < 4; i++)
            {
                Vector2 spawn = ProjUtil.GetFallingProjectileSpawn(player, i);
                Vector2 direction = Main.MouseWorld - spawn;
                if (direction.Y < 0f)
                    direction.Y *= -1f;
                if (direction.Y < 20f)
                    direction.Y = 20f;
                direction = direction.SafeNormalize(Vector2.UnitX * player.direction)
                    * Item.shootSpeed;
                direction.X += Main.rand.NextFloat(-40f, 40f) * 0.02f;
                direction.Y += Main.rand.NextFloat(-40f, 40f) * 0.02f;
                Projectile.NewProjectile(source, spawn, direction, projectileType, damage / 2
                    , knockback, player.whoAmI, 0f, Main.rand.Next(5), 0f);
                Projectile.NewProjectile(source, spawn, direction, projectileType, damage / 2
                    , knockback, player.whoAmI, 0f, Main.rand.Next(3), 1f);
                Projectile.NewProjectile(source, spawn, direction, projectileType, damage / 2
                    , knockback, player.whoAmI, 0f, 0f, 2f);
            }
            return false;
        }
        /// <summary>修正剑身挥砍位置并生成粉色精灵尘。</summary>
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            CRUtil.BetterSwing(player);
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height
                    , DustID.PinkFairy);
            }
        }
        /// <summary>命中 NPC 时附加灵液、着火与霜燃。</summary>
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            ApplyDebuffs(target);
        }
        /// <summary>PvP 命中时使用完全相同的三项减益。</summary>
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            ApplyDebuffs(target);
        }
        /// <summary>由灾变阔剑、月亮锭和陨石锭在远古操纵机升阶。</summary>
        public override void AddRecipes()
        {
            if (!ModLoader.HasMod("CalamityMod")
                && !ModLoader.HasMod("CalamityModClassicPreTrailer")
                && !ModLoader.HasMod("CalRD"))
                return;
            CreateRecipe()
                .AddIngredient<CatastropheClaymore>()
                .AddIngredient(ItemID.LunarBar, 5)
                .AddIngredient(ItemID.MeteoriteBar, 10)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
        /// <summary>把三项命中减益统一施加到 NPC 或 PvP 玩家。</summary>
        private static void ApplyDebuffs(Entity target)
        {
            switch (target)
            {
                case NPC npc:
                    npc.AddBuff(BuffID.Ichor, 60);
                    npc.AddBuff(BuffID.OnFire, 180);
                    npc.AddBuff(BuffID.Frostburn, 120);
                    break;
                case Player player:
                    player.AddBuff(BuffID.Ichor, 60);
                    player.AddBuff(BuffID.OnFire, 180);
                    player.AddBuff(BuffID.Frostburn, 120);
                    break;
            }
        }
    }
}
