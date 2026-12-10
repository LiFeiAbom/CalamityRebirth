using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 射水鱼：将普通火枪弹转化为水柱，特殊弹药则保留原有弹幕。
    /// 该武器不参与合成，获取入口由深渊宝箱、深渊稀有渔获和对应匣子掉落接管。
    /// </summary>
    internal sealed class Archerfish : ModItem
    {
        /// <summary>武器作为唯一装备只需研究一次；经济采用现代橙色稀有度与五金币售价。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用二十三点远程伤害、十帧使用间隔、二点击退和十一弹速；
        /// 物品判定框为七十八乘三十六，与贴图本体尺寸分开处理。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 78;
            Item.height = 36;
            Item.damage = 23;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 10;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item11;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<ArcherfishShot>();
            Item.shootSpeed = 11f;
            Item.useAmmo = AmmoID.Bullet;
            RarityUtil.Apply(Item, ItemRarityID.Orange, Item.buyPrice(0, 5, 0, 0));
        }
        /// <summary>枪口向左偏移十像素、向上偏移五像素，使贴图与原版持握方向贴合。</summary>
        public override Vector2? HoldoutOffset() => new Vector2(-10f, -5f);
        /// <summary>
        /// 普通火枪弹替换为水柱弹，其余特殊弹药保留原弹幕。
        /// 本版本不生成枪口气泡或近距离水环。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            int projectileType = type == ProjectileID.Bullet
                ? ModContent.ProjectileType<ArcherfishShot>() : type;
            Projectile.NewProjectile(source, position, velocity, projectileType
                , damage, knockback, player.whoAmI);
            return false;
        }
    }
}
