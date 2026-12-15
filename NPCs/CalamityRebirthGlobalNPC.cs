using CalamityRebirth.Content.ModBuffs.Debuffs;
using CalamityRebirth.Content.Items.Potions.PermanentPowerUps;
using CalamityRebirth.Content.Items.Accessories.HealthandMana;
using CalamityRebirth.Content.Items.Accessories.Immunity;
using CalamityRebirth.Content.Items.Accessories.Combat.Summon;
using CalamityRebirth.Content.Items.Accessories.Combat;
using CalamityRebirth.Content.Items.Accessories.Combat.Magic;
using CalamityRebirth.Content.Items.Accessories.Combat.Ranged;
using CalamityRebirth.Content.Items.Accessories.Movement;
using CalamityRebirth.Content.Items.Weapons.Magic;
using CalamityRebirth.Content.Items.Weapons.Melee;
using CalamityRebirth.Content.Items.Weapons.Ranged;
using CalamityRebirth.Content.Items.Weapons.Rogue;
using CalamityRebirth.Content.Items.Weapons.Summon;
using CalamityRebirth.Content.Particles;
using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.NPCs
{
    /// <summary>
    /// 本模组 NPC 全局状态容器。
    /// 每个 NPC 实例独立保存本工程的战斗减益标记，并在每个 AI 帧开始时清除，由对应 Buff 重新写入。
    /// </summary>
    internal class CalamityRebirthGlobalNPC : GlobalNPC
    {
        /// <summary>当前 NPC 是否处于始源林海迟滞状态。</summary>
        public bool silvaHysteresis;
        /// <summary>当前 NPC 是否处于魔影灼燃状态。</summary>
        public bool demonshadeBurn;
        /// <summary>当前 NPC 底部附着的紫色火簇。</summary>
        public DemonshadeBurnParticleSet demonshadeBurnFireDrawer;
        /// <summary>当前 NPC 是否处于狂怒状态。</summary>
        public bool enraged;
        /// <summary>
        /// 启用按实体实例保存状态。若为 false，同一 ID 的所有 NPC 会共享标记并互相污染。
        /// </summary>
        public override bool InstancePerEntity => true;
        /// <summary>
        /// 每个更新周期先清空状态，再由 Buff.Update 根据当前 buff 列表重新标记。
        /// </summary>
        public override void ResetEffects(NPC npc)
        {
            silvaHysteresis = false;
            demonshadeBurn = false;
            enraged = false;
        }
        /// <summary>
        /// 血腥玛丽在血月期间把玩家刷怪率提高十倍。
        /// spawnRate 越小生成越快，因此先除十并限制最低为 1；最大同时刷怪量直接乘十。
        /// </summary>
        public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
        {
            if (!Main.bloodMoon || !player.GetModPlayer<CalamityRebirthPlayer>().bloodyMary)
                return;
            spawnRate /= 10;
            if (spawnRate < 1)
                spawnRate = 1;
            maxSpawns *= 10;
        }
        /// <summary>
        /// 汇总持续伤害。先压制正再生，再叠加两种 DoT，并为游戏内置伤害数字设置最小显示值。
        /// 两个减益同时存在时伤害会叠加，符合原版独立 debuff 的结算习惯。
        /// </summary>
        public override void UpdateLifeRegen(NPC npc, ref int damage)
        {
            if (silvaHysteresis)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= Content.ModBuffs.Debuffs.SilvaHysteresis.NpcLifeRegenLoss;
                if (damage < Content.ModBuffs.Debuffs.SilvaHysteresis.MinimumDisplayedDamage)
                    damage = Content.ModBuffs.Debuffs.SilvaHysteresis.MinimumDisplayedDamage;
            }
            if (demonshadeBurn)
            {
                if (npc.lifeRegen > 0)
                    npc.lifeRegen = 0;
                npc.lifeRegen -= DemonshadeBurn.DamagePerSecond * 2;
                if (damage < DemonshadeBurn.DamagePerSecond)
                    damage = DemonshadeBurn.DamagePerSecond;
            }
        }
        /// <summary>狂怒敌怪造成的伤害提高二十五百分点。</summary>
        public override void ModifyHitPlayer(NPC npc, Player target, ref Player.HurtModifiers modifiers)
        {
            if (enraged)
                modifiers.FinalDamage *= 1.25f;
        }
        /// <summary>把狂怒敌怪染成暗红色。</summary>
        public override Color? GetAlpha(NPC npc, Color drawColor)
        {
            return enraged ? new Color(200, 50, 50, npc.alpha) : null;
        }
        /// <summary>
        /// 龙蒿套装持有者附近的合法敌怪死亡时，有 1/5 概率额外掉落红心。
        /// 掉落只在服务端或单机生成，避免多人客户端重复创建物品。
        /// </summary>
        public override void OnKill(NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.SpawnedFromStatue)
                return;
            TrySpawnTarragonHeart(npc);
            TrySpawnBloodflareBloodOrb(npc);
        }
        /// <summary>血炎套装的最近玩家附近敌怪死亡时生成额外红心。</summary>
        private static void TrySpawnTarragonHeart(NPC npc)
        {
            int closest = (int)Player.FindClosest(npc.position, npc.width, npc.height);
            if (!Main.player.IndexInRange(closest)
                || !Main.player[closest].active
                || !Main.player[closest].GetModPlayer<CalamityRebirthPlayer>().tarraSet
                || (npc.damage <= 5 && !npc.boss) || npc.lifeMax <= 100
                || !Main.rand.NextBool(5))
                return;
            Item.NewItem(npc.GetSource_FromThis(), npc.position, npc.Size, ItemID.Heart);
        }
        /// <summary>
        /// 血炎套装持有者附近的地表敌怪在血月死亡时，有 1/2 概率额外掉落当前灾厄分支的血珠。
        /// </summary>
        private static void TrySpawnBloodflareBloodOrb(NPC npc)
        {
            if (!Main.bloodMoon || !npc.HasPlayerTarget || npc.position.Y / 16f >= Main.worldSurface
                || (npc.damage <= 5 && !npc.boss))
                return;
            int closest = (int)Player.FindClosest(npc.position, npc.width, npc.height);
            if (!Main.player.IndexInRange(closest)
                || !Main.player[closest].active
                || !Main.player[closest].GetModPlayer<CalamityRebirthPlayer>().bloodflareSet
                || !Main.rand.NextBool(2))
                return;
            foreach (string modName in new[] { "CalamityMod", "CalamityModClassicPreTrailer", "CalRD" })
            {
                if (ModLoader.TryGetMod(modName, out Mod mod)
                    && mod.TryFind<ModItem>("BloodOrb", out ModItem bloodOrb))
                {
                    Item.NewItem(npc.GetSource_FromThis(), npc.position, npc.Size, bloodOrb.Type);
                    return;
                }
            }
        }
        /// <summary>玩家物品命中时按目标生命阈值和 3 秒冷却生成红心或魔力星。</summary>
        public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit
            , int damageDone)
        {
            TrySpawnBloodflareResource(player, npc);
        }
        /// <summary>玩家弹幕命中时按目标生命阈值和 3 秒冷却生成红心或魔力星。</summary>
        public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit
            , int damageDone)
        {
            if (projectile.owner < 0 || projectile.owner >= Main.maxPlayers)
                return;
            TrySpawnBloodflareResource(Main.player[projectile.owner], npc);
        }
        /// <summary>以攻击者的血炎套装计时器限制红心/魔力星生成。</summary>
        private static void TrySpawnBloodflareResource(Player player, NPC npc)
        {
            if (Main.netMode == NetmodeID.MultiplayerClient || npc.SpawnedFromStatue
                || npc.damage <= 0)
                return;
            CalamityRebirthPlayer modPlayer = player.GetModPlayer<CalamityRebirthPlayer>();
            if (!modPlayer.bloodflareSet)
                return;
            float lifeRatio = npc.life / (float)npc.lifeMax;
            if (lifeRatio < 0.5f && modPlayer.bloodflareHeartTimer <= 0)
            {
                modPlayer.bloodflareHeartTimer = 180;
                Item.NewItem(npc.GetSource_FromThis(), npc.position, npc.Size, ItemID.Heart);
            }
            else if (lifeRatio > 0.5f && modPlayer.bloodflareManaTimer <= 0)
            {
                modPlayer.bloodflareManaTimer = 180;
                Item.NewItem(npc.GetSource_FromThis(), npc.position, npc.Size, ItemID.Star);
            }
        }
        /// <summary>
        /// 把减益粒子挂到 NPC 的正常绘制流程中，确保粒子与实体位置、屏幕变换保持一致。
        /// </summary>
        public override void DrawEffects(NPC npc, ref Color drawColor)
        {
            if (demonshadeBurn)
                DemonshadeBurnParticleSet.SpawnSurfaceVisuals(npc);
        }
        /// <summary>按魔影灼燃剩余时间维护 NPC 底部的紫色火簇。</summary>
        public override void PostAI(NPC npc)
        {
            if (Main.dedServ)
                return;
            if (!demonshadeBurn)
            {
                demonshadeBurnFireDrawer = null;
                return;
            }
            int buffIndex = npc.FindBuffIndex(ModContent.BuffType<DemonshadeBurn>());
            int buffTime = buffIndex >= 0 ? Math.Max(1, npc.buffTime[buffIndex]) : 1;
            if (demonshadeBurnFireDrawer is null || demonshadeBurnFireDrawer.Finished)
            {
                demonshadeBurnFireDrawer = new DemonshadeBurnParticleSet(buffTime
                    , npc.width * 0.6f, npc.height / 100f);
            }
            else
            {
                demonshadeBurnFireDrawer.SetLifetime =
                    demonshadeBurnFireDrawer.LocalTimer + buffTime;
            }
            demonshadeBurnFireDrawer.Update();
        }
        /// <summary>把紫色火簇绘制到 NPC 底部上方的十二像素处。</summary>
        public override void PostDraw(NPC npc, SpriteBatch spriteBatch, Vector2 screenPos
            , Color drawColor)
        {
            if (Main.dedServ || demonshadeBurnFireDrawer is null)
                return;
            Vector2 basePosition = npc.Bottom - Vector2.UnitY * (12f - npc.gfxOffY);
            demonshadeBurnFireDrawer.Draw(spriteBatch, basePosition);
        }
        /// <summary>
        /// 月亮领主核心额外掉落一个天界洋葱。
        /// 与其他月亮领主战利品共用原版单次掉落流程。
        /// </summary>
        public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
        {
			if (ModLoader.HasMod("CalamityMod")
				|| ModLoader.HasMod("CalamityModClassicPreTrailer")
				|| ModLoader.HasMod("CalRD"))
				AddElementalChainVanillaDrops(npc, npcLoot);
            if (npc.type == NPCID.KingSlime)
            {
                npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<CrownJewel>(), 10, 10));
            }
            if (npc.type == NPCID.GoblinSummoner)
            {
                npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<TheFirstShadowflame>(), 7, 5));
            }
            if (npc.type == NPCID.PossessedArmor)
            {
                AddPsychoticAmuletDrops(npcLoot);
            }
            if (npc.type == NPCID.Demon)
            {
                npcLoot.Add(ItemDropRule.NormalvsExpert(
                    ModContent.ItemType<BladecrestOathsword>(), 25, 20));
            }
            if (npc.type == NPCID.BoneSerpentHead)
            {
                npcLoot.Add(ItemDropRule.NormalvsExpert(
                    ModContent.ItemType<OldLordOathsword>(), 25, 20));
            }
            if (npc.type == NPCID.MoonLordCore)
            {
                LeadingConditionRule expertOnly = new(new Conditions.IsExpert());
                expertOnly.OnSuccess(new PerPlayerDropRule(ModContent.ItemType<CelestialOnion>()));
                npcLoot.Add(expertOnly);
            }
            AddBossLootForMod(npc, npcLoot, "CalamityMod");
            AddBossLootForMod(npc, npcLoot, "CalamityModClassicPreTrailer");
            AddBossLootForMod(npc, npcLoot, "CalRD");
            ReplaceNativeMeowthrowerDrops(npc, npcLoot);
            ReplaceNativeMepheticSprayerDrops(npc, npcLoot);
            ReplaceNativeBrimstoneFlamesprayerDrops(npc, npcLoot);
            AddSpongeChainDrops(npc, npcLoot);
            AddFrostBarrierDrops(npc, npcLoot);
            AddLeadCoreDrops(npc, npcLoot);
            ReplaceYharonDragonBreathDrop(npc, npcLoot, "CalamityMod");
            ReplaceYharonDragonBreathDrop(npc, npcLoot, "CalamityModClassicPreTrailer");
            ReplaceYharonDragonBreathDrop(npc, npcLoot, "CalRD");
            ReplaceSpikecragStaffDrop(npc, npcLoot, "CalamityMod");
            ReplaceSpikecragStaffDrop(npc, npcLoot, "CalamityModClassicPreTrailer");
            ReplaceSpikecragStaffDrop(npc, npcLoot, "CalRD");
            ReplaceSpentFuelContainerDrop(npc, npcLoot, "CalamityMod");
            ReplaceSpentFuelContainerDrop(npc, npcLoot, "CalRD");
            ReplaceSpentFuelContainerDrop(npc, npcLoot, "CalamityModClassicPreTrailer");
            if (IsShockGrenadeDropCarrier(npc.type))
            {
                ReplaceNativeShockGrenadeDrops(npcLoot, "CalRD", "ShockGrenade");
                ReplaceNativeShockGrenadeDrops(npcLoot, "CalamityMod", "DoomsdayDevice");
            }
            AddClassicShockGrenadeDrops(npc, npcLoot);
        }
        /// <summary>
        /// 把三个灾厄分支中血肉墙的原生喵喵喷射器原位替换为本工程版本。
        /// 递归替换保留普通模式的百分比、武器池条件和选项权重。
        /// </summary>
        /// <param name="npc">当前正在生成掉落的 NPC。</param>
        /// <param name="npcLoot">NPC 掉落表。</param>
        private static void ReplaceNativeMeowthrowerDrops(NPC npc, NPCLoot npcLoot)
        {
            if (npc.type != NPCID.WallofFlesh)
                return;
            int localType = ModContent.ItemType<Meowthrower>();
            bool replaced = false;
            foreach (string modName in new[]
            {
                "CalamityMod",
                "CalamityModClassicPreTrailer",
                "CalRD"
            })
            {
                if (!ModLoader.TryGetMod(modName, out Mod mod)
                    || !mod.TryFind<ModItem>("Meowthrower", out ModItem native))
                    continue;
                HashSet<object> visited = new();
                foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                {
                    if (!ReplaceDropItemTypes(rule, native.Type, localType, visited))
                        continue;
                    replaced = true;
                    break;
                }
                if (replaced)
                    break;
            }
            if (!replaced)
            {
                LeadingConditionRule normalOnly = new(new Conditions.NotExpert());
                normalOnly.OnSuccess(new CommonDrop(localType, 5));
                npcLoot.Add(normalOnly);
            }
        }
        /// <summary>
        /// 把两个经典灾厄分支中瘟疫使者歌莉娅的原生瘟疫喷吐器替换为本工程版本。
        /// 修改武器池内部物品类型，因此保留普通模式每个武器四分之一的基础掉率。
        /// </summary>
        /// <param name="npc">当前正在生成掉落的 NPC。</param>
        /// <param name="npcLoot">NPC 掉落表。</param>
        private static void ReplaceNativeMepheticSprayerDrops(NPC npc, NPCLoot npcLoot)
        {
            int localType = ModContent.ItemType<MepheticSprayer>();
            foreach (string modName in new[]
            {
                "CalamityModClassicPreTrailer",
                "CalRD"
            })
            {
                if (!ModLoader.TryGetMod(modName, out Mod mod)
                    || !NpcMatchesAny(mod, npc, "PlaguebringerGoliath")
                    || !mod.TryFind<ModItem>("MepheticSprayer", out ModItem native))
                    continue;
                HashSet<object> visited = new();
                foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                    ReplaceDropItemTypes(rule, native.Type, localType, visited);
            }
        }
        /// <summary>
        /// 把三个灾厄分支灾难掉落的逻辑同名硫火喷射器替换为本工程版本。
        /// 现代分支使用 HavocsBreath，两个经典分支使用 BrimstoneFlamesprayer。
        /// </summary>
        /// <param name="npc">当前正在生成掉落的 NPC。</param>
        /// <param name="npcLoot">NPC 掉落表。</param>
        private static void ReplaceNativeBrimstoneFlamesprayerDrops(NPC npc
            , NPCLoot npcLoot)
        {
            int localType = ModContent.ItemType<BrimstoneFlamesprayer>();
            foreach (string modName in new[]
            {
                "CalamityMod",
                "CalamityModClassicPreTrailer",
                "CalRD"
            })
            {
                if (!ModLoader.TryGetMod(modName, out Mod mod))
                    continue;
                string npcName = modName == "CalamityMod" ? "Cataclysm" : "CalamitasRun";
                string itemName = modName == "CalamityMod"
                    ? "HavocsBreath" : "BrimstoneFlamesprayer";
                if (!NpcMatchesAny(mod, npc, npcName)
                    || !mod.TryFind<ModItem>(itemName, out ModItem native))
                    continue;
                HashSet<object> visited = new();
                foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                    ReplaceDropItemTypes(rule, native.Type, localType, visited);
            }
        }
        /// <summary>
        /// 把三个灾厄分支掠夺者普通武器池中的原生尖刺岩法杖原位替换为本地版本。
        /// 递归修改保留原掉落概率、条件与选项权重，不追加第二次抽取。
        /// </summary>
        /// <param name="npc">当前正在生成掉落的 NPC。</param>
        /// <param name="npcLoot">NPC 掉落表。</param>
        /// <param name="modName">灾厄分支内部模组名。</param>
        private static void ReplaceSpikecragStaffDrop(NPC npc, NPCLoot npcLoot
            , string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>("SpikecragStaff", out ModItem native))
                return;
            bool isRavager = mod.TryFind<ModNPC>("RavagerBody", out ModNPC ravager)
                && npc.type == ravager.Type;
            if (!isRavager)
            {
                isRavager = mod.TryFind<ModNPC>("ScavengerBody", out ModNPC scavenger)
                    && npc.type == scavenger.Type;
            }
            if (!isRavager)
                return;
            int localType = ModContent.ItemType<SpikecragStaff>();
            HashSet<object> visited = new();
            foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                ReplaceDropItemTypes(rule, native.Type, localType, visited);
        }
        /// <summary>
        /// 把指定灾厄分支所有掉落规则中的原生电击手雷或其现代重命名物品递归替换为本工程版本；
        /// 保留原掉落概率、数量范围、专家条件和选项权重。
        /// </summary>
        /// <param name="npcLoot">当前 NPC 的完整掉落表。</param>
        /// <param name="modName">提供原生物品的灾厄分支内部模组名。</param>
        /// <param name="nativeItemName">该分支中对应电击手雷的内部物品类型名。</param>
        private static void ReplaceNativeShockGrenadeDrops(NPCLoot npcLoot, string modName
            , string nativeItemName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>(nativeItemName, out ModItem native))
                return;
            int localType = ModContent.ItemType<ShockGrenade>();
            HashSet<object> visited = new();
            foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                ReplaceDropItemTypes(rule, native.Type, localType, visited);
        }
        /// <summary>
        /// 判断指定 NPC 是否可能携带电击手雷或其现代重命名物品的原生掉落规则。
        /// 该过滤把全 NPC 掉落表反射扫描限制在火星军官与六类火星步兵，避免模组加载时
        /// 对数千个无关掉落规则执行无条件递归遍历。
        /// </summary>
        /// <param name="npcType">当前正在注册掉落表的 NPC 类型。</param>
        /// <returns>属于电击手雷目标掉落来源时返回 true。</returns>
        private static bool IsShockGrenadeDropCarrier(int npcType)
        {
            switch (npcType)
            {
                case NPCID.MartianOfficer:
                case NPCID.BrainScrambler:
                case NPCID.GrayGrunt:
                case NPCID.GigaZapper:
                case NPCID.MartianEngineer:
                case NPCID.RayGunner:
                case NPCID.ScutlixRider:
                    return true;
                default:
                    return false;
            }
        }
        /// <summary>
        /// 经典分支既没有电击手雷也没有现代重命名项，因此只在独占加载该分支时，
        /// 为火星暴乱军官与六类火星步兵补充固定的普通/专家掉落规则。
        /// </summary>
        /// <param name="npc">当前正在生成掉落的 NPC。</param>
        /// <param name="npcLoot">该 NPC 的掉落表。</param>
        private static void AddClassicShockGrenadeDrops(NPC npc, NPCLoot npcLoot)
        {
            if (!IsShockGrenadeDropCarrier(npc.type))
                return;
            if (!ModLoader.HasMod("CalamityModClassicPreTrailer")
                || ModLoader.HasMod("CalamityMod")
                || ModLoader.HasMod("CalRD"))
                return;
            int localType = ModContent.ItemType<ShockGrenade>();
            switch (npc.type)
            {
                case NPCID.MartianOfficer:
                    AddShockGrenadeDropRule(npcLoot, localType, true, 3, 3, 8);
                    AddShockGrenadeDropRule(npcLoot, localType, false, 4, 3, 8);
                    break;
                case NPCID.BrainScrambler:
                case NPCID.GrayGrunt:
                case NPCID.GigaZapper:
                case NPCID.MartianEngineer:
                case NPCID.RayGunner:
                case NPCID.ScutlixRider:
                    AddShockGrenadeDropRule(npcLoot, localType, true, 4, 1, 4);
                    AddShockGrenadeDropRule(npcLoot, localType, false, 5, 1, 4);
                    break;
            }
        }
        /// <summary>按专家或普通条件追加一条带掉落数量范围的电击手雷规则。</summary>
        /// <param name="npcLoot">目标 NPC 掉落表。</param>
        /// <param name="itemType">本工程电击手雷物品类型。</param>
        /// <param name="expert">为 true 时只在专家及大师世界生效。</param>
        /// <param name="chanceDenominator">掉率分母。</param>
        /// <param name="minimumDrops">最少掉落数量。</param>
        /// <param name="maximumDrops">最多掉落数量。</param>
        private static void AddShockGrenadeDropRule(NPCLoot npcLoot, int itemType
            , bool expert, int chanceDenominator, int minimumDrops, int maximumDrops)
        {
            IItemDropRuleCondition condition;
            if (expert)
                condition = new Conditions.IsExpert();
            else
                condition = new Conditions.NotExpert();
            LeadingConditionRule rule = new(condition);
            rule.OnSuccess(new CommonDrop(itemType, chanceDenominator
                , minimumDrops, maximumDrops));
            npcLoot.Add(rule);
        }
        /// <summary>
        /// 把指定灾厄分支中酸雨首领的乏燃料容器掉落原位替换为本工程版本；
        /// 递归改写保留原生普通/专家概率、击杀进度条件与选项权重。
        /// 该分支没有同名原生物品但存在首领时，改为补充一条固定掉落。
        /// </summary>
        /// <param name="npc">当前正在生成掉落的 NPC。</param>
        /// <param name="npcLoot">该 NPC 的掉落表。</param>
        /// <param name="modName">待匹配的灾厄分支内部模组名。</param>
        private static void ReplaceSpentFuelContainerDrop(NPC npc, NPCLoot npcLoot
            , string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModNPC>("CragmawMire", out ModNPC cragmawMire)
                || npc.type != cragmawMire.Type)
                return;
            int localType = ModContent.ItemType<SpentFuelContainer>();
            if (!mod.TryFind<ModItem>("SpentFuelContainer", out ModItem native))
            {
                npcLoot.Add(ItemDropRule.Common(localType));
                return;
            }
            HashSet<object> visited = new();
            foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                ReplaceDropItemTypes(rule, native.Type, localType, visited);
        }
        /// <summary>
        /// 在指定灾厄分支的 Yharon 掉落池中把原生 Dragon's Breath 替换为本工程版本。
        /// 递归修改候选池中的物品类型，因此保留普通/专家概率和武器池权重。
        /// </summary>
        private static void ReplaceYharonDragonBreathDrop(NPC npc, NPCLoot npcLoot, string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModNPC>("Yharon", out ModNPC yharon)
                || npc.type != yharon.Type
                || !mod.TryFind<ModItem>("DragonsBreath", out ModItem native))
                return;
            int localType = ModContent.ItemType<DragonsBreath>();
            HashSet<object> visited = new();
            foreach (IItemDropRule rule in npcLoot.Get().ToArray())
                ReplaceDropItemTypes(rule, native.Type, localType, visited);
        }
        /// <summary>递归替换掉落规则对象中的整数物品类型，支持数组、列表、条件和链式规则。</summary>
        private static bool ReplaceDropItemTypes(object value, int nativeItemType
            , int replacementItemType, HashSet<object> visited)
        {
            if (value is null || value is string || value.GetType().IsPrimitive || !visited.Add(value))
                return false;
            bool changed = false;
            for (Type currentType = value.GetType(); currentType is not null
                && currentType != typeof(object); currentType = currentType.BaseType)
            {
                foreach (FieldInfo field in currentType.GetFields(
                    BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
                    | BindingFlags.DeclaredOnly))
                {
                    if (field.IsStatic)
                        continue;
                    object child = field.GetValue(value);
                    if (field.FieldType == typeof(int) && child is int integer
                        && integer == nativeItemType)
                    {
                        field.SetValue(value, replacementItemType);
                        changed = true;
                        continue;
                    }
                    if (field.FieldType.IsArray
                        && field.FieldType.GetElementType() == typeof(int)
                        && child is int[] options)
                    {
                        for (int i = 0; i < options.Length; i++)
                        {
                            if (options[i] != nativeItemType)
                                continue;
                            options[i] = replacementItemType;
                            changed = true;
                        }
                        continue;
                    }
                    if (child is IList<int> optionList)
                    {
                        for (int i = 0; i < optionList.Count; i++)
                        {
                            if (optionList[i] != nativeItemType)
                                continue;
                            optionList[i] = replacementItemType;
                            changed = true;
                        }
                        continue;
                    }
                    if (child is IEnumerable enumerable)
                    {
                        // 掉落规则可能直接保存字典；递归会改写字典值，因此先复制快照再遍历。
                        foreach (object entry in enumerable.Cast<object>().ToArray())
                            changed |= ReplaceDropItemTypes(entry, nativeItemType
                                , replacementItemType, visited);
                        continue;
                    }
                    changed |= ReplaceDropItemTypes(child, nativeItemType
                        , replacementItemType, visited);
                }
            }
            return changed;
        }
        /// <summary>
        /// 用本工程疯狂护符替换两款经典灾厄原版的同名规则。
        /// 三版本统一采用普通 1/200、专家/大师 1/150。
        /// </summary>
        private static void AddPsychoticAmuletDrops(NPCLoot npcLoot)
        {
            RemoveNativeItemDrop(npcLoot, "CalamityModClassicPreTrailer", "PsychoticAmulet");
            RemoveNativeItemDrop(npcLoot, "CalRD", "PsychoticAmulet");
            npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<PsychoticAmulet>(), 200, 150));
        }
        /// <summary>
        /// 为三个灾厄分支的冰 clasp 敌怪添加本工程寒霜屏障掉落，统一为 1/10。
        /// 各分支内部类名一致但运行时类型不同，因此必须逐版本弱依赖匹配。
        /// </summary>
        private static void AddFrostBarrierDrops(NPC npc, NPCLoot npcLoot)
        {
            AddFrostBarrierDropForMod(npc, npcLoot, "CalamityMod");
            AddFrostBarrierDropForMod(npc, npcLoot, "CalamityModClassicPreTrailer");
            AddFrostBarrierDropForMod(npc, npcLoot, "CalRD");
        }
        /// <summary>从指定灾厄版本查找 IceClasper 并追加寒霜屏障掉落。</summary>
        private static void AddFrostBarrierDropForMod(NPC npc, NPCLoot npcLoot, string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModNPC>("IceClasper", out ModNPC iceClasper)
                || npc.type != iceClasper.Type)
                return;
            RemoveNativeItemDrop(npcLoot, modName, "FrostBarrier");
            npcLoot.Add(new CommonDrop(ModContent.ItemType<FrostBarrier>(), 10));
        }
        /// <summary>为三版本辐射史莱姆替换并由本工程版本提供 1/10 的铅芯掉落。</summary>
        private static void AddLeadCoreDrops(NPC npc, NPCLoot npcLoot)
        {
            AddLeadCoreDropForMod(npc, npcLoot, "CalamityMod");
            AddLeadCoreDropForMod(npc, npcLoot, "CalamityModClassicPreTrailer");
            AddLeadCoreDropForMod(npc, npcLoot, "CalRD");
        }
        /// <summary>从指定灾厄版本查找辐射史莱姆并登记本工程铅芯。</summary>
        private static void AddLeadCoreDropForMod(NPC npc, NPCLoot npcLoot, string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModNPC>("IrradiatedSlime", out ModNPC irradiatedSlime)
                || npc.type != irradiatedSlime.Type)
                return;
            RemoveNativeItemDrop(npcLoot, modName, "LeadCore");
            npcLoot.Add(new CommonDrop(ModContent.ItemType<LeadCore>(), 10));
        }
        /// <summary>
        /// 移除指定灾厄分支的原生同名掉落，避免本工程物品与原生物品同时掉落。
        /// </summary>
        private static void RemoveNativeItemDrop(NPCLoot npcLoot, string modName, string itemName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>(itemName, out ModItem nativeItem))
                return;
            foreach (IItemDropRule rule in npcLoot.Get().ToArray())
            {
                if (ContainsItemDrop(rule, nativeItem.Type))
                    npcLoot.Remove(rule);
            }
        }
        /// <summary>递归检查掉落规则链是否包含指定物品。</summary>
        private static bool ContainsItemDrop(IItemDropRule rule, int itemType)
        {
            if (rule is CommonDrop commonDrop && commonDrop.itemId == itemType)
                return true;
            foreach (IItemDropRuleChainAttempt chain in rule.ChainedRules)
            {
                if (ContainsItemDrop(chain.RuleToChain, itemType))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// 将旅行商人原生的寒霜屏障商品替换为本工程版本，并在没有原生商品时补入本工程版本。
        /// </summary>
        public override void ModifyActiveShop(NPC npc, string shopName, Item[] items)
        {
            ReplaceNativeShopItem(items, "CalamityMod", "FrostBarrier");
            ReplaceNativeShopItem(items, "CalamityModClassicPreTrailer", "FrostBarrier");
            ReplaceNativeShopItem(items, "CalRD", "FrostBarrier");
            if (npc.type != NPCID.TravellingMerchant || Main.moonPhase != 0)
                return;
            int localType = ModContent.ItemType<FrostBarrier>();
            foreach (Item item in items)
            {
                if (item is not null && item.type == localType)
                    return;
            }
            for (int i = 0; i < items.Length; i++)
            {
                if (items[i] is not null && items[i].type != ItemID.None)
                    continue;
                items[i] = new Item();
                items[i].SetDefaults(localType);
                return;
            }
        }
        /// <summary>在活动商店数组中替换指定原生物品；原物品不存在时安全跳过。</summary>
        private static void ReplaceNativeShopItem(Item[] items, string modName, string itemName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind<ModItem>(itemName, out ModItem nativeItem))
                return;
            int replacementType = ModContent.ItemType<FrostBarrier>();
            foreach (Item item in items)
            {
                if (item is not null && item.type == nativeItem.Type)
                    item.SetDefaults(replacementType);
            }
        }
		/// <summary>
		/// 沙元素在普通和专家模式分别掉落瓶装沙元素，专家模式另有二十分之一概率掉落稀有版本。
		/// </summary>
		private static void AddElementalChainVanillaDrops(NPC npc, NPCLoot npcLoot)
		{
			if (npc.type != NPCID.SandElemental)
				return;
			npcLoot.Add(ItemDropRule.NormalvsExpert(
				ModContent.ItemType<WifeinaBottle>(), 7, 5));
			npcLoot.Add(ItemDropRule.ByCondition(new Conditions.IsExpert()
				, ModContent.ItemType<WifeinaBottlewithBoobs>(), 20));
		}
        /// <summary>为涡流虹吸石链的凝胶、甲壳、海贝与火花前置添加普通/专家掉落。</summary>
        private static void AddSpongeChainDrops(NPC npc, NPCLoot npcLoot)
        {
            if (!ModLoader.HasMod("CalamityMod")
                && !ModLoader.HasMod("CalamityModClassicPreTrailer")
                && !ModLoader.HasMod("CalRD"))
                return;
            switch (npc.type)
            {
                case NPCID.BlueJellyfish:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<ManaJelly>(), 7, 5));
                    break;
                case NPCID.PinkJellyfish:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<LifeJelly>(), 7, 5));
                    break;
                case NPCID.GreenJellyfish:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<VitalJelly>(), 7, 5));
                    break;
                case NPCID.SeaSnail:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<SeaShell>(), 3, 2));
                    break;
                case NPCID.Crawdad:
                case NPCID.Crawdad2:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<CrawCarapace>(), 7, 5));
                    break;
                case NPCID.AnomuraFungus:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<FungalCarapace>(), 7, 5));
                    break;
                case NPCID.GiantTortoise:
                {
                    LeadingConditionRule expertTortoise = new(new Conditions.IsExpert());
                    expertTortoise.OnSuccess(new OneFromOptionsDropRule(200, 2,
                        [ModContent.ItemType<GiantTortoiseShell>()]));
                    LeadingConditionRule normalTortoise = new(new Conditions.NotExpert());
                    normalTortoise.OnSuccess(new OneFromOptionsDropRule(203, 2,
                        [ModContent.ItemType<GiantTortoiseShell>()]));
                    npcLoot.Add(expertTortoise);
                    npcLoot.Add(normalTortoise);
                    break;
                }
                case NPCID.GiantShelly:
                case NPCID.GiantShelly2:
                    npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<GiantShell>(), 7, 5));
                    break;
            }
            AddCnidrionDrop(npc, npcLoot, "CalamityMod");
            AddCnidrionDrop(npc, npcLoot, "CalamityModClassicPreTrailer");
            AddCnidrionDrop(npc, npcLoot, "CalRD");
        }
        /// <summary>从指定分支查找水母类敌怪并添加火花掉落。</summary>
        private static void AddCnidrionDrop(NPC npc, NPCLoot npcLoot, string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod)
                || !mod.TryFind("Cnidrion", out ModNPC cnidrion)
                || npc.type != cnidrion.Type)
                return;
            npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<AmidiasSpark>(), 6, 4));
        }
        /// <summary>向指定灾厄分支的硫磺火元素与亵渎天神追加本地链物品。</summary>
        private static void AddBossLootForMod(NPC npc, NPCLoot npcLoot, string modName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod))
                return;
            RemoveTheCommunityBossDrop(mod, npc, npcLoot);
            AddShatteredCommunityClassicDrop(mod, npc, npcLoot);
			AddElementalChainBossDrops(npc, npcLoot, mod);
            if (mod.TryFind("BrimstoneElemental", out ModNPC brimstoneElemental)
                && npc.type == brimstoneElemental.Type)
                npcLoot.Add(ItemDropRule.NormalvsExpert(ModContent.ItemType<Abaddon>(), 12, 7));
            if (mod.TryFind("Providence", out ModNPC providence)
                && npc.type == providence.Type)
                npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<ElysianAegis>()));
            AddCalamitasInfernoDrop(mod, npc, npcLoot);
        }
        /// <summary>
        /// 两个经典分支没有灾厄 NPC 形态和死灵炼注，因此改由至尊灾厄本体以百分之二概率掉落幻灭心元石。
        /// 现代分支由炼注映射获得，不添加本方法对应的直接掉落。
        /// </summary>
        /// <param name="mod">当前灾厄分支模组实例。</param>
        /// <param name="npc">正在生成掉落表的 NPC。</param>
        /// <param name="npcLoot">NPC 掉落表。</param>
        private static void AddShatteredCommunityClassicDrop(Mod mod, NPC npc, NPCLoot npcLoot)
        {
            if (mod.Name == "CalamityMod"
                || !mod.TryFind<ModNPC>("SupremeCalamitas", out ModNPC supremeCalamitas)
                || npc.type != supremeCalamitas.Type)
                return;
            npcLoot.Add(ItemDropRule.Common(
                ModContent.ItemType<ShatteredCommunity>(), 50));
        }
        /// <summary>
        /// 从对应灾厄分支利维坦本体掉落表中移除原生归一心元石。
        /// 本工程版本只从宝藏袋以百分之二概率产出，因此不能保留本体直接掉落。
        /// </summary>
        /// <param name="mod">当前灾厄分支模组实例。</param>
        /// <param name="npc">正在生成掉落表的 NPC。</param>
        /// <param name="npcLoot">NPC 掉落表。</param>
        private static void RemoveTheCommunityBossDrop(Mod mod, NPC npc, NPCLoot npcLoot)
        {
            if (!mod.TryFind<ModNPC>("Leviathan", out ModNPC leviathan)
                || npc.type != leviathan.Type)
                return;
            RemoveNativeItemDrop(npcLoot, mod.Name, "TheCommunity");
        }
        /// <summary>
        /// Restores the normal-mode 1/4 weapon roll for the local Lashes of Chaos.
        /// Both current and renamed Calamitas boss identities are matched.
        /// Native weapon rules remain untouched.
        /// </summary>
        /// <param name="mod">Loaded Calamity variant.</param>
        /// <param name="npc">NPC currently generating loot.</param>
        /// <param name="npcLoot">Loot table receiving the local weapon.</param>
        private static void AddCalamitasInfernoDrop(Mod mod, NPC npc, NPCLoot npcLoot)
        {
            if (!NpcMatchesAny(mod, npc, "CalamitasClone", "CalamitasRun3", "Calamitas"))
                return;
            LeadingConditionRule normalOnly = new(new Conditions.NotExpert());
            normalOnly.OnSuccess(new CommonDrop(ModContent.ItemType<CalamitasInferno>(), 4));
            npcLoot.Add(normalOnly);
        }
		/// <summary>
		/// 为指定灾厄分支的塞壬、云元素和五类元素来源 Boss 添加普通模式掉落。
		/// Lure 与风暴之眼使用普通/专家七分之一和五分之一，元素石只在非专家模式以十分之一掉落。
		/// </summary>
		private static void AddElementalChainBossDrops(NPC npc, NPCLoot npcLoot, Mod mod)
		{
			string lureName = mod.Name == "CalamityMod" ? "Anahita" : "Siren";
			string eyeName = mod.Name == "CalamityMod" ? "CloudElemental" : "ThiccWaifu";
			string chaosName = mod.Name == "CalamityMod" ? "CalamitasClone"
				: mod.Name == "CalRD" ? "CalamitasRun3" : "Calamitas";
			if (NpcMatchesAny(mod, npc, lureName))
			{
				npcLoot.Add(ItemDropRule.NormalvsExpert(
					ModContent.ItemType<LureofEnthrallment>(), 7, 5));
				return;
			}
			if (NpcMatchesAny(mod, npc, eyeName))
			{
				npcLoot.Add(ItemDropRule.NormalvsExpert(
					ModContent.ItemType<EyeoftheStorm>(), 7, 5));
				return;
			}
			if (NpcMatchesAny(mod, npc, "BrimstoneElemental"))
			{
				AddElementStoneDrop(npcLoot, ModContent.ItemType<RoseStone>());
				return;
			}
			if (NpcMatchesAny(mod, npc, "DesertScourgeHead", "AquaticScourgeHead"))
			{
				AddElementStoneDrop(npcLoot, ModContent.ItemType<AeroStone>());
				return;
			}
			if (NpcMatchesAny(mod, npc, "Cryogen"))
				AddElementStoneDrop(npcLoot, ModContent.ItemType<CryoStone>());
			else if (NpcMatchesAny(mod, npc, chaosName))
				AddElementStoneDrop(npcLoot, ModContent.ItemType<ChaosStone>());
			else if (NpcMatchesAny(mod, npc, "PlaguebringerGoliath"))
				AddElementStoneDrop(npcLoot, ModContent.ItemType<BloomStone>());
		}
		/// <summary>判断当前 Boss 是否匹配指定模组中的任一候选内部类名。</summary>
		private static bool NpcMatchesAny(Mod mod, NPC npc, params string[] names)
		{
			foreach (string name in names)
			{
				if (mod.TryFind(name, out ModNPC modNpc) && npc.type == modNpc.Type)
					return true;
			}
			return false;
		}
		/// <summary>以非专家十分之一概率加入一枚元素石。</summary>
		private static void AddElementStoneDrop(NPCLoot npcLoot, int itemType)
		{
			LeadingConditionRule notExpert = new(new Conditions.NotExpert());
			notExpert.OnSuccess(new CommonDrop(itemType, 10));
			npcLoot.Add(notExpert);
		}
    }
}
