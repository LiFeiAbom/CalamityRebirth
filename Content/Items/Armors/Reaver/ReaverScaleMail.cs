using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Armors.Reaver
{
    /// <summary>掠夺者鳞甲：五职业共用的通用伤害、暴击与生命胸甲。</summary>
    [AutoloadEquip(EquipType.Body)]
    internal sealed class ReaverScaleMail : ReaverArmorItem
    {
        /// <summary>设置 34×22 判定和 19 防御。</summary>
        public override void SetDefaults()
        {
            SetArmorDefaults(34, 22, 19);
        }
        /// <summary>隐藏身体皮肤和手臂以完整显示鳞甲装备层。</summary>
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            if (Main.dedServ)
                return;
            int equipSlot = EquipLoader.GetEquipSlot(Mod, Name, EquipType.Body);
            ArmorIDs.Body.Sets.HidesTopSkin[equipSlot] = true;
            ArmorIDs.Body.Sets.HidesArms[equipSlot] = true;
        }
        /// <summary>提供 20 最大生命、10% 通用伤害和 5% 通用暴击。</summary>
        public override void UpdateEquip(Player player)
        {
            player.statLifeMax2 += 20;
            player.GetDamage(DamageClass.Generic) += 0.10f;
            player.GetCritChance(DamageClass.Generic) += 5f;
        }
        /// <summary>注册三版本 10 常青锭/德雷登锭配方。</summary>
        public override void AddRecipes()
        {
            AddReaverArmorRecipes(10, 8, 2);
        }
    }
}
