using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 哈雷狱火：消耗凝胶发射大尺寸、高暴击的彗星，命中施加夜魇减益。
    /// </summary>
    internal sealed class HalleysInferno : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用一千六百六十六点远程伤害、额外二十点暴击、三十帧使用周期和百分之五十省弹概率。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 84;
            Item.height = 34;
            Item.damage = 1666;
            Item.crit += 20;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<HalleysComet>();
            Item.shootSpeed = 14.6f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ModContent.RarityType<PureGreenRarity>()
                , Item.buyPrice(1, 75, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移十五像素。</summary>
        public override Vector2? HoldoutOffset() => new(-15f, 0f);
        /// <summary>每次实际消耗凝胶时有百分之五十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= 50;
        /// <summary>注册现代材料配方和两个经典分支的目标配方。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddTargetVersionRecipe(CalamityRecipeVersion.Classic142);
            AddTargetVersionRecipe(CalamityRecipeVersion.CalRD);
        }
        /// <summary>
        /// 现代分支使用精灵熔炉、流明晶、毁灭之魂和奇异残骸。
        /// </summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("Lumenyl", 8),
                new("RuinousSoul", 4),
                new("ExodiumCluster", 20)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.ElfMelter)
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 两个经典分支使用狙击镜、流明石、毁灭之魂和奇异残骸在远古操纵机制作。
        /// </summary>
        private void AddTargetVersionRecipe(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials =
            {
                new("Lumenite", 6),
                new("RuinousSoul", 4),
                new("ExodiumClusterOre", 12)
            };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.SniperScope)
                .AddMaterials(items, materials)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
