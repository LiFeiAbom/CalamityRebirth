using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 巨齿鲨：按 Public 1.3 口径在普通子弹与射手鱼水柱之间交替射出。
    /// 武器本身高速自动开火，水柱复用同版本的 ArcherfishShot，不包含后续水环或追踪火箭。
    /// </summary>
    internal sealed class Megalodon : ModItem
    {
        /// <summary>
        /// 1.3 的射出节拍状态。零和偶数阶段发射水柱，一阶段发射实体子弹，超过二后回到子弹阶段。
        /// </summary>
        private int shotType;
        /// <summary>武器作为唯一装备只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用三十四点远程伤害、六帧使用间隔、二点五击退和十六弹速；
        /// 物品判定框保持七十二乘三十二，贴图本体为七十八乘三十四；经济采用现代青柠色与四十五金售价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 72;
            Item.height = 32;
            Item.damage = 34;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 6;
            Item.useAnimation = 6;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 16f;
            Item.useAmmo = AmmoID.Bullet;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 45, 0, 0));
        }
        /// <summary>枪体贴图相对默认持握位置向左五像素。</summary>
        public override Vector2? HoldoutOffset() => new Vector2(-5f, 0f);
        /// <summary>
        /// 每发水平与垂直速度分别加入 -0.5 到 0.5 的随机散布。
        /// 状态一发射当前子弹，其余阶段发射 ArcherfishShot；状态超过二时在下一发重置为子弹。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            float speedX = velocity.X + Main.rand.Next(-10, 11) * 0.05f;
            float speedY = velocity.Y + Main.rand.Next(-10, 11) * 0.05f;
            if (shotType > 2)
                shotType = 1;
            int projectileType = shotType == 1
                ? type : ModContent.ProjectileType<ArcherfishShot>();
            Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY
                , projectileType, damage, knockback, player.whoAmI);
            shotType++;
            return false;
        }
        /// <summary>状态二的水柱射出不会消耗弹药，形成 1.3 的交替免费水柱节拍。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player) => shotType != 2;
        /// <summary>遍历三个灾厄版本并分别注册当前分支可用的配方。</summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
                AddRecipeForVersion(version);
        }
        /// <summary>
        /// 按指定灾厄版本解析材料并注册配方。
        /// 现代版把 Lumenite、Tenebris 映射为 Lumenyl、PlantyMush，两个经典版本保留原名。
        /// </summary>
        /// <param name="version">当前适配的灾厄版本。</param>
        private void AddRecipeForVersion(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials = RecipeUtil.IsModern(version)
                ? new[]
                {
                    new RecipeMaterial("DepthCells", 10),
                    new RecipeMaterial("Lumenyl", 10),
                    new RecipeMaterial("PlantyMush", 5)
                }
                : new[]
                {
                    new RecipeMaterial("DepthCells", 10),
                    new RecipeMaterial("Lumenite", 10),
                    new RecipeMaterial("Tenebris", 5)
                };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.Megashark)
                .AddIngredient<Archerfish>()
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
