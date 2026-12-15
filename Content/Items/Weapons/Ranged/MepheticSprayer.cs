using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 瘟疫喷吐器：持续消耗凝胶喷射腐蚀火焰，命中时施加瘟疫减益。
    /// </summary>
    internal sealed class MepheticSprayer : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用一百一十点远程伤害、十帧间隔和三十帧使用动画，所有实际射击均消耗凝胶。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 76;
            Item.height = 36;
            Item.damage = 110;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 10;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<CorossiveFlames>();
            Item.shootSpeed = 7.5f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ItemRarityID.Yellow, Item.buyPrice(0, 80, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移十像素。</summary>
        public override Vector2? HoldoutOffset() => new(-10f, 0f);
        /// <summary>
        /// 现代分支使用当前灾厄的合成路径；两个经典分支通过 Boss 掉落获取。
        /// </summary>
        public override void AddRecipes()
        {
            RecipeMaterial[] materials =
            {
                new("SparkSpreader"),
                new("InfectedArmorPlating", 5),
                new("PlagueCellCanister", 10)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(TileID.MythrilAnvil)
                .Register();
        }
    }
}
