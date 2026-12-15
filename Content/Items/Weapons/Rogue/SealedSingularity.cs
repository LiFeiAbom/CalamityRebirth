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
    /// 封印奇点：投出撞击后碎裂的奇点炸弹，生成牵引敌怪的黑洞与三枚伤害碎片；
    /// 潜行攻击会生成持续时间更长且吸力更强的黑洞。
    /// </summary>
    internal sealed class SealedSingularity : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用用户指定的二百六十点盗贼伤害、二十五帧周期、击退五点与弹速十二点。
        /// 经济按现代 1.4.4 取绿松石稀有度与一铂金五十金。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 34;
            Item.height = 34;
            Item.damage = 260;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 25;
            Item.useTime = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item106;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<SealedSingularityProj>();
            Item.shootSpeed = 12f;
            RarityUtil.Apply(Item, ModContent.RarityType<TurquoiseRarity>()
                , Item.buyPrice(1, 50, 0, 0));
        }
        /// <summary>
        /// 潜行条件满足时以原弹速生成主弹并逐枚标记潜行；普通投掷沿用默认生成流程。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity
                , type, damage, Item.knockBack, player.whoAmI);
            DamageUtil.MarkStealthStrike(projectile);
            return false;
        }
        /// <summary>把经典分支独立维护的盗贼伤害倍率应用于手持面板。</summary>
        public override void ModifyWeaponDamage(Player player, ref StatModifier damage)
            => DamageUtil.ApplyRogueWeaponDamage(player, ref damage);
        /// <summary>把经典分支独立维护的盗贼额外暴击追加到武器暴击。</summary>
        public override void ModifyWeaponCrit(Player player, ref float crit)
            => crit += DamageUtil.GetRogueWeaponCritBonus(player);
        /// <summary>应用 CalRD 三件盗贼加成装备对使用周期的倍率修正。</summary>
        public override float UseSpeedMultiplier(Player player)
            => DamageUtil.GetRogueWeaponUseSpeedMultiplier(player);
        /// <summary>分别注册 CalRD、现代 1.4.4 与经典 1.4.2.101 的配方分支。</summary>
        public override void AddRecipes()
        {
            AddCalRDRecipe();
            AddModernRecipe();
            AddClassic142Recipe();
        }
        /// <summary>CalRD 1.4.5.7 使用本地瓶中沙尘暴、暗物质三份与远古操纵机。</summary>
        private void AddCalRDRecipe()
            => AddCompatRecipe(CalamityRecipeVersion.CalRD, TileID.LunarCraftingStation);
        /// <summary>现代 1.4.4 使用本地瓶中沙尘暴、暗物质三份与秘银砧。</summary>
        private void AddModernRecipe()
            => AddCompatRecipe(CalamityRecipeVersion.Modern, TileID.MythrilAnvil);
        /// <summary>经典 1.4.2.101 没有原生物品，沿用本地前置、暗物质三份与远古操纵机。</summary>
        private void AddClassic142Recipe()
            => AddCompatRecipe(CalamityRecipeVersion.Classic142, TileID.LunarCraftingStation);
        /// <summary>按指定灾厄分支解析暗物质并注册对应的制作站配方。</summary>
        private void AddCompatRecipe(CalamityRecipeVersion version, int tileType)
        {
            RecipeMaterial[] materials =
            {
                new("DarkPlasma", 3)
            };
            if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddIngredient<DuststormInABottle>()
                .AddMaterials(items, materials)
                .AddTile(tileType)
                .Register();
        }
    }
}
