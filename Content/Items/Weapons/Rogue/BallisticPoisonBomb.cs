using CalamityRebirth.Content.Projectiles.Rogue;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// 弹道毒弹：投出粘附炸弹，爆炸后生成毒刺与持续毒云；潜行攻击一次扇形投出三枚。
    /// </summary>
    internal sealed class BallisticPoisonBomb : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用五十点盗贼伤害、二十六帧周期、击退六点五与弹速十二点。
        /// 经济按现代 1.4.4 取青柠色、四十五金。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 38;
            Item.damage = 50;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 26;
            Item.useTime = 26;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<BallisticPoisonBombProj>();
            Item.shootSpeed = 12f;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 45, 0, 0));
        }
        /// <summary>
        /// 潜行攻击按五度起始角、逐步递减的散布连续生成三枚并逐枚标记；普通投掷沿用默认单发。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            float spread = 5f;
            for (int index = 0; index < 3; index++)
            {
                Vector2 perturbedVelocity = new Vector2(
                    velocity.X + Main.rand.Next(-3, 4)
                    , velocity.Y + Main.rand.Next(-3, 4))
                    .RotatedBy(MathHelper.ToRadians(spread));
                Projectile projectile = Projectile.NewProjectileDirect(source, position
                    , perturbedVelocity, type, damage, Item.knockBack, player.whoAmI);
                DamageUtil.MarkStealthStrike(projectile);
                spread -= Main.rand.Next(2, 6);
            }
            return false;
        }
        /// <summary>分别注册 CalRD、现代 1.4.4 与经典 1.4.2.101 的配方结构。</summary>
        public override void AddRecipes()
        {
            AddCalRDRecipe();
            AddModernRecipe();
            AddClassic142Recipe();
        }
        /// <summary>CalRD 1.4.5.7 消耗本工程海沫炸弹、深渊细胞、硫磺沙与暗影碎块。</summary>
        private void AddCalRDRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("DepthCells", 10),
                new("SulphurousSand", 20),
                new("Tenebris", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.CalRD
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient<SeafoamBomb>()
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>Modern 1.4.4 使用硫磺沙×10、虚空石×10 与深渊细胞×20。</summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("SulphurousSand", 10),
                new("Voidstone", 10),
                new("DepthCells", 20)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient<SeafoamBomb>()
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>Classic 1.4.2.101 不消耗海沫炸弹，只消耗三种原生材料。</summary>
        private void AddClassic142Recipe()
        {
            RecipeMaterial[] materials =
            {
                new("DepthCells", 10),
                new("SulphurousSand", 20),
                new("Tenebris", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Classic142
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
