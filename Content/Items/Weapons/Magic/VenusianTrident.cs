using CalamityRebirth.Content.Projectiles.Magic;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Venusian Trident's direct-fire magic behavior: an infernal bolt
    /// that explodes into a persistent fire field and several bouncing cinders.
    /// The Pure Green rarity is paired with the specified damage, mana, speed, and recipe values.
    /// </summary>
    internal sealed class VenusianTrident : ModItem
    {
        /// <summary>Base damage used to create the bolt and all inherited explosions.</summary>
        private const int BaseDamage = 108;
        /// <summary>Registers the staff visual marker and research unlock count.</summary>
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// Applies the specified combat panel, price, and Pure Green rarity.
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 70;
            Item.height = 68;
            Item.damage = BaseDamage;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 9f;
            Item.UseSound = SoundID.Item45;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<VenusianBolt>();
            Item.shootSpeed = 19f;
            RarityUtil.Apply(Item, ModContent.RarityType<PureGreenRarity>(), Item.buyPrice(1, 40, 0, 0));
        }
        /// <summary>Moves the staff origin to the animated trident tip.</summary>
        public override Vector2? HoldoutOrigin() => new Vector2(15f, 15f);
        /// <summary>
        /// Registers the Ancient Manipulator recipe for each loaded Calamity branch.
        /// Ruinous Soul and Twisting Nether are resolved by name so no hard dependency is required.
        /// </summary>
        public override void AddRecipes()
        {
            AddRecipeForCalamityVariant("CalamityMod");
            AddRecipeForCalamityVariant("CalamityModClassicPreTrailer");
            AddRecipeForCalamityVariant("CalRD");
        }
        /// <summary>Creates one recipe branch when both native progression materials are present.</summary>
        /// <param name="modName">Internal name of the Calamity variant to query.</param>
        private void AddRecipeForCalamityVariant(string modName)
        {
            if (!CalamityCompatUtil.TryFindItem(modName, out ModItem ruinousSoul, "RuinousSoul")
                || !CalamityCompatUtil.TryFindItem(modName, out ModItem twistingNether, "TwistingNether"))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.InfernoFork)
                .AddIngredient(ruinousSoul.Type, 2)
                .AddIngredient(twistingNether.Type)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
