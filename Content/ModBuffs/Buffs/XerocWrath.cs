using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>克希洛克之怒：宇宙力量提高四职业暴击。</summary>
    internal sealed class XerocWrath : ModBuff
    {
        /// <summary>注册为不存盘的正面 PvP 增益。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = false;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        /// <summary>提高近战、远程、魔法、盗贼暴击各 10%。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            player.GetCritChance(DamageClass.Melee) += 10f;
            player.GetCritChance(DamageClass.Ranged) += 10f;
            player.GetCritChance(DamageClass.Magic) += 10f;
            DamageUtil.ApplyRogueOffense(player, 0f, 10, 0f);
        }
    }
}
