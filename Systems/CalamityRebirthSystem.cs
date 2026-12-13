using CalamityRebirth.Content.Items.Weapons.Melee;
using CalamityRebirth.Content.Items.Weapons.Ranged;
using CalamityRebirth.Content.Particles;
using System.Collections.Generic;
using Terraria;
using Terraria.GameInput;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
namespace CalamityRebirth.Systems
{
    /// <summary>
    /// 本模组唯一的全局系统入口，集中处理按键注册、客户端粒子生命周期、世界刷新和射水鱼获取。
    /// 所有客户端粒子管理器只有一个更新入口和一个绘制订阅，服务器不会请求客户端贴图。
    /// </summary>
    internal sealed class CalamityRebirthSystem : ModSystem
    {
        /// <summary>魔影套装狂暴技能默认快捷键。</summary>
        private const string DemonshadeDefaultKey = "Y";
        /// <summary>弑神者冲刺默认快捷键。</summary>
        private const string GodslayerDefaultKey = "H";
        /// <summary>极乐之盾守护状态默认快捷键。</summary>
        private const string ElysianDefaultKey = "N";
        /// <summary>龙蒿生命护罩默认快捷键。</summary>
        private const string TarragonDefaultKey = "Y";
        /// <summary>蓝色欧米茄深渊疯狂默认快捷键。</summary>
        private const string OmegaBlueDefaultKey = "Y";
        /// <summary>当前世界是否已经处理过原生村正宝箱追加。</summary>
        private bool murasamaChestInjected;
        /// <summary>魔影套装狂暴技能快捷键。</summary>
        public static ModKeybind DemonshadeHotKey { get; private set; }
        /// <summary>弑神者冲刺快捷键。</summary>
        public static ModKeybind GodslayerDashHotKey { get; private set; }
        /// <summary>极乐之盾守护状态快捷键。</summary>
        public static ModKeybind ElysianHotKey { get; private set; }
        /// <summary>龙蒿生命护罩快捷键。</summary>
        public static ModKeybind TarragonHotKey { get; private set; }
        /// <summary>蓝色欧米茄深渊疯狂快捷键。</summary>
        public static ModKeybind OmegaBlueHotKey { get; private set; }
        /// <summary>魔影套装狂暴快捷键的显示文本。</summary>
        public static string DemonshadeKeyDisplay => GetKeyDisplay(DemonshadeHotKey, DemonshadeDefaultKey);
        /// <summary>弑神者冲刺快捷键的显示文本。</summary>
        public static string GodslayerKeyDisplay => GetKeyDisplay(GodslayerDashHotKey, GodslayerDefaultKey);
        /// <summary>极乐之盾守护快捷键的显示文本。</summary>
        public static string ElysianKeyDisplay => GetKeyDisplay(ElysianHotKey, ElysianDefaultKey);
        /// <summary>龙蒿生命护罩快捷键的显示文本。</summary>
        public static string TarragonKeyDisplay => GetKeyDisplay(TarragonHotKey, TarragonDefaultKey);
        /// <summary>蓝色欧米茄深渊疯狂快捷键的显示文本。</summary>
        public static string OmegaBlueKeyDisplay => GetKeyDisplay(OmegaBlueHotKey, OmegaBlueDefaultKey);
        /// <summary>
        /// 注册全部快捷键，并在客户端初始化四套粒子管理器。
        /// 四套粒子只共用一个世界绘制事件和一个逐帧更新入口。
        /// </summary>
        public override void Load()
        {
            DemonshadeHotKey = KeybindLoader.RegisterKeybind(Mod, "Demonshade", DemonshadeDefaultKey);
            GodslayerDashHotKey = KeybindLoader.RegisterKeybind(Mod, "GodslayerDash", GodslayerDefaultKey);
            ElysianHotKey = KeybindLoader.RegisterKeybind(Mod, "Elysian", ElysianDefaultKey);
            TarragonHotKey = KeybindLoader.RegisterKeybind(Mod, "Tarragon", TarragonDefaultKey);
            OmegaBlueHotKey = KeybindLoader.RegisterKeybind(Mod, "OmegaBlue", OmegaBlueDefaultKey);
            if (Main.dedServ)
                return;
            ShieldSlamParticles.Load();
            GodSlayerDashParticles.Load();
            AtaraxiaParticles.Load();
            DemonshadeBurnSparks.Load();
            MurasamaParticles.Load();
            On_Main.DrawInfernoRings += DrawParticles;
        }
        /// <summary>释放快捷键、粒子贴图和唯一的世界绘制订阅。</summary>
        public override void Unload()
        {
            DemonshadeHotKey = null;
            GodslayerDashHotKey = null;
            ElysianHotKey = null;
            TarragonHotKey = null;
            OmegaBlueHotKey = null;
            if (!Main.dedServ)
                On_Main.DrawInfernoRings -= DrawParticles;
            ShieldSlamParticles.Unload();
            GodSlayerDashParticles.Unload();
            AtaraxiaParticles.Unload();
            DemonshadeBurnSparks.Unload();
            MurasamaParticles.Unload();
        }
        /// <summary>世界卸载时清空四套粒子列表，避免跨世界残留坐标和实体引用。</summary>
        public override void OnWorldUnload()
        {
            murasamaChestInjected = false;
            if (Main.dedServ)
                return;
            ShieldSlamParticles.Clear();
            GodSlayerDashParticles.Clear();
            AtaraxiaParticles.Clear();
            DemonshadeBurnSparks.Clear();
            MurasamaParticles.Clear();
        }
        /// <summary>保存原生村正宝箱的一次性追加状态，防止玩家取走追加物品后重载重复生成。</summary>
        public override void SaveWorldData(TagCompound tag)
        {
            tag["murasamaChestInjected"] = murasamaChestInjected;
        }
        /// <summary>读取原生村正宝箱追加状态。</summary>
        public override void LoadWorldData(TagCompound tag)
        {
            murasamaChestInjected = tag.GetBool("murasamaChestInjected");
        }
        /// <summary>所有模组世界生成结束后处理新世界宝箱。</summary>
        public override void PostWorldGen()
        {
            ReplaceChestArcherfish();
            InjectMurasamaIntoChest();
        }
        /// <summary>旧世界由服务器或单机加载时扫描；多人客户端等待服务器同步宝箱内容。</summary>
        public override void OnWorldLoad()
        {
            if (Main.netMode != NetmodeID.MultiplayerClient)
            {
                ReplaceChestArcherfish();
                InjectMurasamaIntoChest();
            }
        }
        /// <summary>使用单次 PostUpdateEverything Hook 推进所有客户端粒子管理器。</summary>
        public override void PostUpdateEverything()
        {
            if (Main.dedServ)
                return;
            ShieldSlamParticles.Update();
            GodSlayerDashParticles.Update();
            AtaraxiaParticles.Update();
            DemonshadeBurnSparks.Update();
            MurasamaParticles.Update();
        }
        /// <summary>检查物品类型是否为任一已加载灾厄分支的原生射水鱼。</summary>
        internal static bool IsNativeArcherfish(int itemType)
        {
            return IsNativeArcherfish(itemType, "CalamityMod")
                || IsNativeArcherfish(itemType, "CalamityModClassicPreTrailer")
                || IsNativeArcherfish(itemType, "CalRD");
        }
        /// <summary>遍历所有宝箱和槽位，只将原生射水鱼替换为工程版本并保留堆叠数。</summary>
        private static void ReplaceChestArcherfish()
        {
            int localType = ModContent.ItemType<Archerfish>();
            foreach (Chest chest in Main.chest)
            {
                if (chest is null)
                    continue;
                for (int i = 0; i < chest.item.Length; i++)
                {
                    Item item = chest.item[i];
                    if (item is null || !IsNativeArcherfish(item.type))
                        continue;
                    int stack = item.stack;
                    item.SetDefaults(localType);
                    item.stack = stack;
                }
            }
        }
        /// <summary>按内部模组名查询原生射水鱼并比较注册类型。</summary>
        private static bool IsNativeArcherfish(int itemType, string modName)
        {
            return ModLoader.TryGetMod(modName, out Mod mod)
                && mod.TryFind<ModItem>("Archerfish", out ModItem native)
                && native.Type == itemType;
        }
        /// <summary>
        /// 在含有原生鬼妖村正的宝箱空槽追加一把本工程版本，并保持原生村正不变。
        /// 只处理一次；没有目标时也记录完成，避免玩家移动原生村正后在新箱子重复生成。
        /// </summary>
        private void InjectMurasamaIntoChest()
        {
            if (murasamaChestInjected || Main.netMode == NetmodeID.MultiplayerClient)
                return;
            int nativeType = FindNativeMurasamaType();
            if (nativeType <= 0)
                return;
            int localType = ModContent.ItemType<MurasamaNewEffect>();
            foreach (Chest chest in Main.chest)
            {
                if (chest is null)
                    continue;
                bool containsNative = false;
                bool containsLocal = false;
                int emptySlot = -1;
                for (int i = 0; i < chest.item.Length; i++)
                {
                    Item item = chest.item[i];
                    if (item is null || item.IsAir)
                    {
                        if (emptySlot < 0)
                            emptySlot = i;
                        continue;
                    }
                    containsNative |= item.type == nativeType;
                    containsLocal |= item.type == localType;
                }
                if (!containsNative)
                    continue;
                if (containsLocal)
                {
                    murasamaChestInjected = true;
                    return;
                }
                if (emptySlot < 0)
                    continue;
                Item result = chest.item[emptySlot];
                result.SetDefaults(localType);
                result.stack = 1;
                result.Prefix(-1);
                murasamaChestInjected = true;
                return;
            }
            murasamaChestInjected = true;
        }
        /// <summary>按加载分支弱依赖查找原生鬼妖村正。</summary>
        private static int FindNativeMurasamaType()
        {
            return FindNativeMurasamaType("CalamityMod")
                ?? FindNativeMurasamaType("CalamityModClassicPreTrailer")
                ?? FindNativeMurasamaType("CalRD")
                ?? 0;
        }
        /// <summary>在指定模组内查找 Murasama，未加载或不存在时返回空。</summary>
        private static int? FindNativeMurasamaType(string modName)
        {
            return ModLoader.TryGetMod(modName, out Mod mod)
                && mod.TryFind<ModItem>("Murasama", out ModItem native)
                ? native.Type
                : null;
        }
        /// <summary>读取键盘模式下的已绑定按键；没有绑定时返回该功能的默认键。</summary>
        private static string GetKeyDisplay(ModKeybind keybind, string defaultKey)
        {
            List<string> assigned = keybind?.GetAssignedKeys(InputMode.Keyboard);
            return assigned is { Count: > 0 } ? string.Join("/", assigned) : defaultKey;
        }
        /// <summary>先执行原版绘制，再依次绘制四套世界粒子；每个管理器自行管理透明度和混合批次。</summary>
        private static void DrawParticles(On_Main.orig_DrawInfernoRings orig, Main self)
        {
            orig(self);
            if (Main.dedServ)
                return;
            ShieldSlamParticles.Draw();
            GodSlayerDashParticles.Draw();
            AtaraxiaParticles.Draw();
            DemonshadeBurnSparks.Draw();
            MurasamaParticles.Draw();
        }
    }
}
