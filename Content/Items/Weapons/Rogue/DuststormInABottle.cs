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
    /// 瓶中沙尘暴：投出瓶子并在消失处释放沙尘云，潜行攻击会生成数量翻倍且更持久的潜行沙尘云。
    /// </summary>
    internal sealed class DuststormInABottle : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用用户指定的一百一十点盗贼伤害、二十五帧周期、击退五与弹速十二。
        /// 经济按现代 1.4.4 取青柠色、四十五金。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 24;
            Item.damage = 110;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 25;
            Item.useTime = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item106;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<DuststormInABottleProj>();
            Item.shootSpeed = 12f;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 45, 0, 0));
        }
        /// <summary>
        /// 满足潜行条件时以相同速度生成并标记潜行投掷物；普通投掷沿用默认单发流程。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Projectile projectile = Projectile.NewProjectileDirect(source, position
                , velocity, type, damage, Item.knockBack, player.whoAmI);
            DamageUtil.MarkStealthStrike(projectile);
            return false;
        }
        /// <summary>注册 CalRD/Classic 的圣水沙尘瓶配方与 Modern 1.4.4 的柠檬手雷配方。</summary>
        public override void AddRecipes()
        {
            AddClassicRecipe(CalamityRecipeVersion.CalRD);
            AddClassicRecipe(CalamityRecipeVersion.Classic142);
            AddModernRecipe();
        }
        /// <summary>两个经典分支使用圣水、大鳞片和原版沙尘暴瓶在秘银砧制作。</summary>
        private void AddClassicRecipe(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials =
            {
                new("GrandScale")
            };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.HolyWater, 20)
                .AddIngredient(ItemID.SandstorminaBottle)
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>Modern 1.4.4 使用柠檬手雷、远古布匹和大鳞片。</summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("LemonNade"),
                new("GrandScale")
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.AncientCloth, 2)
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
