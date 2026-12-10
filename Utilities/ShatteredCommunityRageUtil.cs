using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Utilities
{
    /// <summary>
    /// 幻灭心元石的跨版本怒气适配器。
    /// 现代版使用原生 shatteredCommunity/RageDamageBoost；CalRD 与 Classic 1.4.2 使用各自的原生怒气字段和界面。
    /// </summary>
    internal static class ShatteredCommunityRageUtil
    {
        /// <summary>现代灾厄内部名。</summary>
        private const string ModernModName = "CalamityMod";
        /// <summary>CalRD 内部名。</summary>
        private const string CalRDModName = "CalRD";
        /// <summary>Classic 1.4.2 内部名。</summary>
        private const string ClassicModName = "CalamityModClassicPreTrailer";
        /// <summary>当前是否加载现代分支。</summary>
        internal static bool ModernLoaded => ModLoader.HasMod(ModernModName);
        /// <summary>当前是否加载 CalRD 且未加载现代分支。</summary>
        internal static bool CalRDLoaded => !ModernLoaded && ModLoader.HasMod(CalRDModName);
        /// <summary>当前是否只加载 Classic 1.4.2。</summary>
        internal static bool ClassicLoaded => !ModernLoaded && !ModLoader.HasMod(CalRDModName)
            && ModLoader.HasMod(ClassicModName);
        /// <summary>现代版把幻灭标记写进原生 Rage 系统，并叠加当前等级伤害。</summary>
        internal static void ApplyModernShatteredState(Player player, int level)
        {
            if (!ModernLoaded)
                return;
            CalamityCompatUtil.TrySetPlayerBool(player, ModernModName, "CalamityPlayer"
                , "shatteredCommunity", true);
            if (CalamityCompatUtil.TryGetPlayerNumber(player, ModernModName, "CalamityPlayer"
                , "RageDamageBoost", out double currentBoost))
            {
                CalamityCompatUtil.TrySetPlayerNumber(player, ModernModName, "CalamityPlayer"
                    , "RageDamageBoost", currentBoost + level * 0.01D);
            }
        }
        /// <summary>读取当前分支怒气模式状态。</summary>
        internal static bool IsRageActive(Player player)
        {
            if (ModernLoaded || CalRDLoaded)
            {
                string modName = ModernLoaded ? ModernModName : CalRDModName;
                return CalamityCompatUtil.TryGetPlayerBool(player, modName, "CalamityPlayer"
                    , "rageModeActive", out bool active) && active;
            }
            if (ClassicLoaded)
            {
                return CalamityCompatUtil.TryGetPlayerBool(player, ClassicModName
                    , "CalamityPlayerPreTrailer", "rageMode", out bool active) && active;
            }
            return false;
        }
        /// <summary>读取当前怒气的零到一比例。</summary>
        internal static float GetRagePercent(Player player)
        {
            if (ModernLoaded || CalRDLoaded)
            {
                string modName = ModernLoaded ? ModernModName : CalRDModName;
                if (!CalamityCompatUtil.TryGetPlayerNumber(player, modName, "CalamityPlayer"
                    , "rage", out double rage)
                    || !CalamityCompatUtil.TryGetPlayerNumber(player, modName, "CalamityPlayer"
                        , "rageMax", out double rageMax) || rageMax <= 0D)
                    return 0f;
                return (float)(rage / rageMax);
            }
            if (ClassicLoaded)
            {
                if (!CalamityCompatUtil.TryGetPlayerNumber(player, ClassicModName
                    , "CalamityPlayerPreTrailer", "stress", out double stress))
                    return 0f;
                return (float)(stress / 10000D);
            }
            return 0f;
        }
        /// <summary>
        /// 给经典分支的原生怒气增加指定比例。
        /// 现代分支已由原生每秒2%逻辑处理，因此不重复写入。
        /// </summary>
        internal static void AddRagePercent(Player player, float percent)
        {
            if (percent <= 0f)
                return;
            if (CalRDLoaded)
            {
                if (CalamityCompatUtil.TryGetPlayerNumber(player, CalRDModName, "CalamityPlayer"
                    , "rage", out double rage)
                    && CalamityCompatUtil.TryGetPlayerNumber(player, CalRDModName
                        , "CalamityPlayer", "rageMax", out double rageMax))
                {
                    CalamityCompatUtil.TrySetPlayerNumber(player, CalRDModName, "CalamityPlayer"
                        , "rage", System.Math.Min(rage + rageMax * percent, rageMax));
                }
            }
            else if (ClassicLoaded)
            {
                if (CalamityCompatUtil.TryGetPlayerNumber(player, ClassicModName
                    , "CalamityPlayerPreTrailer", "stress", out double stress))
                {
                    CalamityCompatUtil.TrySetPlayerNumber(player, ClassicModName
                        , "CalamityPlayerPreTrailer", "stress"
                        , System.Math.Min(stress + 10000D * percent, 10000D));
                }
            }
        }
        /// <summary>给非现代经典分支补充怒气模式等级伤害。</summary>
        internal static float GetClassicRageDamageBonus(int level)
        {
            if (!IsRevengeanceEnabled())
                return 0.35f + level * 0.01f;
            return level * 0.01f;
        }
        /// <summary>判断当前加载分支是否启用复仇模式。</summary>
        internal static bool IsRevengeanceEnabled()
        {
            return CalamityCompatUtil.TryGetCalamityWorldBool("revenge");
        }
    }
}
