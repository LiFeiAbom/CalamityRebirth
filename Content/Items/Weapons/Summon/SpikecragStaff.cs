using CalamityRebirth.Content.Projectiles.Summon;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Summon
{
    /// <summary>尖刺岩法杖：在鼠标位置召唤固定哨兵，并通过掠夺者掉落获取。</summary>
    internal sealed class SpikecragStaff : ModItem
    {
        /// <summary>武器只研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>设置五十六点哨兵伤害、二十帧使用和现代黄色六十金经济档位。</summary>
        public override void SetDefaults()
        {
            Item.damage = 56;
            Item.mana = 10;
            Item.DamageType = DamageClass.Summon;
            Item.sentry = true;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.autoReuse = true;
            Item.shootSpeed = 20f;
            Item.UseSound = SoundID.Item78;
            Item.shoot = ModContent.ProjectileType<Spikecrag>();
            RarityUtil.Apply(Item, ItemRarityID.Yellow, Item.buyPrice(0, 60, 0, 0));
        }
        /// <summary>在鼠标位置生成尖刺岩，并立即刷新玩家的哨兵上限。</summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, Main.MouseWorld, Vector2.Zero, type, damage
                , Item.knockBack, player.whoAmI, 120f, 0f);
            player.UpdateMaxTurrets();
            return false;
        }
    }
}
