using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Content.Projectiles.Melee;
using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Melee
{
    /// <summary>
    /// 破灭魔王剑：散射三把誓言镰刀，并以准星轴为轴召唤上下对称的恶魔叉阵。
    /// </summary>
    internal sealed class DevilsDevastation : ModItem
    {
        /// <summary>三把誓言镰刀相对准星方向的最大展开角。</summary>
        private const int OathbladeSpreadDegrees = 8;
        /// <summary>上下两端的恶魔叉组数。</summary>
        private const int ForkGroups = 3;
        /// <summary>每组向同一方向发射的恶魔叉数量。</summary>
        private const int ForksPerGroup = 3;
        /// <summary>每次近战命中追加的无倍率面板伤害倍数。</summary>
        private const float BonusDamageMultiplier = 4f;
        /// <summary>该终局武器只需研究一次。</summary>
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }
        /// <summary>
        /// 使用该武器链的十四帧挥砍、520 伤害与 6.75 击退，并采用现代暗紫稀有度和两铂金价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 118;
            Item.height = 118;
            Item.damage = 520;
            Item.DamageType = DamageClass.Melee;
            Item.useAnimation = 14;
            Item.useTime = 14;
            Item.useTurn = false;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 6.75f;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            RarityUtil.Apply(Item, ModContent.RarityType<CosmicPurpleRarity>());
            Item.shoot = ModContent.ProjectileType<Oathblade>();
            Item.shootSpeed = 28f;
        }
        /// <summary>
        /// 生成三把誓言镰刀；随后从下方生成三组、每组三把恶魔叉。
        /// </summary>
        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source
            , Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int angle = -OathbladeSpreadDegrees
                ; angle <= OathbladeSpreadDegrees
                ; angle += OathbladeSpreadDegrees)
            {
                Vector2 spreadVelocity = velocity.RotatedBy(MathHelper.ToRadians(angle));
                Projectile.NewProjectile(source, position, spreadVelocity, type, damage
                    , knockback, player.whoAmI);
            }
            Vector2 mouseWorld = Main.MouseWorld;
            int forkType = ModContent.ProjectileType<DemonFork>();
            for (int group = 0; group < ForkGroups; group++)
            {
                Vector2 spawn = new(
                    player.Center.X + Main.rand.Next(201) * -player.direction
                        + mouseWorld.X - player.position.X,
                    player.MountedCenter.Y + 600f);
                spawn.X = (spawn.X + player.Center.X) / 2f + Main.rand.Next(-200, 201);
                spawn.Y += 100f * group;
                spawn.Y = MathHelper.Clamp(spawn.Y, 16f, Main.maxTilesY * 16f - 16f);
                Vector2 direction = mouseWorld - spawn;
                if (direction.Y < 0f)
                    direction.Y *= -1f;
                if (direction.Y < 20f)
                    direction.Y = 20f;
                direction = direction.SafeNormalize(Vector2.UnitX * player.direction)
                    * Item.shootSpeed;
                direction.X += Main.rand.NextFloat(-40f, 40f) * 0.02f;
                direction.Y += Main.rand.NextFloat(-40f, 40f) * 0.02f;
                direction.Y *= -1f;
                for (int i = 0; i < ForksPerGroup; i++)
                {
                    Projectile.NewProjectile(source, spawn, direction, forkType, damage
                        , knockback, player.whoAmI);
                }
            }
            return false;
        }
        /// <summary>修正大型剑身挥砍位置并生成暗影束粉尘。</summary>
        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            CRUtil.BetterSwing(player);
            if (Main.rand.NextBool(3))
            {
                Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height
                    , DustID.ShadowbeamStaff);
            }
        }
        /// <summary>
        /// 将四倍裸面板追加伤害合并进主 NPC 命中，避免再次调用 StrikeNPC 造成独立同步与潜在重入。
        /// </summary>
        public override void ModifyHitNPC(Player player, NPC target
            , ref NPC.HitModifiers modifiers)
        {
            modifiers.FlatBonusDamage += GetBonusDamage(player);
        }
        /// <summary>
        /// 将同样的四倍裸面板伤害合并进主 PvP 命中，不再修改目标的免疫计时。
        /// </summary>
        public override void ModifyHitPvp(Player player, Player target
            , ref Player.HurtModifiers modifiers)
        {
            modifiers.SourceDamage.Flat += GetBonusDamage(player);
        }
        /// <summary>近战命中 NPC 时施加九秒暗影焰与着火，并播放暗影爆尘。</summary>
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            target.AddBuff(BuffID.ShadowFlame, 450);
            target.AddBuff(BuffID.OnFire, 900);
            PlayHitVisuals(target.Center, GetDustVelocity(target));
        }
        /// <summary>PvP 使用本工程暗影焰，保证减益对玩家实际生效。</summary>
        public override void OnHitPvp(Player player, Player target, Player.HurtInfo hurtInfo)
        {
            ShadowflameII.ApplyToPlayer(target, 450);
            target.AddBuff(BuffID.OnFire, 900);
            PlayHitVisuals(target.Center, Vector2.UnitX * target.direction
                * target.velocity.Length());
        }
        /// <summary>
        /// 使用四倍裸面板再乘当前近战总伤害倍率；乘算只执行一次，避免追加伤害二次缩放。
        /// </summary>
        private int GetBonusDamage(Player player)
        {
            float damage = player.GetTotalDamage<MeleeDamageClass>()
                .ApplyTo(Item.damage * BonusDamageMultiplier);
            return (int)damage;
        }
        /// <summary>按 NPC 朝向与速度生成尘土跟随速度。</summary>
        private static Vector2 GetDustVelocity(NPC target)
        {
            return (target.rotation - MathHelper.PiOver2).ToRotationVector2()
                * target.velocity.Length();
        }
        /// <summary>生成两层四十颗暗影尘土与二十颗余烬，并播放一次命中爆炸声。</summary>
        private static void PlayHitVisuals(Vector2 center, Vector2 dustVelocity)
        {
            if (Main.dedServ)
                return;
            SoundEngine.PlaySound(SoundID.Item14, center);
            for (int i = 0; i < 40; i++)
            {
                int dustIndex = Dust.NewDust(center, 1, 1, DustID.ShadowbeamStaff
                    , 0f, 0f, 200, default, 1.7f);
                Dust big = Main.dust[dustIndex];
                big.position = center + Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi)
                    * Main.rand.NextFloat() * 30f;
                big.noGravity = true;
                big.velocity.Y -= 4.5f;
                big.velocity *= 3f;
                big.velocity += dustVelocity * Main.rand.NextFloat();
                dustIndex = Dust.NewDust(center, 1, 1, DustID.ShadowbeamStaff
                    , 0f, 0f, 100, default, 0.8f);
                Dust small = Main.dust[dustIndex];
                small.position = center + Vector2.UnitY.RotatedByRandom(MathHelper.TwoPi)
                    * Main.rand.NextFloat() * 30f;
                small.noGravity = true;
                small.velocity.Y -= 3f;
                small.velocity *= 2f;
                small.fadeIn = 1f;
                small.color = Color.Crimson * 0.5f;
                small.velocity += dustVelocity * Main.rand.NextFloat();
            }
            for (int i = 0; i < 20; i++)
            {
                int dustIndex = Dust.NewDust(center, 1, 1, DustID.ShadowbeamStaff
                    , 0f, 0f, 0, default, 2f);
                Dust streak = Main.dust[dustIndex];
                streak.position = center + Vector2.UnitX.RotatedByRandom(MathHelper.TwoPi)
                    .RotatedBy(dustVelocity.ToRotation()) * 30f;
                streak.noGravity = true;
                streak.velocity.Y -= 1.5f;
                streak.velocity *= 0.5f;
                streak.velocity += dustVelocity
                    * (0.6f + 0.6f * Main.rand.NextFloat());
            }
        }
        /// <summary>分别注册现代、经典 1.4.2.101 与 CalRD 的三版本升阶配方。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddClassicRecipe();
            AddCalRDRecipe();
        }
        /// <summary>现代分支使用暗日碎片与星宇砧，并保持该武器链既定配方结构。</summary>
        private void AddModernRecipe()
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity)
                || !calamity.TryFind<ModItem>("CosmiliteBar", out ModItem cosmiliteBar)
                || !calamity.TryFind<ModItem>("DarksunFragment", out ModItem darksunFragment)
                || !calamity.TryFind<ModTile>("CosmicAnvil", out ModTile cosmicAnvil))
                return;
            CreateRecipe()
                .AddIngredient<Devastation>()
                .AddIngredient<ExaltedOathblade>()
                .AddIngredient(cosmiliteBar.Type, 8)
                .AddIngredient(darksunFragment.Type, 20)
                .AddTile(cosmicAnvil.Type)
                .Register();
        }
        /// <summary>经典 1.4.2.101 分支消耗宇宙锭与幽魂质并在嘉登熔炉制作。</summary>
        private void AddClassicRecipe()
        {
            if (!ModLoader.TryGetMod("CalamityModClassicPreTrailer", out Mod classic)
                || !classic.TryFind<ModItem>("CosmiliteBar", out ModItem cosmiliteBar)
                || !classic.TryFind<ModItem>("Phantoplasm", out ModItem phantoplasm)
                || !classic.TryFind<ModTile>("DraedonsForge", out ModTile forge))
                return;
            CreateRecipe()
                .AddIngredient<Devastation>()
                .AddIngredient<ExaltedOathblade>()
                .AddIngredient(cosmiliteBar.Type, 5)
                .AddIngredient(phantoplasm.Type, 5)
                .AddTile(forge.Type)
                .Register();
        }
        /// <summary>CalRD 分支按该版本原配方使用宇宙锭与化神魂精。</summary>
        private void AddCalRDRecipe()
        {
            if (!ModLoader.TryGetMod("CalRD", out Mod calRD)
                || !calRD.TryFind<ModItem>("CosmiliteBar", out ModItem cosmiliteBar)
                || !calRD.TryFind<ModItem>("AscendantSpiritEssence", out ModItem essence)
                || !calRD.TryFind<ModTile>("DraedonsForge", out ModTile forge))
                return;
            CreateRecipe()
                .AddIngredient<Devastation>()
                .AddIngredient<ExaltedOathblade>()
                .AddIngredient(cosmiliteBar.Type, 5)
                .AddIngredient(essence.Type)
                .AddTile(forge.Type)
                .Register();
        }
    }
}
