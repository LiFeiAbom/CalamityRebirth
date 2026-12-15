using CalamityRebirth.Content.Projectiles.Summon;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>光阴时流伞的魔法帽增益，只在对应召唤物存活时持续。</summary>
    internal sealed class MagicHatBuff : ModBuff
    {
        /// <summary>隐藏倒计时且不写入存档，由魔法帽每帧续期。</summary>
        public override void SetStaticDefaults()
        {
            Main.buffNoTimeDisplay[Type] = true;
            Main.buffNoSave[Type] = true;
        }
        /// <summary>场上存在本地魔法帽时持续刷新；帽子消失后立即移除增益。</summary>
        public override void Update(Player player, ref int buffIndex)
        {
            if (player.ownedProjectileCounts[ModContent.ProjectileType<MagicHat>()] > 0)
            {
                player.buffTime[buffIndex] = 18000;
                return;
            }
            player.DelBuff(buffIndex);
            buffIndex--;
        }
    }
}
