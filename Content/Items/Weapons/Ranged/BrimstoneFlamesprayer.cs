using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 浩劫之息：持续消耗凝胶喷射硫火，命中时施加硫火减益。
    /// </summary>
    internal sealed class BrimstoneFlamesprayer : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用七十四点远程伤害、九帧间隔和三十帧使用动画，所有实际射击均消耗凝胶。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 50;
            Item.height = 18;
            Item.damage = 74;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 9;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1.5f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<BrimstoneFireFriendly>();
            Item.shootSpeed = 8.5f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 60, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移十像素。</summary>
        public override Vector2? HoldoutOffset() => new(-10f, 0f);
    }
}
