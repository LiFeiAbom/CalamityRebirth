using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 旧主誓约剑：骨蛇掉落的早期追踪火焰剑。
    /// </summary>
    internal sealed class OldLordOathsword : ModItem
    {
        /// <summary>该链中每件武器只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 保留该武器链既定面板，并使用现代橙色稀有度的五金币价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 78;
            Item.height = 78;
            Item.damage = 144;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = 21;
            Item.useTime = 21;
            Item.useTurn = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4.5f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            RarityUtil.Apply(Item, ItemRarityID.Orange);
            Item.shoot = ModContent.ProjectileType<OathswordFlame>();
            Item.shootSpeed = 8f;
        }
        /// <summary>修正剑身挥砍位置；火焰使用默认发射路径。</summary>
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            CRUtil.BetterSwing(player);
        }
    }
}
