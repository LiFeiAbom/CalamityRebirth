using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Projectiles.Magic
{
    /// <summary>掠夺者魔法孢子第一种绿色外观。</summary>
    internal sealed class ReaverMageSpore : ReaverSporeProjectile
    {
        /// <summary>使用魔法伤害类型。</summary>
        protected override DamageClass SporeDamageClass => DamageClass.Magic;
    }
}
