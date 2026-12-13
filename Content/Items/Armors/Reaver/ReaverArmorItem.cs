using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>
    /// 掠夺者遗产护甲的公共默认值、环境能力与三版本配方入口。
    /// 七件装备统一使用淡绿色稀有度、48 金购买价和单次研究解锁。
    /// </summary>
    internal abstract class ReaverArmorItem : ModItem
    {
        /// <summary>设置物品只研究一次即可解锁复制。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>写入物品尺寸、防御、淡绿色稀有度和 48 金售价。</summary>
        protected void SetArmorDefaults(int width, int height, int defense)
        {
            Item.width = width;
            Item.height = height;
            Item.defense = defense;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 48, 0, 0));
        }
        /// <summary>五顶头部共用的液体穿行能力。</summary>
        protected static void ApplyHeadProtection(Player player)
        {
            player.ignoreWater = true;
        }
        /// <summary>
        /// 分别注册现代、经典 1.4.2.101 与 CalRD 的配方。
        /// 现代使用原生常青锭，经典两版使用对应版本的原生德雷登锭。
        /// </summary>
        protected void AddReaverArmorRecipes(int barCount, int sporeCount, int essenceCount)
        {
            AddRecipeVersion("CalamityMod", "PerennialBar", barCount, sporeCount, essenceCount);
            AddRecipeVersion("CalamityModClassicPreTrailer", "DraedonBar", barCount, sporeCount, essenceCount);
            AddRecipeVersion("CalRD", "DraedonBar", barCount, sporeCount, essenceCount);
        }
        /// <summary>弱依赖查找指定灾厄分支的材料并在秘银砧注册一条配方。</summary>
        private void AddRecipeVersion(string modName, string barName, int barCount
            , int sporeCount, int essenceCount)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>(barName, out ModItem bar)
                || !mod.TryFind<ModItem>("EssenceofEleum", out ModItem essence))
                return;
            CreateRecipe()
                .AddIngredient(bar.Type, barCount)
                .AddIngredient(ItemID.JungleSpores, sporeCount)
                .AddIngredient(essence.Type, essenceCount)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
