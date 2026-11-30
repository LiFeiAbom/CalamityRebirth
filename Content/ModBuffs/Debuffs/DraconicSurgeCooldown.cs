using CalamityRebirth.Content.ModBuffs.Buffs;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Debuffs
{
    /// <summary>龙魂冷却：阻止再次饮用本工程龙魂秘药。</summary>
    internal sealed class DraconicSurgeCooldown : ModBuff
    {
        /// <summary>注册为不可被护士移除、不随存档保存的负面冷却状态。</summary>
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.pvpBuff[Type] = true;
            Main.buffNoSave[Type] = true;
            BuffID.Sets.LongerExpertDebuff[Type] = false;
            BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }
        /// <summary>冷却期间清除通过其他来源重新获得的本工程龙之涌动。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            int ownBuffType = ModContent.BuffType<DraconicSurge>();
            if (player.HasBuff(ownBuffType))
                player.ClearBuff(ownBuffType);
        }
    }
}
