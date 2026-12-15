using CalamityRebirth.Content.Projectiles.Summon;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>太阳神法杖的召唤维持增益。</summary>
    internal sealed class SolarSpiritGod : ModBuff
    {
        /// <summary>不显示倒计时，也不保存到玩家存档。</summary>
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        /// <summary>仅在太阳神精灵存活时持续刷新增益，否则立即移除。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<SolarGod>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
                return;
            }
            player.DelBuff(buffIndex);
            buffIndex--;
        }
    }
}
