using CalamityRebirth.Content.Rarities;
using CalamityRebirth.Utilities;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
namespace CalamityRebirth.Content.Items.Weapons.Ranged
{
	/// <summary>
	/// 速射机枪：沿用 1.3 的三个使用节拍与直接发射当前子弹的机制。
	/// 伤害按用户要求提高到 550，贴图和判定尺寸采用 2.0 的 92×44 版本。
	/// </summary>
	internal sealed class Minigun : ModItem
	{
		/// <summary>唯一武器只需研究一次。</summary>
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}
		/// <summary>
		/// 采用用户指定的灼辉金源稀有度，并保留 1 铂金 50 金的旧价格；
		/// 射速、击退、弹速与 80% 省弹概率保持 1.3 口径。
		/// </summary>
		public override void SetDefaults()
		{
			Item.width = 92;
			Item.height = 44;
			Item.damage = 550;
			Item.DamageType = DamageClass.Ranged;
			Item.useTime = 3;
			Item.useAnimation = 3;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.noMelee = true;
			Item.knockBack = 2.5f;
			Item.UseSound = SoundID.Item41;
			Item.autoReuse = true;
			Item.shoot = ProjectileID.PurificationPowder;
			Item.shootSpeed = 22f;
			Item.useAmmo = AmmoID.Bullet;
			RarityUtil.Apply(Item, ModContent.RarityType<BurnishedAuricRarity>()
				, Item.buyPrice(1, 50, 0, 0));
		}
		/// <summary>枪口相对玩家的偏移保持 1.3 版本的向左十像素。</summary>
		public override Vector2? HoldoutOffset() => new(-10f, 0f);
		/// <summary>
		/// 在水平与垂直速度上各追加正负 0.75 的随机散布，再生成实际子弹；
		/// 返回 false，防止默认射击流程重复生成弹幕。
		/// </summary>
		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position
			, Vector2 velocity, int type, int damage, float knockback)
		{
			float speedX = velocity.X + Main.rand.Next(-15, 16) * 0.05f;
			float speedY = velocity.Y + Main.rand.Next(-15, 16) * 0.05f;
			Projectile.NewProjectile(source, position.X, position.Y, speedX, speedY, type, damage
				, knockback, player.whoAmI);
			return false;
		}
		/// <summary>每次实际消耗弹药时有 80% 概率改为不消耗。</summary>
		public override bool CanConsumeAmmo(Item ammo, Player player) => Main.rand.NextFloat() > 0.8f;
		/// <summary>分别注册现代、经典 1.4.2.101 与 CalRD 的配方，三版均消耗本工程 P90。</summary>
		public override void AddRecipes()
		{
			AddModernRecipe();
			AddClassic142Recipe();
			AddCalRDRecipe();
		}
		/// <summary>现代版使用链式机枪、本工程 P90 与五份金源锭，在星宇砧制作。</summary>
		private void AddModernRecipe()
		{
			if (!ModLoader.TryGetMod("CalamityMod", out Mod calamity)
				|| !calamity.TryFind<ModItem>("AuricBar", out ModItem auricBar)
				|| !calamity.TryFind<ModTile>("CosmicAnvil", out ModTile cosmicAnvil))
				return;
			CreateRecipe()
				.AddIngredient(ItemID.ChainGun)
				.AddIngredient<P90>()
				.AddIngredient(auricBar.Type, 5)
				.AddTile(cosmicAnvil.Type)
				.Register();
		}
		/// <summary>
		/// 经典 1.4.2.101 使用本工程 P90，并把缺失的金源锭换算为
		/// 二十五份金源矿与五份龙魂碎片，在嘉登熔炉制作。
		/// </summary>
		private void AddClassic142Recipe()
		{
			if (!ModLoader.TryGetMod("CalamityModClassicPreTrailer", out Mod classic)
				|| !classic.TryFind<ModTile>("DraedonsForge", out ModTile forge))
				return;
			Recipe recipe = CreateRecipe()
				.AddIngredient(ItemID.ChainGun)
				.AddIngredient<P90>();
			if (!CRUtil.TryAddClassicAuricBar(recipe, 5))
				return;
			recipe.AddTile(forge.Type).Register();
		}
		/// <summary>CalRD 1.4.5.7 使用本工程 P90、五份金源锭与嘉登熔炉。</summary>
		private void AddCalRDRecipe()
		{
			if (!ModLoader.TryGetMod("CalRD", out Mod calRD)
				|| !calRD.TryFind<ModItem>("AuricBar", out ModItem auricBar)
				|| !calRD.TryFind<ModTile>("DraedonsForge", out ModTile forge))
				return;
			CreateRecipe()
				.AddIngredient(ItemID.ChainGun)
				.AddIngredient<P90>()
				.AddIngredient(auricBar.Type, 5)
				.AddTile(forge.Type)
				.Register();
		}
	}
}
