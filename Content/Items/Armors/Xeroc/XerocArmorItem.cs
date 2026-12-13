using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Xeroc
{
    /// <summary>克希洛克 1.2 三件套的公共尺寸、经济与三版本配方入口。</summary>
    internal abstract class XerocArmorItem : ModItem
    {
        /// <summary>每件装备只研究一次即可解锁复制。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>写入 18×18 判定、青色稀有度和指定的精确购买价。</summary>
        protected void SetArmorDefaults(int defense, int buyPrice)
        {
            Item.width = 18;
            Item.height = 18;
            Item.defense = defense;
            RarityUtil.Apply(Item, ItemRarityID.Cyan, buyPrice);
        }
        /// <summary>注册现代、经典 1.4.2.101 与 CalRD 的三版本配方。</summary>
        protected void AddXerocRecipes(int barCount)
        {
            AddRecipeVersion("CalamityMod", "MeldConstruct", barCount);
            AddRecipeVersion("CalamityModClassicPreTrailer", "MeldiateBar", barCount);
            AddRecipeVersion("CalRD", "MeldiateBar", barCount);
        }
        /// <summary>弱依赖查找指定分支的融合材料并在远古操纵机注册配方。</summary>
        private void AddRecipeVersion(string modName, string barName, int barCount)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>(barName, out ModItem bar))
                return;
            CreateRecipe()
                .AddIngredient(bar.Type, barCount)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
