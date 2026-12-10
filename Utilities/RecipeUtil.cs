using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Utilities
{
    /// <summary>当前工程明确适配的三个灾厄版本。</summary>
    internal enum CalamityRecipeVersion
    {
        /// <summary>现代 CalamityMod。</summary>
        Modern,
        /// <summary>经典 1.4.2.101。</summary>
        Classic142,
        /// <summary>经典 1.4.5.7。</summary>
        CalRD
    }
    /// <summary>一条需要从灾厄版本中解析的配方材料。</summary>
    /// <param name="Name">灾厄原生物品的内部名称。</param>
    /// <param name="Stack">配方消耗数量。</param>
    internal readonly record struct RecipeMaterial(string Name, int Stack = 1);
    /// <summary>
    /// 收拢三版本灾厄配方的材料查询、制作站选择和材料追加流程。
    /// 物品类只描述各版本使用的名称与数量，不再重复编写弱依赖查询样板。
    /// </summary>
    internal static class RecipeUtil
    {
        /// <summary>内部固定版本顺序，不向调用方暴露可变数组。</summary>
        private static readonly CalamityRecipeVersion[] AllCalamityVersions =
        {
            CalamityRecipeVersion.Modern,
            CalamityRecipeVersion.Classic142,
            CalamityRecipeVersion.CalRD
        };
        /// <summary>按固定顺序遍历当前支持的全部灾厄版本。</summary>
        internal static IReadOnlyList<CalamityRecipeVersion> SupportedCalamityVersions
            => AllCalamityVersions;
        /// <summary>取得指定灾厄版本对应的内部模组名。</summary>
        /// <param name="version">目标灾厄版本。</param>
        /// <returns>用于弱依赖查询的内部模组名。</returns>
        internal static string GetModName(CalamityRecipeVersion version) => version switch
        {
            CalamityRecipeVersion.Modern => "CalamityMod",
            CalamityRecipeVersion.Classic142 => "CalamityModClassicPreTrailer",
            CalamityRecipeVersion.CalRD => "CalRD",
            _ => throw new ArgumentOutOfRangeException(nameof(version))
        };
        /// <summary>判断指定版本是否为现代灾厄。</summary>
        /// <param name="version">待判断版本。</param>
        /// <returns>现代版本返回 true。</returns>
        internal static bool IsModern(CalamityRecipeVersion version)
            => version == CalamityRecipeVersion.Modern;
        /// <summary>
        /// 按声明顺序解析指定版本的灾厄原生物品。
        /// 任一物品缺失时返回 false，避免注册出缺少材料的残缺配方。
        /// </summary>
        /// <param name="version">目标灾厄版本。</param>
        /// <param name="items">成功时按声明顺序返回的物品实例。</param>
        /// <param name="materials">需要解析的材料名称与数量。</param>
        /// <returns>全部物品均成功解析时返回 true。</returns>
        internal static bool TryResolveMaterials(CalamityRecipeVersion version, out ModItem[] items
            , params RecipeMaterial[] materials)
        {
            string modName = GetModName(version);
            ModItem[] resolved = new ModItem[materials.Length];
            for (int index = 0; index < materials.Length; index++)
            {
                if (materials[index].Stack <= 0)
                {
                    items = Array.Empty<ModItem>();
                    return false;
                }
                if (!CalamityCompatUtil.TryFindItem(modName, out resolved[index], materials[index].Name))
                {
                    items = Array.Empty<ModItem>();
                    return false;
                }
            }
            items = resolved;
            return true;
        }
        /// <summary>
        /// 将已解析材料和其数量依次加入配方。
        /// 两个数组由 <see cref="TryResolveMaterials"/> 保证索引与长度一致。
        /// </summary>
        /// <param name="recipe">正在构建的配方。</param>
        /// <param name="items">已解析的灾厄原生物品。</param>
        /// <param name="materials">与物品顺序一致的材料声明。</param>
        /// <returns>当前配方，便于继续链式配置。</returns>
        internal static Recipe AddMaterials(this Recipe recipe, IReadOnlyList<ModItem> items
            , IReadOnlyList<RecipeMaterial> materials)
        {
            if (items.Count != materials.Count)
                throw new ArgumentException("Recipe material metadata count does not match resolved item count."
                    , nameof(materials));
            for (int index = 0; index < items.Count; index++)
                recipe.AddIngredient(items[index].Type, materials[index].Stack);
            return recipe;
        }
        /// <summary>
        /// 查找指定版本的终局制作站。
        /// 三个版本均优先使用嘉登熔炉；仅现代版接口缺失时才回退宇宙砧。
        /// </summary>
        /// <param name="version">目标灾厄版本。</param>
        /// <param name="tile">成功时返回的制作站。</param>
        /// <returns>找到任一兼容制作站时返回 true。</returns>
        internal static bool TryResolveEndgameForge(CalamityRecipeVersion version, out ModTile tile)
        {
            string modName = GetModName(version);
            if (CalamityCompatUtil.TryFindTile(modName, out tile, "DraedonsForge"))
                return true;
            return IsModern(version)
                && CalamityCompatUtil.TryFindTile(modName, out tile, "CosmicAnvil");
        }
    }
}
