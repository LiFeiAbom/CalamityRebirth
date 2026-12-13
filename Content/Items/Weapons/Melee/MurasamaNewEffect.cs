using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 鬼妖村正：使用入鞘怀抱姿势、双段持握姿态与十四帧大型斩击。
    /// 物品本身隐藏默认绘制，手持期间的刀鞘、双臂和刀光均由独立弹幕负责。
    /// </summary>
    internal sealed class MurasamaNewEffect : ModItem
    {
        /// <summary>物品图标动画帧序号。</summary>
        private int frame;
        /// <summary>物品图标动画计时器。</summary>
        private int frameCounter;
        /// <summary>注册十三帧竖向图标动画，并关闭魂类描边以保留入鞘状态显示。</summary>
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Type, new DrawAnimationVertical(6, 13));
            ItemID.Sets.AnimatesAsSoul[Type] = false;
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用真实近战无攻速缩放职业、五帧持续使用和 20001 基础伤害。
        /// 主斩击弹幕在持续引导期间只允许存在一个。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 56;
            Item.height = 134;
            Item.damage = 20001;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.noMelee = true;
            Item.noUseGraphic = true;
            Item.channel = true;
            Item.useAnimation = 25;
            Item.useTime = 5;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.knockBack = 6.5f;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<MurasamaRebirthSlash>();
            Item.shootSpeed = 24f;
            RarityUtil.Apply(Item, ModContent.RarityType<CosmicPurpleRarity>());
        }
        /// <summary>让近战速度词缀和前缀系统识别这把真实近战武器。</summary>
        public override bool MeleePrefix() => true;
        /// <summary>在原有零暴击基础上追加 30% 暴击率。</summary>
        public override void ModifyWeaponCrit(Player player, ref float crit) => crit += 30f;
        /// <summary>手持该物品时维持一个零伤害持握弹幕。</summary>
        public override void HoldItem(Player player)
        {
            if (Main.dedServ || player.whoAmI != Main.myPlayer)
                return;
            int heldType = ModContent.ProjectileType<MurasamaRebirthHeld>();
            if (player.ownedProjectileCounts[heldType] > 0)
                return;
            Projectile.NewProjectileDirect(player.GetSource_ItemUse(Item), player.Center
                , Vector2.Zero, heldType, Item.damage, Item.knockBack, player.whoAmI);
        }
        /// <summary>引导斩击尚未结束时不再创建第二枚斩击，并检查神明吞噬者解锁条件。</summary>
        public override bool CanUseItem(Player player)
        {
            return player.ownedProjectileCounts[Item.shoot] <= 0 && IsUnlocked(player);
        }
        /// <summary>创建独立斩击弹幕并继承物品的 20001 基础伤害。</summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false;
        }
        /// <summary>未解锁时显示入鞘贴图，解锁后显示十三帧发光刀身动画。</summary>
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frameI
            , Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            Texture2D texture;
            if (IsUnlocked(Main.LocalPlayer))
            {
                texture = ModContent.Request<Texture2D>(Texture).Value;
                spriteBatch.Draw(texture, position, GetCurrentFrame(texture, true)
                    , Color.White, 0f, origin, scale, SpriteEffects.None, 0f);
            }
            else
            {
                texture = ModContent.Request<Texture2D>(
                    "CalamityRebirth/Content/Items/Weapons/Melee/MurasamaSheathed").Value;
                spriteBatch.Draw(texture, position, null, Color.White, 0f, origin, scale
                    , SpriteEffects.None, 0f);
            }
            return false;
        }
        /// <summary>世界中同样根据解锁状态切换入鞘与出鞘动画贴图。</summary>
        public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor
            , ref float rotation, ref float scale, int whoAmI)
        {
            Texture2D texture;
            if (IsUnlocked(Main.LocalPlayer))
            {
                texture = ModContent.Request<Texture2D>(Texture).Value;
                spriteBatch.Draw(texture, Item.position - Main.screenPosition
                    , GetCurrentFrame(texture, true), lightColor, 0f
                    , Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
            else
            {
                texture = ModContent.Request<Texture2D>(
                    "CalamityRebirth/Content/Items/Weapons/Melee/MurasamaSheathed").Value;
                spriteBatch.Draw(texture, Item.position - Main.screenPosition, null, lightColor
                    , 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
            }
            return false;
        }
        /// <summary>解锁后在世界物品上方叠加同步帧序的刀身辉光。</summary>
        public override void PostDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor
            , float rotation, float scale, int whoAmI)
        {
            if (!IsUnlocked(Main.LocalPlayer))
                return;
            Texture2D texture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Items/Weapons/Melee/MurasamaGlow").Value;
            spriteBatch.Draw(texture, Item.position - Main.screenPosition
                , GetCurrentFrame(texture, false), Color.White
                , 0f, Vector2.Zero, 1f, SpriteEffects.None, 0f);
        }
        /// <summary>
        /// 按两帧间隔推进十三帧图标动画；辉光绘制复用当前帧而不再次推进计时器。
        /// </summary>
        private Rectangle GetCurrentFrame(Texture2D texture, bool advance)
        {
            if (advance)
            {
                frameCounter++;
                if (frameCounter >= 2)
                {
                    frameCounter = 0;
                    frame = (frame + 1) % 13;
                }
            }
            return texture.Frame(verticalFrames: 13, frameY: frame);
        }
        /// <summary>神明吞噬者后解锁，并保留 Samuel Rodrigues 名称例外。</summary>
        private static bool IsUnlocked(Player player)
        {
            return CalamityCompatUtil.IsDevourerOfGodsDowned()
                || player.name == "Jetstream Sam"
                || player.name == "Samuel Rodrigues";
        }
    }
}
