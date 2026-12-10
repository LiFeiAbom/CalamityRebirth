using CalamityRebirth.Content.Projectiles.Magic;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Magic
{
    /// <summary>
    /// 绝学法杖：移植经典版高穿透反弹光束、法球与追踪弹链，伤害按用户要求固定为 999。
    /// </summary>
    internal sealed class Fabstaff : ModItem
    {
        /// <summary>作为法杖参与原版法杖绘制判定，并且只需要研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用经典面板：999 魔法伤害、50 魔力、20 帧使用时间、5 击退和 6 弹速。
        /// 稀有度保留红色，售价使用经典版五铂金。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 84;
            Item.height = 84;
            Item.damage = 999;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 50;
            Item.useTime = 20;
            Item.useAnimation = 20;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.UseSound = SoundID.Item60;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<FabRay>();
            Item.shootSpeed = 6f;
            RarityUtil.Apply(Item, ItemRarityID.Red, Item.buyPrice(5, 0, 0, 0));
        }
        /// <summary>持握位置相对默认枪口向左移动五像素。</summary>
        public override Vector2? HoldoutOffset() => new(-5f, 0f);
        /// <summary>名称颜色沿用经典绝学法杖的彩虹紫特效，在每次提示刷新时重新取样。</summary>
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            foreach (TooltipLine tooltip in tooltips)
            {
                if (tooltip.Mod == "Terraria" && tooltip.Name == "ItemName")
                    tooltip.OverrideColor = new Color(Main.DiscoR, 100, 255);
            }
        }
        /// <summary>分别为两个经典灾厄分支注册使用其原生材料的配方。</summary>
        public override void AddRecipes()
        {
            AddClassicRecipe("CalamityModClassicPreTrailer");
            AddClassicRecipe("CalRD");
        }
        /// <summary>
        /// 经典配方固定为彩虹魔杖、幻影质一百、幻影锭五十和嘉登熔炉；
        /// 任一弱依赖材料缺失时跳过该分支，不生成半成品配方。
        /// </summary>
        private void AddClassicRecipe(string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>("Phantoplasm", out ModItem phantoplasm)
                || !mod.TryFind<ModItem>("ShadowspecBar", out ModItem shadowspecBar)
                || !mod.TryFind<ModTile>("DraedonsForge", out ModTile forge))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.RainbowRod)
                .AddIngredient(phantoplasm.Type, 100)
                .AddIngredient(shadowspecBar.Type, 50)
                .AddTile(forge.Type)
                .Register();
        }
    }
}
