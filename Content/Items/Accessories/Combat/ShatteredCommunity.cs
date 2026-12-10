using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using System.IO;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CalamityRebirth.Content.Items.Accessories.Combat
{
    /// <summary>
    /// 幻灭心元石：固定使用归一心元石最高档面板。
    /// 当前版本已移除怒气、等级与相关界面，只保留饰品本体、固定属性和获取互斥结构。
    /// </summary>
    internal sealed class ShatteredCommunity : ModItem
    {
        /// <summary>每级所需的基础怒气模式伤害。</summary>
        internal const long BaseLevelCost = 400000L;
        /// <summary>最高等级。</summary>
        internal const int MaxLevel = 25;
        /// <summary>当前物品等级。</summary>
        internal int level;
        /// <summary>在怒气模式中累计造成的有效伤害。</summary>
        internal long totalRageDamage;
        /// <summary>注册五帧灵魂动画与研究数量。</summary>
        public override void SetStaticDefaults()
        {
            Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(7, 5));
            ItemID.Sets.AnimatesAsSoul[Type] = true;
            ItemID.Sets.ShimmerTransformToItem[Type] = ModContent.ItemType<TheCommunity>();
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>设置现代原版的二十像素判定、Hot Pink 稀有度与二铂金八十金价格。</summary>
        public override void SetDefaults()
        {
            Item.width = 20;
            Item.height = 20;
            Item.accessory = true;
            RarityUtil.Apply(Item, ModContent.RarityType<HotPinkRarity>(), Item.buyPrice(2, 80, 0, 0));
        }
        /// <summary>工具提示需要读取物品自身等级，因此克隆时同步两个持久字段。</summary>
        public override ModItem Clone(Item newEntity)
        {
            ShatteredCommunity clone = (ShatteredCommunity)base.Clone(newEntity);
            clone.level = level;
            clone.totalRageDamage = totalRageDamage;
            return clone;
        }
        /// <summary>装备时点亮固定面板，并把当前物品实例交给玩家累计等级伤害。</summary>
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            modPlayer.shatteredCommunity = true;
            modPlayer.shatteredCommunityItem = this;
        }
        /// <summary>幻灭心元石不能主动使用。</summary>
        public override bool CanUseItem(Player player) => false;
        /// <summary>归一心元石与幻灭心元石双向互斥。</summary>
        public override bool CanAccessoryBeEquippedWith(Item equippedItem, Item incomingItem
            , Player player) => incomingItem.type != ModContent.ItemType<TheCommunity>();
        /// <summary>在地面掉落时发出稳定的紫色微光。</summary>
        public override void PostUpdate()
        {
            Lighting.AddLight(Item.Center, 0.92f * Main.essScale
                , 0.42f * Main.essScale, 0.92f * Main.essScale);
        }
        /// <summary>返回指定等级升到下一级所需的增量伤害。</summary>
        internal static long LevelCost(int targetLevel) => BaseLevelCost * targetLevel;
        /// <summary>返回从零升到指定等级所需的累计伤害。</summary>
        internal static long CumulativeLevelCost(int targetLevel) =>
            BaseLevelCost / 2L * targetLevel * (targetLevel + 1);
        /// <summary>累加怒气模式期间的实际伤害并按二次曲线升级。</summary>
        internal void AccumulateRageDamage(Player player, long damage)
        {
            if (damage <= 0L)
                return;
            totalRageDamage += damage;
            if (level >= MaxLevel || totalRageDamage <= CumulativeLevelCost(level + 1))
                return;
            level++;
            Item.NetStateChanged();
            PlayLevelUpEffects(player);
        }
        /// <summary>生成 DD2 紫色光柱、空间音效与升级战斗文本。</summary>
        private void PlayLevelUpEffects(Player player)
        {
            if (Main.dedServ)
                return;
            var source = player.GetSource_Accessory(Item);
            Projectile effect = Projectile.NewProjectileDirect(source
                , player.Center + new Vector2(0f, 800f), Vector2.Zero
                , ProjectileID.DD2ElderWins, 0, 0f, player.whoAmI);
            effect.friendly = false;
            effect.hostile = false;
            effect.timeLeft = 107;
            effect.MaxUpdates = 2;
            SoundStyle levelSound = SoundID.DD2_EtherianPortalDryadTouch with
            {
                Volume = SoundID.DD2_EtherianPortalDryadTouch.Volume * 1.4f
            };
            SoundEngine.PlaySound(levelSound, player.Center);
            CombatText.NewText(new Rectangle((int)player.Center.X, (int)player.Center.Y, 1, 1)
                , new Color(236, 209, 236)
                , Language.GetTextValue("Mods.CalamityRebirth.Items.ShatteredCommunity.LevelUpText"));
        }
        /// <summary>把等级、升级进度和累计怒气模式伤害写入工具提示。</summary>
        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            string levelState = Language.GetText(
                "Mods.CalamityRebirth.Items.ShatteredCommunity.LevelState")
                .Format(level, MaxLevel, level).ToString();
            string progressState;
            if (level < MaxLevel)
            {
                long progress = totalRageDamage - CumulativeLevelCost(level);
                long required = LevelCost(level + 1);
                double percent = required > 0L
                    ? System.Math.Clamp(progress * 100D / required, 0D, 100D) : 100D;
                progressState = Language.GetText(
                    "Mods.CalamityRebirth.Items.ShatteredCommunity.LevelProgress")
                    .Format(percent.ToString("0.00"), totalRageDamage).ToString();
            }
            else
            {
                progressState = Language.GetText(
                    "Mods.CalamityRebirth.Items.ShatteredCommunity.LevelMaximum")
                    .Format(totalRageDamage).ToString();
            }
            foreach (TooltipLine line in tooltips)
            {
                line.Text = line.Text.Replace("[SHATTERED_LEVEL]", levelState)
                    .Replace("[SHATTERED_PROGRESS]", progressState);
            }
        }
        /// <summary>保存物品等级与怒气模式累计伤害。</summary>
        public override void SaveData(TagCompound tag)
        {
            tag.Add("level", level);
            tag.Add("totalRageDamage", totalRageDamage);
        }
        /// <summary>读取并限制等级和累计伤害的有效范围。</summary>
        public override void LoadData(TagCompound tag)
        {
            level = System.Math.Clamp(tag.GetInt("level"), 0, MaxLevel);
            totalRageDamage = System.Math.Max(0L, tag.GetLong("totalRageDamage"));
        }
        /// <summary>同步等级与累计怒气模式伤害。</summary>
        public override void NetSend(BinaryWriter writer)
        {
            writer.Write(level);
            writer.Write(totalRageDamage);
        }
        /// <summary>接收并限制等级和累计伤害。</summary>
        public override void NetReceive(BinaryReader reader)
        {
            level = System.Math.Clamp(reader.ReadInt32(), 0, MaxLevel);
            totalRageDamage = System.Math.Max(0L, reader.ReadInt64());
        }
        /// <summary>按原版零点五倍库存尺寸绘制大型灵魂动画。</summary>
        public override bool PreDrawInInventory(SpriteBatch spriteBatch, Vector2 position
            , Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
        {
            float wantedScale = System.Math.Max(scale, 0.5f * Main.inventoryScale);
            position += new Vector2(0f, 2f) * wantedScale;
            if (itemColor == Color.Transparent)
                itemColor = Color.White;
            spriteBatch.Draw(TextureAssets.Item[Type].Value, position, frame
                , itemColor.MultiplyRGB(drawColor), 0f, origin, wantedScale
                , SpriteEffects.None, 0f);
            return true;
        }
    }
}
