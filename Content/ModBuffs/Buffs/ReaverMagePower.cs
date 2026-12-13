using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>掠夺者之力：魔法命中后提高伤害并降低下一段施法耗魔。</summary>
    internal sealed class ReaverMagePower : ModBuff
    {
        /// <summary>注册为不存盘、可在 PvP 中存在的正面增益。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
        }
        /// <summary>提供 10% 魔法伤害，并把耗魔系数乘以 0.80。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            player.manaCost *= 0.80f;
            player.GetDamage(DamageClass.Magic) += 0.10f;
        }
    }
}
