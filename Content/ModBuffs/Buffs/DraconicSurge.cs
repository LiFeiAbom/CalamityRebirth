using CalamityRebirth.Players;
using Terraria;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>龙之涌动：强化飞行、防御并改变本模组古圣金源套装的复苏治疗。</summary>
    public class DraconicSurge : PositivePotionBuff
    {
        /// <summary>点亮本帧龙之涌动标记。</summary>
        protected override void ApplyEffect(Player player, CalamityRebirthPlayer modPlayer)
            => modPlayer.draconicSurge = true;
    }
}
