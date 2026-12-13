using CalamityRebirth.Content.Projectiles.Magic;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Summon
{
    /// <summary>掠夺者宝珠召唤孢子第二种绿色外观。</summary>
    internal sealed class ReaverSummonSpore2 : ReaverSporeProjectile
    {
        /// <summary>使用召唤伤害类型。</summary>
        protected override DamageClass SporeDamageClass => DamageClass.Summon;
    }
}
