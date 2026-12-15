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
    /// 毁灭之星：投出巨大的毁灭星体，星体在场地中穿行并记录命中目标数；
    /// 消失时按命中数释放毁灭弹，潜行打击始终释放最大十六枚毁灭弹。
    /// </summary>
    internal sealed class StarofDestruction : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用四百三十八点盗贼伤害、三十八帧周期、十点击退和五点基础弹速；
        /// 物品采用红色稀有度与一铂金购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 94;
            Item.height = 94;
            Item.damage = 438;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.useAnimation = 38;
            Item.useTime = 38;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 10f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<DestructionStar>();
            Item.shootSpeed = 5f;
            RarityUtil.Apply(Item, ItemRarityID.Red, Item.buyPrice(1, 0, 0, 0));
        }
        /// <summary>
        /// 普通攻击沿用默认单发生成；潜行攻击手动生成星体、写入次 AI 参数一与潜行标记，
        /// 并请求网络同步。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity
                , type, damage, Item.knockBack, player.whoAmI, 0f, 1f);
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
        /// <summary>按当前实际加载的版本分支分别注册对应材料结构的远古操纵机配方。</summary>
        public override void AddRecipes()
        {
            if (ModLoader.HasMod("CalamityMod"))
                AddModernRecipe();
            if (ModLoader.HasMod("CalRD"))
                AddCalRDRecipe();
            if (ModLoader.HasMod("CalamityModClassicPreTrailer"))
                AddClassicRecipe();
        }
        /// <summary>现代分支使用原生融块十八份，在远古操纵机制作。</summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("MeldBlob", 18)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
        /// <summary>经典灾厄分支使用原生融聚锭十块，在远古操纵机制作。</summary>
        private void AddCalRDRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("MeldiateBar", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.CalRD
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
        /// <summary>
        /// 经典分支没有专属物品，但融聚锭与远古操纵机均存在，
        /// 因此使用融聚锭十块在远古操纵机制作。
        /// </summary>
        private void AddClassicRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("MeldiateBar", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Classic142
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
