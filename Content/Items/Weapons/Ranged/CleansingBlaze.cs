using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 净化烈焰：高速散射紫色宇宙火焰，火焰可穿透并施加弑神者狱火。
    /// </summary>
    internal sealed class CleansingBlaze : ModItem
    {
        /// <summary>唯一武器只计入一次研究解锁。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用二百九十点远程伤害、三帧间隔和十二帧动画，并以百分之九十概率节省凝胶。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 64;
            Item.height = 32;
            Item.damage = 290;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 3;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.UseSound = SoundID.Item34;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<EssenceFire>();
            Item.shootSpeed = 14f;
            Item.useAmmo = AmmoID.Gel;
            RarityUtil.Apply(Item, ModContent.RarityType<CosmicPurpleRarity>()
                , Item.buyPrice(2, 0, 0, 0));
        }
        /// <summary>枪口相对玩家向左偏移五像素。</summary>
        public override Vector2? HoldoutOffset() => new(-5f, 0f);
        /// <summary>
        /// 每次使用生成二至三枚独立散布的紫色火焰，并返回 false 避免默认射击重复生成。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int fireCount = Main.rand.Next(2, 4);
            for (int index = 0; index < fireCount; index++)
            {
                float speedX = velocity.X + Main.rand.Next(-15, 16) * 0.05f;
                float speedY = velocity.Y + Main.rand.Next(-15, 16) * 0.05f;
                Projectile.NewProjectile(source, position, new Vector2(speedX, speedY)
                    , type, damage, knockback, player.whoAmI);
            }
            return false;
        }
        /// <summary>每次实际消耗凝胶时有百分之九十概率取消消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player)
            => Main.rand.Next(100) >= 90;
        /// <summary>在世界中绘制与物品本体同尺寸的紫色发光遮罩。</summary>
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor
            , Color alphaColor, float rotation, float scale, int whoAmI)
        {
            Texture2D glowTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Items/Weapons/Ranged/CleansingBlazeGlow").Value;
            Vector2 origin = new(glowTexture.Width * 0.5f, glowTexture.Height * 0.5f);
            spriteBatch.Draw(glowTexture, Item.Center - Main.screenPosition, null
                , Color.White, rotation, origin, 1f, SpriteEffects.None, 0f);
        }
        /// <summary>注册现代、经典 1.4.2.101 与 CalRD 1.4.5.7 三种材料结构。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddClassicRecipe();
            AddCalRDRecipe();
        }
        /// <summary>现代 1.4.4 使用十份宇宙锭在宇宙砧制作。</summary>
        private void AddModernRecipe()
        {
            if (!CalamityCompatUtil.TryFindItem("CalamityMod", out ModItem bar, "CosmiliteBar")
                || !CalamityCompatUtil.TryFindTile("CalamityMod", out ModTile anvil, "CosmicAnvil"))
                return;
            CreateRecipe()
                .AddIngredient(bar.Type, 10)
                .AddTile(anvil.Type)
                .Register();
        }
        /// <summary>经典 1.4.2.101 使用十二份宇宙锭在嘉登熔炉制作。</summary>
        private void AddClassicRecipe()
        {
            if (!CalamityCompatUtil.TryFindItem("CalamityModClassicPreTrailer"
                    , out ModItem bar, "CosmiliteBar")
                || !CalamityCompatUtil.TryFindTile("CalamityModClassicPreTrailer"
                    , out ModTile forge, "DraedonsForge"))
                return;
            CreateRecipe()
                .AddIngredient(bar.Type, 12)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>CalRD 1.4.5.7 使用十二份宇宙锭和六份噩梦燃料或恒温能量。</summary>
        private void AddCalRDRecipe()
        {
            if (!CalamityCompatUtil.TryFindItem("CalRD", out ModItem bar, "CosmiliteBar"))
                return;
            CreateRecipe()
                .AddIngredient(bar.Type, 12)
                .AddRecipeGroup("NForEE", 6)
                .AddTile(TileID.LunarCraftingStation)
                .Register();
        }
    }
}
