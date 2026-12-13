using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.OmegaBlue
{
    /// <summary>蓝色欧米茄三件套的公共尺寸、纯绿稀有度与三版本配方入口。</summary>
    internal abstract class OmegaBlueArmorItem : ModItem
    {
        /// <summary>写入 18×18 判定尺寸、防御、纯绿稀有度和显式购买价。</summary>
        protected void SetArmorDefaults(int defense, int buyPrice)
        {
            Item.width = 18;
            Item.height = 18;
            Item.defense = defense;
            RarityUtil.Apply(Item, ModContent.RarityType<PureGreenRarity>(), buyPrice);
        }
        /// <summary>
        /// 注册现代、经典 1.4.2.101 与 CalRD 三条配方，制作站均为原版远古操纵机。
        /// 现代消耗 ReaperTooth、DepthCells 与 RuinousSoul；
        /// 两个经典分支消耗 ReaperTooth、Lumenite、Tenebris 与 RuinousSoul。
        /// </summary>
        protected void AddOmegaBlueRecipes(int modernReaperTooth, int modernDepthCells, int modernSoul
            , int classicReaperTooth, int classicLumenite, int classicTenebris, int classicSoul)
        {
            AddModernRecipe(modernReaperTooth, modernDepthCells, modernSoul);
            AddClassicRecipe("CalamityModClassicPreTrailer", classicReaperTooth, classicLumenite
                , classicTenebris, classicSoul);
            AddClassicRecipe("CalRD", classicReaperTooth, classicLumenite, classicTenebris, classicSoul);
        }
        /// <summary>现代配方：死神牙、深海细胞与毁灭之魂，在远古操纵机制作。</summary>
        private void AddModernRecipe(int reaperToothCount, int depthCellsCount, int soulCount)
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod mod)
                || !mod.TryFind<ModItem>("ReaperTooth", out ModItem reaperTooth)
                || !mod.TryFind<ModItem>("DepthCells", out ModItem depthCells)
                || !mod.TryFind<ModItem>("RuinousSoul", out ModItem soul))
                return;
            CreateRecipe()
                .AddIngredient(reaperTooth.Type, reaperToothCount)
                .AddIngredient(depthCells.Type, depthCellsCount)
                .AddIngredient(soul.Type, soulCount)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
        /// <summary>经典分支配方：死神牙、夜明石、黑暗物质与毁灭之魂，在远古操纵机制作。</summary>
        private void AddClassicRecipe(string modName, int reaperToothCount, int lumeniteCount
            , int tenebrisCount, int soulCount)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>("ReaperTooth", out ModItem reaperTooth)
                || !mod.TryFind<ModItem>("Lumenite", out ModItem lumenite)
                || !mod.TryFind<ModItem>("Tenebris", out ModItem tenebris)
                || !mod.TryFind<ModItem>("RuinousSoul", out ModItem soul))
                return;
            CreateRecipe()
                .AddIngredient(reaperTooth.Type, reaperToothCount)
                .AddIngredient(lumenite.Type, lumeniteCount)
                .AddIngredient(tenebris.Type, tenebrisCount)
                .AddIngredient(soul.Type, soulCount)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
