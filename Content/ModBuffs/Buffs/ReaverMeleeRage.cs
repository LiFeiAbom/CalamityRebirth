using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>掠夺者之怒：受伤后短时间提高近战输出与防御。</summary>
    internal sealed class ReaverMeleeRage : ModBuff
    {
        /// <summary>注册为不存盘、可在 PvP 中存在的正面增益。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        /// <summary>提供 10% 近战伤害、10% 近战攻速和 10 点防御。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Melee) += 0.10f;
            player.GetAttackSpeed(DamageClass.Melee) += 0.10f;
            player.statDefense += 10;
        }
    }
}
