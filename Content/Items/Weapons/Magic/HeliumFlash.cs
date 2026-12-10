using CalamityRebirth.Content.Projectiles.Magic;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Helium Flash's direct-fire implementation.
    /// Every successful use launches a volatile starcore; the starcore explodes on any kill
    /// into a 210-pixel fusion blast that repeatedly damages nearby enemies.
    /// The Burnished Auric rarity is applied without holdout charge mechanics.
    /// </summary>
    internal sealed class HeliumFlash : ModItem
    {
        /// <summary>
        /// Fraction of the starcore's damage passed to the spawned fusion blast.
        /// The value keeps the direct-fire damage profile substantially below the starcore's hit.
        /// </summary>
        internal const float ExplosionDamageMultiplier = 0.125f;
        /// <summary>Registers the staff marker and research unlock count.</summary>
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// Uses 2727 damage, 26 mana, a 40-frame use cycle, a direct starcore projectile,
        /// and the Burnished Auric rarity.
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 112;
            Item.height = 112;
            Item.damage = 2727;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 26;
            Item.useTime = 40;
            Item.useAnimation = 40;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 9.5f;
            Item.UseSound = SoundID.Item73;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<VolatileStarcore>();
            Item.shootSpeed = 15f;
            RarityUtil.Apply(Item, ModContent.RarityType<BurnishedAuricRarity>(), Item.buyPrice(2, 40, 0, 0));
        }
        /// <summary>
        /// Registers the complete lower weapon chain recipe for each loaded Calamity variant.
        /// Solar and Nebula fragments are vanilla; Auric Bars and the anvil are weakly resolved.
        /// </summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddClassic142Recipe();
            AddCalRDRecipe();
        }
        /// <summary>Creates the standard recipe with five native Auric Bars at the Cosmic Anvil.</summary>
        private void AddModernRecipe()
        {
            if (!CalamityCompatUtil.TryFindItem("CalamityMod", out ModItem auricBar, "AuricBar")
                || !CalamityCompatUtil.TryFindTile("CalamityMod", out ModTile anvil, "CosmicAnvil"))
                return;
            CreateRecipe()
                .AddIngredient<VenusianTrident>()
                .AddIngredient<CalamitasInferno>()
                .AddIngredient<ForbiddenSun>()
                .AddIngredient(ItemID.FragmentSolar, 20)
                .AddIngredient(ItemID.FragmentNebula, 5)
                .AddIngredient(auricBar.Type, 5)
                .AddTile(anvil.Type)
                .Register();
        }
        /// <summary>
        /// Creates the 1.4.2.101 recipe by expanding every missing Auric Bar into five Auric Ore
        /// and one Hellcaster Fragment, then crafting at Draedon's Forge.
        /// </summary>
        private void AddClassic142Recipe()
        {
            if (!ModLoader.TryGetMod("CalamityModClassicPreTrailer", out Mod classic)
                || !classic.TryFind<ModTile>("DraedonsForge", out ModTile forge))
                return;
            Recipe recipe = CreateRecipe()
                .AddIngredient<VenusianTrident>()
                .AddIngredient<CalamitasInferno>()
                .AddIngredient<ForbiddenSun>()
                .AddIngredient(ItemID.FragmentSolar, 20)
                .AddIngredient(ItemID.FragmentNebula, 5);
            if (!CRUtil.TryAddClassicAuricBar(recipe, 5))
                return;
            recipe.AddTile(forge.Type).Register();
        }
        /// <summary>Creates the CalRD recipe using five native Auric Bars at Draedon's Forge.</summary>
        private void AddCalRDRecipe()
        {
            if (!CalamityCompatUtil.TryFindItem("CalRD", out ModItem auricBar, "AuricBar")
                || !CalamityCompatUtil.TryFindTile("CalRD", out ModTile forge, "DraedonsForge"))
                return;
            CreateRecipe()
                .AddIngredient<VenusianTrident>()
                .AddIngredient<CalamitasInferno>()
                .AddIngredient<ForbiddenSun>()
                .AddIngredient(ItemID.FragmentSolar, 20)
                .AddIngredient(ItemID.FragmentNebula, 5)
                .AddIngredient(auricBar.Type, 5)
                .AddTile(forge.Type)
                .Register();
        }
    }
}
