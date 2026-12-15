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
    /// 光噬者：左键连射高穿透外神火焰并周期性发射光弹，右键发射追踪粘连的爆裂光束。
    /// </summary>
    internal sealed class Photoviscerator : ModItem
    {
        /// <summary>右键主弹相对基础伤害的四点二七倍倍率。</summary>
        private const double AltFireDamageMult = 4.27;
        /// <summary>右键主弹固定飞行速度。</summary>
        private const float AltFireShootSpeed = 17f;
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用二百五十点远程伤害、两帧间隔和十帧动画，所有射击均消耗凝胶并由动态弹幕类型决定左右键。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 84;
            Item.height = 30;
            Item.damage = 495;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 2;
            Item.useAnimation = 10;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 2f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shootSpeed = 6f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ModContent.RarityType<ExoticRainbowRarity>()
                , Item.buyPrice(2, 40, 0, 0));
        }
        /// <summary>允许右键触发追踪爆裂光束。</summary>
        public override bool AltFunctionUse(Player player) => true;
        /// <summary>根据左右键切换弹幕类型、射速和使用动画。</summary>
        public override bool CanUseItem(Player player)
        {
            if (player.altFunctionUse == 2)
            {
                Item.shoot = ModContent.ProjectileType<ExoLightBurst>();
                Item.useTime = Item.useAnimation = 27;
            }
            else
            {
                Item.useTime = 2;
                Item.useAnimation = 10;
                Item.shoot = ModContent.ProjectileType<ExoFire>();
            }
            return base.CanUseItem(player);
        }
        /// <summary>枪口相对玩家向左偏移十五像素。</summary>
        public override Vector2? HoldoutOffset() => new(-15f, 0f);
        /// <summary>
        /// 右键生成一枚高伤害追踪弹；左键生成两枚外神火焰，并在动画首帧有八分之一概率追加一对光弹。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (player.altFunctionUse == 2)
            {
                position += velocity.ToRotation().ToRotationVector2() * 80f;
                Projectile.NewProjectile(source, position
                    , velocity.SafeNormalize(Vector2.Zero) * AltFireShootSpeed
                    , ModContent.ProjectileType<ExoLightBurst>()
                    , (int)(damage * AltFireDamageMult), Item.knockBack, player.whoAmI);
                return false;
            }
            for (int index = 0; index < 2; index++)
            {
                Vector2 fireVelocity = velocity.RotatedByRandom(0.05f);
                Projectile.NewProjectile(source, position, fireVelocity, type, damage
                    , Item.knockBack, player.whoAmI);
            }
            if (Main.rand.NextBool(8))
            {
                for (int index = 0; index < 2; index++)
                {
                    Vector2 bombVelocity = velocity * 2f;
                    position += bombVelocity.ToRotation().ToRotationVector2() * 64f;
                    int direction = (index == 0).ToDirectionInt();
                    bombVelocity = bombVelocity.RotatedBy(0.2f * direction);
                    Projectile bomb = Projectile.NewProjectileDirect(source, position, bombVelocity
                        , ModContent.ProjectileType<ExoLightBomb>(), damage
                        , Item.knockBack, player.whoAmI);
                    bomb.localAI[1] = direction;
                    bomb.netUpdate = true;
                }
            }
            return false;
        }
        /// <summary>每次实际消耗凝胶时有百分之九十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= 90;
        /// <summary>按现代、经典 1.4.2.101 与 CalRD 1.4.5.7 分别注册终件配方。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddClassicRecipe();
            AddCalRDRecipe();
        }
        /// <summary>现代 1.4.4 使用对应重命名武器、亡日之风与奇迹物质在嘉登熔炉制作。</summary>
        private void AddModernRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("ChromaticEruption"),
                new("HalleysInferno"),
                new("DeadSunsWind"),
                new("MiracleMatter")
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Modern
                    , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalamityMod"
                    , out ModTile forge, "DraedonsForge"))
                return;
            CreateRecipe()
                .AddMaterials(items, materials)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>经典 1.4.2.101 消耗本工程前置和其原生高阶材料。</summary>
        private void AddClassicRecipe()
        {
            RecipeMaterial[] materials =
            {
                new("NightmareFuel", 5),
                new("EndothermicEnergy", 5),
                new("CosmiliteBar", 5),
                new("DarksunFragment", 5),
                new("HellcasterFragment", 3),
                new("Phantoplasm", 5),
                new("AuricOre", 25)
            };
            if (!RecipeUtil.TryResolveMaterials(CalamityRecipeVersion.Classic142
                    , out ModItem[] items, materials)
                || !CalamityCompatUtil.TryFindTile("CalamityModClassicPreTrailer"
                    , out ModTile forge, "DraedonsForge"))
                return;
            CreateRecipe()
                .AddIngredient<ElementalEruption>()
                .AddIngredient<CleansingBlaze>()
                .AddMaterials(items, materials)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>CalRD 1.4.5.7 消耗本工程三件前置和四份原生圣金源锭。</summary>
        private void AddCalRDRecipe()
        {
            if (!CalamityCompatUtil.TryFindItem("CalRD", out ModItem auricBar
                    , "AuricBar")
                || !CalamityCompatUtil.TryFindTile("CalRD", out ModTile forge
                    , "DraedonsForge"))
                return;
            CreateRecipe()
                .AddIngredient<ElementalEruption>()
                .AddIngredient<CleansingBlaze>()
                .AddIngredient<HalleysInferno>()
                .AddIngredient(auricBar.Type, 4)
                .AddTile(forge.Type)
                .Register();
        }
    }
}
