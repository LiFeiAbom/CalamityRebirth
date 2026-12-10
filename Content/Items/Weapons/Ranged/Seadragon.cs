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
    /// 海龙：按 Classic 1.4.2.101 的战斗口径高速发射当前子弹，并有概率追加一枚追踪火箭。
    /// 经济项采用现代 Turquoise 稀有度与 1 铂金 50 金售价，不采用 Classic 的 Pure Green 经济档。
    /// </summary>
    internal sealed class Seadragon : ModItem
    {
        /// <summary>每次发射追加追踪火箭的概率分母，即每次独立判定约为百分之十。</summary>
        private const int RocketChanceDenominator = 10;
        /// <summary>普通弹药消耗前的省弹判定分母，低于一半时跳过消耗。</summary>
        private const int AmmoSaveNumerator = 50;
        /// <summary>武器作为唯一装备只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用一百一十点远程伤害、五帧使用间隔、二点五击退和十六弹速；
        /// 物品判定框保持七十八乘二十六，现代经济采用 Turquoise 与一铂金五十金。
        /// </summary>
        public override void SetDefaults()
        {
            Item.damage = 110;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 78;
            Item.height = 26;
            Item.useTime = 5;
            Item.useAnimation = 5;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.5f;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.shoot = ProjectileID.PurificationPowder;
            Item.shootSpeed = 16f;
            Item.useAmmo = AmmoID.Bullet;
            RarityUtil.Apply(Item, ModContent.RarityType<TurquoiseRarity>()
                , Item.buyPrice(1, 50, 0, 0));
        }
        /// <summary>枪体贴图相对默认持握位置向左十像素。</summary>
        public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);
        /// <summary>
        /// 每发水平与垂直速度分别加入 -0.5 到 0.5 的随机散布；
        /// 十次独立判定命中一次时，再以两倍面板伤害生成追踪火箭。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            float speedX = velocity.X + Main.rand.Next(-10, 11) * 0.05f;
            float speedY = velocity.Y + Main.rand.Next(-10, 11) * 0.05f;
            Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY
                , type, damage, knockback, player.whoAmI);
            if (Main.rand.Next(RocketChanceDenominator) == 0)
            {
                Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY
                    , ModContent.ProjectileType<SeaDragonRocket>(), damage * 2, knockback
                    , player.whoAmI);
            }
            return false;
        }
        /// <summary>每次消耗弹药前有百分之五十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= AmmoSaveNumerator;
        /// <summary>遍历三个灾厄版本并分别注册当前分支可用的配方。</summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
                AddRecipeForVersion(version);
        }
        /// <summary>
        /// 按指定灾厄版本解析材料并注册配方。
        /// 现代版使用 Necroplasm、SeaPrism 与 ArmoredShell，两个经典版本使用 Phantoplasm 和深渊阶梯材料。
        /// </summary>
        /// <param name="version">当前适配的灾厄版本。</param>
        private void AddRecipeForVersion(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials = RecipeUtil.IsModern(version)
                ? new[]
                {
                    new RecipeMaterial("Necroplasm", 9),
                    new RecipeMaterial("SeaPrism", 10),
                    new RecipeMaterial("ArmoredShell", 3)
                }
                : new[]
                {
                    new RecipeMaterial("Phantoplasm", 9),
                    new RecipeMaterial("ArmoredShell", 3),
                    new RecipeMaterial("DepthCells", 15),
                    new RecipeMaterial("Lumenite", 15),
                    new RecipeMaterial("Tenebris", 5)
                };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient<Megalodon>()
                .AddMaterials(items, materials)
                .AddTile(RecipeUtil.IsModern(version)
                    ? TileID.MythrilAnvil : TileID.LunarCraftingStation)
                .Register();
        }
    }
}
