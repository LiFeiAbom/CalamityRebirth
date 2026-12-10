using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Accessories.Combat
{
    /// <summary>
    /// 归一心元石 / The Community：随当前灾厄分支的世界首领进度线性成长的综合饰品。
    /// 三个分支统一使用以石巨人为起点的 16 个里程碑，并通过内容名、反射世界状态和缺失安全回退实现软依赖。
    /// </summary>
    internal sealed class TheCommunity : ModItem
    {
        /// <summary>最低档的通用百分比属性。</summary>
        internal const float InitialPercentBonus = 0.03f;
        /// <summary>最高档的通用百分比属性。</summary>
        internal const float MaximumPercentBonus = 0.20f;
        /// <summary>最低档的固定防御值。</summary>
        internal const int InitialDefense = 3;
        /// <summary>最高档的固定防御值。</summary>
        internal const int MaximumDefense = 20;
        /// <summary>最低档的飞行时间加成。</summary>
        internal const float InitialFlightBonus = 0.10f;
        /// <summary>最高档的飞行时间加成。</summary>
        internal const float MaximumFlightBonus = 0.35f;
        /// <summary>最低档的每秒生命再生。</summary>
        internal const int InitialLifeRegen = 1;
        /// <summary>最高档的每秒生命再生。</summary>
        internal const int MaximumLifeRegen = 5;
        /// <summary>最低档的每秒魔力再生。</summary>
        internal const int InitialManaRegen = 1;
        /// <summary>最高档的每秒魔力再生。</summary>
        internal const int MaximumManaRegen = 5;
        /// <summary>最高档额外提供的召唤栏数量。</summary>
        internal const int MaximumTierMinionBonus = 2;
        /// <summary>三个分支统一使用十六个里程碑节点。</summary>
        private const int ProgressNodeCount = 16;
        /// <summary>同一帧内复用进度查询，下一帧即可反映新的世界状态。</summary>
        private const uint ProgressCacheFrames = 1;
        /// <summary>最近一次写入进度缓存的游戏帧。</summary>
        private static uint cachedProgressFrame;
        /// <summary>缓存的分支编号，用于世界或模组切换后立即失效。</summary>
        private static int cachedBranch = -1;
        /// <summary>缓存的已完成节点数。</summary>
        private static int cachedCompletedNodes;
        /// <summary>缓存的节点总数。</summary>
        private static int cachedTotalNodes;
        /// <summary>缓存的十六节点完成位图，最低位对应第一个节点。</summary>
        private static int cachedProgressMask;
        /// <summary>注册十帧纵向灵魂动画、研究数量与灵魂绘制标记。</summary>
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(5, 10));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用现代版 34×64 动画贴图尺寸与黄绿色底档稀有度。
        /// 现代分支价格为四十五金，经典两个分支保留六十金价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 64;
            int value = HasModernBranch() ? Item.buyPrice(0, 45, 0, 0)
                : Item.buyPrice(0, 60, 0, 0);
            RarityUtil.Apply(Item, ItemRarityID.Lime, value);
            Item.accessory = true;
        }
        /// <summary>只点亮本帧饰品标记，全部数值由玩家结算类统一应用。</summary>
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().theCommunity = true;
            float progress = GetProgress();
            float percent = GetPercentBonus(progress);
            player.statLifeMax2 += (int)(player.statLifeMax * percent);
        }
        /// <summary>归一心元石与幻灭心元石双向互斥，防止最高档固定面板重复叠加。</summary>
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem
            , Player player) => incomingItem.type != ModContent.ItemType<ShatteredCommunity>();
        /// <summary>
        /// 返回零到一的成长比例；三个分支共用十六节点固定进度线。
        /// 未安装任何支持分支时沿用现代节点，使普通原版进度仍可独立成长。
        /// </summary>
        internal static float GetProgress()
        {
            (int completed, int total) = GetProgressCounts();
            if (total <= 0)
                return 0f;
            return MathHelper.Clamp(completed / (float)total, 0f, 1f);
        }
        /// <summary>返回缓存后的已完成节点数与节点总数。</summary>
        internal static (int Completed, int Total) GetProgressCounts()
        {
            int branch = GetActiveBranch();
            if (branch == cachedBranch
                && Main.GameUpdateCount - cachedProgressFrame < ProgressCacheFrames)
                return (cachedCompletedNodes, cachedTotalNodes);
            cachedProgressMask = GetProgressMask();
            cachedCompletedNodes = CountSetBits(cachedProgressMask);
            cachedTotalNodes = ProgressNodeCount;
            cachedBranch = branch;
            cachedProgressFrame = Main.GameUpdateCount;
            return (cachedCompletedNodes, cachedTotalNodes);
        }
        /// <summary>返回当前成长比例对应的通用百分比属性。</summary>
        internal static float GetPercentBonus(float progress) => MathHelper.Lerp(
            InitialPercentBonus, MaximumPercentBonus, MathHelper.Clamp(progress, 0f, 1f));
        /// <summary>返回当前成长比例对应的固定防御值。</summary>
        internal static int GetDefenseBonus(float progress) => (int)MathHelper.Lerp(
            InitialDefense, MaximumDefense, MathHelper.Clamp(progress, 0f, 1f));
        /// <summary>返回当前成长比例对应的飞行时间加成。</summary>
        internal static float GetFlightBonus(float progress) => MathHelper.Lerp(
            InitialFlightBonus, MaximumFlightBonus, MathHelper.Clamp(progress, 0f, 1f));
        /// <summary>返回当前成长比例对应的整数生命再生值。</summary>
        internal static int GetLifeRegenBonus(float progress) => (int)MathHelper.Lerp(
            InitialLifeRegen, MaximumLifeRegen, MathHelper.Clamp(progress, 0f, 1f));
        /// <summary>返回当前成长比例对应的整数魔力再生值。</summary>
        internal static int GetManaRegenBonus(float progress) => (int)MathHelper.Lerp(
            InitialManaRegen, MaximumManaRegen, MathHelper.Clamp(progress, 0f, 1f));
        /// <summary>
        /// 判断是否满足最终档召唤栏奖励。
        /// 现代分支击败星流巨械或至尊灾厄任一即可；两个经典分支只要求至尊灾厄。
        /// </summary>
        internal static bool HasMaximumTierMinionBonus()
        {
            if (HasModernBranch())
            {
                return CalamityCompatUtil.IsExoMechsDowned()
                    || CalamityCompatUtil.IsSupremeCalamitasDowned();
            }
            return CalamityCompatUtil.IsSupremeCalamitasDowned();
        }
        /// <summary>生成包含当前属性、节点进度与最终档奖励的完整说明。</summary>
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            float progress = GetProgress();
            (int completed, int total) = GetProgressCounts();
            float percent = GetPercentBonus(progress);
            int defense = GetDefenseBonus(progress);
            int lifeRegen = GetLifeRegenBonus(progress);
            int manaRegen = GetManaRegenBonus(progress);
            float flight = GetFlightBonus(progress);
            string stats = Language.GetText("Mods.CalamityRebirth.Items.TheCommunity.StatsList").Format(
                FormatPercent(percent),
                FormatPercent(percent),
                FormatPercent(percent),
                FormatPercent(percent),
                FormatPercent(percent),
                defense,
                FormatPercent(percent),
                FormatPercent(percent),
                FormatPercent(flight),
                lifeRegen,
                manaRegen,
                FormatPercent(percent));
            string progressText = BuildProgressText(cachedProgressMask, completed, total);
            string bonusKey = HasMaximumTierMinionBonus()
                ? "Mods.CalamityRebirth.Items.TheCommunity.MaximumTierBonusUnlocked"
                : HasModernBranch()
                    ? "Mods.CalamityRebirth.Items.TheCommunity.MaximumTierBonusModern"
                    : "Mods.CalamityRebirth.Items.TheCommunity.MaximumTierBonusClassic";
            string bonus = Language.GetTextValue(bonusKey);
            ExpandTooltipPlaceholder(tooltips, "[COMMUNITY_STATS]", stats, "CommunityStats");
            ExpandTooltipPlaceholder(tooltips, "[COMMUNITY_PROGRESS]", progressText
                , "CommunityProgress");
            foreach (TooltipLine line in tooltips)
            {
                line.Text = line.Text.Replace("[COMMUNITY_MAX_BONUS]", bonus);
                if (line.Name == "ItemName" && line.Mod == "Terraria")
                    line.OverrideColor = Main.DiscoColor;
            }
        }
        /// <summary>
        /// 将多行动态文本替换为多个独立 TooltipLine，确保中英文换行和逐节点状态正常显示。
        /// </summary>
        /// <param name="tooltips">当前物品的完整 Tooltip 列表。</param>
        /// <param name="placeholder">需要替换的占位文本。</param>
        /// <param name="text">包含换行的本地化动态文本。</param>
        /// <param name="namePrefix">新增 TooltipLine 的稳定名称前缀。</param>
        private void ExpandTooltipPlaceholder(List<TooltipLine> tooltips, string placeholder
            , string text, string namePrefix)
        {
            int index = tooltips.FindIndex(line => line.Text.Contains(placeholder));
            if (index < 0)
                return;
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;
                tooltips.Insert(index, new TooltipLine(Mod, namePrefix + i, lines[i].TrimEnd('\r')));
                index++;
            }
            tooltips.RemoveAt(index);
        }
        /// <summary>构建带十六个实时完成标记的进度说明。</summary>
        private static string BuildProgressText(int progressMask, int completed, int total)
        {
            string completedMark = Language.GetTextValue(
                "Mods.CalamityRebirth.Items.TheCommunity.ProgressCompleted");
            string pendingMark = Language.GetTextValue(
                "Mods.CalamityRebirth.Items.TheCommunity.ProgressPending");
            StringBuilder builder = new(Language.GetText("Mods.CalamityRebirth.Items.TheCommunity.ProgressHeader")
                .Format(completed, total, total > 0 ? completed * 100 / total : 0).ToString());
            float percentStep = (MaximumPercentBonus - InitialPercentBonus) / ProgressNodeCount;
            float defenseStep = (MaximumDefense - InitialDefense) / (float)ProgressNodeCount;
            float flightStep = (MaximumFlightBonus - InitialFlightBonus) / ProgressNodeCount;
            float regenStep = (MaximumLifeRegen - InitialLifeRegen) / (float)ProgressNodeCount;
            string perNode = Language.GetText("Mods.CalamityRebirth.Items.TheCommunity.ProgressPerNode")
                .Format(FormatPercent(percentStep), defenseStep.ToString("0.##")
                    , FormatPercent(flightStep), regenStep.ToString("0.##")).ToString();
            builder.Append('\n').Append(perNode);
            for (int i = 0; i < ProgressNodeCount; i++)
            {
                bool completedNode = (progressMask & 1 << i) != 0;
                string nodeName = Language.GetTextValue(
                    $"Mods.CalamityRebirth.Items.TheCommunity.ProgressNode{i + 1}");
                builder.Append('\n')
                    .Append(completedNode ? completedMark : pendingMark)
                    .Append(' ')
                    .Append(nodeName);
            }
            return builder.ToString();
        }
        /// <summary>所有工具提示百分比最多保留一位小数，整数时不显示小数点。</summary>
        private static string FormatPercent(float value) => (value * 100f).ToString("0.#");
        /// <summary>现代分支编号为零，两个经典分支共用编号一。</summary>
        private static int GetActiveBranch()
        {
            if (HasModernBranch())
                return 0;
            return 1;
        }
        /// <summary>检测现代灾厄内部模组名。</summary>
        private static bool HasModernBranch() => ModLoader.HasMod("CalamityMod");
        /// <summary>
        /// 把三个分支统一压成十六个里程碑，并返回各节点完成位图。
        /// 位图最低位是石巨人，最高位是至尊灾厄或星流巨械。
        /// </summary>
        private static int GetProgressMask()
        {
            int mask = 0;
            SetProgressBit(ref mask, 0, NPC.downedGolemBoss);
            SetProgressBit(ref mask, 1
                , CalamityCompatUtil.TryGetCalamityWorldBool("downedPlaguebringer"));
            SetProgressBit(ref mask, 2, CalamityCompatUtil.TryGetCalamityWorldBool(
                "downedRavager", "downedScavenger"));
            SetProgressBit(ref mask, 3, NPC.downedFishron);
            SetProgressBit(ref mask, 4, NPC.downedEmpressOfLight);
            SetProgressBit(ref mask, 5, NPC.downedAncientCultist);
            SetProgressBit(ref mask, 6, NPC.downedMoonlord);
            SetProgressBit(ref mask, 7
                , CalamityCompatUtil.TryGetCalamityWorldBool("downedGuardians"));
            SetProgressBit(ref mask, 8, CalamityCompatUtil.TryGetCalamityWorldBool(
                "downedDragonfolly", "downedBumble"));
            SetProgressBit(ref mask, 9
                , CalamityCompatUtil.TryGetCalamityWorldBool("downedProvidence"));
            SetProgressBit(ref mask, 10
                , CalamityCompatUtil.TryGetCalamityWorldBool("downedPolterghast"));
            bool ceaselessVoid = CalamityCompatUtil.TryGetCalamityWorldBool(
                "downedCeaselessVoid", "downedSentinel1");
            bool stormWeaver = CalamityCompatUtil.TryGetCalamityWorldBool(
                "downedStormWeaver", "downedSentinel2");
            bool signus = CalamityCompatUtil.TryGetCalamityWorldBool(
                "downedSignus", "downedSentinel3");
            SetProgressBit(ref mask, 11, ceaselessVoid && stormWeaver && signus);
            SetProgressBit(ref mask, 12, CalamityCompatUtil.TryGetCalamityWorldBool(
                "downedBoomerDuke", "downedOldDuke"));
            SetProgressBit(ref mask, 13, CalamityCompatUtil.TryGetCalamityWorldBool("downedDoG"));
            SetProgressBit(ref mask, 14, CalamityCompatUtil.TryGetCalamityWorldBool("downedYharon"));
            bool finalBoss = CalamityCompatUtil.IsSupremeCalamitasDowned()
                || CalamityCompatUtil.IsExoMechsDowned();
            SetProgressBit(ref mask, 15, finalBoss);
            return mask;
        }
        /// <summary>按节点序号写入完成位，序号从零开始。</summary>
        private static void SetProgressBit(ref int mask, int index, bool completed)
        {
            if (completed)
                mask |= 1 << index;
        }
        /// <summary>统计位图中值为一的节点数量。</summary>
        private static int CountSetBits(int mask)
        {
            int count = 0;
            while (mask != 0)
            {
                count += mask & 1;
                mask >>= 1;
            }
            return count;
        }
        /// <summary>按现代版的 0.7 倍库存目标尺寸绘制纵向灵魂动画。</summary>
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position
            , Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            float wantedScale = System.Math.Max(scale, 0.7f * Main.inventoryScale);
            if (itemColor == Color.Transparent)
                itemColor = Color.White;
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame
                , itemColor.MultiplyRGB(drawColor), 0f, origin, wantedScale
                , SpriteEffects.None, 0f);
            return false;
        }
    }
}
