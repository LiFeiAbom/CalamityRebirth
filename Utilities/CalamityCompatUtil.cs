using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Utilities
{
    /// <summary>
    /// 血神核心系列使用到的三版本灾厄弱依赖查询。
    /// 这里只通过 tModLoader 的内容查找与反射读取外部模组成员，不建立编译期强引用。
    /// </summary>
    internal static class CalamityCompatUtil
    {
        /// <summary>现代灾厄内部模组名。</summary>
        private const string ModernModName = "CalamityMod";
        /// <summary>经典 1.4.2.101 内部模组名。</summary>
        private const string ClassicModName = "CalamityModClassicPreTrailer";
        /// <summary>经典 1.4.5.7 内部模组名。</summary>
        private const string CalRDModName = "CalRD";
        /// <summary>
        /// 缓存各灾厄版本读取玩家星陨群系所需的反射成员。
        /// 键由模组名和 ModPlayer 类型名组成，避免弹幕每帧重复扫描程序集。
        /// </summary>
        private static readonly Dictionary<string, (MethodInfo Getter, PropertyInfo Property)> AstralBindings = new();
        /// <summary>缓存外部模组的 buff 类型，避免每帧重复查找。</summary>
        private static readonly Dictionary<(string ModName, string BuffName), int> BuffTypeCache = new();
        /// <summary>缓存外部模组的尘类型，供缺乏本地同名尘的专属弹幕复用。</summary>
        private static readonly Dictionary<(string ModName, string DustName), int> DustTypeCache = new();
        /// <summary>缓存外部 ModPlayer 的布尔字段写入绑定。</summary>
        private static readonly Dictionary<string, (MethodInfo Getter, FieldInfo Field)> PlayerBoolBindings = new();
        /// <summary>缓存外部 ModPlayer 的整数和浮点字段读写绑定。</summary>
        private static readonly Dictionary<string, (MethodInfo Getter, FieldInfo Field)> PlayerNumberBindings = new();
        /// <summary>缓存各灾厄分支的原生 NPC 牵引过滤委托。</summary>
        private static readonly Dictionary<string, Func<NPC, bool>> NpcAffectBindings = new();
        /// <summary>缓存各灾厄分支的超级假人 NPC 类型；缺失时记录为零。</summary>
        private static readonly Dictionary<string, int> SuperDummyNpcTypeCache = new();
        /// <summary>
        /// Finds an external Calamity item by one or more internal type names.
        /// Candidate order resolves renamed progression materials without compile-time references.
        /// </summary>
        /// <param name="modName">Internal name of the target Calamity variant.</param>
        /// <param name="item">Resolved item, or null when no candidate exists.</param>
        /// <param name="names">Candidate internal type names in priority order.</param>
        /// <returns>True when any candidate exists.</returns>
        internal static bool TryFindItem(string modName, out ModItem item, params string[] names)
        {
            item = null;
            if (!ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            foreach (string name in names)
            {
                if (mod.TryFind(name, out item))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// Finds an external Calamity crafting station by one or more internal type names.
        /// This allows a recipe branch to prefer the modern Cosmic Anvil and fall back to
        /// Draedon's Forge in classic variants where the modern station is absent.
        /// </summary>
        /// <param name="modName">Internal name of the target Calamity variant.</param>
        /// <param name="tile">Resolved tile, or null when no candidate exists.</param>
        /// <param name="names">Candidate internal type names in priority order.</param>
        /// <returns>True when any candidate exists.</returns>
        internal static bool TryFindTile(string modName, out ModTile tile, params string[] names)
        {
            tile = null;
            if (!ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            foreach (string name in names)
            {
                if (mod.TryFind(name, out tile))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// 将一个布尔状态镜像到指定灾厄 ModPlayer 字段。
        /// 用于让外部模组继续消费本工程饰品的等价兼容标记。
        /// </summary>
        internal static bool TrySetPlayerBool(Player player, string modName
            , string playerTypeName, string fieldName, bool value)
        {
            if (player is null || !ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            string key = modName + "|" + playerTypeName + "|" + fieldName;
            if (!PlayerBoolBindings.TryGetValue(key, out (MethodInfo Getter, FieldInfo Field) binding))
            {
                Type playerType = FindModPlayerType(mod, playerTypeName);
                MethodInfo getter = playerType is null ? null : CreatePlayerGetter(playerType);
                FieldInfo field = playerType?.GetField(fieldName
                    , BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getter is null || field is null || field.FieldType != typeof(bool))
                    return false;
                binding = (getter, field);
                PlayerBoolBindings[key] = binding;
            }
            object modPlayer = binding.Getter.Invoke(player, null);
            if (modPlayer is null)
                return false;
            binding.Field.SetValue(modPlayer, value);
            return true;
        }
        /// <summary>读取外部 ModPlayer 的布尔字段；字段缺失或类型不符时返回 false。</summary>
        internal static bool TryGetPlayerBool(Player player, string modName
            , string playerTypeName, string fieldName, out bool value)
        {
            value = false;
            if (player is null || !ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            string key = modName + "|" + playerTypeName + "|" + fieldName;
            if (!PlayerBoolBindings.TryGetValue(key
                , out (MethodInfo Getter, FieldInfo Field) binding))
            {
                Type playerType = FindModPlayerType(mod, playerTypeName);
                MethodInfo getter = playerType is null ? null : CreatePlayerGetter(playerType);
                FieldInfo field = playerType?.GetField(fieldName
                    , BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getter is null || field is null || field.FieldType != typeof(bool))
                    return false;
                binding = (getter, field);
                PlayerBoolBindings[key] = binding;
            }
            object modPlayer = binding.Getter.Invoke(player, null);
            if (modPlayer is null)
                return false;
            value = binding.Field.GetValue(modPlayer) is true;
            return true;
        }
        /// <summary>读取外部 ModPlayer 的整数或浮点字段，并统一转换为 double。</summary>
        internal static bool TryGetPlayerNumber(Player player, string modName
            , string playerTypeName, string fieldName, out double value)
        {
            value = 0D;
            if (!TryGetPlayerNumberField(player, modName, playerTypeName, fieldName
                , out object modPlayer, out FieldInfo field))
                return false;
            value = Convert.ToDouble(field.GetValue(modPlayer));
            return true;
        }
        /// <summary>写入外部 ModPlayer 的整数或浮点字段，并按字段原类型转换。</summary>
        internal static bool TrySetPlayerNumber(Player player, string modName
            , string playerTypeName, string fieldName, double value)
        {
            if (!TryGetPlayerNumberField(player, modName, playerTypeName, fieldName
                , out object modPlayer, out FieldInfo field))
                return false;
            object converted = field.FieldType == typeof(float)
                ? (float)value : field.FieldType == typeof(double)
                    ? value : Convert.ChangeType(value, field.FieldType);
            field.SetValue(modPlayer, converted);
            return true;
        }
        /// <summary>把炽天使翼靴的金源排斥与危险砖块免疫标记镜像到现代灾厄玩家。</summary>
        internal static bool MirrorSeraphTracersToCalamity(Player player)
        {
            return TrySetPlayerBool(player, ModernModName, "CalamityPlayer"
                , "seraphTracers", true);
        }
        /// <summary>
        /// 判断玩家是否位于任意一个已加载灾厄版本的星陨感染群系。
        /// 三个版本使用不同的 ModPlayer 类型名，但都提供只读的 ZoneAstral 属性。
        /// </summary>
        internal static bool IsInAstralInfection(Player player)
        {
            return TryGetZoneAstral(player, ModernModName, "CalamityPlayer")
                || TryGetZoneAstral(player, ClassicModName, "CalamityPlayerPreTrailer")
                || TryGetZoneAstral(player, CalRDModName, "CalamityPlayer");
        }
        /// <summary>
        /// 判断当前世界是否已经击败亵渎天神。
        /// 三个灾厄分支分别把进度存放在不同静态成员中，缺失时安全返回 false。
        /// </summary>
        internal static bool IsProvidenceDowned()
        {
            return TryGetStaticBool(ModernModName, "CalamityMod.DownedBossSystem", "downedProvidence")
                || TryGetStaticBool(ClassicModName, "CalamityModClassicPreTrailer.CalamityWorldPreTrailer", "downedProvidence")
                || TryGetStaticBool(CalRDModName, "CalRD.World.CalamityWorld", "downedProvidence");
        }
        /// <summary>
        /// 判断当前世界是否已经击败神明吞噬者。
        /// 三个灾厄版本使用不同进度容器，缺失成员时安全返回 false。
        /// </summary>
        internal static bool IsDevourerOfGodsDowned()
        {
            return TryGetStaticBool(ModernModName, "CalamityMod.DownedBossSystem", "downedDoG")
                || TryGetStaticBool(ClassicModName
                    , "CalamityModClassicPreTrailer.CalamityWorldPreTrailer", "downedDoG")
                || TryGetStaticBool(CalRDModName, "CalRD.World.CalamityWorld", "downedDoG");
        }
        /// <summary>
        /// 判断当前世界是否已经击败犽戎。
        /// 供元素仆从随进度缩短本地命中冷却。
        /// </summary>
        internal static bool IsYharonDowned()
        {
            return TryGetStaticBool(ModernModName, "CalamityMod.DownedBossSystem", "downedYharon")
                || TryGetStaticBool(ClassicModName
                    , "CalamityModClassicPreTrailer.CalamityWorldPreTrailer", "downedYharon")
                || TryGetStaticBool(CalRDModName, "CalRD.World.CalamityWorld", "downedYharon");
        }
        /// <summary>
        /// 判断当前经典分支世界是否启用了 Defiled 模式。现代 2.2.2 已移除该模式，因此只查询两款经典版。
        /// </summary>
        internal static bool IsDefiled()
        {
            return TryGetStaticBool(ClassicModName
                , "CalamityModClassicPreTrailer.CalamityWorldPreTrailer", "defiled")
                || TryGetStaticBool(CalRDModName, "CalRD.World.CalamityWorld", "defiled");
        }
        /// <summary>
        /// 读取当前加载灾厄分支的世界进度布尔值。
        /// 优先现代灾厄，其次 CalRD，最后经典 1.4.2；字段缺失或未安装对应模组时返回 false。
        /// </summary>
        /// <param name="memberNames">世界状态容器中的候选公开静态字段或属性名，按优先级查询。</param>
        /// <returns>当前分支对应进度是否已完成。</returns>
        internal static bool TryGetCalamityWorldBool(params string[] memberNames)
        {
            string modName;
            string typeName;
            if (ModLoader.HasMod(ModernModName))
            {
                modName = ModernModName;
                typeName = "CalamityMod.DownedBossSystem";
            }
            else if (ModLoader.HasMod(CalRDModName))
            {
                modName = CalRDModName;
                typeName = "CalRD.World.CalamityWorld";
            }
            else if (ModLoader.HasMod(ClassicModName))
            {
                modName = ClassicModName;
                typeName = "CalamityModClassicPreTrailer.CalamityWorldPreTrailer";
            }
            else
            {
                return false;
            }
            foreach (string memberName in memberNames)
            {
                if (TryGetStaticBool(modName, typeName, memberName))
                    return true;
            }
            return false;
        }
        /// <summary>
        /// 判断当前分支是否已击败至尊灾厄。
        /// 现代版使用 downedCalamitas，两个经典版使用 downedSCal；字段不会跨分支混用。
        /// </summary>
        internal static bool IsSupremeCalamitasDowned()
        {
            if (ModLoader.HasMod(ModernModName))
                return TryGetStaticBool(ModernModName, "CalamityMod.DownedBossSystem"
                    , "downedCalamitas");
            if (ModLoader.HasMod(CalRDModName))
                return TryGetStaticBool(CalRDModName, "CalRD.World.CalamityWorld", "downedSCal");
            if (ModLoader.HasMod(ClassicModName))
                return TryGetStaticBool(ClassicModName
                    , "CalamityModClassicPreTrailer.CalamityWorldPreTrailer", "downedSCal");
            return false;
        }
        /// <summary>判断现代分支是否已击败星流巨械；经典分支不存在该最终首领，始终返回 false。</summary>
        internal static bool IsExoMechsDowned()
        {
            return ModLoader.HasMod(ModernModName)
                && TryGetStaticBool(ModernModName, "CalamityMod.DownedBossSystem"
                    , "downedExoMechs");
        }
        /// <summary>
        /// 在仅加载现代灾厄时把死灵炼注的归一心元石升级目标改为本工程幻灭心元石。
        /// 通过反射写入公开静态字典，未安装现代灾厄或字典结构变化时安全跳过。
        /// </summary>
        /// <param name="communityType">本工程归一心元石物品类型。</param>
        /// <param name="shatteredType">本工程幻灭心元石物品类型。</param>
        /// <returns>映射是否成功写入。</returns>
        internal static bool TryRedirectCommunityUpgrade(int communityType, int shatteredType)
        {
            if (!ModLoader.TryGetMod(ModernModName, out Mod modern))
                return false;
            Type managerType = modern.Code?.GetType(
                "CalamityMod.UI.CalamitasEnchants.EnchantmentManager");
            PropertyInfo relationship = managerType?.GetProperty(
                "ItemUpgradeRelationship", BindingFlags.Public | BindingFlags.Static);
            if (relationship?.GetValue(null) is not IDictionary<int, int> upgrades)
                return false;
            upgrades[communityType] = shatteredType;
            return true;
        }
        /// <summary>尝试给 NPC 施加指定外部模组的 buff，缺失时安全返回 false。</summary>
        internal static bool TryAddBuff(NPC target, string modName, string buffName, int duration)
        {
            if (target is null || !target.active || !TryFindBuff(modName, buffName, out ModBuff buff))
                return false;
            target.AddBuff(buff.Type, duration);
            return true;
        }
        /// <summary>
        /// 按现代、CalRD、经典 1.4.2.101 的顺序给敌怪施加三个分支共用的同名减益。
        /// 当前加载分支缺失或没有对应减益时继续尝试下一分支。
        /// </summary>
        /// <param name="target">需要施加减益的敌怪。</param>
        /// <param name="buffName">三个分支约定共用的内部减益名称。</param>
        /// <param name="duration">持续时间，单位为帧。</param>
        /// <returns>任一分支成功施加减益时返回 true。</returns>
        internal static bool TryAddCalamityBuff(NPC target, string buffName, int duration)
        {
            return TryAddBuff(target, ModernModName, buffName, duration)
                || TryAddBuff(target, CalRDModName, buffName, duration)
                || TryAddBuff(target, ClassicModName, buffName, duration);
        }
        /// <summary>尝试给玩家施加指定外部模组的 buff，供 PvP 药水命中复用。</summary>
        internal static bool TryAddBuff(Player target, string modName, string buffName, int duration)
        {
            if (target is null || !target.active || !TryFindBuff(modName, buffName, out ModBuff buff))
                return false;
            target.AddBuff(buff.Type, duration);
            return true;
        }
        /// <summary>
        /// 按现代、CalRD、经典 1.4.2.101 的顺序尝试给 PvP 玩家施加同名灾厄减益。
        /// 当前加载分支缺少对应增益时继续尝试下一分支。
        /// </summary>
        /// <param name="target">PvP 命中目标。</param>
        /// <param name="buffName">三个分支共用的内部增益名。</param>
        /// <param name="duration">减益持续时间，单位为帧。</param>
        /// <returns>任一分支成功施加减益时返回 true。</returns>
        internal static bool TryAddCalamityBuff(Player target, string buffName, int duration)
        {
            return TryAddBuff(target, ModernModName, buffName, duration)
                || TryAddBuff(target, CalRDModName, buffName, duration)
                || TryAddBuff(target, ClassicModName, buffName, duration);
        }
        /// <summary>
        /// 判断指定敌对 NPC 是否允许被黑洞等范围牵引效果影响。
        /// 已加载的灾厄分支提供原生 ShouldAffectNPC 时复用其完整规则；
        /// 单独运行或经典 1.4.2.101 未提供该接口时，使用等价的原版敌怪筛选兜底。
        /// </summary>
        /// <param name="target">当前正在检查的 NPC 实例。</param>
        /// <returns>该 NPC 允许接受牵引时返回 true。</returns>
        internal static bool ShouldAffectNPC(NPC target)
        {
            if (target is null || !target.active)
                return false;
            string targetModName = target.ModNPC?.Mod?.Name;
            if (!string.IsNullOrEmpty(targetModName)
                && TryInvokeNpcAffectFilter(targetModName, target, out bool targetResult))
                return targetResult;
            if (TryInvokeNpcAffectFilter(ModernModName, target, out bool modernResult))
                return modernResult;
            if (TryInvokeNpcAffectFilter(CalRDModName, target, out bool calRdResult))
                return calRdResult;
            return FallbackShouldAffectNPC(target);
        }
        /// <summary>
        /// 判断目标是否为任一现代或经典灾厄分支注册的超级假人。
        /// 黑洞允许牵引该测试目标，即使其伤害与普通敌怪筛选规则不同。
        /// </summary>
        /// <param name="target">当前正在检查的 NPC 实例。</param>
        /// <returns>目标是已加载分支的 SuperDummyNPC 时返回 true。</returns>
        internal static bool IsSuperDummyNPC(NPC target)
        {
            if (target is null || !target.active)
                return false;
            return IsSuperDummyNpcType(target.type, ModernModName)
                || IsSuperDummyNpcType(target.type, CalRDModName)
                || IsSuperDummyNpcType(target.type, ClassicModName);
        }
        /// <summary>缓存并调用指定灾厄分支的原生 NPC 牵引过滤方法。</summary>
        /// <param name="modName">灾厄分支内部模组名。</param>
        /// <param name="target">待检查的 NPC。</param>
        /// <param name="result">原生过滤方法返回值。</param>
        /// <returns>成功调用原生方法时返回 true。</returns>
        private static bool TryInvokeNpcAffectFilter(string modName, NPC target, out bool result)
        {
            result = false;
            if (string.IsNullOrEmpty(modName) || !ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            if (!NpcAffectBindings.TryGetValue(modName, out Func<NPC, bool> filter))
            {
                string typeName = modName == ModernModName
                    ? "CalamityMod.NPCs.CalamityGlobalNPC"
                    : modName == CalRDModName ? "CalRD.NPCs.CalamityGlobalNPC" : null;
                Type globalType = typeName is null ? null : mod.Code?.GetType(typeName);
                MethodInfo method = globalType?.GetMethod("ShouldAffectNPC"
                    , BindingFlags.Public | BindingFlags.Static, null
                    , new[] { typeof(NPC) }, null);
                if (method != null && method.ReturnType == typeof(bool))
                    filter = (Func<NPC, bool>)Delegate.CreateDelegate(typeof(Func<NPC, bool>)
                        , method);
                NpcAffectBindings[modName] = filter;
            }
            if (filter is null)
                return false;
            result = filter(target);
            return true;
        }
        /// <summary>查询并缓存指定分支的 SuperDummyNPC 类型编号。</summary>
        /// <param name="npcType">当前 NPC 的类型编号。</param>
        /// <param name="modName">灾厄分支内部模组名。</param>
        /// <returns>目标类型与超级假人一致时返回 true。</returns>
        private static bool IsSuperDummyNpcType(int npcType, string modName)
        {
            if (!SuperDummyNpcTypeCache.TryGetValue(modName, out int dummyType))
            {
                dummyType = ModLoader.TryGetMod(modName, out Mod mod)
                    && mod.TryFind("SuperDummyNPC", out ModNPC dummy) ? dummy.Type : 0;
                SuperDummyNpcTypeCache[modName] = dummyType;
            }
            return dummyType > 0 && npcType == dummyType;
        }
        /// <summary>
        /// 在未取得灾厄原生过滤方法时复现其原版敌怪筛选。
        /// 排除世界吞噬者、毁灭者体节、Boss、友好或无敌目标及指定特殊敌怪。
        /// </summary>
        /// <param name="target">待检查的 NPC。</param>
        /// <returns>符合基础牵引条件时返回 true。</returns>
        private static bool FallbackShouldAffectNPC(NPC target)
        {
            switch (target.type)
            {
                case NPCID.EaterofWorldsHead:
                case NPCID.EaterofWorldsBody:
                case NPCID.EaterofWorldsTail:
                case NPCID.TheDestroyer:
                case NPCID.TheDestroyerBody:
                case NPCID.TheDestroyerTail:
                    return false;
            }
            if (target.damage <= 0 || target.boss || target.friendly || target.dontTakeDamage)
                return false;
            switch (target.type)
            {
                case NPCID.Creeper:
                case NPCID.MourningWood:
                case NPCID.Everscream:
                case NPCID.SantaNK1:
                case NPCID.GolemFistLeft:
                case NPCID.GolemFistRight:
                case NPCID.DD2Betsy:
                    return false;
                default:
                    return true;
            }
        }
        /// <summary>取得外部模组 buff 的类型；模组或 buff 缺失时返回零。</summary>
        internal static int GetBuffType(string modName, string buffName)
        {
            if (BuffTypeCache.TryGetValue((modName, buffName), out int cached))
                return cached;
            int type = ModLoader.TryGetMod(modName, out Mod mod)
                && mod.TryFind(buffName, out ModBuff buff) ? buff.Type : 0;
            BuffTypeCache[(modName, buffName)] = type;
            return type;
        }
        /// <summary>取得指定外部模组的尘类型；模组或尘缺失时返回零。</summary>
        /// <param name="modName">提供尘的外部模组内部名。</param>
        /// <param name="dustName">外部尘的内部类型名。</param>
        /// <returns>存在时返回外部尘类型，否则返回零。</returns>
        internal static int GetDustType(string modName, string dustName)
        {
            if (DustTypeCache.TryGetValue((modName, dustName), out int cached))
                return cached;
            int type = ModContent.TryFind<ModDust>(modName, dustName, out ModDust dust)
                ? dust.Type : 0;
            DustTypeCache[(modName, dustName)] = type;
            return type;
        }
        /// <summary>按给定模组顺序取得第一个存在的外部尘类型，全部缺失时返回零。</summary>
        /// <param name="dustName">外部尘的内部类型名。</param>
        /// <param name="modNames">按优先级排列的模组内部名。</param>
        /// <returns>首个可用的外部尘类型，全部缺失时返回零。</returns>
        internal static int GetFirstAvailableDustType(string dustName, params string[] modNames)
        {
            foreach (string modName in modNames)
            {
                int type = GetDustType(modName, dustName);
                if (type > 0)
                    return type;
            }
            return 0;
        }
        /// <summary>清空跨模组缓存，防止热重载后继续引用旧类型。</summary>
        internal static void ClearBuffTypeCache() => BuffTypeCache.Clear();
        /// <summary>清空外部尘类型缓存，防止热重载后继续引用旧类型。</summary>
        internal static void ClearDustTypeCache() => DustTypeCache.Clear();
        /// <summary>清空外部 ModPlayer 布尔字段绑定缓存。</summary>
        internal static void ClearPlayerBoolBindings() => PlayerBoolBindings.Clear();
        /// <summary>清空外部 ModPlayer 数字字段绑定缓存。</summary>
        internal static void ClearPlayerNumberBindings() => PlayerNumberBindings.Clear();
        /// <summary>清空星辉环境反射绑定，避免热重载后引用失效类型。</summary>
        internal static void ClearAstralBindings() => AstralBindings.Clear();
        /// <summary>清空 NPC 牵引过滤委托与超级假人类型缓存。</summary>
        internal static void ClearNpcBindings()
        {
            NpcAffectBindings.Clear();
            SuperDummyNpcTypeCache.Clear();
        }
        /// <summary>在外部模组中按名称查找 ModBuff。</summary>
        private static bool TryFindBuff(string modName, string buffName, out ModBuff buff)
        {
            buff = null;
            return ModLoader.TryGetMod(modName, out Mod mod)
                && mod.TryFind(buffName, out buff);
        }
        /// <summary>解析并缓存外部 ModPlayer 的整型或浮点字段。</summary>
        private static bool TryGetPlayerNumberField(Player player, string modName
            , string playerTypeName, string fieldName, out object modPlayer, out FieldInfo field)
        {
            modPlayer = null;
            field = null;
            if (player is null || !ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            string key = modName + "|" + playerTypeName + "|" + fieldName;
            if (!PlayerNumberBindings.TryGetValue(key
                , out (MethodInfo Getter, FieldInfo Field) binding))
            {
                Type playerType = FindModPlayerType(mod, playerTypeName);
                MethodInfo getter = playerType is null ? null : CreatePlayerGetter(playerType);
                FieldInfo candidate = playerType?.GetField(fieldName
                    , BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getter is null || candidate is null
                    || candidate.FieldType != typeof(int) && candidate.FieldType != typeof(float)
                    && candidate.FieldType != typeof(double))
                    return false;
                binding = (getter, candidate);
                PlayerNumberBindings[key] = binding;
            }
            modPlayer = binding.Getter.Invoke(player, null);
            field = binding.Field;
            return modPlayer is not null;
        }
        /// <summary>
        /// 从指定外部程序集读取静态 bool 字段或同名属性。
        /// 类型、成员或值类型不匹配时返回 false，避免灾厄小版本变化导致加载失败。
        /// </summary>
        private static bool TryGetStaticBool(string modName, string typeName, string memberName)
        {
            if (!ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            Type worldType = mod.Code?.GetType(typeName);
            FieldInfo field = worldType?.GetField(memberName, BindingFlags.Public | BindingFlags.Static);
            if (field?.GetValue(null) is bool fieldValue)
                return fieldValue;
            PropertyInfo property = worldType?.GetProperty(memberName, BindingFlags.Public | BindingFlags.Static);
            return property?.GetValue(null) is true;
        }
        /// <summary>
        /// 从指定灾厄版本读取玩家 ModPlayer 的 ZoneAstral 只读属性。
        /// 类型、属性或泛型 GetModPlayer 方法缺失时返回 false，避免外部版本变化导致本模组加载失败。
        /// </summary>
        private static bool TryGetZoneAstral(Player player, string modName, string playerTypeName)
        {
            if (player is null || !ModLoader.TryGetMod(modName, out Mod mod))
                return false;
            string cacheKey = modName + "|" + playerTypeName;
            if (!AstralBindings.TryGetValue(cacheKey, out (MethodInfo Getter, PropertyInfo Property) binding))
            {
                Type playerType = FindModPlayerType(mod, playerTypeName);
                MethodInfo getter = playerType is null ? null : CreatePlayerGetter(playerType);
                PropertyInfo property = playerType?.GetProperty("ZoneAstral"
                    , BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (getter is null || property is null || property.PropertyType != typeof(bool))
                    return false;
                binding = (getter, property);
                AstralBindings[cacheKey] = binding;
            }
            object modPlayer = binding.Getter.Invoke(player, null);
            return modPlayer is not null && binding.Property.GetValue(modPlayer) is true;
        }
        /// <summary>
        /// 在外部模组程序集中查找指定名称的 ModPlayer 子类。
        /// 优先使用正常类型枚举；若出现部分类型加载失败，则从异常携带的成功类型中继续查找。
        /// </summary>
        private static Type FindModPlayerType(Mod mod, string playerTypeName)
        {
            try
            {
                return mod.Code?.GetTypes().FirstOrDefault(type =>
                    type.Name == playerTypeName && type.IsSubclassOf(typeof(ModPlayer)));
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.FirstOrDefault(type =>
                    type is not null && type.Name == playerTypeName && type.IsSubclassOf(typeof(ModPlayer)));
            }
        }
        /// <summary>
        /// 为外部 ModPlayer 类型构造 Player.GetModPlayer&lt;T&gt; 的封闭泛型方法。
        /// 通过反射调用可保持三版本弱依赖，不产生灾厄类型的编译期引用。
        /// </summary>
        private static MethodInfo CreatePlayerGetter(Type playerType)
        {
            MethodInfo genericMethod = typeof(Player).GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(method => method.Name == "GetModPlayer"
                    && method.IsGenericMethodDefinition
                    && method.GetParameters().Length == 0);
            return genericMethod?.MakeGenericMethod(playerType);
        }
    }
}
