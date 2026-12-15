using CalamityRebirth.Content.Items.Weapons.Ranged;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Systems.Graphic
{
    /// <summary>
    /// 在原版手持物品绘制之后额外绘制净化烈焰的发光遮罩。
    /// </summary>
    internal sealed class CleansingBlazeHeldGlowLayer : PlayerDrawLayer
    {
        /// <summary>将本层固定在原版手持物品之后。</summary>
        public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.HeldItem);
        /// <summary>只在正常玩家绘制阶段显示，跳过残影阴影阶段。</summary>
        public override bool GetDefaultVisibility(PlayerDrawSet drawInfo)
            => drawInfo.shadow == 0f;
        /// <summary>
        /// 使用目标版宽度减三十七像素的中心偏移、玩家朝向和重力方向复现发光武器位置。
        /// </summary>
        protected override void Draw(ref PlayerDrawSet drawInfo)
        {
            Player drawPlayer = drawInfo.drawPlayer;
            Item heldItem = drawInfo.heldItem;
            if (drawPlayer.JustDroppedAnItem
                || heldItem.type != ModContent.ItemType<CleansingBlaze>()
                || drawPlayer.frozen
                || drawPlayer.dead
                || heldItem.noUseGraphic
                || (drawPlayer.wet && heldItem.noWet)
                || !((drawPlayer.itemAnimation > 0 && heldItem.useStyle != ItemUseStyleID.None)
                    || (heldItem.holdStyle > 0 && !drawPlayer.pulley)))
                return;
            Texture2D itemTexture = Terraria.GameContent.TextureAssets.Item[heldItem.type].Value;
            Texture2D glowTexture = ModContent.Request<Texture2D>(
                "CalamityRebirth/Content/Items/Weapons/Ranged/CleansingBlazeGlow").Value;
            Vector2 center = itemTexture.Size() * 0.5f;
            int originOffsetX = (int)center.X - 37;
            Vector2 origin = new(-originOffsetX, glowTexture.Height * 0.5f);
            if (drawPlayer.direction == -1)
                origin = new(glowTexture.Width + originOffsetX, glowTexture.Height * 0.5f);
            SpriteEffects effects = drawPlayer.direction == 1
                ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
            if (drawPlayer.gravDir != 1f)
                effects |= SpriteEffects.FlipVertically;
            DrawData data = new(glowTexture
                , new Vector2((int)(drawPlayer.itemLocation.X - Main.screenPosition.X + center.X)
                    , (int)(drawPlayer.itemLocation.Y - Main.screenPosition.Y + center.Y))
                    - new Vector2(glowTexture.Width * 0.5f, 0f)
                , itemTexture.Bounds, Color.White, drawPlayer.itemRotation, origin
                , drawPlayer.GetAdjustedItemScale(heldItem), effects, 0);
            drawInfo.DrawDataCache.Add(data);
        }
    }
}
