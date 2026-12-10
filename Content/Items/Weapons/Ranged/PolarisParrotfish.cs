using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Players;
using CalamityRebirth.Sounds;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 北辰鹦哥鱼：战斗机制沿用 1.3 版本，命中积攒能量后让极星弹分裂或追踪爆炸。
    /// 物品尺寸、稀有度、价格、专家武器标记、贴图与音效使用现代版本口径。
    /// </summary>
    internal sealed class PolarisParrotfish : ModItem
    {
        /// <summary>鱼形武器作为唯一物品只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.IsRangedSpecialistWeapon[Type] = true;
            Item.staff[Type] = true;
        }
        /// <summary>
        /// 使用现代 36×34 判定、粉色稀有度与二十金价格；
        /// 战斗数值保留 1.3 的五十伤害、二十一帧使用时间、十五弹速和二点二五击退。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 36;
            Item.height = 34;
            Item.damage = 50;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 21;
            Item.useAnimation = 21;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2.25f;
            Item.UseSound = CalamityRebirthSounds.PolarisShot;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<PolarStar>();
            Item.shootSpeed = 15f;
            RarityUtil.Apply(Item, ItemRarityID.Pink);
        }
        /// <summary>
        /// 十层北极星能量让弹幕获得 1.25 倍伤害并在消失时分裂；
        /// 二十层让弹幕追踪敌人并在命中或消失时产生范围爆炸。
        /// 未达到强化层数时交给默认射击生成普通极星弹。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            PolarisParrotfishPlayer modPlayer = player.GetModPlayer<PolarisParrotfishPlayer>();
            int shotMode = modPlayer.GetShotMode();
            if (shotMode == 2)
            {
                Projectile.NewProjectile(source, position, velocity, type, damage, knockback
                    , player.whoAmI, 0f, 2f);
                return false;
            }
            if (shotMode == 1)
            {
                Projectile.NewProjectile(source, position, velocity, type, (int)(damage * 1.25f)
                    , knockback, player.whoAmI, 0f, 1f);
                return false;
            }
            return true;
        }
    }
}
