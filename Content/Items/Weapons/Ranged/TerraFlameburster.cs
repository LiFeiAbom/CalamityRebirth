using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 泰拉焰爆器：消耗凝胶连续喷射绿色火焰，火焰可无限穿透并施加诅咒狱火与着火了。
    /// </summary>
    internal sealed class TerraFlameburster : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用四十三点远程伤害、三帧间隔和十五帧使用动画，并以百分之八十概率节省凝胶。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 68;
            Item.height = 22;
            Item.damage = 78;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 3;
            Item.useAnimation = 15;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3.25f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<Projectiles.Ranged.TerraFireGreen>();
            Item.shootSpeed = 7.5f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ItemRarityID.Yellow, Item.buyPrice(0, 80, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移十像素。</summary>
        public override Vector2? HoldoutOffset() => new(-10f, 0f);
        /// <summary>每次实际消耗凝胶时有百分之八十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= 80;
        /// <summary>注册现代替代配方以及两个经典分支的目标配方。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddTargetVersionRecipe(CalamityRecipeVersion.Classic142);
            AddTargetVersionRecipe(CalamityRecipeVersion.CalRD);
        }
        /// <summary>
        /// 现代分支中该武器已由 Wildfire Bloom 重构，因此采用其对应材料结构。
        /// </summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("LivingShard", 12),
                new("EssenceofSunlight", 5)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.Flamethrower)
                .AddIngredient<Meowthrower>()
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 两个经典分支使用原版火焰喷射器、生命碎片和炽热精华在秘银砧制作。
        /// </summary>
        private void AddTargetVersionRecipe(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials =
            {
                new("LivingShard", 7),
                new("EssenceofCinder", 5)
            };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.Flamethrower)
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
