using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Players;
using CalamityRebirth.Utilities;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Accessories.Combat.Melee
{
    /// <summary>
    /// 元素之握：元素之握前置链的顶点饰品。
    /// 提供强化近战面板，并为三版灾厄分别注册对应配方。
    /// </summary>
    internal sealed class ElementalGauntlet : ModItem
    {
        /// <summary>近战伤害、暴击率与攻击速度的统一加成比例。</summary>
        public const float MeleeBonus = 0.20f;
        /// <summary>近战暴击率加成，单位为百分点。</summary>
        public const float MeleeCritBonus = 20f;
        /// <summary>额外提供的岩浆免疫帧数。</summary>
        public const int LavaImmunityFrames = 240;
        /// <summary>现代分支统一使用六秒持续时间。</summary>
        public const int ModernDuration = 360;
        /// <summary>经典 1.4.2.101 分支统一使用的持续时间。</summary>
        private const int Classic142Duration = 120;
        /// <summary>CalRD 分支普通减益的持续时间。</summary>
        private const int CalRDDuration = 90;
        /// <summary>CalRD 分支诅咒地狱的持续时间。</summary>
        private const int CalRDCursedInfernoDuration = 45;
        /// <summary>现代与 CalRD 配方消耗的化神魂精数量。</summary>
        private const int AscendantSpiritCount = 4;
        /// <summary>经典 1.4.2 配方中三种终局材料各自的数量。</summary>
        private const int ClassicMaterialCount = 20;
        /// <summary>
        /// 使用 22×38 的灾厄原生判定尺寸，并与血神核心保持 CosmicPurple 稀有度和标准价格。
        /// </summary>
        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 38;
            Item.accessory = true;
            RarityUtil.Apply(Item, ModContent.RarityType<CosmicPurpleRarity>());
        }
        /// <summary>
        /// 仅点亮本帧装备状态；完整面板和命中减益由玩家结算入口统一处理。
        /// </summary>
        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetModPlayer<CalamityRebirthPlayer>().elementalGauntlet = true;
        }
        /// <summary>按当前实际加载的灾厄分支，对 NPC 施加对应元素之握减益表。</summary>
        public static void ApplyDebuffs(NPC target)
        {
            if (ModLoader.HasMod("CalamityMod"))
            {
                CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "ElementalMix", ModernDuration);
                ApplyModernCalamityExtras(target);
                target.AddBuff(BuffID.Ichor, ModernDuration);
                target.AddBuff(BuffID.BetsysCurse, ModernDuration);
            }
            else if (ModLoader.HasMod("CalamityModClassicPreTrailer"))
            {
                ApplyClassic142Extras(target);
                ApplyClassicVanillaDebuffs(target, Classic142Duration);
            }
            else if (ModLoader.HasMod("CalRD"))
            {
                ApplyCalRDExtras(target);
                ApplyCalRDVanillaDebuffs(target);
            }
        }
        /// <summary>按当前实际加载的灾厄分支，对 PvP 玩家施加对应元素之握减益表。</summary>
        public static void ApplyDebuffs(Player target)
        {
            if (ModLoader.HasMod("CalamityMod"))
            {
                CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "ElementalMix", ModernDuration);
                ApplyModernCalamityExtras(target);
                target.AddBuff(BuffID.Ichor, ModernDuration);
                target.AddBuff(BuffID.BetsysCurse, ModernDuration);
            }
            else if (ModLoader.HasMod("CalamityModClassicPreTrailer"))
            {
                ApplyClassic142Extras(target);
                ApplyClassicVanillaDebuffs(target, Classic142Duration);
            }
            else if (ModLoader.HasMod("CalRD"))
            {
                ApplyCalRDExtras(target);
                ApplyCalRDVanillaDebuffs(target);
            }
        }
        /// <summary>现代版在 ElementalMix 之外追加的灾厄减益。</summary>
        private static void ApplyModernCalamityExtras(NPC target)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Nightwither", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Voidfrost", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "HadopelagicPressure", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Plague", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "SulphuricPoisoning", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "AstralInfectionDebuff", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "HolyFlames", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "GodSlayerInferno", ModernDuration);
        }
        /// <summary>现代版在 ElementalMix 之外追加的灾厄减益。</summary>
        private static void ApplyModernCalamityExtras(Player target)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Nightwither", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Voidfrost", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "HadopelagicPressure", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "Plague", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "SulphuricPoisoning", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "AstralInfectionDebuff", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "HolyFlames", ModernDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityMod", "GodSlayerInferno", ModernDuration);
        }
        /// <summary>完整复制经典 1.4.2.101 的灾厄减益表。</summary>
        private static void ApplyClassic142Extras(NPC target)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "AbyssalFlames", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "HolyLight", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "Plague", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "BrimstoneFlames", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "GodSlayerInferno", Classic142Duration);
            if (Main.rand.NextBool(5))
            {
                CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                    , "GlacialState", Classic142Duration);
            }
        }
        /// <summary>完整复制经典 1.4.2.101 的灾厄减益表。</summary>
        private static void ApplyClassic142Extras(Player target)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "AbyssalFlames", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "HolyLight", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "Plague", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "BrimstoneFlames", Classic142Duration);
            CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                , "GodSlayerInferno", Classic142Duration);
            if (Main.rand.NextBool(5))
            {
                CalamityCompatUtil.TryAddBuff(target, "CalamityModClassicPreTrailer"
                    , "GlacialState", Classic142Duration);
            }
        }
        /// <summary>完整复制经典 1.4.2.101 的原版减益表。</summary>
        private static void ApplyClassicVanillaDebuffs(NPC target, int duration)
        {
            target.AddBuff(BuffID.Poisoned, duration);
            target.AddBuff(BuffID.OnFire, duration);
            target.AddBuff(BuffID.CursedInferno, duration);
            target.AddBuff(BuffID.Frostburn, duration);
            target.AddBuff(BuffID.Ichor, duration);
            target.AddBuff(BuffID.Venom, duration);
        }
        /// <summary>完整复制经典 1.4.2.101 的原版减益表。</summary>
        private static void ApplyClassicVanillaDebuffs(Player target, int duration)
        {
            target.AddBuff(BuffID.Poisoned, duration);
            target.AddBuff(BuffID.OnFire, duration);
            target.AddBuff(BuffID.CursedInferno, duration);
            target.AddBuff(BuffID.Frostburn, duration);
            target.AddBuff(BuffID.Ichor, duration);
            target.AddBuff(BuffID.Venom, duration);
        }
        /// <summary>完整复制 CalRD 1.4.5.7 的灾厄减益表。</summary>
        private static void ApplyCalRDExtras(NPC target)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "GodSlayerInferno", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "AbyssalFlames", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "HolyFlames", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "Plague", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "BrimstoneFlames", CalRDDuration);
            if (Main.rand.NextBool(5))
                CalamityCompatUtil.TryAddBuff(target, "CalRD", "GlacialState", CalRDDuration);
        }
        /// <summary>完整复制 CalRD 1.4.5.7 的灾厄减益表。</summary>
        private static void ApplyCalRDExtras(Player target)
        {
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "GodSlayerInferno", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "AbyssalFlames", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "HolyFlames", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "Plague", CalRDDuration);
            CalamityCompatUtil.TryAddBuff(target, "CalRD", "BrimstoneFlames", CalRDDuration);
            if (Main.rand.NextBool(5))
                CalamityCompatUtil.TryAddBuff(target, "CalRD", "GlacialState", CalRDDuration);
        }
        /// <summary>完整复制 CalRD 1.4.5.7 的原版减益表。</summary>
        private static void ApplyCalRDVanillaDebuffs(NPC target)
        {
            target.AddBuff(BuffID.CursedInferno, CalRDCursedInfernoDuration);
            target.AddBuff(BuffID.Frostburn, CalRDDuration);
            target.AddBuff(BuffID.Ichor, CalRDDuration);
            target.AddBuff(BuffID.Venom, CalRDDuration);
        }
        /// <summary>完整复制 CalRD 1.4.5.7 的原版减益表。</summary>
        private static void ApplyCalRDVanillaDebuffs(Player target)
        {
            target.AddBuff(BuffID.CursedInferno, CalRDCursedInfernoDuration);
            target.AddBuff(BuffID.Frostburn, CalRDDuration);
            target.AddBuff(BuffID.Ichor, CalRDDuration);
            target.AddBuff(BuffID.Venom, CalRDDuration);
        }
        /// <summary>注册现代、经典 1.4.2.101 与 CalRD 三版灾厄配方。</summary>
        public override void AddRecipes()
        {
            AddModernRecipe();
            AddClassic142Recipe();
            AddCalRDRecipe();
        }
        /// <summary>
        /// 现代 2.2.2：原版烈火手套 + 化神魂精×4，于星宇砧制作。
        /// </summary>
        private void AddModernRecipe()
        {
            if (!ModLoader.TryGetMod("CalamityMod", out Mod modern)
                || !modern.TryFind<ModItem>("AscendantSpiritEssence", out ModItem spiritEssence)
                || !modern.TryFind<ModTile>("CosmicAnvil", out ModTile cosmicAnvil))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.FireGauntlet)
                .AddIngredient(spiritEssence.Type, AscendantSpiritCount)
                .AddTile(cosmicAnvil.Type)
                .Register();
        }
        /// <summary>
        /// 经典 1.4.2.101：保留魔君之证章与三类终局材料，于嘉登熔炉制作。
        /// </summary>
        private void AddClassic142Recipe()
        {
            if (!ModLoader.TryGetMod("CalamityModClassicPreTrailer", out Mod classic)
                || !classic.TryFind<ModItem>("Phantoplasm", out ModItem phantoplasm)
                || !classic.TryFind<ModItem>("NightmareFuel", out ModItem nightmareFuel)
                || !classic.TryFind<ModItem>("EndothermicEnergy", out ModItem endothermicEnergy)
                || !classic.TryFind<ModTile>("DraedonsForge", out ModTile draedonsForge))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.FireGauntlet)
                .AddIngredient<YharimsInsignia>()
                .AddIngredient(phantoplasm.Type, ClassicMaterialCount)
                .AddIngredient(nightmareFuel.Type, ClassicMaterialCount)
                .AddIngredient(endothermicEnergy.Type, ClassicMaterialCount)
                .AddTile(draedonsForge.Type)
                .Register();
        }
        /// <summary>
        /// CalRD 1.4.5.7：原版烈火手套 + 魔君之证章 + 化神魂精×4，于嘉登熔炉制作。
        /// </summary>
        private void AddCalRDRecipe()
        {
            if (!ModLoader.TryGetMod("CalRD", out Mod calRD)
                || !calRD.TryFind<ModItem>("AscendantSpiritEssence", out ModItem spiritEssence)
                || !calRD.TryFind<ModTile>("DraedonsForge", out ModTile draedonsForge))
                return;
            CreateRecipe()
                .AddIngredient(ItemID.FireGauntlet)
                .AddIngredient<YharimsInsignia>()
                .AddIngredient(spiritEssence.Type, AscendantSpiritCount)
                .AddTile(draedonsForge.Type)
                .Register();
        }
    }
}
