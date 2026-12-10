using CalamityRebirth.Systems;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>原版 Buff 的统一回调入口，负责在当前灾厄分支上恢复被削减的原版增益数值。</summary>
    internal sealed class CalamityRebirthGlobalBuff : GlobalBuff
    {
        /// <summary>玩家持有原版 Buff 时执行当前灾厄分支对应的数值恢复。</summary>
        public override void Update(int type, Player player, ref int buffIndex)
        {
            VanillaNerfRevertSystem.RestoreBuffStats(type, player);
        }
    }
}
