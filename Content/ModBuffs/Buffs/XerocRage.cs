using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>克希洛克之怒：宇宙力量提高五职业伤害。</summary>
    internal sealed class XerocRage : ModBuff
    {
        /// <summary>注册为不存盘的正面 PvP 增益。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        /// <summary>提高近战、远程、魔法、召唤、盗贼伤害各 10%。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetDamage(DamageClass.Melee) += 0.10f;
            player.GetDamage(DamageClass.Ranged) += 0.10f;
            player.GetDamage(DamageClass.Magic) += 0.10f;
            player.GetDamage(DamageClass.Summon) += 0.10f;
            DamageUtil.ApplyRogueOffense(player, 0.10f, 0, 0f);
        }
    }
}
