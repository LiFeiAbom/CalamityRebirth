using CalamityRebirth.Content.Projectiles.Summon;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Summon
{
    /// <summary>太阳神法杖：召唤太阳神精灵，以自定义太阳光束攻击视野内目标。</summary>
    internal sealed class SunGodStaff : ModItem
    {
        /// <summary>武器只研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>设置六十点召唤伤害、二十五帧使用时间和现代浅紫色经济档位。</summary>
        public override void SetDefaults()
        {
            Item.damage = 60;
            Item.mana = 10;
            Item.width = 50;
            Item.height = 50;
            Item.useTime = Item.useAnimation = 25;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 1.25f;
            Item.UseSound = SoundID.Item44;
            Item.shoot = ModContent.ProjectileType<SolarGod>();
            Item.DamageType = DamageClass.Summon;
            RarityUtil.Apply(Item, ItemRarityID.LightPurple
                , Item.buyPrice(0, 35, 0, 0));
        }
        /// <summary>清除已有太阳神精灵，再生成新的唯一仆从。</summary>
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
        /// <summary>现代分支使用日光精华，两个经典分支使用各自的灾厄之烬。</summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
            {
                string essenceName = RecipeUtil.IsModern(version)
                    ? "EssenceofSunlight" : "EssenceofCinder";
                RecipeMaterial[] materials =
                [
                    new(essenceName, 5)
                ];
                if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] resolved
                    , materials))
                    continue;
                CreateRecipe()
                    .AddIngredient<SunSpiritStaff>()
                    .AddIngredient(resolved[0].Type, materials[0].Stack)
                    .AddIngredient(ItemID.SoulofMight, 3)
                    .AddIngredient(ItemID.SoulofSight, 3)
                    .AddIngredient(ItemID.SoulofFright, 3)
                    .AddTile(TileID.MythrilAnvil)
                    .Register();
            }
        }
    }
}
