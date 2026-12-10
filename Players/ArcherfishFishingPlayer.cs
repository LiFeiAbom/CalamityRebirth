using CalamityRebirth.Content.Items.Weapons.Ranged;
using CalamityRebirth.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
namespace CalamityRebirth.Players
{
    /// <summary>
    /// 将灾厄分支直接钓出的原生射水鱼替换为本工程版本。
    /// 概率和区域条件完全复用当前加载灾厄分支的钓获结果，不额外建立第二套随机池。
    /// </summary>
    internal sealed class ArcherfishFishingPlayer : ModPlayer
    {
        /// <summary>仅当本次钓获确实为原生射水鱼时改写结果，其余鱼类和匣子保持不变。</summary>
        public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn
            , ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
        {
            if (CalamityRebirthSystem.IsNativeArcherfish(itemDrop))
                itemDrop = ModContent.ItemType<Archerfish>();
        }
    }
}
