using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// P90：沿用遗产版的普通世界双发机制，每次以同一散布方向生成两发当前弹药子弹。
	/// 已删除天顶世界的伤害、射速和十三发随机弹幕特殊分支。
	/// </summary>
	internal sealed class P90 : ModItem
	{
		/// <summary>武器只需研究一次。</summary>
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}
		/// <summary>
		/// 使用六点远程伤害、两帧使用时间、二十点穿甲、十八弹速与一点五击退；
		/// 稀有度和价格保留遗产版的青柠色与四十八金。
		/// </summary>
		public override void SetDefaults()
		{
			Item.width = 60;
			Item.height = 28;
			Item.damage = 6;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 2;
			Item.useAnimation = 2;
			Item.ArmorPenetration = 20;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 1.5f;
			Item.UseSound = SoundID.Item11;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 18f;
			Item.useAmmo = AmmoID.Bullet;
			RarityUtil.Apply(Item, ItemRarityID.Lime, Item.buyPrice(0, 48, 0, 0));
		}
		/// <summary>枪口相对玩家向左十四像素、向上偏移一像素。</summary>
		public override Vector2? HoldoutOffset() => new(-14f, -1f);
		/// <summary>
		/// 只计算一次双轴随机散布，并以完全相同的速度和方向生成两发当前弹药子弹。
		/// 返回 false，阻止默认单发流程重复生成弹幕。
		/// </summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
			, Vector2 velocity, int type, int damage, float knockback)
		{
			float speedX = velocity.X + Main.rand.Next(-15, 16) * 0.05f;
			float speedY = velocity.Y + Main.rand.Next(-15, 16) * 0.05f;
			Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY, type, damage
				, knockback, player.whoAmI);
			Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY, type, damage
				, knockback, player.whoAmI);
			return false;
		}
		/// <summary>每次消耗判定有 33% 概率改为不消耗弹药。</summary>
		public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.Next(100) >= 33;
		/// <summary>分别注册现代材料展开、经典 1.4.2.101 和 CalRD 的配方。</summary>
		public override void AddRecipes()
		{
			AddModernRecipes();
			AddClassic142Recipes();
			AddCalRDRecipes();
		}
		/// <summary>
		/// 现代灾厄删除 CoreofEleum 后，按一枚核心等于一份寒元精华加一份灵气展开；
		/// 铁锭与铅锭两条旧配方分别保留，制作站仍为秘银砧。
		/// </summary>
		private void AddModernRecipes()
		{
			if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity)
				|| !calamity.TryFind<ModItem>("EssenceofEleum", out ModItem eleumEssence))
				return;
			CreateRecipe()
				.AddIngredient(ItemID.IronBar, 10)
				.AddIngredient(eleumEssence.Type, 7)
				.AddIngredient(ItemID.Ectoplasm, 7)
				.AddTile(TileID.MythrilAnvil)
				.Register();
			CreateRecipe()
				.AddIngredient(ItemID.LeadBar, 10)
				.AddIngredient(eleumEssence.Type, 7)
				.AddIngredient(ItemID.Ectoplasm, 7)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
		/// <summary>经典 1.4.2.101 使用原生 CoreofEleum，铁锭与铅锭分别注册。</summary>
		private void AddClassic142Recipes()
		{
			if (!ModLoader.TryGetMod("CalamityModClassicPreTrailer", out Mod classic)
				|| !classic.TryFind<ModItem>("CoreofEleum", out ModItem coreOfEleum))
				return;
			CreateRecipe()
				.AddIngredient(ItemID.IronBar, 10)
				.AddIngredient(coreOfEleum.Type, 7)
				.AddTile(TileID.MythrilAnvil)
				.Register();
			CreateRecipe()
				.AddIngredient(ItemID.LeadBar, 10)
				.AddIngredient(coreOfEleum.Type, 7)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
		/// <summary>CalRD 1.4.5.7 使用原生 CoreofEleum，铁锭与铅锭分别注册。</summary>
		private void AddCalRDRecipes()
		{
			if (!ModLoader.TryGetMod("CalRD", out Mod calRD)
				|| !calRD.TryFind<ModItem>("CoreofEleum", out ModItem coreOfEleum))
				return;
			CreateRecipe()
				.AddIngredient(ItemID.IronBar, 10)
				.AddIngredient(coreOfEleum.Type, 7)
				.AddTile(TileID.MythrilAnvil)
				.Register();
			CreateRecipe()
				.AddIngredient(ItemID.LeadBar, 10)
				.AddIngredient(coreOfEleum.Type, 7)
				.AddTile(TileID.MythrilAnvil)
				.Register();
		}
	}
}
