using CalamityRebirth.Content.Projectiles.Ranged;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
    /// <summary>
    /// 龙息：按 Public 1.3 的六弹丸点射与右键混合全自动机制移植。
    /// 点射后延迟与右键百分之二十伤害惩罚均已取消，战斗面板提高到二百六十。
    /// </summary>
    internal sealed class DragonsBreath : ModItem
    {
        /// <summary>每次射击生成的弹丸数量。</summary>
        private const int PelletsPerShot = 6;
        /// <summary>右键全自动相对普通使用间隔的倍率。</summary>
        private const float FullAutoFireRateMultiplier = 0.8f;
        /// <summary>相邻弹丸之间的基础弧度间隔。</summary>
        private const float Spread = 0.018f;
        /// <summary>右键需要允许持续触发，才能形成连续混合全自动。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ItemID.Sets.ItemsThatAllowRepeatedRightClick[Type] = true;
        }
        /// <summary>
        /// 使用二百六十点远程伤害、九帧单次使用时间和十八帧完整点射动画；
        /// 物品判定框采用用户提供的 58×36 贴图尺寸；
        /// 经济项按现代版对齐为 BurnishedAuric 与二铂金四十金。
        /// </summary>
        public override void SetDefaults()
        {
            Item.damage = 260;
            Item.DamageType = DamageClass.Ranged;
            Item.width = 58;
            Item.height = 36;
            Item.useTime = 9;
            Item.useAnimation = 18;
            Item.autoReuse = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 6.5f;
            Item.shoot = ModContent.ProjectileType<DragonsBreathRound>();
            Item.shootSpeed = 12f;
            Item.useAmmo = AmmoID.Bullet;
            RarityUtil.Apply(Item, ModContent.RarityType<BurnishedAuricRarity>()
                , Item.buyPrice(2, 40, 0, 0));
        }
        /// <summary>右键使用额外功能，但不再缩短伤害；只保留百分之二十的射速加快。</summary>
        public override bool AltFunctionUse(Player player) => true;
        /// <summary>右键全自动的使用间隔缩短到普通点射的百分之八十。</summary>
        public override float UseTimeMultiplier(Player player)
            => player.altFunctionUse == 2 ? FullAutoFireRateMultiplier : 1f;
        /// <summary>武器贴图相对默认持握位置向左五像素、向下五像素。</summary>
        public override Vector2? HoldoutOffset() => new Vector2(-5f, 5f);
        /// <summary>每次实际消耗判定有百分之六十六概率取消子弹消耗。</summary>
        public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextFloat() > 0.66f;
        /// <summary>
        /// 左键第一发发射六枚当前子弹，第二发发射六枚紧凑龙息弹；
        /// 右键发射六枚随机混合弹丸，扩大散射并加快射速，但保持完整伤害。
        /// 每次点射结束后不再设置额外复用延迟。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
            , Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item38, position);
            bool spawnDragonDust = false;
            int[] projectileTypes = new int[PelletsPerShot];
            float spreadMultiplier = 1f;
            if (player.altFunctionUse == 2)
            {
                for (int i = 0; i < PelletsPerShot; i++)
                    projectileTypes[i] = type;
                int dragonRoundsAdded = 0;
                while (dragonRoundsAdded < PelletsPerShot / 2)
                {
                    int index = Main.rand.Next(PelletsPerShot);
                    if (projectileTypes[index] == Item.shoot)
                        continue;
                    projectileTypes[index] = Item.shoot;
                    dragonRoundsAdded++;
                }
                spreadMultiplier = 1.52f;
            }
            else if (player.itemAnimation == player.itemAnimationMax - 1)
            {
                for (int i = 0; i < PelletsPerShot; i++)
                    projectileTypes[i] = type;
            }
            else
            {
                SoundEngine.PlaySound(SoundID.Item74, position);
                for (int i = 0; i < PelletsPerShot; i++)
                    projectileTypes[i] = Item.shoot;
                spreadMultiplier = 0.5f;
                spawnDragonDust = true;
            }
            float angleOffset = Spread * -0.5f * (PelletsPerShot - 1) * spreadMultiplier;
            for (int i = 0; i < PelletsPerShot; i++)
            {
                Vector2 pelletVelocity = velocity.RotatedBy(angleOffset);
                Projectile.NewProjectile(source, position, pelletVelocity, projectileTypes[i]
                    , damage, knockback, player.whoAmI);
                angleOffset += Spread * spreadMultiplier;
                if (spawnDragonDust)
                    SpawnDragonDust(position, pelletVelocity);
            }
            return false;
        }
        /// <summary>龙息第二发每颗弹丸生成三十枚烟火混合尘，并让四分之一尘流向上方。</summary>
        private void SpawnDragonDust(Vector2 position, Vector2 velocity)
        {
            position += velocity.SafeNormalize(Vector2.Zero) * Item.width * Item.scale * 0.71f;
            for (int i = 0; i < 30; i++)
            {
                int dustType = Main.rand.Next(6) switch
                {
                    0 => 262,
                    1 or 2 => 54,
                    _ => 53
                };
                float dustSpeed = Main.rand.NextFloat(3f, 13f);
                Vector2 dustVelocity = new Vector2(dustSpeed, 0f).RotatedBy(velocity.ToRotation())
                    .RotatedBy(-0.06f).RotatedByRandom(0.12f);
                if (Main.rand.NextBool(4))
                {
                    dustVelocity = Vector2.Lerp(dustVelocity
                        , -Vector2.UnitY * dustVelocity.Length()
                        , Main.rand.NextFloat(0.6f, 0.85f)) * 0.6f;
                }
                int index = Dust.NewDust(position, 1, 1, dustType, dustVelocity.X
                    , dustVelocity.Y, 0, default, Main.rand.NextFloat(0.5f, 1.6f));
                Main.dust[index].noGravity = true;
                Main.dust[index].position = position;
            }
        }
    }
}
