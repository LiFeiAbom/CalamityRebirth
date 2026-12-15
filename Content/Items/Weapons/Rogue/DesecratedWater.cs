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
    /// 亵渎之水：投出受重力影响的邪恶水瓶，消失时爆裂成一团追踪魔泡；
    /// 潜行打击会生成更多魔泡，并使魔泡附带灵液与诅咒狱火。
    /// </summary>
    internal sealed class DesecratedWater : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用五十五点盗贼伤害、二十九帧周期、四点五击退和十二点基础弹速。
        /// 物品采用粉色稀有度与二十金的购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 24;
            Item.damage = 55;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 29;
            Item.useTime = 29;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 4.5f;
            Item.UseSound = SoundID.Item106;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<DesecratedWaterProj>();
            Item.shootSpeed = 12f;
            RarityUtil.Apply(Item, ItemRarityID.Pink, Item.buyPrice(0, 20, 0, 0));
        }
        /// <summary>
        /// 普通攻击沿用默认单发生成流程；潜行条件满足时手动生成主弹并立即标记潜行状态，
        /// 同时请求一次网络同步以确保其他端获得额外 AI 标记。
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
        /// <summary>按当前实际加载的灾厄分支分别注册对应材料结构的秘银砧配方。</summary>
        public override void AddRecipes()
        {
            if (ModLoader.HasMod("CalamityMod"))
                AddModernRecipe();
            if (ModLoader.HasMod("CalRD"))
                AddCalRDRecipe();
            if (ModLoader.HasMod("CalamityModClassicPreTrailer"))
                AddClassicRecipes();
        }
        /// <summary>
        /// 现代分支使用邪恶水瓶一百瓶、精金或钛金锭五块、诅咒焰或灵液五份与暗影之魂七个，
        /// 在秘银砧处制作。
        /// </summary>
        private void AddModernRecipe()
        {
            if (!RecipeGroup.recipeGroupIDs.ContainsKey("AnyEvilWater")
                || !RecipeGroup.recipeGroupIDs.ContainsKey("AnyAdamantiteBar")
                || !RecipeGroup.recipeGroupIDs.ContainsKey("CursedFlameIchor"))
                return;
            CreateRecipe()
                .AddRecipeGroup("AnyEvilWater", 100)
                .AddRecipeGroup("AnyAdamantiteBar", 5)
                .AddRecipeGroup("CursedFlameIchor", 5)
                .AddIngredient(ItemID.SoulofNight, 7)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 经典灾厄分支使用邪恶水瓶一百瓶、神圣锭五块、诅咒焰或灵液五份与暗影之魂七个，
        /// 在秘银砧处制作。
        /// </summary>
        private void AddCalRDRecipe()
        {
            if (!RecipeGroup.recipeGroupIDs.ContainsKey("AnyEvilWater")
                || !RecipeGroup.recipeGroupIDs.ContainsKey("CursedFlameIchor"))
                return;
            CreateRecipe()
                .AddRecipeGroup("AnyEvilWater", 100)
                .AddIngredient(ItemID.HallowedBar, 5)
                .AddRecipeGroup("CursedFlameIchor", 5)
                .AddIngredient(ItemID.SoulofNight, 7)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
        /// <summary>
        /// 经典分支缺少两个邪恶材料配方组，因此把邪水与邪恶材料分别展开为
        /// 腐化/猩红的四种组合，每种均消耗神圣锭五块、暗影之魂七个并在秘银砧制作。
        /// </summary>
        private void AddClassicRecipes()
        {
            int[] evilWaters = { ItemID.UnholyWater, ItemID.BloodWater };
            int[] evilMaterials = { ItemID.CursedFlame, ItemID.Ichor };
            foreach (int evilWater in evilWaters)
            {
                foreach (int evilMaterial in evilMaterials)
                {
                    CreateRecipe()
                        .AddIngredient(evilWater, 100)
                        .AddIngredient(ItemID.HallowedBar, 5)
                        .AddIngredient(evilMaterial, 5)
                        .AddIngredient(ItemID.SoulofNight, 7)
                        .AddTile(TileID.MythrilAnvil)
                        .Register();
                }
            }
        }
    }
}
