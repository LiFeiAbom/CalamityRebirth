using CalamityRebirth.Players;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>
    /// 极星强化：极星弹命中后短暂刷新，并在持有北辰鹦哥鱼时提供防护与射击强化状态。
    /// </summary>
    internal sealed class PolarisBoost : ModBuff
    {
        /// <summary>注册为不存档、不显示剩余时间的正面 PvP 增益。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        /// <summary>提供 1.3 版本的二点防御与百分之一伤害减免，并点亮本帧强化标记。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            player.statDefense += 2;
            player.endurance += 0.01f;
            player.GetModPlayer<PolarisParrotfishPlayer>().polarisBoost = true;
        }
    }
}
