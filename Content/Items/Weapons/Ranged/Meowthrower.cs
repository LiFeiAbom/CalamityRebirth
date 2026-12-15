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
    /// 喵喵喷射器：消耗凝胶发射随机数量的蓝焰或粉焰，命中时播放猫叫并施加对应减益。
    /// </summary>
    internal sealed class Meowthrower : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用二十八点远程伤害、十帧间隔和三十帧使用动画，并以百分之五十概率节省凝胶。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 74;
            Item.height = 24;
            Item.damage = 48;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 10;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 1.25f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<MeowFire>();
            Item.shootSpeed = 5.5f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ItemRarityID.LightRed, Item.buyPrice(0, 12, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移十像素。</summary>
        public override Vector2? HoldoutOffset() => new(-10f, 0f);
        /// <summary>每次实际消耗凝胶时有百分之五十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= 50;
        /// <summary>
        /// 每次使用生成一到两枚火焰，每枚独立随机为蓝焰或粉焰，并为速度施加轻微散布。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int fireCount = Main.rand.Next(1, 3);
            for (int index = 0; index < fireCount; index++)
            {
                float speedX = velocity.X + Main.rand.Next(-15, 16) * 0.05f;
                float speedY = velocity.Y + Main.rand.Next(-15, 16) * 0.05f;
                switch (Main.rand.Next(3))
                {
                    case 1:
                        type = ModContent.ProjectileType<MeowFire>();
                        break;
                    case 2:
                        type = ModContent.ProjectileType<MeowFire2>();
                        break;
                }
                Projectile.NewProjectile(source, position
                    , new Vector2(speedX, speedY), type, damage, knockback, player.whoAmI);
            }
            return false;
        }
    }
}
