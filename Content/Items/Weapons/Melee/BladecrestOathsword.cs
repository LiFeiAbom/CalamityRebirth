using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 刃冠誓约剑：恶魔掉落的早期近战剑。
    /// </summary>
    internal sealed class BladecrestOathsword : ModItem
    {
        /// <summary>该链中每件武器只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 保留该武器链既定战斗面板，并使用现代橙色稀有度的五金币价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 58;
            Item.height = 58;
            Item.damage = 36;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = 23;
            Item.useTime = 23;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = false;
            RarityUtil.Apply(Item, ItemRarityID.Orange);
            Item.shoot = ModContent.ProjectileType<BloodScythe>();
            Item.shootSpeed = 6f;
        }
        /// <summary>修正剑身挥砍位置。</summary>
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            CRUtil.BetterSwing(player);
        }
        /// <summary>命中 NPC 时附加三秒着火。</summary>
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.OnFire, 200);
        }
        /// <summary>命中 PvP 玩家时附加三秒着火。</summary>
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            target.AddBuff(BuffID.OnFire, 200);
        }
    }
}
