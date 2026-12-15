using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 元素喷发：汇集四把底层喷火器，以高射速散射三至四枚彩虹火焰并高概率节省凝胶。
    /// </summary>
    internal sealed class ElementalEruption : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用一百二十七点远程伤害、七帧间隔和十四帧使用动画，并以百分之九十概率节省凝胶。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 34;
            Item.damage = 127;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 7;
            Item.useAnimation = 14;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3.5f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<TerraFireGreen2>();
            Item.shootSpeed = 10f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ModContent.RarityType<TurquoiseRarity>()
                , Item.buyPrice(1, 20, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移十像素。</summary>
        public override Vector2? HoldoutOffset() => new(-10f, 0f);
        /// <summary>
        /// 每次使用生成三至四枚独立散布的火焰，并保持百分之九十的凝胶节省概率。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int fireCount = Main.rand.Next(3, 5);
            for (int index = 0; index < fireCount; index++)
            {
                float speedX = velocity.X + Main.rand.Next(-20, 21) * 0.05f;
                float speedY = velocity.Y + Main.rand.Next(-20, 21) * 0.05f;
                Projectile.NewProjectile(source, position, new Vector2(speedX, speedY)
                    , type, damage, knockback, player.whoAmI);
            }
            return false;
        }
        /// <summary>每次实际消耗凝胶时有百分之九十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= 90;
        /// <summary>注册现代替代配方与两个经典分支的四喷汇聚配方。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddTargetVersionRecipe(CalamityRecipeVersion.Classic142);
            AddTargetVersionRecipe(CalamityRecipeVersion.CalRD);
        }
        /// <summary>
        /// 现代分支使用当前灾厄的重命名武器与其月后材料结构。
        /// </summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("WildfireBloom"),
                new("LifeAlloy", 5)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddIngredient(ItemID.LunarBar, 5)
                .AddIngredient(ItemID.FragmentVortex, 5)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 两个经典分支消耗本工程四把底层喷火器、银河奇点和夜明锭。
        /// </summary>
        private void AddTargetVersionRecipe(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials =
            {
                new("GalacticaSingularity", 5)
            };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient<TerraFlameburster>()
                .AddIngredient<Meowthrower>()
                .AddIngredient<MepheticSprayer>()
                .AddIngredient<BrimstoneFlamesprayer>()
                .AddMaterials(items, materials)
                .AddIngredient(ItemID.LunarBar, 5)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
