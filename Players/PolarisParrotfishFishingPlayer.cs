using CalamityRebirth.Content.Items.Weapons.Ranged;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CalamityRebirth.Players
{
    /// <summary>
    /// 北辰鹦哥鱼的星辉渔获入口。
    /// 已安装灾厄时优先把原生同名渔获替换为本工程版本；无原生同名结果时保留 1.3 的 3% 兜底概率。
    /// </summary>
    internal sealed class PolarisParrotfishFishingPlayer : ModPlayer
    {
        /// <summary>1.3 版本星辉水域成功渔获中的固定获取概率分母。</summary>
        private const int FallbackChanceDenominator = 100;
        /// <summary>1.3 版本固定获取概率的分子。</summary>
        private const int FallbackChanceNumerator = 3;
        /// <summary>
        /// 仅在玩家处于星辉感染时处理。原生同名物品出现时直接替换；
        /// 若当前钩子收到空结果，则按旧版 3% 概率生成本工程版本。
        /// </summary>
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn
            , ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (!CalamityCompatUtil.IsInAstralInfection(Player))
                return;
            int localType = ModContent.ItemType<PolarisParrotfish>();
            if (IsNativePolaris(itemDrop, "CalamityMod")
                || IsNativePolaris(itemDrop, "CalamityModClassicPreTrailer")
                || IsNativePolaris(itemDrop, "CalRD"))
            {
                itemDrop = localType;
                return;
            }
            if (itemDrop == 0 && Main.rand.Next(FallbackChanceDenominator) < FallbackChanceNumerator)
                itemDrop = localType;
        }
        /// <summary>检查当前渔获是否为指定灾厄分支的原生北辰鹦哥鱼。</summary>
        private static bool IsNativePolaris(int itemType, string modName)
        {
            return ModLoader.TryGetMod(modName, out Mod mod)
                && mod.TryFind<ModItem>("PolarisParrotfish", out ModItem native)
                && native.Type == itemType;
        }
    }
}
