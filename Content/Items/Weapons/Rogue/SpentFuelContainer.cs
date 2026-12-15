using CalamityRebirth.Content.Projectiles.Rogue;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// 乏燃料容器：投出含微量钚的燃料罐，落地后引发大范围核爆；
    /// 潜行打击会在爆炸动画结束后保留持续辐射伤害区。
    /// </summary>
    internal sealed class SpentFuelContainer : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用五十点盗贼伤害、三十五帧周期、四点五击退和十五点基础弹速。
        /// 物品采用粉色稀有度与二十金的购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.damage = 50;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 35;
            Item.useTime = 35;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4.5f;
            Item.UseSound = SoundID.Item106;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SpentFuelContainerProjectile>();
            Item.shootSpeed = 15f;
            RarityUtil.Apply(Item, ItemRarityID.Pink, Item.buyPrice(0, 20, 0, 0));
        }
        /// <summary>
        /// 普通与潜行投掷都手动生成主弹，并把潜行状态写入首 AI 参数；
        /// 潜行弹幕同时写入兼容接口和已加载灾厄分支的全局潜行字段，并请求网络同步。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealthStrike = DamageUtil.StealthStrikeAvailable(player);
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity
                , type, damage, Item.knockBack, player.whoAmI, stealthStrike ? 1f : 0f);
            if (stealthStrike)
            {
                DamageUtil.MarkStealthStrike(projectile);
                projectile.netUpdate = true;
            }
            return false;
        }
        /// <summary>把经典灾厄分支独立维护的盗贼伤害倍率应用到手持面板。</summary>
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
            => DamageUtil.ApplyRogueWeaponDamage(player, ref damage);
        /// <summary>把经典灾厄分支独立维护的盗贼额外暴击追加到武器暴击。</summary>
        public override void ModifyWeaponCrit(Player player, ref float crit)
            => crit += DamageUtil.GetRogueWeaponCritBonus(player);
        /// <summary>应用经典灾厄盗贼加成装备对武器使用周期的倍率修正。</summary>
        public override float UseSpeedMultiplier(Player player)
            => DamageUtil.GetRogueWeaponUseSpeedMultiplier(player);
        /// <summary>允许本武器取得通用武器词缀，并关闭远程词缀池。</summary>
        public override bool WeaponPrefix() => true;
        /// <summary>禁止按远程职业规则选择词缀。</summary>
        public override bool RangedPrefix() => false;
        /// <summary>
        /// 经典分支没有酸雨首领、对应匣子与原生物品，因此仅在该分支提供以神圣锭、
        /// 暗影之魂和诅咒焰或灵液在秘银砧制作的兼容获取路径。
        /// </summary>
        public override void AddRecipes()
        {
            if (!ModLoader.HasMod("CalamityModClassicPreTrailer"))
                return;
            int[] evilMaterials = { ItemID.CursedFlame, ItemID.Ichor };
            foreach (int evilMaterial in evilMaterials)
            {
                CreateRecipe()
                    .AddIngredient(ItemID.HallowedBar, 5)
                    .AddIngredient(ItemID.SoulofNight, 7)
                    .AddIngredient(evilMaterial, 5)
                    .AddTile(TileID.MythrilAnvil)
                    .Register();
            }
        }
    }
}
