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
    /// <summary>萨罗斯附身：固定消耗四个仆从栏并召唤按四栏强化的荣耀光环。</summary>
    internal sealed class SarosPossession : ModItem
    {
        /// <summary>当前是否至少有四个空闲仆从栏位。</summary>
        private bool hasFourSlots;
        /// <summary>武器只研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>设置六百八十一点召唤伤害、一百魔力和十帧使用时间。</summary>
        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 56;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.UseSound = SoundID.DD2_BetsyFlameBreath;
            Item.DamageType = DamageClass.Summon;
            Item.mana = 100;
            Item.damage = 681;
            Item.knockBack = 4f;
            Item.useTime = Item.useAnimation = 10;
            Item.shoot = ModContent.ProjectileType<RadiantResolutionAura>();
            Item.shootSpeed = 10f;
            RarityUtil.Apply(Item, ModContent.RarityType<BurnishedAuricRarity>());
        }
        /// <summary>统计其他仆从占用，检查是否还能容纳固定的四个仆从栏。</summary>
        public override void HoldItem(Player player)
        {
            float occupiedSlots = 0f;
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.owner == player.whoAmI && projectile.minion
                    && projectile.type != Item.shoot)
                    occupiedSlots += projectile.minionSlots;
            }
            hasFourSlots = player.maxMinions - occupiedSlots >= 4f;
        }
        /// <summary>至少有四个空闲仆从栏位时允许召唤。</summary>
        public override bool CanUseItem(Player player) => hasFourSlots;
        /// <summary>清除旧光环，并把固定四栏写入新光环的 ai[0]。</summary>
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
                , Item.knockBack, player.whoAmI, 4f);
            return false;
        }
        /// <summary>三个分支统一消耗原生暗日碎片并在终局熔炉制作。</summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
            {
                RecipeMaterial[] materials =
                [
                    new("DarksunFragment", 50)
                ];
                if (!RecipeUtil.TryResolveMaterials(version, out ModItem[] resolved
                    , materials)
                    || !RecipeUtil.TryResolveEndgameForge(version, out ModTile forge))
                    continue;
                CreateRecipe()
                    .AddIngredient<Sirius>()
                    .AddIngredient(resolved[0].Type, materials[0].Stack)
                    .AddTile(forge.Type)
                    .Register();
            }
        }
    }
}
