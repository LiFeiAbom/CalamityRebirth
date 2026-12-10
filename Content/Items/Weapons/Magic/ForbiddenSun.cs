using CalamityRebirth.Content.Projectiles.Magic;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Forbidden Sun's direct-fire fireball implementation.
    /// The projectile expires on water, burns targets, and creates a long-lived radial explosion.
    /// </summary>
    internal sealed class ForbiddenSun : ModItem
    {
        /// <summary>Registers the research unlock count.</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// Applies the specified combat values and price with the Yellow rarity.
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;
            Item.damage = 80;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 33;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7f;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<ForbiddenSunProjectile>();
            Item.shootSpeed = 9f;
            RarityUtil.Apply(Item, ItemRarityID.Yellow, Item.buyPrice(0, 80, 0, 0));
        }
        /// <summary>
        /// Registers the recipe using six Scoria or Cruptix Bars.
        /// </summary>
        public override void AddRecipes()
        {
            AddRecipeForCalamityVariant("CalamityMod");
            AddRecipeForCalamityVariant("CalamityModClassicPreTrailer");
            AddRecipeForCalamityVariant("CalRD");
        }
        /// <summary>Creates the recipe branch when the variant exposes either bar name.</summary>
        /// <param name="modName">Internal name of the Calamity variant to query.</param>
        private void AddRecipeForCalamityVariant(string modName)
        {
            if (!CalamityCompatUtil.TryFindItem(modName, out ModItem bar, "ScoriaBar", "CruptixBar"))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.SpellTome)
                .AddIngredient(bar.Type, 6)
                .AddTile(TileID.Bookcases)
                .Register();
        }
    }
}
