using CalamityRebirth.Content.Projectiles.Summon;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Summon
{
    /// <summary>太阳精灵法杖：召唤跟随玩家的太阳精灵，并向视野内目标发射热射线。</summary>
    internal sealed class SunSpiritStaff : ModItem
    {
        /// <summary>武器只研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>设置十二点召唤伤害、三十五帧使用时间和现代蓝色经济档位。</summary>
        public override void SetDefaults()
        {
            Item.damage = 12;
            Item.mana = 10;
            Item.width = 44;
            Item.height = 42;
            Item.useTime = Item.useAnimation = 35;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 1.15f;
            Item.UseSound = SoundID.Item44;
            Item.shoot = ModContent.ProjectileType<SolarPixie>();
            Item.DamageType = DamageClass.Summon;
            RarityUtil.Apply(Item, ItemRarityID.Blue, Item.buyPrice(0, 1, 0, 0));
        }
        /// <summary>清除已有太阳精灵，再生成新的唯一仆从。</summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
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
        /// <summary>现代分支使用砂岩砖与风暴蚁狮上颚，两个经典分支使用原生沙漠羽。</summary>
        public override void AddRecipes()
        {
            RecipeMaterial[] modernMaterials =
            [
                new("StormlionMandible", 2)
            ];
            if (RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] modernResolved, modernMaterials))
            {
                CreateRecipe()
                    .AddIngredient(ItemID.SandstoneBrick, 20)
                    .AddIngredient(modernResolved[0].Type, modernMaterials[0].Stack)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
            RecipeMaterial[] classicMaterials =
            [
                new("DesertFeather", 2)
            ];
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
            {
                if (version == CalamityRecipeVersion.Modern
                    || !RecipeUtil.TryResolveMaterials(version, out ModItem[] resolved
                        , classicMaterials))
                    continue;
                CreateRecipe()
                    .AddIngredient(ItemID.SandstoneBrick, 20)
                    .AddIngredient(resolved[0].Type, classicMaterials[0].Stack)
                    .AddTile(TileID.Anvils)
                    .Register();
            }
        }
    }
}
