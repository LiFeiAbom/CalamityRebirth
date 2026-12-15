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
    /// 海沫炸弹：投出受重力影响的炸弹，爆炸后生成会逐渐翻倍伤害的海沫泡。
    /// </summary>
    internal sealed class SeafoamBomb : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用十二点盗贼伤害、二十五帧周期、击退与弹速各八点；物品本体不参与挥动绘制。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 26;
            Item.height = 44;
            Item.damage = 12;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 25;
            Item.useTime = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SeafoamBombProj>();
            Item.shootSpeed = 8f;
            RarityUtil.Apply(Item, ItemRarityID.Green, Item.buyPrice(0, 2, 0, 0));
        }
        /// <summary>
        /// 满足潜行条件时以四分之三加速投掷并标记潜行弹幕；普通投掷继续走默认生成流程。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Projectile projectile = Projectile.NewProjectileDirect(source, position
                , new Vector2(velocity.X + velocity.X / 3f, velocity.Y + velocity.Y / 3f)
                , type, damage, Item.knockBack, player.whoAmI);
            DamageUtil.MarkStealthStrike(projectile);
            return false;
        }
        /// <summary>现代 1.4.4 增加珍珠碎片；两个经典分支只消耗炸弹与海棱晶。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddClassicRecipe(CalamityRecipeVersion.Classic142);
            AddClassicRecipe(CalamityRecipeVersion.CalRD);
        }
        /// <summary>注册现代 1.4.4 配方。</summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("SeaPrism", 10),
                new("PearlShard")
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.Bomb, 25)
                .AddMaterials(items, materials)
                .AddTile(TileID.Anvils)
                .Register();
        }
        /// <summary>注册指定经典分支的炸弹与海棱晶配方。</summary>
        private void AddClassicRecipe(CalamityRecipeVersion version)
        {
            RecipeMaterial[] materials =
            {
                new("SeaPrism", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.Bomb, 25)
                .AddMaterials(items, materials)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
