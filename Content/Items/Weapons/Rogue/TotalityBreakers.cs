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
    /// 终焉破灭者：投出装有高挥发性黑焦油的药瓶，撞击后爆炸并散布会浸油与点燃敌人的焦油；
    /// 潜行打击会让药瓶在飞行途中持续滴落焦油。
    /// </summary>
    internal sealed class TotalityBreakers : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用六十四点盗贼伤害、二十八帧周期、五点击退和十二点基础弹速。
        /// 物品采用青柠色稀有度与四十五金的购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 30;
            Item.height = 40;
            Item.damage = 64;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 28;
            Item.useTime = 28;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item106;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<TotalityFlask>();
            Item.shootSpeed = 12f;
            RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 45, 0, 0));
        }
        /// <summary>
        /// 普通攻击沿用默认单发生成流程；潜行条件满足时手动生成药瓶并写入潜行标记，
        /// 同时请求网络同步以确保其他端获得额外 AI 状态。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity
                , type, damage, Item.knockBack, player.whoAmI);
            DamageUtil.MarkStealthStrike(projectile);
            projectile.netUpdate = true;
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
        /// <summary>按当前实际加载的版本分支分别注册对应材料结构的秘银砧配方。</summary>
        public override void AddRecipes()
        {
            if (ModLoader.HasMod("CalamityMod"))
                AddModernRecipe();
            if (ModLoader.HasMod("CalRD"))
                AddCalRDRecipe();
            if (ModLoader.HasMod("CalamityModClassicPreTrailer"))
                AddClassicRecipe();
        }
        /// <summary>
        /// 现代分支使用燃烧瓶五十瓶与原生阳炎纱十份，在秘银砧处制作。
        /// </summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("SolarVeil", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.MolotovCocktail, 50)
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 经典灾厄分支使用燃烧瓶五十瓶、原生阳炎纱十份，以及本工程圣化之水、
        /// 亵渎之水与乏燃料容器各一件，在秘银砧处制作。
        /// </summary>
        private void AddCalRDRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("SolarVeil", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.CalRD
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.MolotovCocktail, 50)
                .AddMaterials(items, materials)
                .AddIngredient<ConsecratedWater>()
                .AddIngredient<DesecratedWater>()
                .AddIngredient<SpentFuelContainer>()
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 经典分支没有阳炎纱，使用灵魂之一十份替代该外部材料，并继续消耗本工程
        /// 三个前置物品与燃烧瓶五十瓶，在秘银砧处制作。
        /// </summary>
        private void AddClassicRecipe()
        {
            CreateRecipe()
                .AddIngredient(ItemID.MolotovCocktail, 50)
                .AddIngredient(ItemID.Ectoplasm, 10)
                .AddIngredient<ConsecratedWater>()
                .AddIngredient<DesecratedWater>()
                .AddIngredient<SpentFuelContainer>()
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
