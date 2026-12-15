using CalamityRebirth.Content.Projectiles.Summon;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Summon
{
    /// <summary>
    /// 光阴时流伞：召唤一顶随机释放魔法工具的礼帽，使用九百六十三点召唤伤害。
    /// </summary>
    internal sealed class TemporalUmbrella : ModItem
    {
        /// <summary>终局召唤武器只研究一次，并在召唤栏提示中显示固定五栏需求。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.StaffMinionSlotsRequired[Type] = 5f;
        }
        /// <summary>设置礼帽召唤面板、九十九点魔力、十帧使用时间与粉红开发稀有度。</summary>
        public override void SetDefaults()
        {
            Item.width = 74;
            Item.height = 72;
            Item.damage = 963;
            Item.DamageType = DamageClass.Summon;
            Item.knockBack = 1f;
            Item.mana = 99;
            Item.useTime = Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item68;
            Item.shoot = ModContent.ProjectileType<MagicHat>();
            Item.shootSpeed = 10f;
            RarityUtil.Apply(Item, ModContent.RarityType<HotPinkRarity>()
                , Item.buyPrice(2, 80, 0, 0));
        }
        /// <summary>至少拥有五栏且场上没有本地魔法帽时允许使用。</summary>
        public override bool CanUseItem(Player player)
        {
            return player.maxMinions >= 5
                && player.ownedProjectileCounts[Item.shoot] <= 0;
        }
        /// <summary>清除旧帽后从鼠标位置生成新帽，帽子会在下一帧固定到玩家头顶。</summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            position = Main.MouseWorld;
            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile projectile = Main.projectile[i];
                if (projectile.active && projectile.owner == player.whoAmI
                    && projectile.type == type)
                    projectile.Kill();
            }
            Projectile.NewProjectile(source, position, Vector2.Zero, type, damage
                , Item.knockBack, player.whoAmI);
            return false;
        }
        /// <summary>
        /// 按 1.4.5.7 配方为三个灾厄分支分别注册四枚 ShadowspecBar 的嘉登熔炉配方。
        /// 分支缺少原生物品或制作站时只跳过该分支。
        /// </summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
            {
                RecipeMaterial[] materials =
                [
                    new("ShadowspecBar", 4)
                ];
                if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] resolved
                    , materials)
                    || !RecipeUtil.TryResolveEndgameForge(version, out ModTile forge))
                    continue;
                CreateRecipe()
                    .AddIngredient<SpikecragStaff>()
                    .AddIngredient<SarosPossession>()
                    .AddIngredient(ItemID.Umbrella)
                    .AddIngredient(ItemID.TopHat)
                    .AddIngredient(resolved[0].Type, materials[0].Stack)
                    .AddTile(forge.Type)
                    .Register();
            }
        }
    }
}
