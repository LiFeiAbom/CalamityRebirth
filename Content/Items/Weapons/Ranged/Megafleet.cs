using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 巨舰星炮：按 Classic 1.2 的高速单发机制移植，消耗坠落之星并发射当前星弹。
    /// 用户指定基础伤害为 1000，配方改为海龙、龙息与魔影锭，经济按现代 HotPink 档对齐。
    /// </summary>
    internal sealed class Megafleet : ModItem
    {
        /// <summary>坠落之星弹幕的实际弹速左右偏移范围。</summary>
        private const int SpreadPixels = 15;
        /// <summary>武器作为唯一装备只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用用户指定的 1000 基础伤害、七帧使用时间、十五击退和三十五弹速；
        /// 贴图保持原始 72×28 分辨率，不额外缩放；持握位置相对默认位置向左偏移十像素。
        /// </summary>
        public override void SetDefaults()
        {
            Item.damage = 1000;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 96;
            Item.height = 38;
            Item.useTime = 7;
            Item.useAnimation = 7;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 15f;
            Item.UseSound = SoundID.Item92;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<PlasmaBlast>();
            Item.shootSpeed = 35f;
            Item.useAmmo = AmmoID.FallenStar;
            RarityUtil.Apply(Item, ModContent.RarityType<HotPinkRarity>()
                , Item.buyPrice(2, 80, 0, 0));
        }
        /// <summary>持握位置相对默认位置向左平移十像素。</summary>
        public override Vector2? HoldoutOffset() => new Vector2(-10f, 0f);
        /// <summary>
        /// 每发在当前坠落之星弹幕的水平与垂直速度上加入正负 0.75 的随机散布。
        /// 自定义射击只生成一次当前弹药弹幕，返回 false 阻止默认射击重复生成。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            float speedX = velocity.X + Main.rand.Next(-SpreadPixels, SpreadPixels + 1) * 0.05f;
            float speedY = velocity.Y + Main.rand.Next(-SpreadPixels, SpreadPixels + 1) * 0.05f;
            Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY
                , type, damage, knockback, player.whoAmI);
            return false;
        }
        /// <summary>每次实际消耗坠落之星前有百分之九十五概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.Next(100) > 95;
        /// <summary>遍历三个灾厄版本并分别注册当前分支可用的配方。</summary>
        public override void AddRecipes()
        {
            foreach (CalamityRecipeVersion version in RecipeUtil.SupportedCalamityVersions)
                AddRecipeForVersion(version);
        }
        /// <summary>
        /// 使用指定分支的原生 ShadowspecBar 与对应终局制作站注册配方。
        /// 三个分支都优先使用 DraedonsForge；现代版仅在实际缺少该接口时回退 CosmicAnvil。
        /// </summary>
        /// <param name="version">当前适配的灾厄版本。</param>
        private void AddRecipeForVersion(CalamityRecipeVersion version)
        {
            string modName = RecipeUtil.GetModName(version);
            if (!CalamityCompatUtil.TryFindItem(modName, out ModItem shadowspecBar, "ShadowspecBar"))
                return;
            if (!RecipeUtil.TryResolveEndgameForge(version, out ModTile forge))
                return;
            CreateRecipe()
                .AddIngredient<Seadragon>()
                .AddIngredient<DragonsBreath>()
                .AddIngredient(shadowspecBar.Type, 5)
                .AddTile(forge.Type)
                .Register();
        }
    }
}
