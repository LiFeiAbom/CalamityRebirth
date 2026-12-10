using CalamityRebirth.Content.Items.Weapons.Ranged;
using CalamityRebirth.Content.ModBuffs.Buffs;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Players
{
    /// <summary>
    /// 北辰鹦哥鱼的逐玩家北极星能量状态。
    /// 能量只在仍持有该武器且北极星增益存在时保留，切换武器或增益结束会立即清空。
    /// </summary>
    internal sealed class PolarisParrotfishPlayer : ModPlayer
    {
        /// <summary>当前已经累积的北极星命中层数，最大封顶二十层。</summary>
        public int polarisBoostCounter;
        /// <summary>本帧是否拥有有效的北极星增益；每帧由增益重新点亮。</summary>
        public bool polarisBoost;
        /// <summary>
        /// 每帧先清除派生的增益标记，再在玩家离开该武器或增益自然结束时重置命中层数。
        /// </summary>
        public override void ResetEffects()
        {
            polarisBoost = false;
            bool holdingWeapon = Player.HeldItem.type == ModContent.ItemType<PolarisParrotfish>();
            if (!holdingWeapon && Player.HasBuff<PolarisBoost>())
                Player.ClearBuff(ModContent.BuffType<PolarisBoost>());
            if (!holdingWeapon || !Player.HasBuff<PolarisBoost>())
                polarisBoostCounter = 0;
        }
        /// <summary>记录一次极星弹对有效敌人的命中，并将层数封顶为二十。</summary>
        public void RegisterHit()
        {
            if (polarisBoostCounter < 20)
                polarisBoostCounter++;
        }
        /// <summary>返回当前射击强化档位：零为普通、一为分裂、二为追踪爆炸。</summary>
        public int GetShotMode()
        {
            if (!polarisBoost)
                return 0;
            if (polarisBoostCounter >= 20)
                return 2;
            return polarisBoostCounter >= 10 ? 1 : 0;
        }
    }
}
