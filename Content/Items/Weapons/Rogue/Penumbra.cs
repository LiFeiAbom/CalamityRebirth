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
    /// 半影：投出一枚暗影炸弹，消失时向四周释放追踪灵魂；
    /// 潜行打击会把炸弹直接送到光标位置，并释放数量更多的灵魂。
    /// </summary>
    internal sealed class Penumbra : ModItem
    {
        /// <summary>基础投掷速度，也是追踪灵魂期望速度的换算基准。</summary>
        public static float ShootSpeed = 8f;
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用一千六百点盗贼伤害、四十帧周期、十六点额外暴击、八点击退与基础弹速八点；
        /// 物品采用宇宙紫稀有度与二铂金购买价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 46;
            Item.height = 32;
            Item.damage = 1600;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.crit = 16;
            Item.autoReuse = true;
            Item.noUseGraphic = true;
            Item.noMelee = true;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.UseSound = SoundID.Item103;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.knockBack = 8f;
            Item.shoot = ModContent.ProjectileType<PenumbraBomb>();
            Item.shootSpeed = ShootSpeed;
            RarityUtil.Apply(Item, ModContent.RarityType<CosmicPurpleRarity>()
                , Item.buyPrice(2, 0, 0, 0));
        }
        /// <summary>
        /// 普通攻击走默认单发流程；潜行攻击根据玩家中心到鼠标世界的方向与距离计算落点，
        /// 在光标附近以竖直向上零点五的速度生成炸弹，并同步潜行标记与次 AI 参数。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Vector2 realPlayerPosition = player.RotatedRelativePoint(player.MountedCenter, true);
            float mouseXDistance = Main.mouseX + Main.screenPosition.X - realPlayerPosition.X;
            float mouseYDistance = Main.mouseY + Main.screenPosition.Y - realPlayerPosition.Y;
            if (player.gravDir == -1f)
            {
                mouseYDistance = Main.screenPosition.Y + Main.screenHeight - Main.mouseY
                    - realPlayerPosition.Y;
            }
            if ((float.IsNaN(mouseXDistance) && float.IsNaN(mouseYDistance))
                || (mouseXDistance == 0f && mouseYDistance == 0f))
            {
                mouseXDistance = player.direction;
                mouseYDistance = 0f;
            }
            realPlayerPosition += new Vector2(mouseXDistance, mouseYDistance);
            Projectile projectile = Projectile.NewProjectileDirect(source, realPlayerPosition
                , new Vector2(0f, -0.5f), type, damage, Item.knockBack, player.whoAmI
                , 0f, 1f);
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
        /// <summary>按当前实际加载的版本分支分别注册对应材料与制作站的配方。</summary>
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
        /// 现代分支使用宇宙锭八块、梦魇燃料二十份与毁灭之魂六份，在宇宙砧制作。
        /// </summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("CosmiliteBar", 8),
                new("NightmareFuel", 20),
                new("RuinousSoul", 6)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalamityMod", out ModTile anvil
                    , "CosmicAnvil"))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(anvil.Type)
                .Register();
        }
        /// <summary>
        /// 经典灾厄分支使用宇宙锭六块、梦魇燃料二十四份与毁灭之魂六份，在嘉登熔炉制作。
        /// </summary>
        private void AddCalRDRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("CosmiliteBar", 6),
                new("NightmareFuel", 24),
                new("RuinousSoul", 6)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.CalRD
                , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalRD", out ModTile forge
                    , "DraedonsForge"))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>
        /// 经典分支没有专属物品，但全部材料与嘉登熔炉均存在，
        /// 因此采用宇宙锭六块、梦魇燃料二十四份与毁灭之魂六份的嘉登熔炉配方。
        /// </summary>
        private void AddClassicRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("CosmiliteBar", 6),
                new("NightmareFuel", 24),
                new("RuinousSoul", 6)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Classic142
                , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalamityModClassicPreTrailer"
                    , out ModTile forge, "DraedonsForge"))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(forge.Type)
                .Register();
        }
    }
}
