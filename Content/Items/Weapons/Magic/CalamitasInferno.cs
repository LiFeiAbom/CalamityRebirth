using CalamityRebirth.Content.Projectiles.Magic;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Magic
{
    /// <summary>
    /// Lashes of Chaos' direct-fire projectile behavior.
    /// The old item fires a piercing brimstone fireball that detonates into a repeated-hit blast.
    /// It remains a Calamitas weapon drop rather than gaining an invented crafting recipe.
    /// </summary>
    internal sealed class CalamitasInferno : ModItem
    {
        /// <summary>Registers the research unlock count while retaining the compatible class identity.</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// Applies the specified damage, mana, use speed, price, projectile speed,
        /// and Lime rarity.
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 30;
            Item.damage = 65;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 20;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 7.5f;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<BrimstoneHellfireballFriendly>();
            Item.shootSpeed = 9f;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 60, 0, 0));
        }
    }
}
