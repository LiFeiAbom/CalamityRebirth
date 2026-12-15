using System;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
namespace CalamityRebirth.Utilities
{
    /// <summary>
    /// 三版本伤害与盗贼适配工具。
    /// 通过软依赖、Mod.Call 与反射避免在编译期引用任何一个灾厄版本的玩家类型，
    /// 使同一构建可在现代 2.2.2、经典 1.4.2.101 和 CalRD 1.4.5.7 下安全运行。
    /// </summary>
    internal static class DamageUtil
    {
        /// <summary>保证版本探测与反射缓存只建立一次。</summary>
        private static bool initialized;
        /// <summary>现代灾厄 Mod 实例，用于潜行相关 Mod.Call。</summary>
        private static Mod modernMod;
        /// <summary>现代灾厄真实 RogueDamageClass。</summary>
        private static DamageClass modernRogueClass;
        /// <summary>现代灾厄 CalamityPlayer 类型。</summary>
        private static Type modernPlayerType;
        /// <summary>现代版“潜行打击只消耗 75%”布尔字段。</summary>
        private static FieldInfo modernStealth75CostField;
        /// <summary>现代版静止潜行恢复加成字段。</summary>
        private static FieldInfo modernStealthStandstillField;
        /// <summary>现代版移动潜行恢复加成字段。</summary>
        private static FieldInfo modernStealthMovingField;
        /// <summary>现代版当前潜行值字段。</summary>
        private static FieldInfo modernStealthCurrentField;
        /// <summary>现代版是否启用盗贼潜行系统的字段。</summary>
        private static FieldInfo modernWearingRogueArmorField;
        /// <summary>现代版潜行打击消耗一半上限字段。</summary>
        private static FieldInfo modernStealthHalfCostField;
        /// <summary>现代版潜行打击必定暴击字段。</summary>
        private static FieldInfo modernStealthAlwaysCritsField;
        /// <summary>现代版暗物质剑鞘移动潜行加速字段。</summary>
        private static FieldInfo modernDarkGodSheathField;
        /// <summary>现代版蚀日魔镜移动潜行加速字段。</summary>
        private static FieldInfo modernEclipseMirrorField;
        /// <summary>现代版盗贼弹速字段。</summary>
        private static FieldInfo modernRogueVelocityField;
        /// <summary>现代版最大潜行值字段。</summary>
        private static FieldInfo modernStealthMaxField;
        /// <summary>现代版本帧是否触发潜行打击的字段。</summary>
        private static FieldInfo modernStealthStrikeThisFrameField;
        /// <summary>现代版泛型 GetModPlayer&lt;CalamityPlayer&gt; 方法缓存。</summary>
        private static MethodInfo modernPlayerGetter;
        /// <summary>CalRD 1.4.5.7 Mod 实例。</summary>
        private static Mod classic1457Mod;
        /// <summary>CalRD 1.4.5.7 玩家类型。</summary>
        private static Type classic1457PlayerType;
        /// <summary>CalRD 自定义投掷伤害字段。</summary>
        private static FieldInfo classic1457DamageField;
        /// <summary>CalRD 自定义投掷暴击字段。</summary>
        private static FieldInfo classic1457CritField;
        /// <summary>CalRD 自定义投掷弹速字段。</summary>
        private static FieldInfo classic1457VelocityField;
        /// <summary>CalRD 盗贼消耗品实际消耗概率字段。</summary>
        private static FieldInfo classic1457ThrowingAmmoCostField;
        /// <summary>CalRD 最大潜行字段。</summary>
        private static FieldInfo classic1457StealthField;
        /// <summary>CalRD 是否穿盗贼套装标记。</summary>
        private static FieldInfo classic1457WearingArmorField;
        /// <summary>CalRD 潜行打击 75% 消耗字段。</summary>
        private static FieldInfo classic1457Stealth75CostField;
        /// <summary>CalRD 静止潜行恢复字段。</summary>
        private static FieldInfo classic1457StealthStandstillField;
        /// <summary>CalRD 移动潜行恢复字段。</summary>
        private static FieldInfo classic1457StealthMovingField;
        /// <summary>CalRD 当前潜行值字段。</summary>
        private static FieldInfo classic1457StealthCurrentField;
        /// <summary>CalRD 潜行打击消耗一半上限字段。</summary>
        private static FieldInfo classic1457StealthHalfCostField;
        /// <summary>CalRD 潜行打击必定暴击字段。</summary>
        private static FieldInfo classic1457StealthAlwaysCritsField;
        /// <summary>CalRD 暗物质剑鞘移动潜行加速字段。</summary>
        private static FieldInfo classic1457DarkGodSheathField;
        /// <summary>CalRD 蚀日魔镜移动潜行加速字段。</summary>
        private static FieldInfo classic1457EclipseMirrorField;
        /// <summary>CalRD 本帧是否触发潜行打击的字段。</summary>
        private static FieldInfo classic1457StealthStrikeThisFrameField;
        /// <summary>CalRD 玩家读取方法缓存。</summary>
        private static MethodInfo classic1457PlayerGetter;
        /// <summary>经典 1.4.2.101 Mod 实例。</summary>
        private static Mod classic142Mod;
        /// <summary>经典 1.4.2.101 的自定义投掷伤害玩家类型。</summary>
        private static Type classic142ThrowingType;
        /// <summary>经典 1.4.2.101 投掷伤害字段。</summary>
        private static FieldInfo classic142DamageField;
        /// <summary>经典 1.4.2.101 投掷暴击字段。</summary>
        private static FieldInfo classic142CritField;
        /// <summary>经典 1.4.2.101 投掷弹速字段。</summary>
        private static FieldInfo classic142VelocityField;
        /// <summary>经典 1.4.2.101 投掷玩家读取方法。</summary>
        private static MethodInfo classic142ThrowingGetter;
        /// <summary>经典 1.4.2.101 的 CalamityPlayerPreTrailer 类型。</summary>
        private static Type classic142PlayerType;
        /// <summary>经典 1.4.2.101 最大潜行字段。</summary>
        private static FieldInfo classic142StealthField;
        /// <summary>经典 1.4.2.101 当前潜行字段。</summary>
        private static FieldInfo classic142StealthCurrentField;
        /// <summary>经典 1.4.2.101 玩家读取方法。</summary>
        private static MethodInfo classic142PlayerGetter;
        /// <summary>现代版 StealthStrikeAvailable 实例方法。</summary>
        private static MethodInfo modernStealthAvailableMethod;
        /// <summary>CalRD 1.4.5.7 的 StealthStrikeAvailable 实例方法。</summary>
        private static MethodInfo classic1457StealthAvailableMethod;
        /// <summary>现代版全局投掷弹幕类型。</summary>
        private static Type modernGlobalProjectileType;
        /// <summary>现代版全局投掷弹幕读取方法。</summary>
        private static MethodInfo modernGlobalProjectileGetter;
        /// <summary>现代版全局投掷弹幕的潜行标记字段。</summary>
        private static FieldInfo modernProjectileStealthStrikeField;
        /// <summary>CalRD 1.4.5.7 全局投掷弹幕类型。</summary>
        private static Type classic1457GlobalProjectileType;
        /// <summary>CalRD 1.4.5.7 全局投掷弹幕读取方法。</summary>
        private static MethodInfo classic1457GlobalProjectileGetter;
        /// <summary>CalRD 1.4.5.7 全局投掷弹幕的潜行标记字段。</summary>
        private static FieldInfo classic1457ProjectileStealthStrikeField;
        /// <summary>CalRD 1.4.5.7 全局投掷弹幕的盗贼类型标记字段。</summary>
        private static FieldInfo classic1457ProjectileRogueField;
        /// <summary>经典 1.4.2.101 全局投掷弹幕类型。</summary>
        private static Type classic142GlobalProjectileType;
        /// <summary>经典 1.4.2.101 全局投掷弹幕读取方法。</summary>
        private static MethodInfo classic142GlobalProjectileGetter;
        /// <summary>经典 1.4.2.101 全局投掷弹幕的盗贼类型标记字段。</summary>
        private static FieldInfo classic142ProjectileRogueField;
        /// <summary>
        /// 应用不绑定固定消耗档位的盗贼面板与潜行恢复，供完整盗贼饰品链组合使用。
        /// </summary>
        public static void ApplyRogueStats(Player player, float damageBonus, int critBonus, float speedBonus
            , float stealthBonus, float standstillRegen, float movingRegen)
        {
            Initialize();
            stealthBonus = NormalizeStealthBonus(stealthBonus);
            standstillRegen = NormalizeStealthBonus(standstillRegen);
            movingRegen = NormalizeStealthBonus(movingRegen);
            if (modernRogueClass != null)
            {
                player.GetDamage(modernRogueClass) += damageBonus;
                player.GetCritChance(modernRogueClass) += critBonus;
                player.GetAttackSpeed(modernRogueClass) += speedBonus;
                if (modernMod != null)
                {
                    modernMod.Call("AddMaxStealth", player, stealthBonus);
                    modernMod.Call("SetWearingRogueArmor", player, true);
                }
                object modPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                SetBool(modernWearingRogueArmorField, modPlayer, true);
                AddFloat(modernStealthStandstillField, modPlayer, standstillRegen);
                AddFloat(modernStealthMovingField, modPlayer, movingRegen);
                return;
            }
            player.GetAttackSpeed(DamageClass.Throwing) += speedBonus;
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                AddFloat(classic1457DamageField, modPlayer, damageBonus);
                AddInt(classic1457CritField, modPlayer, critBonus);
                AddFloat(classic1457StealthField, modPlayer, stealthBonus);
                SetBool(classic1457WearingArmorField, modPlayer, true);
                AddFloat(classic1457StealthStandstillField, modPlayer, standstillRegen);
                AddFloat(classic1457StealthMovingField, modPlayer, movingRegen);
                return;
            }
            if (classic142ThrowingGetter != null)
            {
                object throwingPlayer = classic142ThrowingGetter.Invoke(player, null);
                AddFloat(classic142DamageField, throwingPlayer, damageBonus);
                AddInt(classic142CritField, throwingPlayer, critBonus);
            }
            if (classic142PlayerGetter != null)
            {
                object modPlayer = classic142PlayerGetter.Invoke(player, null);
                AddFloat(classic142StealthField, modPlayer, stealthBonus);
            }
        }
        /// <summary>
        /// 只应用盗贼伤害、暴击和弹速，不启用盗贼护甲标记或潜行系统。
        /// 该入口供套装单件使用，避免只戴头盔时误开启完整盗贼护甲状态。
        /// </summary>
        public static void ApplyRogueOffense(Player player, float damageBonus, int critBonus
            , float velocityBonus)
        {
            Initialize();
            if (modernRogueClass != null)
            {
                player.GetDamage(modernRogueClass) += damageBonus;
                player.GetCritChance(modernRogueClass) += critBonus;
                AddFloat(modernRogueVelocityField, InvokePlayerGetter(modernPlayerGetter, player)
                    , velocityBonus);
                return;
            }
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                AddFloat(classic1457DamageField, modPlayer, damageBonus);
                AddInt(classic1457CritField, modPlayer, critBonus);
                AddFloat(classic1457VelocityField, modPlayer, velocityBonus);
                return;
            }
            if (classic142ThrowingGetter != null)
            {
                object throwingPlayer = classic142ThrowingGetter.Invoke(player, null);
                AddFloat(classic142DamageField, throwingPlayer, damageBonus);
                AddInt(classic142CritField, throwingPlayer, critBonus);
                AddFloat(classic142VelocityField, throwingPlayer, velocityBonus);
            }
        }
        /// <summary>
        /// 按当前最大潜行的指定比例继续增加上限，用于叠乘式盗贼潜行加成。
        /// 三版本分别读取已写入的实时上限，再把增量交给统一潜行接口。
        /// </summary>
        public static void AddRogueStealthRatio(Player player, float ratio)
        {
            Initialize();
            if (ratio <= 0f)
                return;
            if (modernRogueClass != null && modernPlayerGetter != null)
            {
                object modPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                float current = GetFloat(modernStealthMaxField, modPlayer);
                if (current > 0f && modernMod != null)
                    modernMod.Call("AddMaxStealth", player, current * ratio);
                return;
            }
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                float current = GetFloat(classic1457StealthField, modPlayer);
                AddFloat(classic1457StealthField, modPlayer, current * ratio);
                return;
            }
            if (classic142PlayerGetter != null)
            {
                object modPlayer = classic142PlayerGetter.Invoke(player, null);
                float current = GetFloat(classic142StealthField, modPlayer);
                AddFloat(classic142StealthField, modPlayer, current * ratio);
            }
        }
        /// <summary>75% 潜行消耗通用档位。</summary>
        public const float StealthStrikeCost75 = 0.75f;
        /// <summary>50% 潜行消耗通用档位。</summary>
        public const float StealthStrikeCost50 = 0.50f;
        /// <summary>
        /// 设置当前版本唯一的潜行打击消耗档位。
        /// 同时只允许一个消耗布尔字段为真，杜绝不同档位乘算。
        /// </summary>
        public static void SetStealthStrikeCost(Player player, float costFraction)
        {
            Initialize();
            bool halfCost = costFraction <= StealthStrikeCost50 + 0.001f;
            bool seventyFiveCost = !halfCost && costFraction <= StealthStrikeCost75 + 0.001f;
            if (!halfCost && !seventyFiveCost)
                return;
            if (modernPlayerGetter != null)
            {
                object modPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                SetBool(modernStealthHalfCostField, modPlayer, halfCost);
                SetBool(modernStealth75CostField, modPlayer, seventyFiveCost);
                return;
            }
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                SetBool(classic1457StealthHalfCostField, modPlayer, halfCost);
                SetBool(classic1457Stealth75CostField, modPlayer, seventyFiveCost);
            }
        }
        /// <summary>启用现代与 CalRD 支持的潜行打击必定暴击。</summary>
        public static void SetStealthStrikeAlwaysCrits(Player player)
        {
            Initialize();
            if (modernPlayerGetter != null)
            {
                SetBool(modernStealthAlwaysCritsField, InvokePlayerGetter(modernPlayerGetter, player), true);
                return;
            }
            if (classic1457PlayerGetter != null)
                SetBool(classic1457StealthAlwaysCritsField, classic1457PlayerGetter.Invoke(player, null), true);
        }
        /// <summary>启用暗物质剑鞘或蚀日魔镜对应的移动潜行恢复加速。</summary>
        public static void SetStealthAcceleration(Player player, bool eclipse)
        {
            Initialize();
            if (modernPlayerGetter != null)
            {
                object modPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                SetBool(eclipse ? modernEclipseMirrorField : modernDarkGodSheathField, modPlayer, true);
                return;
            }
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                SetBool(eclipse ? classic1457EclipseMirrorField : classic1457DarkGodSheathField, modPlayer, true);
            }
        }
        /// <summary>增加现代与 CalRD 支持的盗贼弹速。</summary>
        public static void AddRogueVelocity(Player player, float velocityBonus)
        {
            Initialize();
            if (modernRogueClass != null)
            {
                AddFloat(modernRogueVelocityField, InvokePlayerGetter(modernPlayerGetter, player), velocityBonus);
                return;
            }
            if (classic1457PlayerGetter != null)
            {
                AddFloat(classic1457VelocityField, classic1457PlayerGetter.Invoke(player, null), velocityBonus);
                return;
            }
            if (classic142ThrowingGetter != null)
                AddFloat(classic142VelocityField, classic142ThrowingGetter.Invoke(player, null), velocityBonus);
        }
        /// <summary>判断伤害类型是否属于当前版本的盗贼职业。</summary>
        public static bool IsRogueDamageType(DamageClass damageType)
        {
            Initialize();
            return modernRogueClass != null
                ? damageType.CountsAsClass(modernRogueClass)
                : damageType.CountsAsClass(DamageClass.Throwing);
        }
        /// <summary>取得当前版本的盗贼伤害类型。</summary>
        public static DamageClass GetRogueDamageClass()
        {
            Initialize();
            return modernRogueClass ?? DamageClass.Throwing;
        }
        /// <summary>
        /// 将 CalRD 与经典 1.4.2.101 单独维护的盗贼伤害倍率乘入物品面板。
        /// 现代版真实 RogueDamageClass 已自动读取职业加成，因此这里只在经典分支结算。
        /// </summary>
        /// <param name="player">正在结算手持物品伤害的玩家。</param>
        /// <param name="damage">待修改的武器伤害乘区。</param>
        public static void ApplyRogueWeaponDamage(Player player, ref StatModifier damage)
        {
            Initialize();
            if (player == null || modernRogueClass != null)
                return;
            float multiplier = 1f;
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                multiplier = GetFloat(classic1457DamageField, modPlayer);
            }
            else if (classic142ThrowingGetter != null)
            {
                object throwingPlayer = classic142ThrowingGetter.Invoke(player, null);
                multiplier = GetFloat(classic142DamageField, throwingPlayer);
            }
            if (multiplier > 0f)
                damage *= multiplier;
        }
        /// <summary>
        /// 读取 CalRD 与经典 1.4.2.101 的盗贼额外暴击点数。
        /// 现代版本由 RogueDamageClass 的原生暴击乘区统一处理，因此返回零。
        /// </summary>
        /// <param name="player">正在结算手持物品暴击的玩家。</param>
        /// <returns>需要追加到武器暴击中的百分点。</returns>
        public static float GetRogueWeaponCritBonus(Player player)
        {
            Initialize();
            if (player == null || modernRogueClass != null)
                return 0f;
            if (classic1457PlayerGetter != null)
            {
                object modPlayer = classic1457PlayerGetter.Invoke(player, null);
                return GetNumber(classic1457CritField, modPlayer);
            }
            if (classic142ThrowingGetter != null)
            {
                object throwingPlayer = classic142ThrowingGetter.Invoke(player, null);
                return GetNumber(classic142CritField, throwingPlayer);
            }
            return 0f;
        }
        /// <summary>
        /// 判断当前盗贼消耗品是否应被消耗：CalRD 分支按玩家当前 throwingAmmoCost
        /// 与一次浮点随机数比较，缺失该字段的现代或经典分支保持默认必定消耗。
        /// </summary>
        /// <param name="player">正在使用消耗品的玩家。</param>
        /// <returns>本次使用应消耗物品时返回 true。</returns>
        internal static bool ConsumeRogueItem(Player player)
        {
            Initialize();
            if (player == null || classic1457PlayerGetter == null
                || classic1457ThrowingAmmoCostField == null)
                return true;
            object modPlayer = classic1457PlayerGetter.Invoke(player, null);
            float cost = GetFloat(classic1457ThrowingAmmoCostField, modPlayer);
            return Main.rand.NextFloat() <= cost;
        }
        /// <summary>
        /// 计算 CalRD 盗贼武器基类的使用速度倍率。
        /// 精密手套使倍率减零点二，鲁莽手套加零点二，泰坦之心相关装备减零点一五；其他分支返回一。
        /// </summary>
        /// <param name="player">正在使用武器的玩家。</param>
        /// <returns>传给物品使用周期的倍率。</returns>
        public static float GetRogueWeaponUseSpeedMultiplier(Player player)
        {
            Initialize();
            if (player == null || modernRogueClass != null || classic1457PlayerGetter == null)
                return 1f;
            float multiplier = 1f;
            if (CalamityCompatUtil.TryGetPlayerBool(player, "CalRD", "CalamityPlayer"
                , "gloveOfPrecision", out bool precision) && precision)
                multiplier -= 0.2f;
            if (CalamityCompatUtil.TryGetPlayerBool(player, "CalRD", "CalamityPlayer"
                , "gloveOfRecklessness", out bool recklessness) && recklessness)
                multiplier += 0.2f;
            if (CalamityCompatUtil.TryGetPlayerBool(player, "CalRD", "CalamityPlayer"
                , "titanHeartMantle", out bool titanHeart) && titanHeart)
                multiplier -= 0.15f;
            return multiplier;
        }
        /// <summary>读取当前灾厄版本是否在本帧触发潜行打击。</summary>
        public static bool IsStealthStrike(Player player)
        {
            Initialize();
            if (modernStealthStrikeThisFrameField != null)
            {
                object modPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                if (TryGetBool(modernStealthStrikeThisFrameField, modPlayer, out bool modernValue))
                    return modernValue;
            }
            if (classic1457StealthStrikeThisFrameField != null)
            {
                object modPlayer = classic1457PlayerGetter?.Invoke(player, null);
                if (TryGetBool(classic1457StealthStrikeThisFrameField, modPlayer, out bool classicValue))
                    return classicValue;
            }
            return false;
        }
        /// <summary>
        /// 判断玩家当前是否满足潜行打击门槛。
        /// 现代版与 CalRD 调用各自原生的 StealthStrikeAvailable；经典 1.4.2.101 按当前潜行是否达到上限判断。
        /// </summary>
        public static bool StealthStrikeAvailable(Player player)
        {
            Initialize();
            if (player == null)
                return false;
            if (modernStealthAvailableMethod != null)
            {
                object modernPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                if (modernPlayer != null
                    && modernStealthAvailableMethod.Invoke(modernPlayer, null) is bool modernValue)
                    return modernValue;
            }
            if (classic1457StealthAvailableMethod != null)
            {
                object classicPlayer = classic1457PlayerGetter?.Invoke(player, null);
                if (classicPlayer != null
                    && classic1457StealthAvailableMethod.Invoke(classicPlayer, null) is bool classicValue)
                    return classicValue;
            }
            if (classic142PlayerGetter != null)
            {
                object classicPlayer = classic142PlayerGetter.Invoke(player, null);
                float maximum = GetFloat(classic142StealthField, classicPlayer);
                float current = GetFloat(classic142StealthCurrentField, classicPlayer);
                return maximum > 0f && current >= maximum;
            }
            return false;
        }
        /// <summary>
        /// 把生成的本工程弹幕标记为潜行攻击，并同步写入现代与 CalRD 的外部全局弹幕字段。
        /// 经典 1.4.2.101 没有对应的全局弹幕字段，因此只保留本工程接口标记。
        /// </summary>
        public static void MarkStealthStrike(Projectile projectile)
        {
            if (projectile == null)
                return;
            Initialize();
            if (projectile.ModProjectile is IStealthStrikeProjectile local)
                local.StealthStrike = true;
            TrySetExternalProjectileFlag(projectile, modernGlobalProjectileGetter
                , modernProjectileStealthStrikeField);
            TrySetExternalProjectileFlag(projectile, classic1457GlobalProjectileGetter
                , classic1457ProjectileStealthStrikeField);
        }
        /// <summary>
        /// 把生成的本工程弹幕标记为盗贼弹幕，并同步写入外部全局弹幕的盗贼类型字段；
        /// 现代自定义伤害职业与缺失该字段的分支会安全跳过。
        /// </summary>
        public static void MarkRogueProjectile(Projectile projectile)
        {
            if (projectile == null)
                return;
            Initialize();
            TrySetExternalProjectileFlag(projectile, classic1457GlobalProjectileGetter
                , classic1457ProjectileRogueField);
            TrySetExternalProjectileFlag(projectile, classic142GlobalProjectileGetter
                , classic142ProjectileRogueField);
        }
        /// <summary>通过缓存的泛型读取方法写入外部全局弹幕布尔字段，缺失时安全跳过。</summary>
        private static void TrySetExternalProjectileFlag(Projectile projectile
            , MethodInfo getter, FieldInfo field)
        {
            if (projectile == null || getter == null || field == null
                || field.FieldType != typeof(bool))
                return;
            object globalProjectile = getter.Invoke(projectile, null);
            field.SetValue(globalProjectile, true);
        }
        /// <summary>把当前潜行值设置为最大潜行的指定比例，供镜子闪避恢复。</summary>
        public static void RestoreRogueStealth(Player player, float remainingFraction)
        {
            Initialize();
            remainingFraction = MathHelper.Clamp(remainingFraction, 0f, 1f);
            if (modernStealthCurrentField != null && modernStealthMaxField != null)
            {
                object modPlayer = InvokePlayerGetter(modernPlayerGetter, player);
                float maximum = GetFloat(modernStealthMaxField, modPlayer);
                if (maximum > 0f)
                    SetFloat(modernStealthCurrentField, modPlayer, maximum * remainingFraction);
                return;
            }
            if (classic1457StealthCurrentField != null && classic1457StealthField != null)
            {
                object modPlayer = classic1457PlayerGetter?.Invoke(player, null);
                float maximum = GetFloat(classic1457StealthField, modPlayer);
                if (maximum > 0f)
                    SetFloat(classic1457StealthCurrentField, modPlayer, maximum * remainingFraction);
            }
        }
        /// <summary>按当前灾厄版本取得盗贼基础伤害经过玩家倍率后的实际伤害。</summary>
        public static int GetRogueDamage(Player player, int baseDamage)
        {
            Initialize();
            if (modernRogueClass != null)
                return (int)player.GetTotalDamage(modernRogueClass).ApplyTo(baseDamage);
            return (int)player.GetTotalDamage(DamageClass.Throwing).ApplyTo(baseDamage);
        }
        /// <summary>
        /// 首次使用时探测三版灾厄并缓存类型、字段和泛型读取方法。
        /// 所有查找都允许失败，以支持弱依赖未安装或内部名称变化的情况。
        /// </summary>
        private static void Initialize()
        {
            if (initialized
                && (modernMod == null || modernPlayerGetter != null)
                && (classic1457Mod == null || classic1457PlayerGetter != null)
                && (classic142Mod == null || classic142PlayerGetter != null))
                return;
            initialized = true;
            if (ModLoader.TryGetMod("CalamityMod", out modernMod)
                && ModContent.TryFind("CalamityMod", "RogueDamageClass", out DamageClass rogueClass))
            {
                modernRogueClass = rogueClass;
            }
            if (modernMod != null)
            {
                // 现代版潜行核心位于 CalamityPlayer，字段用于复刻 75% 消耗和恢复速度。
                modernPlayerType = FindModPlayerType(modernMod, "CalamityPlayer");
                if (modernPlayerType != null)
                {
                    modernStealth75CostField = FindField(modernPlayerType, "stealthStrike75Cost");
                    modernStealthStandstillField = FindField(modernPlayerType, "stealthGenStandstill");
                    modernStealthMovingField = FindField(modernPlayerType, "stealthGenMoving");
                    modernStealthCurrentField = FindField(modernPlayerType, "rogueStealth");
                    modernWearingRogueArmorField = FindField(modernPlayerType, "wearingRogueArmor");
                    modernStealthMaxField = FindField(modernPlayerType, "rogueStealthMax");
                    modernStealthHalfCostField = FindField(modernPlayerType, "stealthStrikeHalfCost");
                    modernStealthAlwaysCritsField = FindField(modernPlayerType, "stealthStrikeAlwaysCrits");
                    modernDarkGodSheathField = FindField(modernPlayerType, "darkGodSheath");
                    modernEclipseMirrorField = FindField(modernPlayerType, "eclipseMirror");
                    modernRogueVelocityField = FindField(modernPlayerType, "rogueVelocity");
                    modernStealthStrikeThisFrameField = FindField(modernPlayerType, "stealthStrikeThisFrame");
                    modernStealthAvailableMethod = modernPlayerType.GetMethod("StealthStrikeAvailable"
                        , BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                    modernPlayerGetter = CreatePlayerGetter(modernPlayerType);
                }
                modernGlobalProjectileType = FindGlobalProjectileType(modernMod
                    , "CalamityGlobalProjectile");
                if (modernGlobalProjectileType != null)
                {
                    modernProjectileStealthStrikeField = FindField(modernGlobalProjectileType
                        , "stealthStrike");
                    modernGlobalProjectileGetter = CreateGlobalProjectileGetter(modernGlobalProjectileType);
                }
            }
            if (ModLoader.TryGetMod("CalRD", out classic1457Mod))
            {
                // CalRD 的 CalamityPlayer 同时承载投掷三围与完整潜行字段。
                classic1457PlayerType = FindModPlayerType(classic1457Mod, "CalamityPlayer");
                if (classic1457PlayerType != null)
                {
                    classic1457DamageField = FindField(classic1457PlayerType, "throwingDamage");
                    classic1457CritField = FindField(classic1457PlayerType, "throwingCrit");
                    classic1457VelocityField = FindField(classic1457PlayerType, "throwingVelocity");
                    classic1457ThrowingAmmoCostField = FindField(classic1457PlayerType
                        , "throwingAmmoCost");
                    classic1457StealthField = FindField(classic1457PlayerType, "rogueStealthMax");
                    classic1457WearingArmorField = FindField(classic1457PlayerType, "wearingRogueArmor");
                    classic1457Stealth75CostField = FindField(classic1457PlayerType, "stealthStrike75Cost");
                    classic1457StealthStandstillField = FindField(classic1457PlayerType, "stealthGenStandstill");
                    classic1457StealthMovingField = FindField(classic1457PlayerType, "stealthGenMoving");
                    classic1457StealthCurrentField = FindField(classic1457PlayerType, "rogueStealth");
                    classic1457StealthHalfCostField = FindField(classic1457PlayerType, "stealthStrikeHalfCost");
                    classic1457StealthAlwaysCritsField = FindField(classic1457PlayerType, "stealthStrikeAlwaysCrits");
                    classic1457DarkGodSheathField = FindField(classic1457PlayerType, "darkGodSheath");
                    classic1457EclipseMirrorField = FindField(classic1457PlayerType, "eclipseMirror");
                    classic1457StealthStrikeThisFrameField = FindField(classic1457PlayerType, "stealthStrikeThisFrame");
                    classic1457StealthAvailableMethod = classic1457PlayerType.GetMethod(
                        "StealthStrikeAvailable", BindingFlags.Public | BindingFlags.NonPublic
                        | BindingFlags.Instance);
                    classic1457PlayerGetter = CreatePlayerGetter(classic1457PlayerType);
                }
                classic1457GlobalProjectileType = FindGlobalProjectileType(classic1457Mod
                    , "CalamityGlobalProjectile");
                if (classic1457GlobalProjectileType != null)
                {
                    classic1457ProjectileStealthStrikeField = FindField(
                        classic1457GlobalProjectileType, "stealthStrike");
                    classic1457ProjectileRogueField = FindField(
                        classic1457GlobalProjectileType, "rogue");
                    classic1457GlobalProjectileGetter = CreateGlobalProjectileGetter(
                        classic1457GlobalProjectileType);
                }
            }
            if (ModLoader.TryGetMod("CalamityModClassicPreTrailer", out classic142Mod))
            {
                // 1.4.2.101 把投掷伤害/暴击拆到独立 ModPlayer，潜行仍在 CalamityPlayerPreTrailer。
                classic142ThrowingType = FindModPlayerType(classic142Mod, "CalamityCustomThrowingDamagePlayer");
                if (classic142ThrowingType != null)
                {
                    classic142DamageField = FindField(classic142ThrowingType, "throwingDamage");
                    classic142CritField = FindField(classic142ThrowingType, "throwingCrit");
                    classic142VelocityField = FindField(classic142ThrowingType, "throwingVelocity");
                    classic142ThrowingGetter = CreatePlayerGetter(classic142ThrowingType);
                }
                classic142PlayerType = FindModPlayerType(classic142Mod, "CalamityPlayerPreTrailer");
                if (classic142PlayerType != null)
                {
                    classic142StealthField = FindField(classic142PlayerType, "rogueStealthMax");
                    classic142StealthCurrentField = FindField(classic142PlayerType, "rogueStealth");
                    classic142PlayerGetter = CreatePlayerGetter(classic142PlayerType);
                }
                classic142GlobalProjectileType = FindGlobalProjectileType(classic142Mod
                    , "CalamityGlobalProjectile");
                if (classic142GlobalProjectileType != null)
                {
                    classic142ProjectileRogueField = FindField(
                        classic142GlobalProjectileType, "rogue");
                    classic142GlobalProjectileGetter = CreateGlobalProjectileGetter(
                        classic142GlobalProjectileType);
                }
            }
        }
        /// <summary>
        /// 热重载或卸载时清空外部模组引用与反射成员，避免下次加载继续使用失效类型。
        /// 仅清空本工具的可写静态引用字段，不触碰其他工具类缓存。
        /// </summary>
        internal static void Unload()
        {
            initialized = false;
            foreach (FieldInfo field in typeof(DamageUtil).GetFields(
                BindingFlags.Static | BindingFlags.NonPublic))
            {
                if (field.IsInitOnly || field.IsLiteral)
                    continue;
                Type type = field.FieldType;
                if (type == typeof(Mod) || type == typeof(Type)
                    || type == typeof(FieldInfo) || type == typeof(MethodInfo)
                    || type == typeof(DamageClass))
                    field.SetValue(null, null);
            }
        }
        /// <summary>
        /// 在模组程序集中按短类型名查找 ModPlayer。
        /// ReflectionTypeLoadException 发生时使用已成功加载的类型继续搜索。
        /// </summary>
        private static Type FindModPlayerType(Mod mod, string typeName)
        {
            try
            {
                foreach (ModPlayer modPlayer in mod.GetContent<ModPlayer>())
                {
                    if (modPlayer.GetType().Name == typeName)
                        return modPlayer.GetType();
                }
            }
            catch
            {
                // 内容枚举失败时继续使用程序集类型反射兜底。
            }
            try
            {
                return mod.Code.GetTypes().FirstOrDefault(type =>
                    type.Name == typeName && type.IsSubclassOf(typeof(ModPlayer)));
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.FirstOrDefault(type =>
                    type != null && type.Name == typeName && type.IsSubclassOf(typeof(ModPlayer)));
            }
        }
        /// <summary>忽略可见性限制查找实例字段，并对缺失字段返回 null。</summary>
        private static FieldInfo FindField(Type type, string fieldName) =>
            type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        /// <summary>构建 Player.GetModPlayer&lt;T&gt; 的封闭泛型方法，避免编译期引用灾厄类型。</summary>
        private static MethodInfo CreatePlayerGetter(Type playerType)
        {
            MethodInfo method = typeof(Player).GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(candidate => candidate.Name == "GetModPlayer"
                    && candidate.IsGenericMethodDefinition
                    && candidate.GetParameters().Length == 0);
            return method?.MakeGenericMethod(playerType);
        }
        /// <summary>按短类型名查找全局投掷弹幕类。</summary>
        private static Type FindGlobalProjectileType(Mod mod, string typeName)
        {
            try
            {
                return mod.Code.GetTypes().FirstOrDefault(type =>
                    type.Name == typeName && type.IsSubclassOf(typeof(GlobalProjectile)));
            }
            catch (ReflectionTypeLoadException ex)
            {
                return ex.Types.FirstOrDefault(type => type != null && type.Name == typeName
                    && type.IsSubclassOf(typeof(GlobalProjectile)));
            }
        }
        /// <summary>构建 Projectile.GetGlobalProjectile&lt;T&gt; 的封闭泛型方法。</summary>
        private static MethodInfo CreateGlobalProjectileGetter(Type globalType)
        {
            MethodInfo method = typeof(Projectile).GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(candidate => candidate.Name == "GetGlobalProjectile"
                    && candidate.IsGenericMethodDefinition
                    && candidate.GetParameters().Length == 0);
            return method?.MakeGenericMethod(globalType);
        }
        /// <summary>调用缓存的泛型 GetModPlayer 方法并返回目标 ModPlayer 或 null。</summary>
        private static object InvokePlayerGetter(MethodInfo getter, Player player)
        {
            if (getter == null || player == null)
                return null;
            return getter.Invoke(player, null);
        }
        /// <summary>若字段存在且当前值为 float，则在其基础上追加浮点值。</summary>
        private static void AddFloat(FieldInfo field, object target, float value)
        {
            if (field == null)
                return;
            if (field.GetValue(target) is float current)
                field.SetValue(target, current + value);
        }
        /// <summary>读取字段中的浮点值；字段缺失或类型不符时返回 0。</summary>
        private static float GetFloat(FieldInfo field, object target)
        {
            if (field == null || target == null)
                return 0f;
            return field.GetValue(target) is float value ? value : 0f;
        }
        /// <summary>读取字段中的整数或浮点值；字段缺失或类型不符时返回零。</summary>
        private static float GetNumber(FieldInfo field, object target)
        {
            if (field == null || target == null)
                return 0f;
            object value = field.GetValue(target);
            return value is float floatValue ? floatValue
                : value is int intValue ? intValue : 0f;
        }
        /// <summary>在字段为 float 时直接写入指定浮点值。</summary>
        private static void SetFloat(FieldInfo field, object target, float value)
        {
            if (field != null && target != null && field.FieldType == typeof(float))
                field.SetValue(target, value);
        }
        /// <summary>在字段为 int 时直接写入指定整数值。</summary>
        private static void SetInt(FieldInfo field, object target, int value)
        {
            if (field != null && target != null && field.FieldType == typeof(int))
                field.SetValue(target, value);
        }
        /// <summary>尝试从布尔字段读取值，用于跨版本判断潜行打击状态。</summary>
        private static bool TryGetBool(FieldInfo field, object target, out bool value)
        {
            if (field != null && target != null && field.GetValue(target) is bool result)
            {
                value = result;
                return true;
            }
            value = false;
            return false;
        }
        /// <summary>
        /// 若字段为 int 或 float，则追加整数加成。
        /// 兼容不同版本可能把暴击字段从整数改成浮点实现。
        /// </summary>
        private static void AddInt(FieldInfo field, object target, int value)
        {
            if (field == null)
                return;
            if (field.GetValue(target) is int current)
                field.SetValue(target, current + value);
            else if (field.GetValue(target) is float currentFloat)
                field.SetValue(target, currentFloat + value);
        }
        /// <summary>仅在字段为 bool 时写入布尔值，防止版本差异导致类型异常。</summary>
        private static void SetBool(FieldInfo field, object target, bool value)
        {
            if (field != null && field.FieldType == typeof(bool))
                field.SetValue(target, value);
        }
        /// <summary>
        /// 统一约束项目内部潜行增量。灾厄潜行 1f 对应显示值 100，本工程合法上限远低于 5；
        /// 将误传的整数点数限制在安全范围内，避免出现几百或几千点潜行。
        /// </summary>
        private static float NormalizeStealthBonus(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value))
                return 0f;
            return MathHelper.Clamp(value, 0f, 5f);
        }
    }
}
