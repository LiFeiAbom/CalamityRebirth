using CalamityRebirth.Content.Projectiles.Summon;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>掠夺者宝珠增益：宝珠存在时维持图标，宝珠消失后自动移除。</summary>
    internal sealed class ReaverSummonSetBuff : ModBuff
    {
        /// <summary>注册为不存盘且不显示剩余时间的套装增益。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        /// <summary>检查玩家是否仍拥有一枚掠夺者宝珠并刷新图标持续时间。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            int orbType = ModContent.ProjectileType<ReaverOrb>();
            if (player.ownedProjectileCounts[orbType] > 0)
            {
                player.buffTime[buffIndex] = 18000;
                return;
            }
            player.DelBuff(buffIndex);
            buffIndex--;
        }
    }
}
