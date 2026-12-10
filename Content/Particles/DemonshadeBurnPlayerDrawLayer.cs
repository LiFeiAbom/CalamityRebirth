using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Players;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Particles
{
    /// <summary>
    /// 在玩家背部饰品层之后绘制魔影灼燃的底部紫色火簇。
    /// </summary>
    internal sealed class DemonshadeBurnPlayerDrawLayer : PlayerDrawLayer
    {
        /// <summary>把火簇放在玩家主体后方，避免遮挡头胸和手持武器。</summary>
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.BackAcc);
        /// <summary>只在正常绘制通道和持有魔影灼燃减益时执行。</summary>
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
        {
            return drawInfo.shadow == 0f
                && drawInfo.drawPlayer.HasBuff(ModContent.BuffType<DemonshadeBurn>());
        }
        /// <summary>转交玩家状态中的火簇实例完成绘制。</summary>
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player player = drawInfo.drawPlayer;
            if (player.dead)
                return;
            player.GetModPlayer<CalamityRebirthPlayer>().DrawDemonshadeBurnFire();
        }
    }
}
