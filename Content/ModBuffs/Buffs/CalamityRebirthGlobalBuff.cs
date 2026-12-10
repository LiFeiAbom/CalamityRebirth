using CalamityRebirth.NPCs;
using CalamityRebirth.Players;
using CalamityRebirth.Systems;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.ModBuffs.Buffs
{
    /// <summary>
    /// 原版 Buff 的统一回调入口，承载晶光头骨触电与近战饰品狱火的强化映射。
    /// </summary>
    internal sealed class CalamityRebirthGlobalBuff : GlobalBuff
    {
        /// <summary>晶光头骨触发的强化触电对 NPC 的每秒伤害。</summary>
        internal const int NpcDamagePerSecond = 125;
        /// <summary>NPC 生命再生按半血点结算，因此每秒伤害乘以二。</summary>
        internal const int NpcLifeRegenLoss = NpcDamagePerSecond * 2;
        /// <summary>强化触电使 NPC 固定损失的防御。</summary>
        internal const float NpcDefenseLoss = 5f;
        /// <summary>强化触电使 NPC 额外承受的伤害倍率。</summary>
        internal const float NpcDamageTakenMultiplier = 1.05f;
        /// <summary>晶光头骨强化触电对玩家的目标每秒伤害。</summary>
        internal const int PlayerDamagePerSecond = 30;
        /// <summary>玩家生命再生按半血点结算，因此每秒伤害乘以二。</summary>
        internal const int PlayerLifeRegenLoss = PlayerDamagePerSecond * 2;
        /// <summary>强化触电使玩家固定损失的防御。</summary>
        internal const int PlayerDefenseLoss = 15;
        /// <summary>原版触电在玩家移动时已经提供的生命再生损失。</summary>
        private const int VanillaMovingLifeRegenLoss = 40;
        /// <summary>原版触电在玩家静止时已经提供的生命再生损失。</summary>
        private const int VanillaIdleLifeRegenLoss = 8;
        /// <summary>近战饰品强化狱火对 NPC 的每秒伤害。</summary>
        internal const int NpcBurningDamagePerSecond = 100;
        /// <summary>原版狱火已经造成的 NPC 生命再生损失，补足后总计二百。</summary>
        internal const int NpcBurningLifeRegenLoss = 170;
        /// <summary>强化狱火使 NPC 固定损失的防御。</summary>
        internal const float NpcBurningDefenseLoss = 10f;
        /// <summary>强化狱火使 NPC 额外承受的伤害倍率。</summary>
        internal const float NpcBurningDamageTakenMultiplier = 1.05f;
        /// <summary>近战饰品强化狱火对玩家的每秒伤害。</summary>
        internal const int PlayerBurningDamagePerSecond = 100;
        /// <summary>强化狱火使玩家固定损失的防御。</summary>
        internal const int PlayerBurningDefenseLoss = 10;
        /// <summary>强化狱火使玩家额外承受的伤害倍率。</summary>
        internal const float PlayerBurningDamageTakenMultiplier = 1.05f;
        /// <summary>原版狱火已经提供的玩家生命再生损失，补足后总计二百。</summary>
        private const int VanillaBurningLifeRegenLoss = 8;
        /// <summary>烈火手套EX强化破晓对 NPC 的每秒伤害。</summary>
        internal const int NpcDaybreakDamagePerSecond = 250;
        /// <summary>强化破晓的 NPC 生命再生目标损失。</summary>
        internal const int NpcDaybreakLifeRegenLoss = NpcDaybreakDamagePerSecond * 2;
        /// <summary>强化破晓使 NPC 固定损失的防御。</summary>
        internal const float NpcDaybreakDefenseLoss = 25f;
        /// <summary>强化破晓使 NPC 额外承受的伤害倍率。</summary>
        internal const float NpcDaybreakDamageTakenMultiplier = 1.1f;
        /// <summary>烈火手套EX强化破晓对玩家的每秒伤害。</summary>
        internal const int PlayerDaybreakDamagePerSecond = 250;
        /// <summary>强化破晓使玩家损失的生命再生。</summary>
        internal const int PlayerDaybreakLifeRegenLoss = PlayerDaybreakDamagePerSecond * 2;
        /// <summary>强化破晓使玩家固定损失的防御。</summary>
        internal const int PlayerDaybreakDefenseLoss = 25;
        /// <summary>强化破晓使玩家额外承受的伤害倍率。</summary>
        internal const float PlayerDaybreakDamageTakenMultiplier = 1.1f;
        /// <summary>原版每枚依附的破晓弹幕对 NPC 造成八点生命再生损失。</summary>
        private const int VanillaNpcDaybreakLossPerProjectile = 8;
        /// <summary>
        /// 玩家持有原版Buff时执行灾厄削弱恢复，并把由晶光头骨施加的触电标记为强化版本。
        /// </summary>
        public override void Update(int type, Player player, ref int buffIndex)
        {
            VanillaNerfRevertSystem.RestoreBuffStats(type, player);
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            if (type == BuffID.Electrified)
                modPlayer.crystalSkullElectrified = HasHostileCrystalSkullWearer(player);
            else if (type == BuffID.OnFire3)
                modPlayer.warriorBurning = HasHostileWarriorEmblemWearer(player);
            else if (type == BuffID.Daybreak)
                modPlayer.warriorDaybreak = HasHostileFireGauntletWearer(player);
        }
        /// <summary>
        /// 原版触电对 NPC 没有基础生命结算字段，因此在这里识别晶光头骨来源，
        /// 并让本工程的全局 NPC 钩子接管掉血、减防与易伤。
        /// </summary>
        public override void Update(int type, NPC npc, ref int buffIndex)
        {
            CalamityRebirthGlobalNPC globalNPC = npc.GetGlobalNPC<CalamityRebirthGlobalNPC>();
            if (type == BuffID.Electrified)
                globalNPC.crystalSkullElectrified = HasCrystalSkullWearer();
            else if (type == BuffID.OnFire3)
                globalNPC.warriorBurning = HasWarriorEmblemWearer();
            else if (type == BuffID.Daybreak)
                globalNPC.warriorDaybreak = HasFireGauntletWearer();
        }
        /// <summary>
        /// 原版玩家触电已经提供图标、照明和前后层电弧，因此玩家不重复生成粒子。
        /// NPC 不存在原版触电字段，才需要沿用强化触电的蓝白电弧尘。
        /// </summary>
        internal static void SpawnNpcElectricVisuals(NPC npc)
        {
            if (Main.dedServ || Main.rand.Next(3) != 0)
                return;
            Vector2 spawn = npc.position + new Vector2(Main.rand.Next(npc.width)
                , Main.rand.Next(npc.height));
            Vector2 velocity = npc.velocity * 0.15f
                + Main.rand.NextVector2Circular(3.5f, 3.5f);
            Dust dust = Dust.NewDustPerfect(spawn, DustID.Electric, velocity, 100
                , Color.Transparent, Main.rand.NextFloat(0.8f, 1.25f));
            dust.noGravity = Main.rand.NextBool(4);
            dust.noLight = false;
            Lighting.AddLight(npc.Center, 0.12f, 0.35f, 0.65f);
        }
        /// <summary>
        /// 原版破晓只给 NPC 生成火焰，因此为 PvP 玩家复刻 NPC 的 OrangeTorch 视觉分支。
        /// </summary>
        internal static void SpawnPlayerDaybreakVisuals(Player player)
        {
            if (Main.dedServ || Main.rand.Next(4) >= 3)
                return;
            Dust dust = Dust.NewDustDirect(
                new Vector2(player.position.X - 2f, player.position.Y - 2f)
                , player.width + 4, player.height + 4, DustID.OrangeTorch
                , player.velocity.X * 0.4f, player.velocity.Y * 0.4f, 100
                , default, 3.5f);
            dust.noGravity = true;
            dust.velocity *= 2.8f;
            dust.velocity.Y -= 0.5f;
            if (Main.rand.NextBool(4))
            {
                dust.noGravity = false;
                dust.scale *= 0.5f;
            }
            Lighting.AddLight(player.Center, 1f, 0.3f, 0.1f);
        }
        /// <summary>
        /// 判断任意存活玩家是否装备晶光头骨；原版 NPC Buff 不保存施加者索引，
        /// 而本工程当前只有晶光头骨会对 NPC 施加触电，因此这是可用的来源判定。
        /// </summary>
        private static bool HasCrystalSkullWearer()
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (!player.dead && player.GetModPlayer<CalamityRebirthPlayer>().crystalSkull)
                    return true;
            }
            return false;
        }
        /// <summary>
        /// PvP 中只有另一名已开启敌对状态的晶光头骨装备者才能强化目标玩家的触电。
        /// </summary>
        private static bool HasHostileCrystalSkullWearer(Player target)
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.whoAmI == target.whoAmI || player.dead || !player.hostile)
                    continue;
                if (player.GetModPlayer<CalamityRebirthPlayer>().crystalSkull)
                    return true;
            }
            return false;
        }
        /// <summary>判断任意存活玩家是否装备烈火手套EX。</summary>
        private static bool HasFireGauntletWearer()
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (!player.dead && player.GetModPlayer<CalamityRebirthPlayer>().fireGauntletEX)
                    return true;
            }
            return false;
        }
        /// <summary>PvP 中只有另一名敌对烈火手套EX装备者才能强化目标破晓。</summary>
        private static bool HasHostileFireGauntletWearer(Player target)
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.whoAmI == target.whoAmI || player.dead || !player.hostile)
                    continue;
                if (player.GetModPlayer<CalamityRebirthPlayer>().fireGauntletEX)
                    return true;
            }
            return false;
        }
        /// <summary>判断任意存活玩家是否装备战士徽章EX或烈火手套EX。</summary>
        private static bool HasWarriorEmblemWearer()
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (!player.dead && HasWarriorBurningTrigger(player))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// PvP 中只有另一名已开启敌对状态的战士徽章EX或烈火手套EX装备者，
        /// 才能把目标玩家身上的原版狱火强化为高额持续伤害效果。
        /// </summary>
        private static bool HasHostileWarriorEmblemWearer(Player target)
        {
            foreach (Player player in Main.ActivePlayers)
            {
                if (player.whoAmI == target.whoAmI || player.dead || !player.hostile)
                    continue;
                if (HasWarriorBurningTrigger(player))
                    return true;
            }
            return false;
        }
        /// <summary>近战命中触发强化狱火的饰品条件。</summary>
        private static bool HasWarriorBurningTrigger(Player player)
        {
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            return modPlayer.warriorEmblemEX || modPlayer.fireGauntletEX;
        }
        /// <summary>
        /// 返回为达到强化触电目标值还需要补足的玩家生命再生损失。
        /// 原版已经按移动状态扣除了 40 或 8，这里只补足到总计 60。
        /// </summary>
        internal static int GetSupplementalPlayerLifeRegenLoss(Player player)
        {
            int vanillaLoss = player.controlLeft || player.controlRight
                ? VanillaMovingLifeRegenLoss
                : VanillaIdleLifeRegenLoss;
            int remaining = PlayerLifeRegenLoss - vanillaLoss;
            return remaining > 0 ? remaining : 0;
        }
        /// <summary>
        /// 原版狱火已经提供八点生命再生损失，因此补足一百九十二点即可达到每秒一百伤害。
        /// </summary>
        internal static int GetSupplementalPlayerBurningLifeRegenLoss()
        {
            return PlayerBurningDamagePerSecond * 2 - VanillaBurningLifeRegenLoss;
        }
        /// <summary>
        /// 计算原版破晓依附弹幕已经提供的 NPC 生命再生损失，便于替换成固定强化总值。
        /// </summary>
        internal static int GetVanillaNpcDaybreakLifeRegenLoss(NPC npc)
        {
            int attachedProjectiles = 0;
            foreach (Projectile projectile in Main.ActiveProjectiles)
            {
                if (projectile.type == ProjectileID.Daybreak && projectile.ai[0] == 1f
                    && projectile.ai[1] == npc.whoAmI)
                    attachedProjectiles++;
            }
            return attachedProjectiles * VanillaNpcDaybreakLossPerProjectile;
        }
    }
}
