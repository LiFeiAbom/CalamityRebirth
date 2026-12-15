using CalamityRebirth.Content.Projectiles.Rogue;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// 超新星：投出会炸成大型爆炸、尖刺与追踪能量的炸弹；
    /// 潜行打击会使炸弹在飞行途中持续向上释放额外追踪能量。
    /// </summary>
    internal sealed class Supernova : ModItem
    {
        /// <summary>配方中消耗的电击手雷数量。</summary>
        private const int ShockGrenadeCount = 200;
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用二千二百五十点盗贼伤害、十九帧周期、八点击退与二十点基础弹速；
        /// 面板为三十四乘三十六，并采用终局异彩稀有度与二铂金四十金购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 36;
            Item.damage = 2250;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 19;
            Item.useTime = 19;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8f;
            Item.UseSound = SoundID.Item15;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SupernovaBomb>();
            Item.shootSpeed = 20f;
            RarityUtil.Apply(Item, ModContent.RarityType<ExoticRainbowRarity>()
                , Item.buyPrice(2, 40, 0, 0));
        }
        /// <summary>
        /// 普通攻击沿用默认单发生成；潜行攻击手动生成炸弹、同步潜行标记并请求网络更新。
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
        /// <summary>按当前实际加载的灾厄分支注册对应的终局配方。</summary>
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
        /// 现代分支使用四件本工程前置、原生奇迹物质，在嘉登熔炉制作。
        /// </summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("MiracleMatter")
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                    , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalamityMod", out ModTile forge
                    , "DraedonsForge"))
                return;
            CreateRecipe()
                .AddIngredient<SealedSingularity>()
                .AddIngredient<StarofDestruction>()
                .AddIngredient<TotalityBreakers>()
                .AddIngredient<BallisticPoisonBomb>()
                .AddMaterials(items, materials)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>
        /// CalRD 分支使用六件本工程前置，其中电击手雷消耗二百枚，
        /// 再加四块原生圣金源锭，在嘉登熔炉制作。
        /// </summary>
        private void AddCalRDRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("AuricBar", 4)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.CalRD
                    , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalRD", out ModTile forge
                    , "DraedonsForge"))
                return;
            CreateRecipe()
                .AddIngredient<TotalityBreakers>()
                .AddIngredient<BallisticPoisonBomb>()
                .AddIngredient<ShockGrenade>(ShockGrenadeCount)
                .AddIngredient<Penumbra>()
                .AddIngredient<StarofDestruction>()
                .AddIngredient<SealedSingularity>()
                .AddMaterials(items, materials)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>
        /// 经典 1.4.2.101 分支保留六件本工程前置，并把四块圣金源锭换算为
        /// 二十份金源矿与四份龙魂碎片，在嘉登熔炉制作。
        /// </summary>
        private void AddClassicRecipe()
        {
            if (!CalamityCompatUtil.TryFindTile("CalamityModClassicPreTrailer"
                    , out ModTile forge, "DraedonsForge"))
                return;
            Recipe recipe = CreateRecipe()
                .AddIngredient<TotalityBreakers>()
                .AddIngredient<BallisticPoisonBomb>()
                .AddIngredient<ShockGrenade>(ShockGrenadeCount)
                .AddIngredient<Penumbra>()
                .AddIngredient<StarofDestruction>()
                .AddIngredient<SealedSingularity>();
            if (!CRUtil.TryAddClassicAuricBar(recipe, 4))
                return;
            recipe.AddTile(forge.Type).Register();
        }
    }
}
