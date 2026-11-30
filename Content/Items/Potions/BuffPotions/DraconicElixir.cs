using CalamityRebirth.Content.ModBuffs.Buffs;
using CalamityRebirth.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Potions.BuffPotions
{
    /// <summary>
    /// 龙魂秘药：提供五分钟龙之涌动，并强化本模组古圣金源套装的复苏治疗。
    /// </summary>
    public class DraconicElixir : AgentiaPotionItem
    {
        /// <summary>设置现代显式价格、橙色稀有度和五分钟增益。</summary>
        public override void SetDefaults() => SetAgentiaDefaults(ModContent.BuffType<DraconicSurge>()
            , 18000, ItemRarityID.Orange, Item.buyPrice(0, 2, 0, 0));
        /// <summary>本工程龙魂秘药自身的冷却期间禁止饮用。</summary>
        public override bool CanUseItem(Player player)
            => !player.GetModPlayer<CalamityRebirthPlayer>().IsLocalDraconicSurgeOnCooldown;
        /// <summary>
        /// 注册三个灾厄分支的龙魂碎片或血珠配方。
        /// </summary>
        public override void AddRecipes()
        {
            if (ModLoader.TryGetMod("CalamityMod", out Mod modern)
                && modern.TryFind<ModItem>("YharonSoulFragment", out ModItem modernFragment))
                AddFlowerRecipe(modernFragment.Type);
            if (ModLoader.TryGetMod("CalamityModClassicPreTrailer", out Mod classic)
                && classic.TryFind<ModItem>("HellcasterFragment", out ModItem classicFragment))
                AddFlowerRecipe(classicFragment.Type);
            if (ModLoader.TryGetMod("CalRD", out Mod calRd)
                && calRd.TryFind<ModItem>("HellcasterFragment", out ModItem calRdFragment))
                AddFlowerRecipe(calRdFragment.Type);
            AddBloodOrbRecipe(50);
        }
        /// <summary>使用三花与指定版本的龙魂碎片在炼药桌制作。</summary>
        private void AddFlowerRecipe(int fragmentType)
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.BottledWater);
            recipe.AddIngredient(fragmentType);
            recipe.AddIngredient(ItemID.Daybloom);
            recipe.AddIngredient(ItemID.Moonglow);
            recipe.AddIngredient(ItemID.Fireblossom);
            recipe.AddTile(TileID.AlchemyTable);
            recipe.Register();
        }
    }
}
