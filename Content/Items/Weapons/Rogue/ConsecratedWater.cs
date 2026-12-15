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
    /// 圣化之水：投出受重力影响的圣水瓶，消失时在下方实心物块上生成神圣火柱；
    /// 潜行打击会同时生成三道火柱。
    /// </summary>
    internal sealed class ConsecratedWater : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用四十八点盗贼伤害、二十九帧周期、四点五击退和十五点基础弹速。
        /// 物品采用粉色稀有度与二十金的购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.damage = 48;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 29;
            Item.useTime = 29;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4.5f;
            Item.UseSound = SoundID.Item106;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<ConsecratedWaterProjectile>();
            Item.shootSpeed = 15f;
            RarityUtil.Apply(Item, ItemRarityID.Pink, Item.buyPrice(0, 20, 0, 0));
        }
        /// <summary>
        /// 以相同的生成位置与速度投出圣水瓶，并把潜行状态写入次 AI 参数。
        /// 潜行弹幕同时标记至兼容接口和各已加载灾厄分支的全局潜行字段。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            bool stealthStrike = DamageUtil.StealthStrikeAvailable(player);
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity
                , type, damage, Item.knockBack, player.whoAmI, 0f, stealthStrike ? 1f : 0f);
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
        /// 仅按当前实际加载的灾厄分支注册对应配方；未加载任何支持分支时保持无配方状态。
        /// </summary>
        public override void AddRecipes()
        {
            if (ModLoader.HasMod("CalamityMod"))
                AddModernRecipe();
            if (ModLoader.HasMod("CalRD") || ModLoader.HasMod("CalamityModClassicPreTrailer"))
                AddClassicRecipe();
        }
        /// <summary>
        /// 现代分支使用圣水一百瓶、精金或钛金锭五块、水晶碎屑十枚与光明之魂七个，
        /// 在秘银砧处制作。
        /// </summary>
        private void AddModernRecipe()
        {
            if (!RecipeGroup.recipeGroupIDs.ContainsKey("AnyAdamantiteBar"))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.HolyWater, 100)
                .AddRecipeGroup("AnyAdamantiteBar", 5)
                .AddIngredient(ItemID.CrystalShard, 10)
                .AddIngredient(ItemID.SoulofLight, 7)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 经典灾厄分支使用圣水一百瓶、神圣锭五块、水晶碎屑二十枚与光明之魂七个，
        /// 在秘银砧处制作。
        /// </summary>
        private void AddClassicRecipe()
        {
            CreateRecipe()
                .AddIngredient(ItemID.HolyWater, 100)
                .AddIngredient(ItemID.HallowedBar, 5)
                .AddIngredient(ItemID.CrystalShard, 20)
                .AddIngredient(ItemID.SoulofLight, 7)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
