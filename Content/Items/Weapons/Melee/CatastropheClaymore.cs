using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 灾变阔剑：困难模式近战剑，挥砍发射随机形态火花。
    /// </summary>
    internal sealed class CatastropheClaymore : ModItem
    {
        /// <summary>该链中每件武器只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用该武器链既定战斗面板，并采用现代淡紫稀有度的三十五金币价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 60;
            Item.damage = 85;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = Item.useTime = 23;
            Item.useTurn = false;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.25f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            RarityUtil.Apply(Item, ItemRarityID.LightPurple);
            Item.shoot = ModContent.ProjectileType<CatastropheClaymoreSparkle>();
            Item.shootSpeed = 11f;
        }
        /// <summary>
        /// 发射一枚随机形态火花，并以发射玩家索引作为弹幕归属。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback
                , player.whoAmI, Main.rand.Next(3));
            return false;
        }
        /// <summary>修正大型剑身挥砍位置并生成粉色精灵尘。</summary>
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            CRUtil.BetterSwing(player);
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height
                    , DustID.PinkFairy);
            }
        }
        /// <summary>三分之一概率对 NPC 施加灵液、三级狱火与二级霜燃。</summary>
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            if (!Main.rand.NextBool(3))
                return;
            ApplyElementalDebuffs(target);
        }
        /// <summary>PvP 使用相同概率与减益组合。</summary>
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            if (!Main.rand.NextBool(3))
                return;
            ApplyElementalDebuffs(target);
        }
        /// <summary>注销灾厄版本时仍注册诅咒焰与灵液两条原版材料分支。</summary>
        public override void AddRecipes()
        {
            if (!ModLoader.HasMod("CalamityMod")
                && !ModLoader.HasMod("CalamityModClassicPreTrailer")
                && !ModLoader.HasMod("CalRD"))
                return;
            AddRecipe(ItemID.CursedFlame);
            AddRecipe(ItemID.Ichor);
        }
        /// <summary>为一种世界邪恶材料创建完整灾变阔剑配方。</summary>
        private void AddRecipe(int evilMaterial)
        {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.HallowedBar, 10);
            recipe.AddIngredient(ItemID.CrystalShard, 15);
            recipe.AddIngredient(ItemID.SoulofNight, 5);
            recipe.AddIngredient(evilMaterial, 5);
            recipe.AddIngredient(ItemID.SoulofMight, 3);
            recipe.AddIngredient(ItemID.SoulofSight, 3);
            recipe.AddIngredient(ItemID.SoulofFright, 3);
            recipe.AddTile(TileID.MythrilAnvil);
            recipe.Register();
        }
        /// <summary>把灾变阔剑的三项命中减益同时施加到 NPC 或 PvP 玩家。</summary>
        private static void ApplyElementalDebuffs(Entity target)
        {
            switch (target)
            {
                case NPC npc:
                    npc.AddBuff(BuffID.Ichor, 60);
                    npc.AddBuff(BuffID.OnFire3, 180);
                    npc.AddBuff(BuffID.Frostburn2, 120);
                    break;
                case Player player:
                    player.AddBuff(BuffID.Ichor, 60);
                    player.AddBuff(BuffID.OnFire3, 180);
                    player.AddBuff(BuffID.Frostburn2, 120);
                    break;
            }
        }
    }
}
