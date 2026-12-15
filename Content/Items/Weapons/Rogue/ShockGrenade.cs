using CalamityRebirth.Content.Projectiles.Rogue;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Rogue
{
    /// <summary>
    /// 电击手雷：消耗一枚手雷并投出，撞击后爆裂成多枚追踪电击弹与范围电磁爆炸；
    /// 潜行打击会让手雷在爆炸时额外留下持续电击光环。
    /// </summary>
    internal sealed class ShockGrenade : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用九十点盗贼伤害、十八帧周期、一点击退与七点五基础弹速；
        /// 作为消耗品堆叠九百九十九枚，并采用黄色稀有度与六十金售价。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 14;
            Item.height = 30;
            Item.damage = 90;
            Item.DamageType = DamageUtil.GetRogueDamageClass();
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.consumable = true;
            Item.useAnimation = 18;
            Item.useTime = 18;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 1f;
            Item.autoReuse = true;
            Item.maxStack = 999;
            Item.shoot = ModContent.ProjectileType<ShockGrenadeProjectile>();
            Item.shootSpeed = 7.5f;
            RarityUtil.Apply(Item, ItemRarityID.Yellow, Item.buyPrice(0, 60, 0, 0));
        }
        /// <summary>
        /// 普通攻击沿用默认单发消耗流程；潜行条件满足时手动生成主弹、写入潜行标记并请求同步。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            if (!DamageUtil.StealthStrikeAvailable(player))
                return true;
            Projectile projectile = Projectile.NewProjectileDirect(source, position, velocity
                , type, damage, Item.knockBack, player.whoAmI);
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
        /// <summary>按当前经典灾厄分支的盗贼弹药消耗概率决定本次是否扣除一枚手雷。</summary>
        public override bool ConsumeItem(Player player)
            => DamageUtil.ConsumeRogueItem(player);
        /// <summary>在世界中持有时按物品旋转角叠加电击手雷的专用发光层。</summary>
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor
            , Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Texture2D glowTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Items/Weapons/Rogue/ShockGrenadeGlow").Value;
            Vector2 origin = new(glowTexture.Width * 0.5f, glowTexture.Height * 0.5f);
            spriteBatch.Draw(glowTexture, Item.Center - Main.screenPosition, null
                , Color.White, rotation, origin, 1f, SpriteEffects.None, 0f);
        }
        /// <summary>
        /// 三个分支都使用同一组基础材料：手雷十枚、火星管道板两块与纳米机器一份在工作台制作，
        /// 每次产出十枚；没有加载任何支持分支时不注册。
        /// </summary>
        public override void AddRecipes()
        {
            if (!ModLoader.HasMod("CalamityMod")
                && !ModLoader.HasMod("CalRD")
                && !ModLoader.HasMod("CalamityModClassicPreTrailer"))
                return;
            CreateRecipe(10)
                .AddIngredient(ItemID.Grenade, 10)
                .AddIngredient(ItemID.MartianConduitPlating, 2)
                .AddIngredient(ItemID.Nanites, 1)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
