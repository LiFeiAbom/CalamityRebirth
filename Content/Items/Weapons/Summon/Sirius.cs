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
    /// <summary>天狼星：固定消耗三个仆从栏，并召唤具有高伤害与三连贯穿的光束仆从。</summary>
    internal sealed class Sirius : ModItem
    {
        /// <summary>当前是否至少有三个空闲仆从栏位。</summary>
        private bool hasThreeSlots;
        /// <summary>武器只研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>设置六百点召唤伤害、六十点魔力、十帧使用和现代纯绿经济档位。</summary>
        public override void SetDefaults()
        {
            Item.width = 62;
            Item.height = 62;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.Item44;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 60;
            Item.damage = 600;
            Item.knockBack = 3f;
            Item.useTime = Item.useAnimation = 10;
            Item.shoot = ModContent.ProjectileType<SiriusMinion>();
            Item.shootSpeed = 10f;
            RarityUtil.Apply(Item, ModContent.RarityType<PureGreenRarity>());
        }
        /// <summary>统计其他仆从占用的栏位，检查是否还能容纳固定的三个仆从栏。</summary>
        public override void HoldItem(Player player)
        {
            float occupiedSlots = 0f;
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.owner == player.whoAmI && projectile.minion
                    && projectile.type != Item.shoot)
                    occupiedSlots += projectile.minionSlots;
            }
            hasThreeSlots = player.maxMinions - occupiedSlots >= 3f;
        }
        /// <summary>至少有三个空闲仆从栏位时允许召唤。</summary>
        public override bool CanUseItem(Player player) => hasThreeSlots;
        /// <summary>清除旧天狼星，并把固定三栏和三十帧攻击计时同步给新仆从。</summary>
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
                , Item.knockBack, player.whoAmI, 3f, 30f);
            return false;
        }
        /// <summary>现代分支查询流明材料，经典两版查询各自的原生光棱材料。</summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
            {
                string lumenName = RecipeUtil.IsModern(version) ? "Lumenyl" : "Lumenite";
                string clusterName = RecipeUtil.IsModern(version)
                    ? "ExodiumCluster" : "ExodiumClusterOre";
                RecipeMaterial[] materials =
                [
                    new(lumenName, 5),
                    new("RuinousSoul", 2),
                    new(clusterName, 12)
                ];
                if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] resolved
                    , materials))
                    continue;
                CreateRecipe()
                    .AddIngredient<SunGodStaff>()
                    .AddIngredient(resolved[0].Type, materials[0].Stack)
                    .AddIngredient(resolved[1].Type, materials[1].Stack)
                    .AddIngredient(resolved[2].Type, materials[2].Stack)
                    .AddTile(RecipeUtil.IsModern(version)
                        ? TileID.MythrilAnvil : TileID.LunarCraftingStation)
                    .Register();
            }
        }
    }
}
