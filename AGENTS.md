# CalamityRebirth — 工程记忆（新会话先读）
> 最后整理：2026-12-12
> 当前目标是按用户点名内容，从 `CalamityExpansion`、`CalamityDemutation` 与指定灾厄版本分步移植；
> 目前只恢复用户指定的鸿蒙方舟完整近战链、破灭魔王剑完整链、禅心剑、北辰鹦哥鱼、
> 绝学法杖、速射机枪、P90 与鬼妖村正 Revamped，
> 不进行其他武器的全量或随机移植。
> 当前版本：`0.1.3.2`
> 当前代码规模：440 个手写 C# 文件，空行数 0
> 最近审计（2026-12-12）：纯编译与完整构建均 0 警告、0 错误；隐式同名贴图 257 个类全部命中；
> 蓝色欧米茄三件套与六条触手已按 `CalamityDemutation` 完整移植，三版本配方与
> 现代/经典深海重压分发已接通。鸿蒙方舟完整链、禅心剑、北辰鹦哥鱼、绝学法杖与速射机枪
> 已按点名范围恢复。魔影盔甲、紫色魔影灼燃、龙魂秘药、氦闪 1.3 下位链、掠夺者遗产套装、
> 克希洛克 1.2 套装、蓝色欧米茄套装与鬼妖村正 Revamped 已完成，
> 各内容待进游戏回归项见对应章节。
> 最近目录整理（2026-11-19）：饰品已按主用途分类，现有 `Combat 44`、`Movement 1`、
> `HealthandMana 4`、`Construction 1`；`Information/Immunity/Fishing/Miscellaneous` 已建为空门类。
## 1. 工程身份与硬口径
- 工程目录：`C:\Users\28155\Documents\My Games\Terraria\tModLoader\ModSources\CalamityRebirth`
- 模组名：`CalamityRebirth`
- 主类：`CalamityRebirth`
- 玩家结算类：`CalamityRebirthPlayer`
- 项目定位：本工程是独立 tModLoader 模组，不是 Calamity Mod 或其分支的官方附属模组，
  不代表、不隶属于且未获得其开发团队官方背书；对外文档不得把项目描述为灾厄附属模组。
- 授权口径：灾厄原生模组内容仍由各自作者和贡献者持有版权，仅通过其开源许可证授权使用；
  开源不等于版权转移或放弃。本工程原创内容归作者所有，不改变任何上游许可证、署名或再分发条件。
- 武器范围：仅包含用户点名并确认资产可用的鸿蒙方舟完整近战链、破灭魔王剑完整链、
  禅心剑、北辰鹦哥鱼、绝学法杖、速射机枪、P90、氦闪 1.3 下位链与鬼妖村正 Revamped；
  不得扩展到其他武器，
  也不得进行全量武器移植。饰品与盔甲自身提供的战斗效果不属于武器本体。
- 氦闪下位链固定包含氦闪、维纳斯三叉戟、混沌之鞭（内部类名 `CalamitasInferno`）
  与禁忌之阳；战斗机制采用 1.3，只有稀有度采用各自现代档位。
- 鸿蒙方舟链固定包含环境之刃、真·环境之刃、欧米茄环境之刃、银河、远古方舟、
  真·远古方舟、元素方舟与鸿蒙方舟；禅心剑独立成链，不与方舟链共享前置。
- 北辰鹦哥鱼采用 1.3 的十层分裂、二十层追踪爆炸与极星强化防护；
  物品贴图、尺寸、稀有度、价格、专家武器标记和专用音效采用现代 2.2.2 口径。
- 破灭魔王剑链的战斗、配方与掉落结构采用 `CalamityDemutation`；
  七件物品的稀有度与售价按现代灾厄经济口径修正，不采用现代投剑重做机制。
- 武器专属弹幕、贴图、音效、减益、粒子与本地化只在上述点名武器链确实需要时恢复；
  `CalamityRebirthSystem` 统一承载全部全局 Hook；`GodSlayerDashParticles` 继续只服务弑神者冲刺，
  不恢复旧武器专用粒子框架。
- 武器代码移植原则：尽可能完整搬运目标版本的源码行为、数值、绘制层、动画帧、音效、
  贴图、粒子与本地化；只有在 tModLoader API、依赖类型或本工程命名空间无法直接兼容时才做
  最小必要改写，不得先以简化粒子或近似流程替代完整实现。
- 每件内容移植完毕、向用户汇报或进入下一件内容前，必须执行要素核查：目标版本的基础面板与
  战斗行为、配方/获取与制作站、稀有度/售价/研究解锁、贴图尺寸与 SHA-256、隐式同名资源、
  中英文本地化结构、三灾厄分支兼容、联网与 PvP 路径、编译和完整构建。发现偏差必须先修正并
  写入开发日志，不得只凭旧日志或旧版本源码直接判定完成。
- 每项内容移植开始前必须由用户明确指定目标版本；不得沿用上一项内容的版本或自行选择版本。
- 每项移植与适配必须同时覆盖 `CalamityMod`、`CalamityModClassicPreTrailer` 与 `CalRD` 三个已支持分支；
  配方、获取、制作站与外部材料查找不得只为单一版本注册。
- 饰品按主用途分类，根目录固定为：
  `Combat`、`Movement`、`Information`、`Immunity`、`Construction`、`HealthandMana`、`Fishing`、`Miscellaneous`。
  战斗职业饰品放 `Combat/<职业>`，综合战斗核心直接放 `Combat`；物品有多个效果时必须按主要用途归类。
  生命、防御、恢复和生命宝石链固定放 `HealthandMana`。不要恢复 `JobAcc`。
- Buff 统一位于 `Content/ModBuffs`：正面增益与增益基类放 `Buffs`，负面减益、酒精中毒与酒类持久减益放 `Debuffs`。
- 所有 Global 类固定使用模组名前缀：
  - `CalamityRebirthGlobalItem`
  - `CalamityRebirthGlobalProjectile`
  - `CalamityRebirthGlobalNPC`
- 用户要求 C# 文件不留空行；新增或移植文件完成后应清理空行。
- 全部代码开发必须补充详细注释：类型与成员使用 `///` 文档注释，非直观流程、兼容分支、联网/绘制约束和数值公式使用就地注释。
- C# 注释只描述功能、数值和实现方式，不记录内容出处、移植来源、参照工程或原件归属。
- Utilities 通用化原则：
  - 初始的 `WeaponUtil`、`MaterialUtil`、`ProjUtil`、`DamageUtil`、`CollisionUtil`
    是稳定拆分的基础工具，不得为了“整合”而合并、改名或迁移，除非用户明确点名。
  - 只整理职责过窄、绑定具体物品链或带版本前缀的工具。
  - 稀有度与价格使用 `RarityUtil`，不再使用 `ModernRarityValueUtil`。
  - 减益查询、环境增益等通用 Buff 逻辑统一放 `BuffUtil`。
  - `CalamityCompatUtil`、`PerPlayerDropRule` 等已有清晰通用职责的类型保持独立。
  - 工具重命名或整合后必须同步全部调用点、清除旧名称并重新编译。
- 配方优先使用对应灾厄版本的原生物品，并通过弱依赖查找；只有该版本确实删除了某个中间物时，
  才把该中间物自身的配方原料直接展开到最终物品配方中，不得在本工程新增同名材料类物品补位。
- `build.txt` 只保存构建字段。当前弱依赖：
  `CalamityMod, CalamityModClassicPreTrailer, CalRD`
- 模组简介在 `description.txt` 与 `description_workshop.txt`，不要在 `build.txt` 写 `description`。
  `description.txt` 保持原有短简介；`description_workshop.txt` 当前为完整中英双语创意工坊文本，且无空行分隔。
- 根目录只保留最终图标：
  `icon.png`、`icon_small.png`、`icon_workshop.png`。
## 2. 参考源码
- 主要移植来源：`D:\Game\Terraria\PrivateMod\CalamityExpansion`
- 历史实现参考：`D:\Game\Terraria\PrivateMod\CalamityDemutation`
- 全部灾厄原生模组参考根目录：`D:\Game\Terraria\ModelMod`。后续核对原版配方、稀有度、基础属性与行为时直接从该根目录检索，用户无需重复提供完整路径。
- 遗产版模组参考根目录：`D:\Game\Terraria\ModModel2`；现有 `CalamityInheritance-Beta1.12` 与
  `CalamityInheritance-Beta2.0`。Murasama 相关件为 `MurasamaNeweffect`（Revamped，新斩击、
  大范围与专属音效粒子）、`Murasamaold`（Legacy，旧 2×7 斩击与 21 帧静态命中）和
  `AncientMurasama`（28 帧高频旧剑气）；两版资产及弹幕一致，Beta 2.0 额外给
  `AncientMurasama` 接通复仇/大师模式吞噬者掉落。当前仅记录，不移植。
- 参考根目录当前包含：
  - `CalamityModClassic-cal-1.0`、`CalamityModClassic-cal-1.1`、`CalamityModClassic-cal-1.2`、`CalamityModClassic-cal-1.4.2.101`
  - `CalamityModPublic-1.3-release`、`CalamityModPublic-2.0`、`CalamityModPublic-2.0.3.9`、`CalamityModPublic-2.0.4`、`CalamityModPublic-2.0.7.2-archipelago`、`CalamityModPublic-2.1`
- 内部模组名：
  - 现代灾厄：`CalamityMod`
  - 经典 1.4.2.101：`CalamityModClassicPreTrailer`
  - 经典 1.4.5.7：`CalRD`
- 1.4.5.7 没有 `CosmicAnvil`，对应高级配方应使用 `DraedonsForge`。
## 3. 当前已移植内容
### 3.1 药水与永久解锁
- `魔君牌兴奋剂 / Yharim's Stimulants`
- 30 分钟增益，Orange 稀有度，售价 40 银币。
- 增益：
  - 全伤害 +22%
  - 全暴击 +10
  - 近战攻速 +12%
  - 防御 +10
  - 伤害减免 +6%
  - 移动速度 +15%
  - 召唤击退 ×1.5
  - 生命再生 +1 HP/s，对应 `Player.lifeRegen += 2`
- 配方：
  - 六种原版药水 @ 炼药桌
  - 血珠 ×50 + 瓶装水 @ 炼药桌
- 已接现代灾厄、1.4.2 经典和 `CalRD`；1.4.5.7 中 `BloodOrb` 已确认存在。
- `龙舌兰日出 / Tequila Sunrise`
  - 28×18、堆叠 30、浅红稀有度、17 帧饮用动作、5 分钟增益。
  - 价值采用现代 2.2.2 的显式 2 银，不套用浅红标准价。
  - 昼夜通用：伤害 +3%、暴击 +2、减伤 +3%、击退 +3%。
  - 白天额外：伤害 +7%、暴击 +3、防御 +10、减伤 +7%、击退 +7%；
    防御按用户要求从参照版 +15 调整为 +10。
  - 生命再生 `lifeRegen -= 10`，约 -5 HP/s；酒醉等级 +1。
  - 双配方：麦芽酒 + `ScoriaOre/CruptixBar/ChaoticOre`×3 @ 酒桶；
    瓶装水 + 血珠×5 + 同类材料×1 @ 炼药桌。
  - 已加入本地酒醉等级和 `AlcoholPoisoning` 提示框架，供后续酒类共用。
- 参照版剩余药水已完成移植；龙魂秘药已于 2026-11-30 按用户要求重新加入，
  当前新增药水为 21 件：
  - Agentia 药剂：渊洋秘药、弹跳药水、韵律药水、钙质药水、无尽饥饿药水、崩裂药水、
    神圣之怒药水、光合作用药水、渎神之怒药水、新生药水、粉碎药水、翱翔药水、泰坦之鳞药水、胜利药水。
  - 酒类：血腥玛丽、加勒比朗姆酒、摩闪酒、莫斯科骡子、朗姆酒、伏特加。
- `龙魂秘药 / Draconic Elixir`
  - 28×18 面板、堆叠 999、橙色、2 金、17 帧饮用动作、5 分钟龙之涌动。
  - 飞行时间 ×1.35、翅膀水平速度与加速度各 +15%、防御 +16。
  - 基础效果与灾厄原生龙魂秘药独立叠加，不共享冷却或增益状态。
  - 仅本工程古圣金源套装触发对应复苏时回满生命；纯弑神者、始源林海及外部灾厄套装不获得
    该复苏强化。治疗消耗本工程龙之涌动并施加 30 秒本地龙魂冷却。
  - 现代使用 `YharonSoulFragment`，1.4.2.101 与 CalRD 使用 `HellcasterFragment`；
    三者均保留血珠×50 兜底配方。
- Agentia 公共基类 `AgentiaPotionItem` 统一 28×18、17 帧进食、消耗品与血珠兜底配方；
  个别现代版保留的药水使用现代价格/稀有度：Bounding/Calcium 为蓝色 2 银，
  Ceaseless Hunger 为 PureGreen 10 银，Photosynthesis/Soaring 为浅红 2 银。
- 酒类公共基类 `AlcoholPotionItem` 统一现代显式 2 银价格、17 帧饮用动作、饮用粒子、酒醉等级与持久减益标记。
- 命中类药水已接入物品、弹幕和 PvP：Holy Wrath 施加 HolyFlames/HolyLight，
  Crumbling/Shattering 施加 ArmorCrunch；所有灾厄 buff 均弱依赖查找。
- 行为类药水已接入原 Hook：Ceaseless Hunger 吸附掉落物、Cadence 商店/磁铁/生命、
  Photosynthesis 静止再生与红心额外治疗、Revivify 受击回复、Triumph 接触减伤、
  Bloody Mary 血月刷怪、Calcium 防摔、Bounding/Soaring/Draconic 飞行或跳跃属性。
- 现代高阶配方直接使用四色月亮碎片各一份替代银河奇点；经典两版继续使用原生银河奇点。
- `天界洋葱 / Celestial Onion`
  - 专家/大师世界月亮领主掉落
  - 使用后永久解锁一个额外饰品槽，不可逆
  - 解锁状态通过 `SaveData` / `LoadData` 持久化
  - 联机状态由 `MsgPermanentUnlock` 消息同步，服务器以连接玩家索引为准
### 3.2 近战饰品
- `战士徽章EX / Warrior Emblem EX`
  - 近战伤害 +18%
  - 近战暴击 +8
  - 近战攻速 +12%
  - 稀有度：`WarriorEXRarity`
  - 售价 3 金
  - 近战命中施加原版狱火；装备者触发时由 GlobalBuff 强化
- `烈火手套EX / Fire Gauntlet EX`
  - 近战伤害、暴击、攻速各 +22%
  - 防御 +8、仇恨 +400、生命再生 +1 HP/s、召唤击退 +1
  - 复合烈火手套与天界壳功能
  - 近战命中施加原版狱火与破晓
  - 破晓使用原版 NPC 火焰、死亡爆尘与传染；PvP 玩家使用克隆自原版 NPC 的火焰尘
- 战士徽章EX／烈火手套EX强化狱火：
  - 300 帧
  - 100 HP/s
  - 防御 -10
  - 受到伤害 +5%
  - 使用原版 `BuffID.OnFire3` 的图标、粒子与 NPC 视觉效果
- 烈火手套EX强化破晓：
  - 300 帧
  - 250 HP/s
  - 防御 -25
  - 受到伤害 +10%
  - 死亡时向 100 像素内敌怪传染
  - 使用原版 `BuffID.Daybreak` 的图标及 NPC 视觉效果
### 3.3 远程饰品
- `游侠徽章EX / Ranger Emblem EX`
  - 远程伤害 +18%
  - 远程暴击 +8
  - 射击速度 +12%
  - 弹速 +8%
  - 省弹概率 20%
  - 稀有度：`RangerEXRarity`
- `代达罗斯纹章 / Daedalus Emblem`
  - 直接移植自 `CalamityDemutation`，贴图逐字节一致。
  - 远程伤害 +15%、远程暴击 +10、省弹概率 20%、防御 +5、生命再生 +1 HP/s、
    召唤击退 +0.5、挖掘速度 +15%。
  - 稀有度按用户要求与现代 `Dynamo Stem Cells` 一致，使用原版紫色；价格保留原版 30 金。
  - 现代 2.2.2、经典 1.4.2.101 与 CalRD 均使用天界石 + 原生 `CoreofCalamity` + 游侠徽章 @ 秘银砧。
- `元素箭袋 / Elemental Quiver`
  - 主体直接移植自 `CalamityDemutation`，贴图逐字节一致。
  - 远程伤害 +20%、远程暴击 +20、省弹概率 20%、防御 +5、生命再生 +1 HP/s、
    召唤击退 +0.5、挖掘速度 +15%。
  - 稀有度与元素之握一致，使用 `CosmicPurpleRarity`；价格保留原版 90 金。
  - 友方箭类远程弹幕每个 AI 更新节拍约 0.5% 概率分裂为两枚镜像箭；
    子箭继承 50% 伤害、持续 60 帧、不掉落物品且不能继续分裂。
  - 额外让非箭类远程弹幕获得 5% 最终乘算伤害，NPC 与 PvP 共用同一倍率。
  - 现代与 1.4.2.101 使用 Demutation 配方；CalRD 使用化神魂精×4 @ 嘉登熔炉。
- `狙击镜EX / Sniper Scope EX`
  - 远程伤害、暴击、射击速度、弹速各 +22%
  - 省弹概率 40%
  - 仇恨 -400
  - 熔岩箭袋、潜行者箭袋的非伤害加成
  - 可见时提供步枪瞄准镜缩放
  - 稀有度：`RangerEXRarity`
### 3.4 法师饰品
- `法师徽章EX / Sorcerer Emblem EX`
  - 魔法伤害 +18%、暴击 +8、施法速度 +12%
  - 最大魔力 +100、魔力消耗 -10%
  - 额外回复 2 魔力/秒
- `天界纹章EX / Celestial Emblem EX`
  - 魔法伤害、暴击、施法速度各 +22%
  - 最大魔力 +200、魔力消耗 -40%
  - 额外回复 4 魔力/秒
  - 免疫魔力病
  - 奥术花、天界手铐、魔力斗篷的非数值能力
  - 稀有度：`SorcererEXRarity`
- `空灵护符 / Ethereal Talisman`
  - 直接移植自 `CalamityDemutation`，贴图逐字节一致；贴图原尺寸 52×40，判定尺寸 28×32。
  - 魔法伤害 +20%、魔法暴击 +20、最大魔力 +150、魔力消耗 -20%。
  - 提供探宝、缩短治疗药水病与自动使用魔力药水。
  - 稀有度按用户要求改为弑神者紫色档，即本工程 `CosmicPurpleRarity`；价格保留 90 金。
  - 配方统一消耗本工程 `灾厄符章`，形成完整的本地前置链。
  - 现代：灾厄符章 + `AnyManaFlower` + 化神魂精×4 @ 星宇砧。
  - 经典 1.4.2.101：灾厄符章 + 魔力花 + 幻影质/梦魇燃料/吸热能量各20 @ 嘉登熔炉。
  - CalRD 1.4.5.7：灾厄符章 + 魔力花 + 化神魂精×4 @ 嘉登熔炉。
- `灾厄符章 / Sigil of Calamitas`
  - 直接移植自 `CalamityDemutation`，34×352 八帧纵向灵魂动画贴图逐字节一致。
  - 魔法伤害 +15%、魔法暴击 +10、最大魔力 +100、魔力消耗 -15%、探宝与缩短药水病。
  - 稀有度按现代版灾厄符章修正为原版黄色。
  - 现代：天界徽章 + 焦炭矿锭×8 + 灾厄之烬×15 @ 秘银砧。
  - 经典 1.4.2.101：神话护身符 + 法师徽章 + 水晶碎块×20 + 灾厄尘×5 + 混乱核心×5
    + 法术书 + 本工程混沌护符 + 邪水/血水×10 @ 秘银砧。
  - CalRD 1.4.5.7：法师徽章 + 天界手铐 + 水晶碎块×20 + 灾厄尘×5 + 混乱核心×5
    + Cruptix 锭×2 + 本工程混沌护符 + `AnyEvilWater`×10 @ 秘银砧。
- `混沌护符 / Chaos Amulet`
  - 直接移植自 `CalamityDemutation`，贴图逐字节一致；固定放在
    `Content/Items/Accessories/Construction`，不要移回战斗饰品目录。
  - +1 HP/s 生命再生、探宝、魔法伤害 +2%、魔法暴击 +2、最大魔力 +20。
  - 稀有度按现代后继 `SpelunkersAmulet` 修正为浅红色。
  - 现代：狱石锭×2 + 灾厄之烬×2 + 洞穴探险药水×7 @ 秘银砧。
  - 经典 1.4.2.101：Cruptix 锭×2 + 洞穴探险药水×7 @ 秘银砧。
  - CalRD 1.4.5.7：混乱精华×7 + 洞穴探险药水×7 @ 秘银砧。
### 3.5 召唤饰品
- `召唤师徽章EX / Summoner Emblem EX`
  - 召唤伤害 +18%
  - 召唤栏 +2、哨兵栏 +1
  - 鞭子攻速与范围各 +12%
  - 召唤击退 +24%
  - 召唤伤害无视 10% 防御
- `甲虫莎草纸EX / Papyrus Scarab EX`
  - 召唤伤害、鞭子攻速、鞭子范围各 +22%
  - 召唤栏 +4、哨兵栏 +1
  - 召唤击退 +44%
  - 召唤伤害无视 30% 防御
  - 稀有度：`SummonerEXRarity`
  - 配方按四种塔防饰品分别注册；统一消耗日曜碎片×20、夜明锭×10、宇宙锭×5
  - 现代 2.2.2 使用化神魂精×5 与星宇砧
  - 经典 1.4.2.101 使用 `CRUtil` 等价换算化神魂精，并使用嘉登熔炉
  - CalRD 1.4.5.7 使用化神魂精×5 与嘉登熔炉
- `始源暗影炎 / The First Shadowflame`
  - 直接移植自 `CalamityDemutation`，26×26 贴图逐字节一致。
  - 用户明确要求使用最纯粹的仆从栏加成：装备时直接 `maxMinions += 1`，
    不经过现代版 `shadowMinions` 的组合式间接结算。
  - 实际仆从与哨兵弹幕命中 NPC 时施加 300 帧原版暗影焰；鞭子不触发。
  - 无配方，普通模式哥布林召唤师 1/7、专家/大师 1/5 掉落。
- `斯塔提斯的祝福 / Statis' Blessing`
  - 直接移植自 `CalamityDemutation`，贴图逐字节一致。
  - 现代稀有度为黄色。
  - 召唤伤害 +10%、召唤击退 +2.5、仆从栏 +3。
  - 召唤伤害弹幕命中施加 60 帧 `TemporalSadness`。
  - 现代：日光精华×5；经典 1.4.2.101 与 CalRD：各版原生 CoreofCinder×5；
    均与甲虫莎草纸、俾格米项链、召唤师徽章、圣水×30 在秘银砧制作。
- `斯塔提斯的诅咒 / Statis' Curse`
  - 召唤伤害 +10%、召唤击退 +2.5、仆从栏 +3、鞭子范围/攻速各 +10%。
  - 召唤攻击施加 60 帧 `TemporalSadness` 与 300 帧暗影焰。
  - 现代使用本工程祝福 + 始源暗影炎 + 星尘碎片×6；两个经典版本使用碎片×10。
- `斯塔提斯诅咒腰带 / Statis' Belt of Curses`
  - 召唤伤害 +20%、召唤击退 +2.5、仆从栏 +4、鞭子范围/攻速各 +20%。
  - 盗贼伤害与暴击各 +20%；保留连续跳跃、爬墙、冲刺与闪避。
  - 召唤攻击施加 120 帧 `TemporalSadness` 与 300 帧暗影焰。
  - 现代/1.4.2 使用本工程诅咒 + 各版原生忍者腰带与旧版三高阶材料；
    CalRD 使用本工程诅咒 + 原生忍者腰带 + 化神魂精×4。
  - 祝福、诅咒、腰带同时装备时只结算最高档，避免降级件重复叠加。
### 3.6 盗贼饰品
- `盗贼徽章EX / Rogue Emblem EX`
  - 盗贼伤害 +18%
  - 盗贼暴击 +8
  - 盗贼攻速 +12%
  - 最大潜行 +60
  - 稀有度：`RogueEXRarity`
  - 潜行打击只消耗 75% 最大潜行值
  - 潜行恢复速度 +5%
  - 静止时再额外 +5%，合计 +10%
  - **用户明确要求删除全部回血效果，不要重新加入**
- `晶光头骨 / Crystal Skull`
  - 最大潜行 +120（内部值 `1.20f`，灾厄 `1f = 100`）、盗贼伤害 +22%、暴击 +22%、攻速 +22%
  - 静止与移动潜行恢复各 +10%，潜行攻击只消耗 50% 最大潜行
  - 盗贼攻击 10% 概率召唤闪电，持续弹幕使用 30 帧防刷屏冷却
  - 闪电造成攻击基础伤害的 300%，并施加原版 `BuffID.Electrified`
  - 继承电工手套：潜行打击 +8 穿甲、+8% 伤害、首次命中回复 10 HP
  - 单次潜行打击最多触发 3 轮、每轮 3 枚电火花；每枚基础伤害 95 后再经盗贼总伤害结算
  - 原版触电持续 300 帧；晶光头骨装备者触发时，GlobalBuff 将其强化为
    NPC 易伤 +5%、防御 -5、125 HP/s，玩家防御 -15、30 HP/s
  - 使用原版触电电弧尘；闪电与火花均为无贴图自定义弹幕
  - 三版本配方底座：盗贼徽章EX + 宏伟蓝图（ID 3619）+ 电线×1000 + 纳米机器人×1000 + 骨头×1000 + 机械头骨
  - 同时采用其他高级 EX 通用材料：日曜碎片×20、夜明锭×10、宇宙锭×5
  - 现代 2.2.2 使用化神魂精×5 与星宇砧
  - 经典 1.4.2.101 使用 `CRUtil` 等价换算化神魂精，并使用嘉登熔炉
  - CalRD 1.4.5.7 使用化神魂精×5 与嘉登熔炉
- 镜片潜行链已完整本地化，全部贴图逐字节取自 `CalamityDemutation`：
  - `欺诈硬币`：现代蓝色；潜行打击仅消耗 75%，盗贼伤害/暴击各 +3。
  - `毁灭徽章`：现代粉色；盗贼伤害/暴击各 +4、最大潜行 +10、潜行打击半价。
  - `静默剑鞘`：现代绿色；盗贼伤害/暴击各 +2、最大潜行 +20、静止/移动恢复各 +15%。
  - `幻影魔镜`：现代橙色；盗贼伤害/暴击各 +2、最大潜行 +15、恢复 +30%/+20%、仇恨 -200。
  - `深渊魔镜`：现代青柠色；盗贼伤害/暴击各 +5、最大潜行 +20、恢复 +30%/+20%、
    仇恨 -450，并提供恢复 50% 潜行的镜子闪避。
  - `暗物质剑鞘`：现代红色；盗贼伤害/暴击各 +6、最大潜行 +20、潜行打击半价且必定暴击、
    移动潜行恢复加速。
  - `蚀日魔镜`：用户指定 `CosmicPurpleRarity`；盗贼伤害/暴击各 +10、最大潜行 +25、
    静止恢复 +20%、移动恢复加速、潜行打击半价且必定暴击、仇恨 -700；
    镜子闪避恢复全部潜行并释放暗日强光。
  - 镜子闪避共享 90 秒冷却，同时装备时蚀日魔镜优先。
- `纳米技术 / Nanotech`
  - 用户指定 `CosmicPurpleRarity`，贴图取自 Demutation。
  - 盗贼伤害/暴击各 +20、弹速 +15%；手持盗贼武器时防御 +30、减伤 +10%。
  - 盗贼弹幕每 30 帧留下纳米刀刃；潜行弹幕 +20 穿甲且命中获得 5% 最终增伤。
  - 潜行打击每次提供一次服务器验证的 1 HP 治疗，并在前三次命中召唤 NanoFlare。
  - 不移植“概率秒杀普通敌怪”。
### 3.7 点名近战武器恢复状态
- 2026-12-01 按用户点名恢复鸿蒙方舟与禅心剑，并同步恢复鸿蒙方舟完整本地前置链。
- 鸿蒙方舟链共 8 件：环境之刃、真·环境之刃、欧米茄环境之刃、银河、远古方舟、
  真·远古方舟、元素方舟与鸿蒙方舟。
- 禅心剑链包含主弹、两侧侧弹、六向针叶弹、近战与主弹爆炸、专属粒子、暗影焰和首次命中音效。
- 方舟链共享环境球、银河弹、永恒光束、元素球与大地弹；全部继续只造成近战伤害。
- 原弑神者冲刺粒子由 `CalamityRebirthSystem` 管理的 `GodSlayerDashParticles` 承载；
  `AtaraxiaParticles` 只承载禅心剑粒子，不得重新合并成旧通用框架。
- 北辰鹦哥鱼使用独立 `PolarisParrotfishPlayer`、`PolarisBoost`、`PolarStar` 与
  `ChargedBlast2`；现代灾厄原生同名渔获会替换为本工程版本，空结果保留 1.3 的 3% 兜底。
- 射水鱼按 Public 1.3 口径移植：23 伤害、10 帧、无省弹、无水环，普通火枪弹转为水流弹，
  特殊弹药保留原弹幕；经济项按现代版对齐为橙色稀有度与 5 金售价。
- 巨齿鲨按 Public 1.3 口径移植：34 伤害、6 帧、50% 省弹，在子弹与射水鱼水柱之间交替；
  经济项按现代版对齐为青柠色与 45 金售价，不包含后续水环、弹匣或追踪火箭。
- 海龙按 Classic 1.4.2.101 口径移植：110 伤害、5 帧、50% 省弹，普通子弹每发独立判定
  10% 概率追加双倍伤害追踪火箭；经济项按现代版对齐为 `TurquoiseRarity` 与 1 铂金 50 金。
- 龙息按 Public 1.3 口径移植，用户指定伤害为 260，取消点射后延迟与右键 20% 伤害削弱；
  保留六弹丸双发点射、右键混合全自动、66% 省弹和 1.3 五帧龙焰爆炸；
  经济项按现代版对齐为 `BurnishedAuricRarity` 与 2 铂金 40 金，武器贴图使用用户提供的 1.4.2.105 版本。
- 巨舰星炮按 Classic 1.2 口径移植，用户指定基础伤害为 1000；消耗坠落之星并发射当前星弹，
  装备后约有 95% 概率不消耗弹药。配方固定为海龙枪 + 龙息 + 原生魔影锭×5 @ 嘉登熔炉；
  经济项按现代版对齐为 `HotPinkRarity` 与 2 铂金 80 金，贴图使用用户提供的 1.1.5.08 原尺寸，
  不进行额外缩放，持握位置向左偏移十像素，弹速为 35。
- `BurnishedAuricRarity` 等共享资源继续供武器、饰品、盔甲或全局结算使用。
### 3.8 灾厄原版削弱回调
- 配置项：`CalamityRebirthConfig.RevertVanillaNerfs`，默认关闭，`ServerSide`，修改后重载。
- 同时处理现代 `CalamityMod 2.2.2`、`CalamityModClassicPreTrailer 1.4.2.101` 与 `CalRD 1.4.5.7`；
  仅恢复各版本实际存在的原版内容削弱，不处理灾厄自身内容。
- 现代 2.2.2：恢复原版武器、弹药、工具、护甲和物品价值字段，包括伤害、使用时间、弹速、防御、
  斧力、镐力、锤力与售价；覆盖魔法帽、丛林套、法袍、武道服、蘑菇矿胸甲、塔防单件、日耀与星旋头等职业属性。
- 现代 2.2.2：恢复侦察镜、狙击镜、野性爪、日月石与天界石/壳，以及 WizardHat、Adamantite、Cobalt、
  Jungle、Molten、SolarFlare 等套装效果。
- 现代 2.2.2：恢复箭术、魔法力量、糖冲刺、挖矿、迅捷、微醺、饱食/熟食、狼人、狂犬病、星云与甲虫增益；
  甲虫耐力按原版每球 15% 乘算关系还原，避免加算超补。
- 现代 2.2.2：恢复蝴蝶翅膀与幽灵翅膀上升倍率，并在 `PostSetupContent` 中恢复火焰、蝙蝠、女皇、
  悬浮类翅膀和天界星盘的静态飞行、水平、悬浮与加速度参数。
- 现代 2.2.2：恢复暗影护甲与腾飞徽章移动属性，包括腾飞徽章跳跃提速和无限飞行时间；
  同时抵消手持其他职业武器时召唤弹幕承受的 0.75 倍惩罚。
- 1.4.2.101：还原 Daedalus Stormbow、Phoenix Blaster、Venus Magnum、Blizzard Staff 的统一 25% 伤害削弱，
  以及 Razorpine、Last Prism 的单独伤害削弱。
- `CalRD 1.4.5.7`：还原 Phantasm、Daedalus Stormbow、Phoenix Blaster、Aerial Bane、Influx Waver、Xenopopper、
  Electrosphere Launcher、Optic Staff、Razorpine、Blizzard Staff、Laser Machinegun、Stardust Dragon Staff 的伤害。
- 1.4.2.101：还原塔防守卫套若干单件的召唤、魔法、近战攻速与暴击属性扣除。
- 两版共通：还原蠕虫围巾 7% 减伤、冰障 10% 减伤、星云伤害与生命回复、三类原版远程弹幕伤害、复仇模式跑鞋速度惩罚；
  CalRD 还额外还原复仇模式对滑冰鞋加速度的 1/3 削弱。
- 两版共通：还原 Precise/Lucky 饰品词缀从近战、远程、魔法职业挪出的 1%/2% 暴击。
- 统一实现位于 `Systems/VanillaNerfRevertSystem.cs`；物品、护甲与翅膀入口为 `CalamityRebirthGlobalItem`，
  增益入口为 `CalamityRebirthGlobalBuff`，弹幕与跑速入口位于 `CalamityRebirthPlayer`，
  翅膀静态表入口位于主类 `CalamityRebirth.PostSetupContent`。
### 3.9 血神核心系列
- 六件饰品：血神核心、血炎晶核、血契、血肉图腾、血腥蠕虫围巾、血腥蠕虫牙。
- 血神核心：最大生命 +10%、通用伤害/暴击 +12%、近战攻速 +12%、减伤 +10%、防御 <100 时通用伤害再 +15%，
  继承血肉图腾接触减伤，并生成基础伤害 40、NPC 本地命中冷却 5 帧的灵魂虹吸光环。
- 血炎晶核：吸血光环与防御 <100 时 +15% 通用伤害；生命 ≤50% 时减伤/通用伤害/暴击 +15%/+10%/+10，
  生命 <15% 时改为 +20%/+20%/+20。
- 血腥蠕虫围巾：近战伤害 +10%、近战攻速 +10%、减伤 +10%；血腥蠕虫牙常态三属性 +5%，生命 <50% 时为 +10%。
- 血契保留旧版最大生命翻倍与 25% 概率承受 2.5 倍最终伤害；血肉图腾保留接触伤害减半与 1200 帧冷却。
- 价格与稀有度采用现代 2.2.2：血神核心 2 铂金/CosmicPurple；血炎晶核 1 铂金 50 金/Turquoise；
  血契与血肉图腾 60 金/黄色；围巾 10 金/浅红；牙齿 5 金/橙色。
- `CosmicPurple` 与 `Turquoise` 已移植为本工程的 `CosmicPurpleRarity`、`TurquoiseRarity`，
  不再借用外部稀有度类型；现代稀有度价格统一由 `RarityUtil.Apply` 设置。
- 2.2.2 将血腥蠕虫牙设为血肉宿主的专家门槛物品：专家/大师固定从 `PerforatorBag` 获得，
  普通模式本体直掉代码在 2.2.2 中处于注释状态，因此普通模式不掉。
- 血契固定、血肉图腾 1/2、血炎晶核在击败亵渎天神后固定进入掠夺者宝藏袋；覆盖现代、1.4.2.101 与 CalRD。
- 血神核心三版本配方均使用四件前置；现代为宇宙锭×5 + 死灵质×5 @ 宇宙砧，
  1.4.2.101 与 CalRD 为宇宙锭×5 + 幻影质×5 @ 嘉登熔炉。
### 3.10 灼辉金源之翼
- `灼辉金源之翼 / Burnished Auric Wings`
- 实际来源：`CalamityExpansion/Content/Items/Accessories/MoveMent/AncientAuricWings.cs`；
  `CalamityDemutation` 中没有此物品。内部类名保留 `AncientAuricWings`，显示名按用户要求调整。
- 基础面板：飞行 400 帧、水平速度 12、水平加速度倍率 3；
  下落上升 1、上升速度 0.175、最大上升倍率 3.25、持续上升 0.15。
- 属性：通用伤害 +8%、通用暴击 +8、近战攻速 +8%、伤害减免 +8%、免疫摔落伤害。
- 稀有度为 `BurnishedAuricRarity`；源物品显式价格 1 铂金，不套用该稀有度通常的 2 铂金 40 金。
- 可见飞行时生成淡金色钻石尘，隐藏外观时关闭粒子。
- 三版本配方：
  - 现代 2.2.2：圣金源锭×12 + 飞翔之魂×20 @ 嘉登熔炉。
  - 经典 1.4.2.101：`CRUtil.TryAddClassicAuricBar(recipe, 12)` 换算为圣金源矿×60 + 龙魂碎片×12，
    再加飞翔之魂×20 @ 嘉登熔炉。
  - CalRD 1.4.5.7：圣金源锭×12 + 飞翔之魂×20 @ 嘉登熔炉。
- 物品贴图 30×26、翅膀贴图 86×248，均与 `CalamityExpansion` 原件逐字节一致。
### 3.11 元素之握链
- 顶点 `元素之握 / ElementalGauntlet` 已移植，整条前置链完成。
- 完整链为两条支流汇合：
  - 烈火手套支流：泰坦手套 → 强力手套 → 机械手套 → 原版烈火手套。
  - 证章支流：勇气勋章 + 烦恼项链 + 战士徽章 + 十字项链 + `CoreofCinder` → 魔君之证章。
  - 顶点：原版烈火手套 + 魔君之证章 + 对应高阶段材料 → 元素之握。
- `勇气勋章 / BadgeofBravery` 已移植：
  - 用户指定属性：近战伤害 +10%、近战暴击 +10、近战盔甲穿透 +10。
  - 不附加参考工程旧版的龙蒿套装条件攻速。
  - 使用现代 2.2.2 贴图（42×30），判定尺寸 30×30，`TurquoiseRarity`，价格 1 铂金 50 金。
  - 现代 2.2.2 配方：战士徽章 + 永恒花锭×12 @ 秘银砧。
  - 经典 1.4.2.101 与 CalRD 配方：`UeliaceBar×2` + 猛爪手套 @ 远古操纵机。
- `烦恼项链 / NecklaceofVexation` 已移植：
  - 采用现代 2.2.2 行为：按已损失生命比例获得通用伤害，满血 0%、空血最高 +30%。
  - 所有武器直击和友方弹幕命中 NPC 时附加 120 帧毒液；PvP 不额外施加毒液，与灾厄现代 NPC 减益入口一致。
  - 使用现代 2.2.2 贴图（26×34），判定尺寸 26×34，柠檬色稀有度，价格 45 金。
  - 现代 2.2.2 配方：复仇者徽章 + 永续锭×10 @ 秘银砧。
  - 经典 1.4.2.101 与 CalRD 配方：复仇者徽章 + `DraedonBar×2` @ 秘银砧。
- `余烬核心 / CoreofCinder` 不再作为本工程物品存在，但版本分支必须优先使用灾厄原生件：
  - 经典 1.4.2.101：从 `CalamityModClassicPreTrailer` 弱依赖查找原生 `CoreofCinder`。
  - CalRD 1.4.5.7：从 `CalRD` 弱依赖查找原生 `CoreofCinder`。
  - 现代 2.2.2：原生物品已删除，魔君之证章分支才直接展开为 `EssenceofSunlight + Ectoplasm`。
  - 不得恢复本工程中间物品、贴图、发光层或本地化条目，也不得让经典版本绕过原生件直接使用原料。
- `魔君之证章 / YharimsInsignia` 已移植：
  - 用户指定基础面板：近战伤害 +15%、近战暴击 +10、近战攻速 +15%。
  - 生命低于 50% 时通用伤害 +10%；获得近战击退、长无敌和额外 240 帧岩浆免疫。
  - 近战武器与近战弹幕直接尝试施加当前灾厄版本的圣火，不建立显式三版本分支。
  - 22×38、30 金、`TurquoiseRarity`；贴图来自 `CalamityDemutation` 原件。
  - 现代 2.2.2：战士徽章 + 烦恼项链 + 日耀精华 + 灵气 + 十字项链 + 勇气勋章 @ 远古操纵机。
  - 经典 1.4.2.101：同一五件链路使用灾厄原生 `CoreofCinder ×5`。
  - CalRD 1.4.5.7：原生 `CoreofCinder ×5` + 神性晶核 ×5，不消耗勇气勋章。
- `元素之握 / ElementalGauntlet` 已移植：
  - 基础面板沿用 `CalamityDemutation`：近战伤害、近战暴击、近战攻速各 +20%；自动挥舞、武器放大、
    烈火手套击退、长无敌、岩浆免疫额外 240 帧。
  - 22×38、2 铂金、`CosmicPurpleRarity`，与血神核心一致；贴图来自 `CalamityDemutation` 原件。
  - 每次近战物品或近战弹幕命中按实际加载分支施加对应原生减益：
    现代固定 `ElementalMix` 360 帧，并追加灵液、贝琪的诅咒、Nightwither、Voidfrost、
    HadopelagicPressure、Plague、SulphuricPoisoning、AstralInfectionDebuff、
    HolyFlames 与 GodSlayerInferno 各 360 帧。
  - 经典 1.4.2.101 复制 AbyssalFlames、HolyLight、Plague、BrimstoneFlames、
    GodSlayerInferno、Poisoned、OnFire、CursedInferno、Frostburn、Ichor、Venom 各 120 帧，
    `GlacialState` 20% 概率 120 帧。
  - CalRD 复制 CursedInferno 45 帧、Frostburn/Ichor/Venom/GodSlayerInferno/
    AbyssalFlames/HolyFlames/Plague/BrimstoneFlames 各 90 帧，
    `GlacialState` 20% 概率 90 帧。
  - NPC、PvP 玩家、物品直击和近战弹幕共用同一版本分发逻辑。
  - 现代 2.2.2：原版烈火手套 + 化神魂精×4 @ 星宇砧。
  - 经典 1.4.2.101：原版烈火手套 + 魔君之证章 + 幻影质×20 + 梦魇燃料×20 + 吸热能量×20 @ 嘉登熔炉。
  - CalRD 1.4.5.7：原版烈火手套 + 魔君之证章 + 化神魂精×4 @ 嘉登熔炉。
### 3.12 生命与减益宝石链
- 古老蜂蜜生命链已完整移植：
  - `蜜露（古）/ HoneyDew2`：20×20、绿色、2 金；最大生命 +30，常驻蜂蜜再生、
    蜂蜜内静止加速再生，并使病症/中毒类减益时长减半。
  - `生命露（古）/ LivingDew2`：34×22、黄绿色、48 金；最大生命 +50，继承蜜露（古），
    并把时长减半扩展到火系/燃烧类减益。
  - `光辉软泥（古）/ RadiantOoze2`：20×20、浅红、12 金；按已损失生命提供约 2～6 HP/s 再生，
    且上位件不在场时发出暖黄光。
  - `甘露安瓿（古）/ AmbrosialAmpoule2`：20×20、青色、80 金；最大生命 +70，
    继承整条古老蜂蜜链，并在静止时提供额外再生。
  - 现代版缺失的 `MurkyPaste` / `TrapperBulb` 不新增同名材料，
    `HoneyDew2` 与 `LivingDew2` 的现代配方分别展开为丛林孢子和藤蔓；经典版继续使用原生材料。
- `王冠宝石 / CrownJewel`
  - 26×26、防御 +4、蓝色稀有度、标准 1 金价格；无配方。
  - 史莱姆王普通与专家均按 10% 掉落。
- `感染宝石 / InfectedJewel`
  - 26×26、防御 +6、柠檬色稀有度、显式 48 金价格。
  - 常态生命再生 +1 HP/s；命中宝石清单中的任一战斗减益时再 +2 HP/s，合计 +3 HP/s，
    并把 `lifeRegenTime` 提升到至少 1800。
  - 首个减益提供 16 防御，同类减益每多一个再 +5；减益消失后按每秒 1 点回落。
  - 现代配方：王冠宝石 + `AureusCell`×10 + `StarblightSoot`×25 @ 秘银砧。
  - 经典 1.4.2.101 与 `CalRD`：王冠宝石 + `AstralJelly`×10 + `Stardust`×25 @ 秘银砧。
- `无暇粹魂晶 / Purity`
  - 18×44、防御 +12、`BurnishedAuricRarity`、保留 1 铂金 50 金显式价格。
  - 最大生命 +100、免疫击退；继承甘露安瓿（古）的常驻蜂蜜再生、站桩再生与目标战斗减益时长减半。
  - 按已损失生命从 3 HP/s 线性提高到 7 HP/s。
  - 有目标战斗减益时抵消最多 12 HP/s 的减益掉血；首个减益提供 20 防御，
    每多一个再 +8，减益消失后按每秒 1 点回落。
  - 有目标战斗减益时每 12 帧直接回复 1 HP；持续 300 帧后治疗间隔逐步延长，
    上限 180 帧。多人客户端不直接改写生命，由服务器验证并广播生命值。
  - 现代配方：甘露安瓿（古）+ 感染宝石 + 圣金源锭×5 + 化神魂精×4 @ 星宇砧。
  - 经典 1.4.2.101 使用 `CRUtil` 等价材料；1.4.2.101 与 CalRD 均使用嘉登熔炉，
    且两版都消耗本工程甘露安瓿（古），不再回引灾厄同名基础件。
- 原月后 15 级紫色档默认映射为现代 `CosmicPurpleRarity`；无暇粹魂晶按用户后续指定改用
  `BurnishedAuricRarity`，并继续保留 1 铂金 50 金的显式价格。
- `BuffUtil` 固定包含参照工程 2.0.3.9 的原版减益清单、本工程四种战斗减益，
  并按已加载灾厄版本弱依赖查找同名灾厄减益；酒精、药水病等长期状态不触发宝石强化。
- 三件宝石按 `无暇粹魂晶 > 感染宝石 > 王冠宝石` 的 `else-if` 优先级结算；
  动态防御与治疗节拍跨帧保存，死亡时归零，避免复活后继承旧惩罚。
### 3.13 已移除的旧武器链
- 原有多件近战武器及其整条配方、武器贴图、专属弹幕、专属音效、本地化路径均已删除。
- 不得从参考工程重新导入这些武器，也不得以同名材料、隐藏物品或调试物品的方式变相恢复。
- `BurnishedAuricRarity` 仍是独立稀有度资源，可由现有非武器内容继续使用。
### 3.14 综合战斗饰品
- `蚀日尊戒 / Dark Sun Ring`
  - 直接移植自 `CalamityDemutation`，32×192 六帧纵向灵魂动画贴图逐字节一致；判定尺寸 26×26。
  - 基础防御 +10、生命再生 +1（约 +0.5 HP/s）。
  - 通用伤害 +12%、近战攻速 +12%、通用暴击 +5、召唤击退 +1.2、最大仆从 +2、挖掘速度 +15%。
  - 白昼额外 `lifeRegen += 3`，约 +1.5 HP/s；夜晚额外防御 +30；日食期间两项同时生效。
  - 稀有度按现代 2.2.2 统一为 `CosmicPurpleRarity`，购买价由 `RarityUtil` 设为 2 铂金。
  - 现代 2.2.2：UelibloomBar×10 + DarksunFragment×20 @ 星宇砧。
  - 经典 1.4.2.101：UeliaceBar×10 + DarksunFragment×100 @ 秘银砧。
  - CalRD 1.4.5.7：UeliaceBar×10 + DarksunFragment×100 @ 嘉登熔炉。
### 3.15 聚合之脑链
- `腐烂之脑 / Rotten Brain`
  - 直接移植自 `CalamityDemutation`；38×26 贴图逐字节一致，判定尺寸 34×34。
  - 生命低于 75% 时通用伤害 +15%；生命低于 50% 时移动速度 -5%。
  - 受击无敌期间每帧 1/8 概率生成 `AuraRain`，每滴基础伤害 18 并按通用伤害结算。
  - 现代 2.2.2 稀有度为原版橙色、价格 5 金；专家标记保留。
  - 三个灾厄分支均向原生 `HiveMindBag` 固定追加本工程腐烂之脑。
- `聚合之脑 / Amalgamated Brain`
  - 直接移植自 `CalamityDemutation`；44×42 贴图逐字节一致，判定尺寸 34×34。
  - 通用伤害 +10%、通用暴击 +5。
  - 受击无敌期间每帧 1/8 概率生成 `AuraRain`，每滴基础伤害 60。
  - 受击时按本次伤害计算半径与时长，使范围内敌怪陷入混乱，并生成原版 `BrainOfConfusion` 幻象弹幕。
  - `FreeDodge` 提供 1/10 概率完全闪避，优先于现有魔镜共享闪避链。
  - 现代 2.2.2 稀有度为浅红色、价格 10 金；专家标记保留。
  - 现代：本工程腐烂之脑 + 混乱之脑 + 暗影魂×3 @ 铁砧。
  - 经典 1.4.2.101 与 CalRD：本工程腐烂之脑 + 混乱之脑 @ 秘银砧。
- `AuraRain / 暗影雨`
  - 复用工程透明贴图，2×2 碰撞箱、300 帧、原版友好雨云 AI 模板、额外更新 1 次。
  - 使用恶魔粉尘表现下坠轨迹；只在拥有者客户端生成，避免多人重复。
- 现代 `BloodyWormTooth` 的墓园拆解配方已改为消耗本工程腐烂之脑，不再依赖灾厄外部同名物品。
### 3.16 融合之脑顶点链
- Demutation 源码中 `AmalgamatedBrain` 与 `TheAmalgam` 的旧中文名都叫“聚合之脑”；
  本工程将顶点 `TheAmalgam` 定名为“融合之脑”，英文仍为 `The Amalgam`。
- `灾厄之环 / Calamity Ring`
  - Demutation 专家饰品，灾厄克隆体宝藏袋掉落。
  - 通用伤害 +15%；受击无敌期间每帧 1/10 概率降下基础伤害 30 的站火。
  - 现代 2.2.2 已删除该物品，保留 Demutation 的柠檬色稀有度、专家标记与 24 金价格。
- `焦热地狱 / Gehenna`
  - 硫磺火元素宝藏袋掉落，每 600 帧向瞄准方向发射 4 枚火球。
  - 每枚基础伤害 54，命中施加 1000 帧灾厄硫磺火，消亡时生成硫磺火爆炸。
  - 现代对应物为 `Slagsplitter Pauldron`，采用现代浅红色稀有度与 10 金价格。
- `终结虚空 / Void of Extinction`
  - 黑曜石玫瑰 + 焦热地狱 + 灾厄之环 @ 秘银砧。
  - 通用伤害 +15%，额外 240 帧岩浆免疫，身处岩浆再 +25% 伤害。
  - 无敌期间每帧 1/10 概率降下基础伤害 40 的站火；每 600 帧发射一轮基础伤害 70 的火球。
  - 现代版已删除该物品，保留 CalRD 的黄色稀有度与 Demutation 的 30 金价格。
- `真菌团块 / Fungal Clump`
  - 克鲁布龙宝藏袋掉落，装备后维持一只不占召唤栏的真菌团块。
  - 仆从命中按实际伤害 25% 吸血，生成追踪治疗珠；现代稀有度为绿色、价格 2 金。
- `利维坦龙涎香 / Leviathan Ambergris`
  - 利维坦宝藏袋掉落；干燥时伤害/减伤 +5%，浸水时伤害 +10%、防御 +20、移速 +75%。
  - 移动时持续留下毒海水；浸水无敌期间按 1/5 检查节拍毒害 200 像素内敌怪。
  - 现代稀有度为柠檬色、价格 45 金。
- `融合之脑 / The Amalgam`
  - 46×276 六帧灵魂动画贴图取自 Demutation。
  - 通用伤害 +20%、暴击 +10，继承终结虚空的岩浆战斗与火球齐射。
  - 无敌期间随机降下暗影雨或站火，基础伤害 500；每 600 帧齐射 4 枚基础伤害 500 的火球。
  - 继承利维坦式水下战斗与毒海水；浸水光环伤害 80；干燥时伤害/减伤 +10%，浸水时防御 +40。
  - 受击困惑周围敌怪；`FreeDodge` 提供 1/8 概率完全闪避。
  - 可见时维持一只基础伤害 250 的真菌团块；隐藏外观时保留属性并关闭仆从。
  - 与聚合之脑、终结虚空、灾厄之环、真菌团块、利维坦龙涎香双向互斥。
  - 现代：四组件 + 宇宙锭×5 + 死灵质×5 @ 星宇砧。
  - 经典 1.4.2.101：四组件 + 宇宙锭×5 + 幻影质×5 @ 嘉登熔炉。
  - CalRD 1.4.5.7：四组件 + 宇宙锭×5 + 飘渺之灵精华×1 @ 嘉登熔炉。
- 三版本宝藏袋均已追加本工程组件：
  腐巢意志→腐烂之脑、硫磺火元素→焦热地狱、灾厄克隆体→灾厄之环、
  克鲁布龙→真菌团块、利维坦→利维坦龙涎香。
- 新增共用弹幕/召唤：
  `AuraRain`、`StandingFire`、`BrimstoneHellfireballFriendly2`、
  `HellfireExplosionFriendly2`、`PoisonousSeawater`、`FungalClumpMinion`、`FungalHeal`；
  真菌团块增益为 `FungalClumpBuff`。
### 3.17 神之壁垒链
- 完整链为 `寒霜壁垒 + 神圣护符 → 神之壁垒`，三件贴图均与 `CalamityDemutation` SHA-256 一致。
- `寒霜壁垒 / Frigid Bulwark`
  - 38×44 判定尺寸、防御 +8、青色稀有度、30 金；击退免疫。
  - 生命高于 25% 时赋予圣骑士护盾；半血以下维持原版冰屏障；
    15% 生命以下额外 +5% 减伤。
  - 现代 2.2.2：圣骑士盾 + 冰冻海龟壳 + `EssenceofEleum`×2 + 灵气×2 @ 秘银砧；
    原 `CoreofEleum` 三枚一组的换算向上取整，不新增本工程同名材料。
  - 经典 1.4.2.101 与 CalRD 1.4.5.7：圣骑士盾 + 冰冻海龟壳 + 原生 `CoreofEleum`×5 @ 秘银砧。
- `神圣护符 / Deific Amulet`
  - 26×26 判定尺寸、现代青色稀有度、45 金；通用护甲穿透 +25。
  - 提供恐慌加速、魔力星吸附、魔法手铐与浸水照明；受击延长无敌并获得 3 枚神圣星辰。
  - 现代 2.2.2：天界手铐 + 水母项链 + 恐慌项链 + 鲨牙项链 + 星星面纱
    + `StarblightSoot`×25 + 陨石锭×25 @ 秘银砧。
  - 经典 1.4.2.101 同上，仅把现代材料换为原生 `Stardust`×25。
  - CalRD 1.4.5.7 使用神话护身符替代天界手铐，其余组件与原生 `Stardust`×25 不变。
- `神之壁垒 / Rampart of Deities`
  - 38×44 判定尺寸、防御 +18、90 金、`BurnishedAuricRarity`，并注册盾牌装备图层。
  - 完整继承神圣护符并强化为通用护甲穿透 +50、受击 6 枚神圣星辰与更高无敌延长。
  - 完整继承寒霜壁垒的圣骑士护盾、冰屏障、击退免疫和残血减伤。
  - 同时装备前置件时只结算顶点档，避免穿甲、星光与护盾重复叠加。
  - 受击星辰只在受伤玩家的主人客户端生成，并使用 5 帧本地 NPC 命中冷却。
  - 现代 2.2.2：寒霜壁垒 + 神圣护符 + `AuricBar`×5 + `AscendantSpiritEssence`×4 @ 星宇砧。
  - 经典 1.4.2.101 与 CalRD 1.4.5.7：寒霜壁垒 + 神圣护符 + 银河奇点×5
    + 神圣晶核×10 + 宇宙锭×20 @ 嘉登熔炉。
### 3.18 阿斯加德系列
- 完整本地链：`华丽盾 + 海之盾 + 阿巴顿 → 阿斯加德之英勇`；
  `阿斯加德之英勇 + 极乐之庇护 → 阿斯加德之庇护`。
- `华丽盾 / Ornate Shield`
  - 36×32、8 防御、12 金、粉色稀有度；最大生命 +20、生命再生 +1 HP/s、低血防御 +4。
  - 双击方向键发动冰霜盾牌冲撞：起手 16.9、过程上限 12.5、撞击伤害 50、击退 3、180 帧霜燃 II。
  - 现代与经典 1.4.2.101 使用各版寒元系矿锭×5 + 水晶碎片×10 @ 秘银砧。
  - CalRD 使用维斯蒂德锭×5 + 水晶碎片×10 @ 秘银砧。
- `海之盾 / Shield of the Ocean`
  - 24×28、2 防御、3 金、绿色稀有度；浸入液体时额外 +5 防御。
  - 现代使用海之遗骸×5 + 珊瑚×5 @ 铁砧；经典两版使用维斯蒂德锭×5 + 珊瑚×5 @ 铁砧。
- `阿巴顿 / Abaddon`
  - 26×26、24 金、粉色稀有度，并注册面部装备图层。
  - 通用暴击 +8；免疫硫磺火；弹幕暴击命中生成硫磺爆裂，15 帧冷却。
  - 硫磺爆裂基础伤害为触发弹幕伤害的 3%（软上限 25），300 像素圆形判定，命中施加 360 帧硫磺火。
  - 各版本硫磺火元素普通/专家分别按 1/12、1/7 掉落。
- `极乐之庇护 / Elysian Aegis`
  - 48×42、16 防御、60 金、`TurquoiseRarity`、专家标记，并注册盾牌装备图层。
  - 最大生命 +30、生命再生 +1.5 HP/s；免疫击退、岩浆、火焰与多数火焰减益。
  - 神圣盾牌冲撞：起手 21.5、过程上限 14、撞击伤害 500、击退 12；
    撞击生成 90×90 神圣爆炸，基础伤害 500、击退 15，并施加 300 帧圣焰。
  - 默认 N 键切换守护状态；守护期间充能由 5 每秒消耗约 4.8，
    最多转化 +15% 伤害、+10 暴击、+1100 仇恨与 +20 防御，同时移动速度下降。
  - 各版本亵渎天神固定掉落。
- `阿斯加德之英勇 / Asgard's Valor`
  - 38×44 判定尺寸、16 防御、45 金价格、现代黄色稀有度，并注册盾牌装备图层。
  - 最大生命 +50；免疫击退、岩浆与火焰；免疫多数冰霜、烈焰和原版战斗减益。
  - 浸入液体时额外 12% 减伤；双击左右方向键发动基础盾牌冲撞。
  - 冲撞起手速度 16.9、过程速度上限 12、撞击基础伤害 200、击退 9。
  - 现代配方：十字章护盾 + 本工程华丽盾、海之盾、阿巴顿 + 原生灾厄核心×3
    + 生命果×5 @ 秘银砧。
  - 经典 1.4.2.101：同一原版链路 + 三种经典核心各×3 @ 秘银砧。
  - CalRD 1.4.5.7：同一原版链路 + 原生灾厄核心×1 @ 秘银砧。
- `阿斯加德之庇护 / Asgardian Aegis`
  - 60×54 判定尺寸、28 防御、90 金价格、`CosmicPurpleRarity`，并注册盾牌装备图层。
  - 最大生命 +40、生命再生 +2.5 HP/s；残血低于 25% 时防御 +10；浸水时额外 12% 减伤。
  - 免疫击退、岩浆与火焰，并扩展免疫冰霜、火焰、毒液、黑暗、神性烈焰与宇宙级减益。
  - 双击方向键发动宇宙盾牌冲撞；起手速度 23.3、过程速度上限 16、撞击伤害 1000、击退 15。
  - 撞击生成 140×140 宇宙爆炸，基础伤害 1000、击退 20，并施加 300 帧弑神者地狱火。
  - 现代：阿斯加德之英勇 + 本工程极乐之庇护 + 宇宙锭×10 + 飞升星魂×4 @ 星宇砧。
  - 经典 1.4.2.101：同链路 + 宇宙锭×5，并换算四份飞升星魂材料 @ 嘉登熔炉。
  - CalRD 1.4.5.7：同链路 + 原生宇宙锭×5 @ 嘉登熔炉。
- 冲刺状态机由玩家分部类承载，使用 30 帧收尾冷却、12 帧命中碰撞免疫和独立双键窗口；
  顶点优先级高于英勇，同时装备时只注册宇宙冲撞。
- 守卫状态由默认 N 键切换，按键显示名随玩家改键实时更新。
- 开始/结束与撞击表现分别使用两条网络消息广播；位移继续由原版玩家同步负责，碰撞伤害只在主人端结算。
- 新增强化圆环、细节爆炸粒子系统，以及宇宙爆炸不可见判定弹幕。
- 六件物品的十张贴图、两张粒子贴图与两段音效均与原件 SHA-256 一致。
### 3.19 灾劫之尖啸
- `灾劫之尖啸 / Affliction`
  - 20×20 判定尺寸、34×40 贴图、60 金价格、专家标记与 `PureGreenRarity`。
  - 通用伤害 +15%、防御 +45、最大生命 +20%、约 4 HP/s 再生、伤害减免 +8%，并免疫击退。
  - 每 10 帧向非同自己的同队玩家刷新 20 帧 `Afflicted / 侵蚀`；队伍编号为 0 时不传播。
  - `Afflicted` 为正面、不存档、可 PvP 传播且不受专家模式时长延长的增益，和饰品共享同一套属性结算。
  - 没有合成配方；现代、经典 1.4.2.101 与 CalRD 的噬魂幽花宝藏袋均将原生同名物品替换为本工程版本。
### 3.20 涡流虹吸石链
- 完整链共 20 件本地饰品：
  `远古化石 → 太古粉末`，`生命之露 → 蜜露`，`腐化之瓶/猩红之瓶 + 太古粉末 + 辉光软泥 + 蜜露 → 百草天香瓶`；
  `生命凝胶 + 法力凝胶 + 活力凝胶 → 绚彩凝胶`；
  `绚彩凝胶 + 海螺壳 + 巨蟹甲壳/巨型贝壳 + 真菌甲壳 + 巨型陆龟壳 + 阿米迪亚斯之火花 → 阴阳吸星石`；
  `阴阳吸星石 + 百草天香瓶 → 涡流虹吸石`。
- `涡流虹吸石 / Sponge`
  - 20×20、20 防御、90 金、月后深蓝稀有度。
  - 生命/魔力 +30、移速 +12%、跳跃 +120%、减伤 +18%、基础再生 +3 HP/s，静止时再 +3 HP/s 与 +2 魔力再生。
  - 免疫中毒、毒液、冰冻、寒冷和两种霜燃；获得蜂蜜式再生；挖掘速度 +50% 并自身发光。
  - 浸水时防御 +5、减伤 +10%、移速 +20% 并忽略水体；接触荆棘伤害 100%。
  - 受击时按原始伤害的 1/16 先回复生命，并触发甲壳爆发、双圈强化火花与双圈强化松露孢子。
  - 现代：阴阳吸星石 + 百草天香瓶 + 宇宙锭×15 + 死灵质×15 @ 星宇砧。
  - 经典 1.4.2.101：同链 + 宇宙锭×15 + 幻影质×15 @ 嘉登熔炉。
  - CalRD 1.4.5.7：同链 + 宇宙锭×5 + 飞升星魂×1 @ 嘉登熔炉。
- 前置链保留两条甲壳路线：巨蟹甲壳版与巨型贝壳版；两者最终都消耗真菌甲壳、巨型陆龟壳和火花。
- 阴阳吸星石提供生命/魔力、移速、跳跃、荆棘、减伤、浸水、受击加速、火花/孢子反击与原始伤害 1/20 的受伤前治疗。
- 新增 `ShellBoost / 甲壳爆发` 正面 Buff 与 `Spark / 火花` 弹幕，并接入蜂类弹幕 25% 减伤。
- 凝胶、甲壳、海螺壳和火花前置均接入普通/专家掉落；新增现代、经典与 CalRD 配方分支。
- 稀有度按现代同名物品适配：辉光软泥浅红、生命之露黄绿、蜜露橙色、活力凝胶蓝色、
  绚彩凝胶粉色、巨型陆龟壳浅红；现代已删除的组件保留 Demutation/对应经典档位。
### 3.21 星云核心
- `星云核心 / NebulousCore`
  - 16×14 判定尺寸、32×32 贴图、专家物品；稀有度与价格采用现代 `CosmicPurpleRarity` 档位。
  - 通用伤害 +20%、通用暴击 +20；该面板沿用 Demutation 本体口径，不采用现代 2.2.2 的仅 +12% 伤害。
  - 可见时约每 15 帧尝试生成一枚星云之星；已有星星越多成功率越低，上限 20 枚。
  - 每枚星星基础伤害 300，按玩家通用伤害加成结算；隐藏外观时停止生成，并让已有星星立即消散。
  - `NebulaStar` 为 34×34 单穿透追踪弹幕，600 像素索敌，使用六种身份方向呼吸漂移；
    命中 NPC 或 PvP 玩家后，由主人端散射 `NebulaDust`。
  - `NebulaDust` 为 32×32 隐身无限穿透区域，本地 NPC 命中冷却 3 帧，生成后先淡入再淡出。
  - 致命伤时按 1/10 概率阻止死亡并回复 100 生命，播放暗束尘与 `Item67`；
    该保命沿用 Demutation/两个经典版本的无冷却口径，不采用现代 90 秒冷却和 300 治疗。
  - 没有合成配方；现代、经典 1.4.2.101 与 CalRD 的神之使徒宝藏袋均将原生同名物品替换为本工程版本。
  - 物品贴图 32×32、星星与发光层均 34×34、尘埃贴图 26×32；四张资源均与 Demutation 原件逐字节一致。
### 3.22 元灵之心链
- 完整链共 10 件本地饰品：4 枚元素石 + 5 件元素召唤饰品 + 元灵之心顶点。
- 元素石：
  - `疾风石 / AeroStone`：浅红稀有度；移动速度 +10%、跳跃速度 +2、通用伤害 +3%，青色照明。
  - `冰晶石 / CryoStone`：6 防御、减伤 +5%、通用伤害 +3%，蓝色照明。
  - `混沌石 / ChaosStone`：青柠稀有度；最大魔力 +50、魔力消耗 -5%、通用伤害 +3%，红色照明。
  - `繁花石 / BloomStone`：青柠稀有度；通用伤害 +2%、通用暴击 +2，绿色照明；周期性诅咒附近敌怪并造成 10 点伤害，脚边可生长花草。
- 元素召唤饰品：
  - `玫瑰石 / RoseStone`：最大生命 +20、生命再生 +1 HP/s、通用伤害 +3%，召唤硫火元素。
  - `风暴之眼 / EyeoftheStorm`：召唤云元素，近距离会高速冲锋撞击。
  - `魅惑之珠 / LureofEnthrallment`：召唤固定在玩家上方的塞壬，轮流水矛、霜雾与歌声。
  - `瓶装沙元素 / WifeinaBottle`：召唤沙元素，沙之箭落点生成沙之印记与竖直沙暴。
  - `稀有瓶装沙元素 / WifeinaBottlewithBoobs`：召唤治疗型沙元素，周期性生成回复 15 HP 的治疗珠。
- `元灵之心 / HeartoftheElements`
  - 20×20 判定、9 防御、现代红色稀有度、显式 80 金价格。
  - 两档共同提供约 2 HP/s 再生、2 魔力再生、魔力消耗 -5%、通用暴击 +10。
  - 可见档：最大生命 +20、最大魔力 +50、移速 +10%、跳跃 +2、减伤 +5%、通用伤害 +10%。
  - 隐藏档：最大生命 +25、最大魔力 +60、移速 +12%、跳跃 +2.2、减伤 +6%、通用伤害 +12%。
  - 可见时维持五种元素仆从各一只；隐藏时关闭全部元素但保留隐藏档属性。
  - 玩家站立时会在草地、神圣草地、丛林草地或无水泥土空位生长花草；与花绽石共用同类诅咒光环。
  - 元素仆从基础伤害为月前 100、月后 300；击败神明吞噬者后 ×2.5。
  - 九件合成配方统一在远古操纵机注册。
- 元素仆从与辅助弹幕：
  - `BigBustyRose`、`CloudyWaifu`、`SirenLure`、`SandyWaifu`、`DrewsSandyWaifu` 五个常驻仆从。
  - `WaterSpearFriendly`、`FrostMistFriendly`、`SirenSongFriendly`、`SandBolt`、`SandMark`、
    `SandTornado`、`CactusHealOrb` 七个辅助弹幕。
  - 六种召唤增益 `HotE`、`BrimstoneWaifu`、`CloudyWaifu`、`SirenLure`、`SandyWaifu`、`DrewsSandyWaifu`
    均无时间条、不存档，并按佩戴物或仆从在场状态自动移除。
- 掉落：
  - 元素石保留非专家约 1/10 Boss 掉落，并在现代、1.4.2.101、CalRD 对应宝藏袋中按原生概率替换。
  - 魅惑之珠与风暴之眼为普通/专家 1/7、1/5 掉落。
  - 瓶装沙元素来自沙元素普通/专家 1/7、1/5；稀有版本仅专家 1/20。
  - 五个可叠加元素召唤饰品和元灵之心双向互斥，避免重复仆从。
  - 十件物品、九张仆从/攻击弹幕贴图和六张增益图标均与 Demutation 原件 SHA-256 一致。
### 3.23 速射机枪
- `速射机枪 / Minigun`
  - 按用户指定移植 `CalamityModPublic-1.3-release` 的直接射击版，不使用继承版 Holdout。
  - 基础伤害为 550；使用时间、动画、击退、弹速与 1.3 一致，分别为 3 帧、3 帧、
    2.5、22；每发两个轴各自随机偏移 `±0.75`，并有 80% 概率不消耗弹药。
  - 贴图、判定尺寸采用 `CalamityModPublic-2.0` 的 92×44 版本，贴图 SHA-256
    `3B913EFAF49BB20D1A1BAB03491B052DA023AC34A02DAF588CCAD03148CFBE29`。
  - 按用户指定使用 `BurnishedAuricRarity`，并保留 1 铂金 50 金显式价格。
  - 三版本配方统一改为链式机枪 + 本工程 `P90` + 金源锭×5；现代使用星宇砧，
    两个经典版本使用 `CRUtil` 等价材料或原生金源锭，并在嘉登熔炉制作。
- `P90`
  - 移植自遗产普通模式：6 伤害、2 帧使用时间、20 穿甲、1.5 击退、18 弹速、
    33% 省弹；每次在同一散布方向生成两发当前弹药子弹，天顶世界特殊分支已删除。
  - 使用遗产 60×28 贴图，SHA-256 `AFBAB5BB9E5B38CB8A8FF85FB1EDE68619B7B39B861A5FB8975233081B8BB0BC`。
  - 原版 Lime 稀有度、48 金价格，铁锭或铅锭×10 加 `CoreofEleum`×7 @ 秘银砧。
  - 现代 2.2.2 删除 `CoreofEleum` 后，按一枚核心等于一份寒元精华加一份灵气展开为
    `EssenceofEleum`×7 + 灵气×7；两个经典版本继续使用原生 `CoreofEleum`×7。
### 3.24 氦闪 1.3 下位链
- 用户点名恢复 1.3 氦闪及其下位链，战斗机制、数值、配方和旧粒子流程保持 1.3；
  稀有度按各武器现代版本分别对齐，不导入 2.1 之后的 88 帧蓄力 Holdout。
- `氦闪 / HeliumFlash`
  - 2727 魔法伤害、26 魔力、40 帧使用时间、9.5 击退、15 弹速、112×112。
  - 直接发射 `VolatileStarcore`；星核命中或消失后按 12.5% 当前伤害生成
    `HeliumFlashBlast`。
  - 爆炸半径 210、持续 40 帧、每目标本地免疫 8 帧并施加 300 帧破晓。
  - 稀有度为现代 `BurnishedAuricRarity`，价格保留 2 铂金 40 金。
  - 配方：维纳斯三叉戟 + 混沌之鞭 + 禁忌之阳 + 日耀碎片×20 + 星云碎片×5
    + 金源锭×5；现代使用星宇砧，CalRD 使用嘉登熔炉，
    1.4.2.101 展开为金源矿×25 + 龙魂碎片×5 @ 嘉登熔炉。
- `维纳斯三叉戟 / VenusianTrident`
  - 108 魔法伤害、20 魔力、25 帧使用时间、9 击退、19 弹速、70×68。
  - 星核弹命中或消失后生成持续 120 帧的 250×250 火焰场，
    并向四周生成 7～9 枚继承 75% 伤害的弹跳余烬。
  - 稀有度为现代 `PureGreenRarity`，价格保留 1 铂金 40 金。
  - 配方：狱火叉 + `RuinousSoul`×2 + `TwistingNether` @ 远古操纵机。
- `混沌之鞭 / CalamitasInferno`
  - 保留 1.3 内部类名，显示名仍为 `Lashes of Chaos`。
  - 65 魔法伤害、20 魔力、25 帧使用时间、7.5 击退、9 弹速、28×30。
  - 狱火球穿透 2、局部命中冷却 10 帧，消失后生成持续 180 帧的硫磺火爆炸。
  - 稀有度为现代 Lime，价格保留 60 金。
  - 无配方；普通灾厄本体 1/4、对应专家宝藏袋 1/3 掉落，现代原生武器掉落保留。
- `禁忌之阳 / ForbiddenSun`
  - 80 魔法伤害、33 魔力、30 帧使用时间、7 击退、9 弹速、28×30。
  - 火球持续 600 帧，遇水消失，死亡后生成持续 150 帧的 220×220 日爆。
  - 稀有度为现代 Yellow，价格保留 80 金。
  - 配方：法术书 + `ScoriaBar/CruptixBar`×6 @ 书架。
- 弹幕链共 9 类：`VenusianBolt`、`VenusianExplosion`、`VenusianFlame`、
  `ForbiddenSunProjectile`、`ForbiddenSunburst`、`BrimstoneHellfireballFriendly`、
  `HellfireExplosionFriendly`、`VolatileStarcore`、`HeliumFlashBlast`。
- 九张二进制资源均与 1.3 原件的 SHA-256 一致；外部灾厄材料与制作站通过
  `CalamityCompatUtil.TryFindItem/TryFindTile` 弱依赖查找。
- 当前验证：`dotnet build` 为 0 警告、0 错误；C# 374 个、空行 0。
- 仍需进游戏回归：
  - 四条配方在三灾厄分支下的材料解析与制作站。
  - 氦闪星核 240 帧寿命、210 半径、8 帧重复命中与破晓/辐照。
  - 三叉戟火焰场、7～9 枚余烬及弹跳重力。
  - 混沌之鞭普通本体与专家宝藏袋掉落不会挤压现代原生武器。
  - 禁日火球遇水、日爆 8 帧接触免疫覆盖、多人归属与 PvP 表现。
## 4. 三版本盗贼软依赖
实现入口：`Utilities/DamageUtil.cs`，内部类型为独立静态类 `DamageUtil`
### 4.1 现代 2.2.2
- 使用真实 `RogueDamageClass`。
- 通过 `ModContent.TryFind<DamageClass>` 获取，不写强类型引用。
- 伤害、暴击、攻速直接修改该 DamageClass。
- 潜行上限通过 `AddMaxStealth` 和 `SetWearingRogueArmor` Mod.Call。
- 75% 消耗和恢复速度使用反射字段：
  `stealthStrike75Cost`、`stealthGenStandstill`、`stealthGenMoving`。
- 75% 与 50% 潜行攻击消耗统一由 `DamageUtil.SetStealthStrikeCost` 写入单一档位；
  每帧只选最低档，晶光头骨也使用通用 50% 档，不使用 `flatStealthLossReduction`。
  潜行打击命中时还会把当前值校准为最大值的 75%。
### 4.2 经典 1.4.2.101
- 武器使用 `DamageClass.Throwing`。
- 自定义伤害/暴击位于：
  `CalamityPlayerPreTrailer` 模组内的 `CalamityCustomThrowingDamagePlayer`
  - `throwingDamage`
  - `throwingCrit`
- 潜行字段位于 `CalamityPlayerPreTrailer`：
  - `rogueStealthMax`
- 该版本没有 `stealthStrike75Cost` 与 `stealthGen*` 字段，不能等价设置离散的 75% 消耗；保留其原生连续消耗机制。
### 4.3 经典 1.4.5.7（`CalRD`）
- 武器同样使用 `DamageClass.Throwing`。
- `CalRD.CalPlayer.CalamityPlayer` 内同时存在：
  - `throwingDamage`
  - `throwingCrit`
  - `rogueStealthMax`
  - `wearingRogueArmor`
  - `stealthStrike75Cost`
  - `stealthGenStandstill`
  - `stealthGenMoving`
  - `rogueStealth`
  - `stealthStrikeThisFrame`
- 全部通过反射写入；字段缺失时安全跳过。
- CalRD 原生支持 50% 潜行攻击消耗字段，晶光头骨与其他半价件共用同档。
## 5. 关键文件
- `Players/CalamityRebirthPlayer.cs`
- 玩家状态、药水增益、饰品结算、回蓝、召唤穿防、盗贼兼容调用。
- `Content/Items/CalamityRebirthGlobalItem.cs`
  - 物品 PvP 命中入口。
  - 血神核心系列宝藏袋掉落与亵渎天神进度条件。
  - 星云核心的三版本神之使徒宝藏袋替换入口。
- `Content/Items/Accessories/Combat/NebulousCore.cs`
  - 星云核心面板、星星生成与专家标记。
- `Content/Projectiles/Typeless/NebulaStar.cs`
- `Content/Projectiles/Typeless/NebulaDust.cs`
  - 星云之星追踪、S 形漂移、发光叠加、命中尘埃与伤害区域。
- `Players/CalamityRebirthPlayer.NebulousCore.cs`
  - 通用伤害/暴击、外观标记与无冷却致命伤保护。
- `Content/Items/Accessories/Combat/HeartoftheElements.cs`
  - 元灵之心九件配方、五元素召唤、隐藏档属性开关与互斥。
- `Content/Items/Accessories/Combat/AeroStone.cs`
- `Content/Items/Accessories/Combat/CryoStone.cs`
- `Content/Items/Accessories/Combat/BloomStone.cs`
- `Content/Items/Accessories/Combat/Magic/ChaosStone.cs`
  - 四枚元素石入口。
- `Content/Items/Accessories/Combat/Summon/RoseStone.cs`
- `Content/Items/Accessories/Combat/Summon/EyeoftheStorm.cs`
- `Content/Items/Accessories/Combat/Summon/LureofEnthrallment.cs`
- `Content/Items/Accessories/Combat/Summon/WifeinaBottle.cs`
- `Content/Items/Accessories/Combat/Summon/WifeinaBottlewithBoobs.cs`
  - 五件独立元素召唤饰品与单仆从维持逻辑。
- `Utilities/ProjUtil.cs`
  - 元素仆从共用索敌、悬停、动画与进度命中冷却。
- `Players/CalamityRebirthPlayer.ElementalChain.cs`
  - 元素石面板、元灵之心两档属性、诅咒光环与植物生长。
- `Content/Items/Accessories/Combat/CoreOfTheBloodGod.cs`
  - 血神核心及三版本高级配方。
- `Content/Items/Accessories/Combat/BloodflareCore.cs`
- `Content/Items/Accessories/HealthandMana/BloodPact.cs`
- `Content/Items/Accessories/HealthandMana/CrownJewel.cs`
  - 宝石链起点、史莱姆王掉落与基础再生。
- `Content/Items/Accessories/HealthandMana/InfectedJewel.cs`
  - 减益启动强化再生与动态防御，三版本升级配方。
- `Content/Items/Accessories/HealthandMana/Purity.cs`
  - 宝石链顶点、甘露安瓿继承、动态再生/防御/治疗与三版本配方。
- `Utilities/BuffUtil.cs`
  - 通用战斗减益查询、环境/月亮事件增益、星陨环境补充增益与热重载清理。
- `Content/Items/Accessories/Combat/FleshTotem.cs`
- `Content/Items/Accessories/Combat/Melee/BloodyWormScarf.cs`
- `Content/Items/Accessories/Combat/Melee/BloodyWormTooth.cs`
- `Content/Items/Accessories/Movement/AncientAuricWings.cs`
  - 灼辉金源之翼本体、三版本配方与翅膀机动性。
- `Content/Items/Accessories/Movement/AngelTreads.cs`
- `Content/Items/Accessories/Movement/InfinityBoots.cs`
- `Content/Items/Accessories/Movement/ElysianTracers.cs`
- `Content/Items/Accessories/Movement/DrewsWings.cs`
- `Content/Items/Accessories/Movement/SeraphTracers.cs`
  - 完整翼靴链、可切换飞行模式、配方与装备贴图入口。
- `Players/CalamityRebirthPlayer.WingChain.cs`
  - 飞行时间、重伤额外无敌与现代灾厄兼容字段镜像。
- `Content/Items/Accessories/Combat/Melee/BadgeofBravery.cs`
  - 元素之握前置勇气勋章；用户指定的近战三属性。
- `Content/Items/Accessories/Combat/Melee/NecklaceofVexation.cs`
  - 低生命动态通用伤害与全攻击毒液入口常量。
- `Content/Items/Accessories/Combat/Melee/YharimsInsignia.cs`
  - 元素之握证章支流中间件、修正面板、低生命增伤、生存属性与三版本配方。
- `Content/Items/Accessories/Combat/Melee/ElementalGauntlet.cs`
  - 元素之握本体、三版本配方、近战面板状态与三版本命中减益分发。
- `Utilities/CalamityCompatUtil.cs`
  - 三版本亵渎天神进度与外部静态成员反射查询。
- `Utilities/RarityUtil.cs`
  - 稀有度到标准购买价的统一映射；灼辉金源固定映射 RarityViolet 的 2 铂金 40 金，
    并支持药水等物品传入显式价格覆盖。
- `Content/Items/Potions/FoodandDrinkPotions/TequilaSunrise.cs`
  - 龙舌兰日出本体、昼夜属性与三版本双配方。
- `Content/Items/Potions/BuffPotions/AgentiaPotionItem.cs`
  - 15 件 Agentia 药水的公共面板和三版本血珠兜底。
- `Content/Items/Potions/FoodandDrinkPotions/AlcoholPotionItem.cs`
  - 酒类药水公共现代价格、食用面板与持久酒类入口。
- `Content/ModBuffs/Debuffs/TequilaSunriseBuff.cs`
  - 龙舌兰日出增益与酒醉等级累计。
- `Content/ModBuffs/Debuffs/AlcoholPoisoning.cs`
  - 超过三级酒醉时共用的酒精中毒提示。
- `Content/Rarities/CosmicPurpleRarity.cs`
  - CosmicPurple 颜色、重铸映射、水晶名称辉光与星屑绘制。
- `Content/Rarities/TurquoiseRarity.cs`
  - Turquoise 颜色与可用重铸映射。
- `Content/Projectiles/CalamityRebirthGlobalProjectile.cs`
  - 弹幕 PvP 命中入口。
- `NPCs/CalamityRebirthGlobalNPC.cs`
  - 近战饰品强化狱火、强化破晓与晶光头骨强化触电的 NPC 掉血、减防易伤和粒子入口。
  - 专家/大师月亮领主核心的天界洋葱掉落。
- `Utilities/MaterialUtil.cs`
  - 现代材料到经典 1.4.2 材料的等价换算。
- `Utilities/DamageUtil.cs`
  - 2.2.2 / 1.4.2.101 / 1.4.5.7 盗贼软依赖桥。
- `Systems/CalamityRebirthConfig.cs`
  - 灾厄原版削弱回调开关；服务器端配置，修改后重载生效。
- `Systems/CalamityRebirthSystem.cs`
  - 全模组唯一的 `ModSystem`；统一注册快捷键、管理客户端粒子更新与绘制、处理射水鱼世界获取。
- `Systems/VanillaNerfRevertSystem.cs`
  - 现代 2.2.2、1.4.2.101 与 `CalRD` 的精确原版数值、护甲、饰品、翅膀、增益、弹幕与跑速回调数据。
- `Content/Particles/GodSlayerDashParticles.cs`
  - 弑神者冲刺火花、龙颚光片与定向脉冲环；不再包含任何武器专用分支。
- `Content/Particles/GodSlayerDashParticle.cs`
  - 弑神者冲刺粒子的位置、寿命、淡出、缩放和绘制实现。
- `Content/Items/Accessories/Combat/Rogue/CrystalSkull.png`
  - 显示名“晶光头骨”；内部资源名保持英文 `CrystalSkull`，采用盗贼徽章EX的暗蓝、暗紫、金属灰与冷白高光色系。
- `Content/Rarities/BurnishedAuricRarity.cs`
  - 灼辉金源完整稀有度绘制。
- `Content/Items/Accessories/Combat/Rogue/CrystalSkull.cs`
  - 晶光头骨本体与可用灾厄分支的融合配方探测。
- `Content/Items/Potions/PermanentPowerUps/CelestialOnion.cs`
  - 天界洋葱消耗品与永久额外饰品槽。
  - `CelestialOnion.png` 已于 2026-11-12 替换为用户提供的 42×52 新贴图。
- `Content/ModBuffs/Buffs/CalamityRebirthGlobalBuff.cs`
  - 原版增益削弱回调，以及晶光头骨对 `BuffID.Electrified` 的强化伤害与 NPC 电弧视觉映射。
- `Content/Projectiles/Rogue/CrystalSkullSpark.cs`
  - 电工手套潜行火花，基础伤害 95。
- `Content/Projectiles/Rogue/CrystalSkullLightning.cs`
  - 10% 盗贼命中闪电与原版触电施加入口。
- `Utilities/ProjUtil.cs`
  - 原生残影模式、追踪、通用落点、仆从悬停/动画和机械蠕虫节段跟随工具。
- `Utilities/CalamityCompatUtil.cs`
  - 三版本 `ZoneAstral` 反射缓存与外部减益入口。
## 6. 1.4.5.7 配方口径
- 高级饰品使用 `DraedonsForge`。
- `AscendantSpiritEssence`、`CosmiliteBar`、`BloodOrb`、`RogueEmblem` 均已确认存在。
- 不要查询或依赖 `CosmicAnvil`；1.4.5.7 没有星宇砧。
- 涉及高级 EX 套件的通用材料：
  - 化神魂精 ×5
  - 宇宙锭 ×5
  - 日曜碎片 ×20
  - 夜明锭 ×10
## 7. 验证
编译：
```powershell
dotnet build -t:Compile -v q -nologo
```
隐式同名贴图检查：
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File `
  "D:\Game\Terraria\PrivateMod\CalamityExpansion\Tools\CheckImplicitTextures.ps1" `
  -Root "C:\Users\28155\Documents\My Games\Terraria\tModLoader\ModSources\CalamityRebirth"
```
当前最后一次验证：
- C# 编译 0 警告、0 错误。
- 直接隐式贴图 93 个类全部命中，4 个抽象类按规则跳过。
- 当前 C# 文件为 176 个，空行数为 0。
- 两套本地化均通过 tModLoader 自带 Hjson 库严格解析；中英文均为 374 条路径，类型差异为 0。
- 中英文本地化 `DisplayName` 均为 139 条，花括号均为 119/119，三引号均为 126/126。
- 元素之握改为按现代、经典 1.4.2.101 与 CalRD 分别施加原生减益；
  旧本地减益、专用粒子系统与贴图均无残留。
  构建会生成 `.vs`、`bin`、`obj` 缓存；2026-11-19 审计发现的 231 字节根目录 `$null`
  错误输出文件已删除。构建缓存不属于发布内容，不应作为工程记忆或交付文件保留。
## 8. 已知限制
- 当前只移植了用户点名的内容，不是完整 `CalamityExpansion`。
- 不要因为看到参考工程的大目录就再次全量复制。
- 现代 2.2.2 的血神核心已改名为 `ChaliceOfTheBloodGod` 且机制不同；本项目按用户指定保留旧版血神核心机制，
  只复用现代价格、稀有度与掉落口径。
- 本工程已独立移植 `CosmicPurpleRarity` 与 `TurquoiseRarity`，独立加载时也保持对应颜色和名称效果。
- `PureGreenRarity` 已补移植，Turquoise 的正向重铸现在按现代版进入 PureGreen。
- 龙魂秘药已按用户要求重新加入；基础飞行与防御允许和灾厄原生龙魂秘药叠加，
  但回满生命的复苏强化只读取本工程 `auricSet`，不增强其它灾厄古圣金源套装。
- 三种高阶 Agentia 药水的现代配方使用四色月亮碎片各一；
  1.4.2.101 与 CalRD 继续使用各自原生银河奇点。
- 血神核心系列已完成编译与贴图检查，仍需进游戏回归测试三版本配方、宝藏袋条件、光环生成和多人表现。
- 2026-11-12 全量审计修复：晶光头骨、新生药水、光合作用红心治疗改为服务器验证请求；
  天界洋葱改为服务器验证解锁、每玩家独立掉落；血神核心低血/低防阈值延后到最终生命与防御结算；
  经典分支银河奇点与 CalRD 光合作用配方补回退；
  无尽饥渴只在本机所属客户端处理未归属掉落；酒类饮用动作、堆叠、粒子颜色、研究数量和暗影焰本地化已修正。
- 1.4.2.101 没有离散潜行打击消耗字段，75% 消耗仅适用于自带该字段的现代版与 `CalRD`。
- 2026-11-09 已删除无消费方的 `WarpShader`、`NeutronWarp`、`NeutronRingShader`、`HellfireIV`、
  `DRK_HeavenfallStar` 和根目录 `1.png`；除非新增对应功能，不要恢复。
- 破晓II 专用 Buff、贴图与 `DaybreakSparkParticle` / `DaybreakParticleSystem` 已删除；
  NPC 使用原版 `BuffID.Daybreak` 视觉，PvP 玩家使用同一 `OrangeTorch` 火焰分支。
  `DRKLoader`、`BaseParticle`、`DRK_Spark` 已全部删除，不要恢复；`StarProj.png` 只允许由
  `GodSlayerDashParticles` 与 `AtaraxiaParticles` 使用。
- 2026-11-10 删除破晓II的全屏渲染目标、`On_Main.DrawNPC` 着色 Hook、`EffectLoader`、
  `DaybreakII.fx/.fxc` 与 `Neurons.png`；该路径会造成命中后背景黑屏和严重卡顿，不要恢复。
  当前强化破晓使用原版 `BuffID.Daybreak` 与 NPC 原生火焰视觉。
- 2026-11-26 的武器清理只代表当时内容范围；2026-12-01 已按用户明确点名恢复鸿蒙方舟链与禅心剑。
  该恢复不改变“仅做点名内容、不进行其他武器移植”的范围口径。
- 2026-11-10 修复灼辉金源中文 tooltip 黑屏：名称效果改为在当前 UI 批次直接绘制，
  不再创建全屏渲染目标或结束/重启 `SpriteBatch`。
- 晶光头骨仍需实测三版本属性、50% 潜行消耗、电工手套火花、闪电触发与原版触电强化的 PvP/NPC 分支。
- 天界洋葱服务器验证、每玩家掉落与多人同步已实现，仍建议在主机/客机、多人同时击杀和重连场景实测。
- 完整打包可能因当前环境无权写入
  `C:\Users\28155\Documents\My Games\Terraria\tModLoader\Mods\CalamityRebirth.tmod`
  而失败；这是权限/文件占用问题，`-t:Compile` 仍可验证代码。
- 2026-11-14 新增的灼辉金源之翼、勇气勋章与烦恼项链均只完成编译/贴图/本地化验证，
  仍需进游戏回归飞行粒子、低生命动态增伤、毒液覆盖范围和三版本配方显示。
- 2026-11-16 新增的魔君之证章已完成编译、隐式贴图与本地化结构验证；
  仍需进游戏回归近战三围、低生命增伤、长无敌、岩浆免疫、圣火施加与三版本配方。
- 2026-11-18 新增的代达罗斯纹章已完成编译、贴图与本地化结构验证；
  仍需进游戏回归远程面板、20% 省弹、召唤击退、挖掘速度与三版本配方。
- 2026-11-18 新增的元素箭袋已完成编译、贴图与本地化结构验证；
  仍需进游戏回归箭矢分裂频率、子箭伤害、非箭远程弹幕 5% 乘算、PvP 与非箭判定。
- 2026-11-18 新增的空灵护符已完成编译、贴图与本地化结构验证；
  仍需进游戏回归魔法面板、魔力消耗、探宝、药水病、自动喝蓝与三版本配方。
- 2026-11-18 补齐混沌护符与灾厄符章后，法师空灵护符链已全部本地化；
  稀有度已按现代版修正，混沌护符已迁入 `Construction`；
  仍需进游戏回归灾厄符章八帧动画、两版邪恶水配方、混沌护符法系面板与完整合成链。
- 2026-11-18 新增的始源暗影炎已完成编译、贴图、掉落与本地化验证；
  仍需进游戏回归纯 +1 仆从栏、仆从与哨兵暗影焰、鞭子排除和哥布林召唤师掉落。
- 2026-11-18 新增的斯塔提斯祝福、诅咒与诅咒腰带已完成编译、贴图与本地化验证；
  仍需进游戏回归召唤栏不叠加、鞭子范围/攻速、时间之殇、暗影焰、
  盗贼桥接、移动作业与三版本配方。
- 2026-11-18 新增的盗贼镜片潜行链与纳米技术已完成编译、贴图和本地化结构验证；
  仍需进游戏回归半价/75% 潜行消耗、必暴字段、90 秒镜子闪避、
  蚀日强光、纳米刀刃追踪、NanoFlare 与多人服务器治疗同步。
- 2026-11-18 全工程审计确认：项目内部潜行单位统一为 `1f = 100`，
  `DamageUtil` 已对传入的潜行增量和恢复比例做 `0–5` 安全约束，禁止整数点数直写。
  盗贼徽章EX为 `0.60f`，晶光头骨为 `1.20f`，镜片链各件为 `0.10f–0.25f`。
- 审计同时修复：晶光头骨改为通用 50% 消耗档，不再与 75% 档乘算；
  镜片链潜行上限先于晶光头骨结算，确保最终上限与统一消耗档一致；
  CalRD/1.4.2 多版本桥改为单分支返回；1.4.2 镜子闪避可恢复当前潜行；
  召唤腰带不再误用会自动附赠潜行恢复的旧 `ApplyStats`；
  纳米治疗仅由主人客户端发起服务器请求；新增弹幕索引均增加越界保护。
- 2026-11-18 进一步核对 ReferenceMod 后确认：50%/75% 消耗依赖
  `stealthStrikeHalfCost`、`stealthStrike75Cost` 两个每帧字段。`DamageUtil` 现优先通过
  `GetContent<ModPlayer>()` 定位实际 CalamityPlayer，并在初始化缺失时自动重试；
  同时在 `PostUpdateEquips` 与 `PostUpdateMiscEffects` 写入同一消耗档，避免字段写入失败。
  Mod.Call 设置盗贼潜行模式后还会通过反射兜底写入 `wearingRogueArmor`。
- 元素之握已改为按三版本分别施加各自原生减益，饰品稀有度仍为 `CosmicPurpleRarity`；
  仍需进游戏回归三版配方、版本切换后的减益清单与时长、PvP 路径，
  以及现代追加减益在专家模式下的时长延长。
- 2026-11-13 新增的王冠宝石、感染宝石与无暇粹魂晶已完成编译/贴图/本地化验证，
  仍需进游戏回归史莱姆王掉落、三版本配方、减益清单、治疗节拍、动态防御回落与多人同步。
- 判断 C# 文件是否“无消费方”时，不能只做普通字符串引用搜索：`ModItem`、`ModBuff`、
  `ModProjectile`、`ModRarity`、`ModSystem`、`GlobalItem`、`GlobalNPC`、`GlobalProjectile`
  由 tModLoader 自动加载；`[AutoloadEquip]` 还会隐式消费 `_Wings`、`_Neck` 等后缀贴图。
- 勇气勋章按用户明确要求保留近战穿甲 10；现代 2.2.2 原值为 5，不要按现代值“修正”。
- 烦恼项链源码只给 NPC 命中附加毒液，不给 PvP 玩家路径补毒液；不要误扩到 `OnHitPvp`。
- 2026-11-16 按用户要求删除自持的余烬核心中间物品。经典 1.4.2.101 与 CalRD
  仍必须使用各自灾厄模组原生的 `CoreofCinder`；只有原生物品已被删除的现代 2.2.2
  才允许在魔君之证章配方中直接展开为 `EssenceofSunlight + Ectoplasm`。
## 9. 2026-11-19 全量审计与交接快照
- 审计方式：
  - `dotnet build -t:Compile -v q -nologo`。
  - `CheckImplicitTextures.ps1` 与 `CheckResources.ps1`。
  - 使用 tModLoader 自带 `Hjson.dll` 递归比较中英文全部对象路径与叶子类型。
  - 扫描重复本地化键、空字符串、重复显示名、NUL/缺失资源、`TODO/FIXME/NotImplemented`。
  - 对本轮 Demutation 血脑/融合之脑链逐项做源码行为对照。
- 已确认无问题：
  - 176 个手写 C# 文件编译 0 警告、0 错误，空行数 0。
  - 93 个直接隐式贴图全部命中；44 条资源路径全部存在。
  - 中英文 Hjson 均可严格解析，双方均为 374 条路径，没有重复键、空字符串、
    同文件重复物品显示名、缺失键或叶子类型冲突。
  - 83 个 `Items` 本地化键均能对应到同名的本工程物品类。
  - 弱依赖查询仅使用 `CalamityMod`、`CalamityModClassicPreTrailer`、`CalRD`；
    69 个弱依赖物品名与 2 个工作站名都能在参考源码中找到同名类。
- 本轮已修正：
  - 中文补齐 `CrystalSkullLightning`、`CrystalSkullSpark`、`AbyssalMirrorProjectile`、
    `EclipseMirrorBurst`、`NanotechBlade` 五条弹幕显示名，Hjson 路径达到 374/374。
  - `FungalClump` 仆从伤害恢复为 `10f * Summon.Multiplicative`，与 Demutation 一致。
  - 灾厄之环站火恢复固定 30 点伤害；终结虚空与融合之脑仍按源码应用通用伤害倍率。
  - `CalamityRing` 互斥条件补回自身，防止同种饰品多槽重复叠加。
  - `FungalClumpMinion` 移除显式伤害类型，恢复 Demutation 的默认结算口径。
  - `FungalHeal` 恢复两档蓝色妖精尘；`moonLeech` 使用目标玩家判定，
    由于目标必然是弹幕主人，与源码本地玩家检查等价。
  - 聚合/融合之脑受击困惑恢复为只排除友方 NPC，不再额外跳过 `dontTakeDamage`。
  - 宝藏袋改用 `ItemLoot.Get/Remove` 递归替换原生组件规则，再追加本工程组件；
    腐巢意志、硫磺火元素/硫磺火妻、灾厄/克隆体、克鲁布龙、利维坦不再同时掉双版本同名件。
  - 根目录 `$null` 错误输出文件已删除。
- 有意的三版本差异：
  - 现代仍存在的组件按现代稀有度/价格；现代删除的灾厄之环与终结虚空保留 Demutation/CalRD 档位。
  - `TheAmalgam` 使用现代、1.4.2、CalRD 三版本配方；Demutation 本身没有 CalRD 分支。
  - 中文把顶点命名为“融合之脑”，避免与 `Amalgamated Brain / 聚合之脑` 重名；英文仍为 `The Amalgam`。
- 新会话优先顺序：
  1. 进游戏回归三版本宝藏袋，确认 `ItemLoot.Remove` 后只剩本工程组件且条件掉率未受影响。
  2. 回归真菌仆从伤害/吸血、毒海水生成频率、火球/站火伤害和多人同步。
  3. 回归融合之脑互斥、受击困惑范围与 1/8 闪避。
  4. 检查三版本配方显示和 CalRD 顶点配方。
## 10. 饰品目录分类（2026-11-19）
- 固定根目录：
  - `Content/Items/Accessories/Combat`
  - `Content/Items/Accessories/Movement`
  - `Content/Items/Accessories/Information`
  - `Content/Items/Accessories/Immunity`
  - `Content/Items/Accessories/Construction`
  - `Content/Items/Accessories/HealthandMana`
  - `Content/Items/Accessories/Fishing`
  - `Content/Items/Accessories/Miscellaneous`
- 当前归档：
  - `Combat`：全部职业战斗饰品、综合输出/专家战斗核心、召唤战斗饰品。
  - `Movement`：`AncientAuricWings / 灼辉金源之翼`。
  - `Information`：当前无物品，保留给探宝、敌人信息、世界信息类饰品。
  - `Immunity`：当前无物品；主要提供状态免疫、减益抵抗的饰品放这里。
  - `Construction`：`ChaosAmulet / 混沌护符`；挖掘、建造、探矿类放这里。
  - `HealthandMana`：`BloodPact`、`CrownJewel`、`InfectedJewel`、`Purity`；
    生命、防御、恢复、生命/法力资源与宝石链固定放这里。
  - `Fishing`：当前无物品，保留给钓鱼与渔获类饰品。
  - `Miscellaneous`：当前无物品；无法归入其他主用途的综合被动件放这里。
- 多效果物品按主用途归类，不按附带属性拆分类：
  - 元素箭袋虽带挖掘速度，主用途仍是远程战斗，留在 `Combat/Ranged`。
  - 蚀日尊戒虽带挖掘速度与再生，主用途仍是综合战斗，留在 `Combat`。
  - 融合之脑与利维坦龙涎香虽带移动/水下效果，主用途仍是战斗，留在 `Combat`。
- 移动代码与同名贴图必须一起迁移，并同步修改 C# `namespace`、调用方 `using` 和工程记忆路径。
## 11. 2026-11-19 收工快照
- 本轮已完成：
  - 全工程代码与本地化审计，并修正审计发现的问题。
  - 中英文 Hjson 达到 374/374，缺失键 0、类型差异 0。
  - 真菌团块、灾厄之环、宝藏袋替换、互斥和弹幕表现已按 Demutation 口径修正。
  - 饰品目录完成主用途分类，`HealthandMana` 按用户要求保留并恢复。
- 当前饰品目录及 C# 文件数：
  - `Combat`：44
  - `Movement`：1，`AncientAuricWings`
  - `Information`：0
  - `Immunity`：0
  - `Construction`：1，`ChaosAmulet`
  - `HealthandMana`：4，`BloodPact`、`CrownJewel`、`InfectedJewel`、`Purity`
  - `Fishing`：0
  - `Miscellaneous`：0
- 当前验证：
  - `dotnet build -t:Compile`：0 警告、0 错误。
  - 隐式贴图 93/93 命中。
  - 资源路径 44/44 命中。
  - 176 个手写 C# 文件，空行数 0。
- 明日继续时优先做游戏内回归：
  1. 三版本宝藏袋是否只掉本工程组件。
  2. 真菌团块伤害/吸血、毒海水频率、站火与火球伤害。
  3. 融合之脑互斥、1/8 闪避、受击困惑和多人同步。
  4. 确认 `HealthandMana` 分类迁移后物品、配方、掉落与贴图正常。
- 用户尚未指定下一件移植物品；新会话应先询问或等待点名，不要自行扩大移植范围。
## 12. 2026-11-20 中止任务交接快照
- 本轮已完成：
  - `灾劫之尖啸 / Affliction`：防御 +45、通用伤害 +15%、最大生命 +20%、约 4 HP/s、
    减伤 +8%、击退免疫，并向同队玩家传播 `Afflicted / 侵蚀`。
  - 阿斯加德完整本地链六件：华丽盾、海之盾、阿巴顿、极乐之庇护、阿斯加德之英勇、
    阿斯加德之庇护；盾牌冲刺、守护按键、`AbaddonCrit`、`HolyExplosionSupreme` 与联机同步均已接入。
  - 涡流虹吸石完整本地链二十件：远古化石、太古粉末、腐化之瓶、猩红之瓶、辉光软泥、
    生命之露、蜜露、百草天香瓶、法力凝胶、生命凝胶、活力凝胶、绚彩凝胶、海螺壳、
    巨蟹甲壳、巨型陆龟壳、真菌甲壳、巨型贝壳、阿米迪亚斯之火花、阴阳吸星石、涡流虹吸石。
  - `Spark`、`ShellBoost`、受伤前吸收治疗、蜂类弹幕减伤、受击火花/孢子反击和相应掉落均已接入。
- 稀有度修正：
  - 辉光软泥：浅红；生命之露：黄绿；蜜露：橙；活力凝胶：蓝；绚彩凝胶：粉；巨型陆龟壳：浅红。
  - 现代已删除的链组件保留 Demutation 或对应经典档位；涡流虹吸石保留月后深蓝。
- 配方修正：
  - 补齐 CalRD 的腐化/猩红瓶、生命露、蜜露与太古粉末专用原料。
  - 涡流虹吸石链不再依赖外部同名前置饰品，所有本地合成节点均可闭合。
- 当前验证：
  - 完整 `dotnet build`：0 警告、0 错误。
  - 219 个手写 C# 文件，空行数 0。
  - 涡流虹吸石链 20 件物品贴图与 `ShellBoost` 图标 SHA-256 全部命中。
  - 中英文 Hjson 严格解析通过。
  - C# 注释中的来源归属关键词扫描 0 命中。
- 当前饰品目录：
  - `Combat`：60 个物品类。
  - `Movement`：8 个物品类。
  - `Construction`：3 个物品类。
  - `HealthandMana`：9 个物品类。
  - `Information`、`Immunity`、`Fishing`、`Miscellaneous`：0。
- 对照统计：源目录 95 个饰品物品类，本工程已对应 69 个，剩余 26 个：
  - `AeroStone`、`AmbrosialAmpoule2`、`AngelTreads`、`BloomStone`、`ChaosStone`、
    `CryoStone`、`DrewsWings`、`ElysianTracers`、`EyeoftheStorm`、`FrostBarrier`、
    `HeartoftheElements`、`HoneyDew2`、`InfinityBoots`、`LeadCore`、`LivingDew2`、
    `LureofEnthrallment`、`ManaPolarizer`、`NebulousCore`、`PsychoticAmulet`、
    `QuiverofNihility`、`RadiantOoze2`、`RoseStone`、`SeraphTracers`、`StatisNinjaBelt`、
    `WifeinaBottle`、`WifeinaBottlewithBoobs`。
- 用户已要求中止当前任务并新开任务。新会话只读取本快照后等待新指令，不自行继续补链。
## 13. 2026-11-21 GitHub 仓库封装
- 本地目录已经是标准 Git 仓库，Git 元数据位于常规 `.git` 目录。
- GitHub 远端固定为：
  - `origin`
  - `https://github.com/LiFeiAbom/CalamityRebirth.git`
- 当前发布分支为 `master`，本地、`origin/master` 与 GitHub 远端均已对齐。
- 已建立的提交：
  - `5f5834f chore: 初始化 CalamityRebirth 仓库`
  - `4068f78 docs: 补齐仓库说明与协作规范`
- 当前版本库跟踪 413 个文件，工作区应保持干净。
- 仓库维护文件：
  - `README.md`：项目简介、当前内容、兼容环境、构建方式、仓库结构与反馈入口。
  - `CONTRIBUTING.md`：修改原则、问题报告格式、代码提交与素材要求。
  - `LICENSE.md`：使用与再分发条款；本仓库不授予开源许可证。
  - `.editorconfig`：UTF-8、LF、C# 制表符缩进和配置文件空格缩进。
  - `.gitattributes`：统一文本行尾并保护 PNG、OGG、WAV、XNB 二进制资源。
- `.gitignore` 固定排除：
  - `bin/`、`obj/`、`.vs/`、`.idea/`、`.vscode/`。
  - `*.tmod`、`*.tmod.pdb`、用户文件、测试结果与日志。
  - `.git-old-*/`、`tmp-remove-git-*/` 等受限会话产生的临时 Git 清理目录。
- 后续提交前至少检查：
  - `git status -sb`，不要提交构建缓存、临时目录或敏感凭据。
  - 涉及 C# 时执行 `dotnet build`，并继续遵守本文件的无空行、文档注释与兼容分支规则。
  - 涉及本地化时检查中英文 Hjson 路径一致。
- 正常发布命令：
  - `git push origin master`
- 不得把 GitHub 令牌、代理账号、Cookie、Credential Manager 内容或其他认证信息写入仓库、文档或 `AGENTS.md`。
- 本快照只记录稳定仓库状态；临时代理端口、登录账号和本次命令行绕过方式不属于工程记忆。
## 14. 2026-11-21 星云核心移植快照
- 本轮完成 `NebulousCore / 星云核心` 全链：
  - 物品、`NebulaStar`、`NebulaDust`、玩家保命结算和三版本神之使徒宝藏袋替换掉落。
  - 四张贴图均从 Demutation 原件复制并通过 SHA-256 核对。
  - 中英文本地化新增物品名、说明、星云之星与星云尘埃显示名。
- 当前验证：
  - `dotnet build -t:Compile -v q -nologo`：0 警告、0 错误。
  - 223 个手写 C# 文件，空行数 0。
  - 132 个直接隐式贴图与 4 个抽象类检查通过，没有缺失。
  - 资源路径 44/44 存在。
  - 中英文 Hjson 均可严格解析，新增路径类型一致。
- 当前饰品数量：
  - `Combat`：61 个物品类。
  - `Movement`：8 个物品类。
  - `Construction`：3 个物品类。
  - `HealthandMana`：9 个物品类。
  - 全部饰品 C# 文件共 81 个。
- 当前 Demutation 饰品对照：95 个源物品类中已对应 70 个，剩余 25 个；
  `NebulousCore` 已从剩余清单完成。
- 仍需进游戏回归：
  - 三版本神之使徒宝藏袋是否只掉本工程星云核心。
  - 隐藏外观后已有星星是否立即消散。
  - 星星生成上限、600 像素追踪、命中尘埃和 PvP 路径。
  - 1/10 致命伤保护、100 点治疗和多人同步表现。
## 15. 2026-11-21 元灵之心链移植快照
- 本轮完成 `HeartoftheElements / 元灵之心` 全链：
  - 4 枚元素石、5 件元素召唤饰品、元灵之心本体。
  - 5 个元素仆从、7 个辅助攻击/沙暴/治疗弹幕和 6 个常驻召唤增益。
  - 三版本普通 Boss、专家宝藏袋和沙元素掉落路径全部接入。
  - 10 张物品贴图、9 张仆从/攻击弹幕贴图和 6 张增益图标逐字节复制并核对 SHA-256。
- 当前验证：
  - `dotnet build -t:Compile -v q -nologo`：0 警告、0 错误。
  - 255 个手写 C# 文件，空行数 0。
  - 160 个直接隐式贴图与 4 个抽象类检查通过，没有缺失。
  - 资源路径 44/44 存在。
  - 中英文 Hjson 严格解析通过，双方均为 549 条对象路径，缺失 0、多余 0、类型差异 0。
  - 同时修复了中文原有 7 条被注释掉的弹幕显示名。
- 当前饰品数量：
  - `Combat`：71 个物品类。
  - `Movement`：8 个物品类。
  - `Construction`：3 个物品类。
  - `HealthandMana`：9 个物品类。
  - 全部饰品 C# 文件共 91 个。
- 当前 Demutation 饰品对照：95 个源物品类中已对应 84 个，剩余 11 个：
  `FrostBarrier`、`LeadCore`、`ManaPolarizer`、`PsychoticAmulet`、`QuiverofNihility`、
  `AngelTreads`、`StatisNinjaBelt`、`DrewsWings`、`ElysianTracers`、`InfinityBoots`、`SeraphTracers`。
- 仍需进游戏回归：
  - 三版本元素石普通掉落与宝藏袋替换是否各只生成一次。
  - 元灵之心可见/隐藏切换是否立即关闭或重建五种元素。
  - 五种元素仆从的索敌、远程攻击、沙暴、治疗珠和多人同步。
  - 花绽石与元灵之心的诅咒光环伤害、植物生长方块同步。
## 17. 2026-11-21 无暇粹魂晶古老生命链补齐
- 新增 `HoneyDew2`、`LivingDew2`、`RadiantOoze2`、`AmbrosialAmpoule2` 四件本地饰品。
- 玩家结算新增：
  - `honeyTurboRegen`：蜂蜜内静止再生。
  - `aAmpoule`：甘露安瓿（古）静止再生与按缺失生命动态再生。
  - `rOoze`：光辉软泥（古）按缺失生命动态再生。
  - `livingDewHalveDebuffs`：把时长减半从病症类扩展到火系类。
- `BuffUtil` 新增独立的病症/中毒与火系/燃烧分类查询；无暇粹魂晶仍使用完整战斗减益清单。
- `Purity` 三版本配方全部改为消耗本工程 `AmbrosialAmpoule2`。
- 当前验证：
  - 编译 0 警告、0 错误。
  - 255 个手写 C# 文件，空行数 0。
  - 163 个直接隐式贴图与 4 个抽象类检查通过。
  - 资源路径 44/44 存在。
  - 中英文 Hjson 均为 558 条路径，缺失、多余、类型差异均为 0。
- 当前 Demutation 对照：已对应 84 件，剩余 11 件。
## 18. 2026-11-21 删除银河奇点材料
- 已彻底删除本工程 `GalacticaSingularity / 银河奇点`：
  - 删除物品类、贴图、中英文本地化键及空的 `Content/Items/Materials` 目录。
  - 不恢复同名材料或替身物品。
- 仅现代 `CalamityMod` 配方按等价关系替换：
  - 旧现代配方消耗银河奇点 ×N 时，改为太阳碎片、星旋碎片、星云碎片、星尘碎片各 ×N。
  - 涉及元素方舟、欧米茄环境之刃、神之壁垒、神圣之怒、渎神之怒与无尽饥渴。
  - 1.4.2.101 与 CalRD 1.4.5.7 继续使用各版本原生 `GalacticaSingularity`。
- 当前验证：
  - 编译 0 警告、0 错误。
  - 255 个手写 C# 文件，空行数 0。
  - 163 个直接隐式贴图全部命中。
  - 资源路径 44/44 存在。
  - 中英文 Hjson 均为 558/558，缺失、多余与类型差异均为 0。
  - 本工程不再持有银河奇点物品；经典配方只通过弱依赖引用外部原生件。
## 19. 2026-11-21 炽天使翼靴链移植快照
- 已完成五件链：
  - `AngelTreads / 天使之靴`
  - `InfinityBoots / 天界翼靴`
  - `ElysianTracers / 极乐翼靴`
  - `DrewsWings / Drew之翼`
  - `SeraphTracers / 炽天使翼靴`
- 天界、极乐、炽天使三件均支持 Shift+右键切换翅膀/履带模式：
  - 状态保存在物品实例上，写入 `SaveData/LoadData`。
  - 通过 `NetSend/NetReceive` 与 `Item.NetStateChanged()` 同步。
  - 履带模式分别提供火箭靴 4/1/2 级，并继承天使之靴 +10% 飞行时间。
- 炽天使翼靴：
  - 单次伤害超过 200 时追加 30 帧无敌，仅本地玩家写入，PvP 同样适用。
  - 现代灾厄通过反射镜像 `seraphTracers`，获得金源排斥与危险砖块免疫。
  - 反射绑定缓存在卸载阶段清空，避免热重载后保留旧字段。
- 配方已覆盖现代、1.4.2.101 与 CalRD；Drew之翼从三版本犽戎宝藏袋固定替换掉落。
- 当前验证：
  - 编译 0 警告、0 错误。
  - 261 个手写 C# 文件，空行数 0。
  - 168 个直接隐式贴图与 4 个抽象类检查通过。
  - 资源路径 44/44 存在。
  - 中英文 Hjson 均为 576/576，缺失、多余与类型差异均为 0。
- 当前饰品数量：
  - `Movement`：13 个物品类。
  - 全部饰品 C# 文件共 100 个。
- 当前 Demutation 对照：95 个源物品类中已对应 89 个，剩余 6 个：
  `FrostBarrier`、`LeadCore`、`ManaPolarizer`、`PsychoticAmulet`、
  `QuiverofNihility`、`StatisNinjaBelt`。
- `TornadoProj.png` 固定放在 `Content/Projectiles` 根目录，与 `InvisibleProj.png` 同级；
  `SandTornado` 的显式贴图路径必须为 `CalamityRebirth/Content/Projectiles/TornadoProj`。
## 16. 2026-11-21 Utilities 通用化整理
- 保留 `WeaponUtil`、`MaterialUtil`、`ProjUtil`、`DamageUtil`、`CollisionUtil`
  的独立职责分工和 `CalamityCompatUtil` 不变；`CRUtil` 仅继续承载材料与近战辅助分片。
- `ModernRarityValueUtil` 已重命名为 `RarityUtil`，所有调用同步更新为 `RarityUtil.Apply`。
- 旧的减益查询与环境增益工具已合并为 `BuffUtil`：
  - `BuffUtil.Contains`：战斗减益查询。
  - `BuffUtil.Unload`：热重载清理。
  - `BuffUtil.ApplyEnvironmentBuffs`：月亮事件、群系与星陨环境增益。
- `Utilities` 当前文件：
  - `BuffUtil.cs`
  - `CalamityCompatUtil.cs`
  - `CollisionUtil.cs`
  - `MaterialUtil.cs`
  - `PerPlayerDropRule.cs`
  - `ProjUtil.cs`
  - `RarityUtil.cs`
  - `DamageUtil.cs`
  - `WeaponUtil.cs`
- 当前版本已提升为 `0.1.2.6`，并同步更新：
  - `build.txt`
  - `description.txt`
  - `description_workshop.txt`
  - `README.md`
- 描述文件已补充 `NebulousCore / 星云核心` 与 `HeartoftheElements / 元灵之心` 全链。
## 20. 2026-11-22 古圣金源前置饰品
- 已完成古圣金源套装的两件直接前置饰品：
  - `FrostBarrier / 寒霜屏障`：归入 `Content/Items/Accessories/Combat`，20×24；
    三版本统一采用 Demutation 的 4 防御、9 金与橙色稀有度；仅免疫寒冷，
    受击冻结按 200～900 像素衰减范围、90～240 帧浮动时长与原生 `GlacialState` 结算，
    缺失时回退原版 `Frozen`。
  - `PsychoticAmulet / 疯狂护符`：归入 `Content/Items/Accessories/Combat/Ranged`，26×26；
    三版本统一采用 Demutation 的 15 金与浅紫稀有度；远程伤害/暴击各 +5%，
    提供蘑菇矿潜行，站定潜行最高再提供远程伤害 +20%、远程暴击 +10、仇恨 -750。
- 获取方式：
  - 寒霜屏障：三版本 `IceClasper` 均为 1/10；旅行商人上架条件沿用 Demutation。
  - 疯狂护符：原版着魔盔甲普通 1/200、专家/大师 1/150，三版本一致，无合成配方。
  - 同名原生 NPC 掉落和商店商品会替换为本工程版本，避免同一来源生成两份。
- 寒霜冻结优先依次查找三个灾厄分支的 `GlacialState`，均缺失时回退原版 `Frozen`。
- 古圣金源套装及其全部下位前置统一以 `CalamityDemutation` 的内容、数值与行为为准；
  `CalamityExpansion` 与其他灾厄版本只用于三版本外部材料、合成站和弱依赖适配。
- 玩家结算集中在 `Players/CalamityRebirthPlayer.AuricTeslaAccessories.cs`；装备标记已接入
  `ResetEffects`、`OnHurt` 与 `PostUpdateMiscEffects`。
- 两张贴图逐字节复制自 Demutation 并通过 SHA-256 核对。
- 当前验证：
  - 编译 0 警告、0 错误；264 个手写 C# 文件，空行数 0。
  - 中英文 Hjson 均可严格解析，双方均为 404 条路径，缺失、多馀与类型差异均为 0。
  - Demutation 饰品剩余 4 件：`LeadCore`、`ManaPolarizer`、`QuiverofNihility`、
    `StatisNinjaBelt`。
## 21. 2026-11-22 龙蒿系列盔甲
- 文件放在 `Content/Items/Armors/Tarragon`，共 7 个物品类与 14 张物品/装备贴图：
  - `TarragonBreastplate`：37 防御、40 生命、约 1 HP/s 再生、通用伤害/暴击各 +10%。
  - `TarragonLeggings`：32 防御、移速 +20%，半血以下再 +15%，通用伤害/暴击各 +10%。
  - `TarragonHelm`：近战伤害/暴击 +10%、攻速 +15%、减伤 +5%。
  - `TarragonVisage`：远程伤害/暴击 +10%、减伤 +5%。
  - `TarragonMask`：魔法伤害/暴击 +10%、减伤 +5%、最大魔力 +100、蓝耗 -15%。
  - `TarragonHornedHelm`：仆从栏 +3、召唤伤害/鞭速/鞭长各 +12%、减伤 +5%。
  - `TarragonHelmet`：盗贼伤害/暴击 +10%、减伤 +5%。
- 五个头部均提供 4 秒岩浆免疫、液体自由移动，并免疫诅咒地狱火、着火了、诅咒与寒冷。
- 配方覆盖三版：
  - 现代：`UelibloomBar` 胸/腿/头 24/18/12、`DivineGeode` 18/12/6，秘银砧。
  - 经典 1.4.2.101 与 CalRD：`UeliaceBar` 胸/腿/头 15/11/7、`DivineGeode`
    18/12/6，远古操纵机。
- 运行依赖：
  - 新增 `TarraLifeRegen` 正面 Buff 与 `TarraEnergy` 隐形生命能量弹幕。
  - 新增龙蒿生命护罩快捷键，默认 `Y`；现统一由 `CalamityRebirthSystem` 注册。
  - `CalamityRebirthPlayer.Tarragon.cs` 负责通用、五职业、套装计数器与跨帧冷却。
  - `CalamityRebirthGlobalItem.Shoot` 处理法师第 5 次暴击后的叶暴风。
  - `CalamityRebirthGlobalProjectile.OnKill` 处理远程弹幕消失分裂生命能量。
  - `CalamityRebirthGlobalNPC.OnKill` 处理龙蒿红心额外掉落。
- 套装效果：
  - 通用：红心磁吸、除近战头外降低刷怪率、合法敌怪死亡 1/5 额外掉红心。
  - 近战：受击 25% 获得 90～179 帧 `TarraLifeRegen`；Y 键 10 秒接触伤害减半，冷却 30 秒。
  - 远程：暴击产生 2～3 枚树叶；弹幕消失 12% 产生 2～3 枚生命能量，单枚封顶 65。
  - 法师：累计 5 次魔法暴击，下次魔法射击释放 9～11 枚树叶；法弹命中按伤害/50 受限治疗。
  - 召唤：套装已有 +50% 召唤伤害；满血额外 +2 仆从栏与 +10% 召唤伤害；每 80 帧结算一次
    300 像素、120 基础伤害的生命光环。
  - 盗贼：潜行上限 +130；每条有效减益 +10% 盗贼伤害；25 次盗贼暴击触发 5 秒免伤，
    冷却 30 秒。
- 当前验证：
  - 编译 0 警告、0 错误；276 个手写 C# 文件，空行数 0。
  - 14 张龙蒿防具贴图与 Demutation 原件 SHA-256 全部一致。
  - 中英文 Hjson 均为 427 条路径，缺失、多馀与类型差异均为 0。
  - 隐式贴图 172/172 命中，资源路径 44/44 命中。
## 22. 2026-11-22 血炎系列盔甲
- 文件放在 `Content/Items/Armors/Bloodflare`，共 7 个物品类与 14 张物品/装备贴图：
  - `BloodflareBodyArmor`：35 防御、+40 生命、通用伤害/暴击各 +14%；岩浆中 +30 防御与再生。
  - `BloodflareCuisses`：29 防御、移速 +30%、通用伤害/暴击各 +10%。
  - `BloodflareMask`：近战伤害/暴击 +10%、攻速 +18%。
  - `BloodflareHornedHelm`：远程伤害/暴击 +10%。
  - `BloodflareHornedMask`：魔法伤害/暴击 +10%、最大魔力 +100、蓝耗 -17%。
  - `BloodflareHelmet`：仆从栏 +3、召唤伤害/鞭速/鞭长各 +12%。
  - `BloodflareHelm`：盗贼伤害/暴击 +10%。
- 所有头部提供 4 秒岩浆免疫与液体自由移动；套装激活时开启细微残影与猩红再生。
- 配方覆盖三版：
  - 现代：`Bloodstone` 胸/腿/头 50/35/25、`BloodOrb` 20/15/10、
    `RuinousSoul` 4/3/2，秘银砧。
  - 经典 1.4.2.101 与 CalRD：`BloodstoneCore` 16/13/11、`RuinousSoul` 4/3/2，
    远古操纵机。
- 新增五个弹幕：
  - `BloodBomb`、`BloodBombExplosion`：2% 远程追加血弹与 250×250 范围爆炸。
  - `GhostlyBolt`：5% 魔法追加隐形幽灵魔弹。
  - `GhostlyMine`：召唤套装每 15 秒生成三枚 550 像素环绕地雷。
  - `BloodflareSoul`：套装键一次释放 16 枚追踪灵魂，单枚基础伤害 800。
- 套装效果：
  - 通用：红心/魔力星掉落各有 180 帧冷却；血月地表击杀 1/2 掉落当前版本血珠。
  - 近战：真近战命中回血；累计 15 次后 5 秒狂怒，近战伤害/暴击 +25%、接触伤害减半，
    冷却 30 秒。
  - 远程：2% 血液炸弹；套装键释放灵魂爆发，冷却 30 秒。
  - 法师：5% 幽灵魔弹；魔法暴击每 2 秒释放三枚火球。
  - 召唤：生命 ≥90% 时召唤伤害 +10%；≤50% 时 +20 防御与 +2 再生；每 15 秒生成环绕地雷。
  - 盗贼：生命 >80% 时 +30 防御与 +5 盗贼暴击；否则 +10% 盗贼伤害；
    潜行上限 +135；盗贼暴击 50% 回 1 HP。
- 当前验证：
  - 编译 0 警告、0 错误；290 个手写 C# 文件，空行数 0。
  - 14 张防具贴图和 4 张弹幕贴图与 Demutation 原件 SHA-256 全部一致。
  - 中英文 Hjson 均为 451 条路径，缺失、多馀与类型差异均为 0。
  - 隐式贴图 177/177 命中，资源路径 44/44 命中。
## 23. 2026-11-22 始源林海系列盔甲
- 文件放在 `Content/Items/Armors/Silva`，共 7 个物品类与 14 张物品/装备贴图：
  - `SilvaArmor`：44 防御、+80 生命、移速 +20%、通用伤害/暴击各 +18%。
  - `SilvaLeggings`：39 防御、移速 +45%、通用伤害/暴击各 +12%。
  - `SilvaHelm`：52 防御、近战伤害/暴击 +13%、攻速 +19%。
  - `SilvaHornedHelm`：36 防御、远程伤害/暴击 +13%。
  - `SilvaMaskedCap`：21 防御、魔法伤害/暴击 +13%、最大魔力 +100、蓝耗 ×0.81。
  - `SilvaHelmet`：13 防御、仆从栏 +5、召唤伤害/鞭速/鞭长各 +12%。
  - `SilvaMask`：30 防御、盗贼伤害/暴击 +13%、移速 +20%、最大潜行 +150。
- 三版本配方按 Demutation：
  - 现代：胸 90/12/4、腿 60/10/3、头 30/8/2（植物混融块/耀斑羽/至尊精神），
    全部额外消耗本工程铅芯，宇宙砧。
  - 经典 1.4.2.101：胸 10/10/10/12/16/16、腿 7/7/7/9/15/15、
    头 5/5/5/6/14/14（暗日碎片/耀斑羽/宇宙锭/暗影之魂/梦魇燃料/吸热能量），嘉登熔炉；
    只有胸甲消耗本工程铅芯。
  - CalRD：胸 10/10/10/12/3、腿 7/7/7/9/2、头 5/5/5/6/2
    （暗日碎片/耀斑羽/金锭/暗影之魂/至尊精神），嘉登熔炉；只有胸甲消耗本工程铅芯。
- 通用套装：战斗减益近全免疫、任意友方弹幕命中生成治疗叶球、跑速与加速度 +5%。
- 免死：1 HP 时开启 600 帧窗口；窗口内再次致命伤扣 100 最大生命，
  最大生命降至 400 时终止；死亡后全部恢复；网络状态由服务端广播。
- 近战：真近战 25% 五倍伤害；近战弹幕 25% 施加 20 帧始源林海迟滞；
  免死结束后接触伤害 ×0.8。
- 远程：持续远程攻速 +10%；免死窗口内远程最终伤害 ×1.4。
- 法师：免死窗口内魔法伤害 +60%；单穿透或即将消失的魔法弹触发 300 帧冷却的 96×96 爆裂。
- 召唤：套装召唤伤害 +75%；生成零仆从栏占用的远古叶棱晶，基础伤害 1500，
  每 25 帧向 1500 像素内目标发射三枚爆裂；免死结束后 +2 仆从栏与 +10% 召唤伤害。
- 盗贼：生命 >50% 时盗贼攻速 +10%；免死窗口内盗贼伤害 +40%。
- 新增 `LeadCore / 铅芯`，放在 `Accessories/Immunity`；三版本辐照史莱姆 1/10 掉落，
  替换原生同名掉落，装备后免疫当前版本 `Irradiated`。
- 新增 Buff：`SilvaRevival`、`SilvaHysteresis`、`SilvaCrystal`。
- 新增弹幕：`SilvaOrb`、`SilvaBurst`、`SilvaCrystal`、`SilvaCrystalExplosion`。
- 当前验证：
  - 编译 0 警告、0 错误；307 个手写 C# 文件，空行数 0。
  - 14 张始源林海防具贴图与 Demutation 原件 SHA-256 全部一致。
  - 中英文 Hjson 均为 479 条路径，缺失、多余与类型差异均为 0。
  - 隐式贴图 161/161 命中，显式贴图 24 个，抽象类 7 个按规则跳过。
## 24. 2026-11-22 弑神者系列盔甲
- 文件放在 `Content/Items/Armors/GodSlayer`，共 7 个物品类与 14 张物品/装备贴图：
  - `GodSlayerChestplate`：41 防御、60 金、+60 生命、移速与通用伤害/暴击各 +15%，
    反伤 +0.9，并启用 2% 完全闪避与动态低伤保护。
  - `GodSlayerLeggings`：35 防御、45 金、移速 +35%、通用伤害/暴击各 +11%。
  - `GodSlayerHelm`：48 防御、75 金、近战伤害/暴击 +14%、攻速 +20%。
  - `GodSlayerHelmet`：35 防御、远程伤害/暴击 +14%。
  - `GodSlayerVisage`：21 防御、魔法伤害/暴击 +14%、最大魔力 +100、蓝耗 ×0.83。
  - `GodSlayerHornedHelm`：12 防御、仆从栏 +3、召唤伤害/鞭速/鞭长各 +12%。
  - `GodSlayerMask`：29 防御、盗贼伤害/暴击 +14%、移速 +18%、潜行上限 160。
- 所有部件使用现代 `Cosmic Purple` 稀有度；三版本价格按 Demutation，头 75 金、胸 60 金、腿 45 金。
- 配方：
  - 现代：头宇宙锭×10 + 至尊精神×2，胸 ×20/×4，腿 ×15/×3，宇宙砧。
  - 经典 1.4.2.101：头宇宙锭×14 + 梦魇燃料×8 + 吸热能量×8，
    胸 23/11/11，腿 18/9/9，嘉登熔炉。
  - CalRD：头宇宙锭×14 + 至尊精神×1，胸 23/2，腿 18/2，嘉登熔炉。
- 通用套装：致命伤恢复 100 生命，45 秒冷却；冷却期间通用伤害 +10%。
- 近战：受击 >80 释放 8 枚 1500 基础伤害飞镖；命中每 60 帧生成八向挂载飞镖；
  80 及以下基础伤害压到 1；反伤提高。
- 远程：溢出 100% 的暴击率或 5% 固定概率触发再次暴击，最终为四倍暴击伤害；
  每 2.5 秒追加一枚破片弹，软上限 1500，炸出 4～6 枚次级破片。
- 法师：魔法命中每 2 帧生成追踪弑神光球，伤害 `(400 + 手持伤害/2)×5`；
  吸血目标生成 5～10 点治疗球；受击释放 1200 伤害、250×250 的弑神烈焰。
- 召唤：套装召唤伤害 +65%；召唤物/哨兵命中按伤害预算生成弑神幻影；
  召唤四节噬神机械蠕虫，基础伤害按召唤加成与仆从数量计算。
- 盗贼：满血时盗贼伤害/暴击/弹速各 +10%；受击 >80 额外 30 帧无敌。
- 八方向冲刺：速度 80，持续 25 帧，单次命中基础伤害 3000，附加 300 帧神谕狱火，
  45 秒冷却；支持开始与命中的多人同步。
- 新增 Buff：`GodSlayerCooldown`、`GodSlayerDashCooldown`、`Mechworm`。
- 新增弹幕：`GodSlayerDart`、`GodSlayerShrapnelRound`、`GodSlayerShrapnel`、
  `GodSlayerOrb`、`GodSlayerHealOrb`、`GodSlayerBlaze`、`GodSlayerPhantom`、
  `MechwormHead`、`MechwormBody`、`MechwormBody2`、`MechwormTail`。
- 当前验证：
  - 编译 0 警告、0 错误；332 个手写 C# 文件。
  - 中英文 Hjson 均为 516 条路径，缺失、多余与类型差异均为 0。
  - 隐式贴图 175/175 命中，显式贴图 24 个，抽象类 8 个按规则跳过。
## 25. 2026-11-22 古圣金源终阶套装
- 文件放在 `Content/Items/Armors/AuricTesla`，共 7 个物品类、15 张物品/装备/披风贴图：
  - `AuricTeslaBodyArmor`：48 防御、1 铂金 44 金、+100 生命、移速 +25%、
    通用伤害/暴击各 +22%，继承寒霜屏障、弑神闪避和动态低伤保护，并注册披风。
  - `AuricTeslaCuisses`：44 防御、1 铂金 8 金、移速 +50%、通用伤害/暴击各 +14%，提供飞毯。
  - `AuricTeslaHelm`：54 防御、1 铂金 80 金、近战伤害/暴击 +20%、攻速 +28%。
  - `AuricTeslaHoodedFacemask`：40 防御、远程伤害/暴击 +30%。
  - `AuricTeslaWireHemmedVisage`：24 防御、魔法伤害 +30%、魔法暴击 +20%、
    最大魔力 +100、蓝耗 ×0.8。
  - `AuricTeslaSpaceHelmet`：12 防御、仆从栏 +7、召唤伤害/鞭速/鞭长 +12%。
  - `AuricTeslaPlumedHelm`：34 防御、盗贼伤害/暴击 +20%、移速 +25%。
- 三版本终阶配方均真实消耗四套对应下位件：
  - 头部：龙蒿、血炎、始源林海、弑神者对应职业头 + 妄想护符。
  - 胸甲：四套胸甲 + 霜冻屏障。
  - 腿甲：四套护腿 + 飞毯。
  - 现代消耗金源锭 头/胸/腿 10/20/15，宇宙砧。
  - 经典 1.4.2.101 使用金源矿及梦魇燃料、吸热能量、幻影质、暗日碎片、生命锭、
    地狱施法者碎片、灾厄核心、银河奇点，嘉登熔炉。
  - CalRD 使用金源锭 10/18/14，嘉登熔炉。
- 五颗头共用静止增益：静止时逐步获得最多 20% 通用伤害与 10 通用暴击，并放大武器击退。
- 套装共通：棘刺 +3、岩浆免疫延长 240 帧、液体自由移动、血腥再生、岩浆中 +30 防御与再生。
- 近战：复合四套近战效果；仇恨 +1200；按当前生命比例提供最多 20% 近战伤害。
- 远程：复合四套远程效果；血炎血弹伤害倍率提高到 ×2.2。
- 法师：复合四套法师效果；血炎幽灵魔弹倍率提高到 ×4.2；龙蒿法弹回血效率减半。
- 召唤：复合四套召唤效果；额外召唤伤害 +120%、仆从栏 +1；
  四套召唤物均启用，并将古圣叶棱晶基础伤害提高到 3000。
- 盗贼：复合四套盗贼效果；最大潜行 160；生命 >50% 时盗贼暴击额外造成 25% 后续伤害。
- 终阶套装额外提供跑速与加速度 +10%，以及金源飞毯、移动拖影和角色染色。
- 当前验证：
  - 编译 0 警告、0 错误；341 个手写 C# 文件，空行数 0。
  - 中英文 Hjson 均为 535 条路径，缺失、多余与类型差异均为 0。
  - 新增 7 个物品贴图全部命中；全局隐式贴图与显式贴图检查无缺失，抽象类 9 个按规则跳过。
  - 15 张古圣金源防具/披风贴图与 Demutation 原件 SHA-256 全部一致。
## 26. 2026-11-22 全量稀有度、BUG 与多人审计
- 月后五阶防具统一映射已确认：
  - 龙蒿源 12 档 → `TurquoiseRarity`。
  - 血炎源 13 档 → `PureGreenRarity`。
  - 弑神者 → 现代 `CosmicPurpleRarity`。
  - 始源林海 → 现代 `CosmicPurpleRarity`。
  - 古圣金源源 20 档 → `BurnishedAuricRarity`。
- `RarityUtil` 补齐 14 档深蓝的标准购买价 2 铂金；所有新防具仍按源物品显式价格覆盖，
  不因档位价格改变 75/60/45 金或 1 铂金 44/8 金等具体售价。
- 常规物品与 Demutation 稀有度差异逐项复核后，保留 AGENTS 已记录的明确用户定制：
  代达罗斯纹章原版紫色、元素之箭袋/元素之握等 CosmicPurple、无暇粹魂晶与速射机枪
  `BurnishedAuricRarity`、灼辉金源之翼，以及血神核心系列指定档位。
- 英文旧名与现代后继只用于定位候选；必须同时核对获取时期、配方和物品强度。
  例如 `Purity → Radiance`、`ElysianTracers → Void Striders` 已有不同阶段或明确用户定制，
  不得仅凭 `[LegacyName]` 直接套用现代 rarity。
- 多人逻辑修正：
  - 仙人掌治疗珠、真菌治疗球改由服务端验证治疗，再广播 `PlayerLifeMana`。
  - 阴阳吸星石/涡流虹吸石的受击前治疗只由单机或服务端写入生命。
  - 龙蒿、血炎、始源林海、弑神者的命中生成逻辑统一限定弹幕主人客户端执行，
    避免远端客户端重复生成树叶、血弹、光球、飞镖和幻影。
- 热重载修正：
  - `DamageUtil.Unload` 清空三版盗贼反射类型、字段、方法与 Mod 引用。
  - 龙蒿与始源林海的外部 Buff ID 伪减益缓存会在卸载时清空。
  - 星辉环境反射绑定和其他灾厄兼容绑定均在卸载时清空。
- 保留的多人设计：治疗叶球/弑神治疗球只允许服务器结算；玩家造成的真实伤害、
  debuff 和冲刺命中仍由服务端权威结果同步到其他客户端。
- 本轮版本号保持 `0.1.2.6`。
## 27. 2026-11-22 弹幕目录整理
- `Content/Projectiles` 根目录只保留：
  - `CalamityRebirthGlobalProjectile.cs`：全局弹幕钩子，不属于具体弹幕。
  - `InvisibleProj.png`：多弹幕共用隐形贴图。
  - `TornadoProj.png`：`SandTornado` 显式引用的共用贴图，路径必须保持
    `CalamityRebirth/Content/Projectiles/TornadoProj`。
- 根目录最后六个实际弹幕已按用途迁移：
  - `Typeless`：`BloodBomb`、`BloodBombExplosion`、`BloodflareSoul`、`TarraEnergy`。
  - `Magic`：`GhostlyBolt`。
  - `Summon`：`GhostlyMine`。
- 对应贴图随类型迁移：
  - `BloodBomb.png`、`BloodBombExplosion.png`、`BloodflareSoul.png` 进入 `Typeless`。
  - `GhostlyMine.png` 进入 `Summon`。
- 所有命名空间、`using` 与本地化分类已同步，避免移动后类型解析或资源路径出错。
## 28. 2026-11-22 玩家结算类合并
- 原 12 个 `CalamityRebirthPlayer.*.cs` 分片已全部机械合并进：
  `Players/CalamityRebirthPlayer.cs`
- 合并前逐段校验 12 个分片的类正文均完整进入候选文件，编译后确认无成员缺失。
- 统一后的文件包含全部玩家状态、装备结算、套装逻辑、冲刺、网络消息与受击保护。
- `partial` 修饰符已移除，`Players` 目录现在仅保留一个 `CalamityRebirthPlayer*.cs` 文件。
- 当前版本号保持 `0.1.2.6`。
## 29. 2026-11-22 最终全量 BUG 与错误审计
- 最终构建：0 警告、0 错误；源码 C# 文件 329 个，空行 0。
- 修复防具本地化节点错误：14 件龙蒿、血炎、始源林海、弑神者与古圣金源头部的
  `DisplayName`、`Tooltip` 和 `SetBonus` 已从中英 Hjson 的 `Buffs` 节点迁回 `Items` 节点。
- 修复 `FungalClumpMinion` 的远端客户端重复生成治疗珠问题；治疗珠生成现在只由弹幕所属客户端触发，
  实际治疗仍由服务器验证并广播。
- 恢复 Drew 之翼飞行粒子对云瓶首跳的排除判断，避免普通云瓶跳跃错误触发翅膀尘埃。
- 清理 C# 注释中残余的参考工程、外部绘制类和来源归属措辞；兼容版本行为说明保留在功能性描述中。
- 中英文 Hjson 均为 759 条完整路径，重复键 0、路径差异 0；`Items` 的 170 个物品条目均包含 `DisplayName`。
- 199 个非抽象直接 `ModItem`、`ModProjectile`、`ModBuff` 类所隐式命中的贴图全部存在；
  15 条显式 `CalamityRebirth/...` 贴图路径全部存在；装备贴图后缀检查全部命中。
- 三版灾厄弱依赖的物品、制作站、Buff 名称已逐项核对；现代版使用 `LegacyName` 的少数旧名与
  经典版专有名称均保留对应分支检查。三版盗贼反射类型、字段和读取方法均存在。
- 所有兼容缓存均在 `Unload()` 清理；治疗、掉落、套装命中生成和远程冲刺消息未发现新的重复写入路径。
- 仍需进游戏回归：
  - 单机与双客户端下的治疗请求、血炎/始源林海/弑神者治疗珠和 Purity 治疗节拍。
  - 远端玩家的弑神者、盾牌冲刺表现，以及机械蠕虫四节链在重连、死亡和切套装后的同步。
  - 古圣叶棱晶在多名召唤玩家同时装备时的生成、伤害基线与切换头盔后的 3000 基础伤害更新。
  - 三版本最终古圣金源九件配方、稀有度颜色和价格在配方浏览器与多人客户端中的显示。
- 本轮未修改版本号，仍为 `0.1.2.6`。
## 30. 2026-11-25 魔影盔甲移植
- `Content/Items/Armors/Demonshade` 已加入通用魔影头盔、胸甲与护腿，三件防御均为 50，
  价格依次为 5、4、3 铂金，名称使用对应现代 `Hot Pink` 自定义色的橙红动态
  `DemonshadeRarity`。
- 魔影头盔提供通用伤害 +50%、通用暴击 +25%、近战攻速 +25%、仆从栏 +10、哨兵栏 +5；
  不提供通用攻击速度，也不读取或染色盗贼潜行。
- 魔影胸甲提供通用伤害 +40%、通用暴击 +20%、生命与魔力上限各 +300、反伤 100、
  远程省弹 50%、魔力消耗 ×0.5、鞭子攻速与范围各 +30%，以及静止暗影再生。
- 魔影护腿提供通用伤害 +30%、通用暴击 +15%，并把最终跑动速度与加速度各提高 50%。
- 三件配方分别消耗对应灾厄分支的原生 `ShadowspecBar` 40、50、45，在 `DraedonsForge`
  制作；现代、1.4.2.101 与 `CalRD` 均使用弱依赖分支。
- 套装额外提供通用伤害 +100%、常驻红魔、受击暗影束/恶魔镰刀、按 Y 的 3000 像素狂怒技能，
  以及最高优先级的魔影盾牌冲刺。狂怒持续 600 帧，提高玩家攻击输出并强化被标记敌怪。
- 红魔使用 `ProjectileID.UnholyTridentFriendly`（114）发射邪秽三叉戟，伤害类型覆盖为通用，
  并对同一 NPC 使用 10 帧本地命中冷却。
- `DemonshadeBurn / 魔影灼燃` 不再使用多档随机时长。所有魔影套直接攻击和友方弹幕命中统一施加
  300 帧，NPC 与 PvP 玩家均为 2500 HP/s。
- 魔影灼燃的视觉效果按现代 `VulnerabilityHex` 结构实现：NPC 与 PvP 玩家底部均持续紫色火簇，
  并共用向上漂移的黑芯紫色火花、少量紫焰尘与照明；PvP 火簇通过独立玩家绘制层输出。
- 魔影套可使用弑神者冲刺，颜色改为黑红，拥有独立 `DemonshadeDashCooldown` 15 秒冷却；
  冷却图标直接使用根目录 `1.png` 的副本。
- 魔影盾牌冲刺属于短促强化宇宙冲撞档：起手 31、过程上限 16.5、命中与爆炸均为 1400；
  高速阶段速度衰减 0.94、跑速以上阶段 0.74，使位移集中在约 20 帧内完成。
- 魔影盾冲的爆发环不再使用默认青色，外层改为黑红主火色、内层改为橙红亮核；
  拖尾、命中爆炸与宇宙爆炸尘同步使用魔影配色。
- 新增 `HatExtensionLayer` 与 `FrontArmOverShoulderpadLayer`，用于完整绘制魔影头盔兜帽/角
  和胸甲前臂；两者仅在客户端绘制，不参与服务端属性结算。
- 前臂绘制必须使用本工程独占接口 `IDrawFrontArmOverShoulderpad`，不得改回
  `IDrawArmOverShoulderpad`；后者与灾厄同名全局接口冲突，会使 tModLoader 编译出的胸甲
  硬绑定 `CalamityMod`，导致未启用现代灾厄时整个模组无法加载。
- 头部附加层必须使用本工程独占接口 `IHatExtensionDrawer`，不得改回 `IExtendedHat`；
  后者同样与灾厄全局接口冲突，并会把魔影头盔硬绑定到 `CalamityMod`。
- 现代版稀有度复核后修正：气之石浅红、花绽石与混沌石青柠、寒霜屏障浅红、
  斯塔提斯的祝福黄色、极乐之庇护绿松石。
- 2026-11-26 封装验证：源码 C# 文件 345 个、空行 0；`dotnet build` 为 0 警告、0 错误；
  中英文 Hjson 均为 555 条路径，缺失、多余与类型差异均为 0；`git diff --check` 未发现空白错误。
- 仍需进游戏回归：红魔在多人重连与死亡后的续存、狂怒网络请求、黑红冲刺远端表现、
  自定义兜帽/前臂层与两套冲刺的切换优先级。
- 本次封装提交不修改版本号，仍为 `0.1.2.6`。
## 31. 2026-11-30 龙魂秘药重新移植
- 新增 `DraconicElixir / 龙魂秘药`、`DraconicSurge / 龙之涌动` 与
  `DraconicSurgeCooldown / 龙魂冷却`；物品和增益贴图逐字节使用 Demutation 原件，
  冷却图标逐字节使用 CalRD 对应图标。
- 药水提供 18000 帧龙之涌动；本地玩家结算负责飞行时间 ×1.35、防御 +16，
  `CalamityRebirthGlobalItem.HorizontalWingSpeeds` 负责水平速度与加速度各 +15%。
- 不向灾厄玩家字段镜像本地龙之涌动，也不读取或清除灾厄原生龙之涌动与冷却。
  两套基础飞行、防御与速度效果按各自来源独立叠加，双方物品和冷却互不锁定。
- 本工程龙魂冷却只阻止再次饮用本工程龙魂秘药，并只清除冷却期间重新获得的本工程龙之涌动。
- 复活强化同时要求本工程 `auricSet` 与本工程龙之涌动；纯弑神者、始源林海或任意灾厄原生
  古圣金源套装都不能触发该回满效果。古圣金源内部仍保持弑神者优先、始源林海其次的顺序。
- 配方覆盖：
  - 现代：`YharonSoulFragment` + 瓶装水、太阳花、月光草、火焰花 @ 炼药桌。
  - 1.4.2.101 与 CalRD：`HellcasterFragment` + 同组花草 @ 炼药桌。
  - 三版本另保留瓶装水 + `BloodOrb`×50 + 对应龙魂碎片。
- 当前验证：`dotnet build` 为 0 警告、0 错误；手写 C# 326 个、空行 0；
  三张物品/增益/冷却贴图 SHA-256 均与对应原件一致；中英文 Hjson 均为 682 条结构路径且差异为 0。
- 仍需进游戏回归：单机与多人下的回满治疗/冷却同步、两套复苏优先级、
  三版本配方、与灾厄原生龙魂秘药同时存在时的独立叠加，以及外部古圣金源套装不会获得回满强化。
- Tooltip 已明确说明基础效果独立叠加、复活强化仅对本模组古圣金源套装生效。
- 本次不修改版本号，仍为 `0.1.2.7`。
## 32. 2026-11-30 0.1.2.8 版本与说明同步
- 构建版本号提升为 `0.1.2.8`。
- `README.md`、`description.txt` 与 `description_workshop.txt` 的当前版本同步为 `0.1.2.8`。
- 创意工坊说明在药水概览中明确包含龙魂秘药；README 增加龙魂秘药、龙之涌动与
  本地龙魂冷却的独立叠加说明。
- 本次仅更新版本号和说明文件，不修改 C#、贴图、本地化条目或游戏内容。
## 33. 2026-12-01 鸿蒙方舟与禅心剑回归
- 武器实机回归尚在进行，构建版本号保持 `0.1.2.8`；全部回归完成后再统一决定是否升版。
- 恢复鸿蒙方舟完整近战链 8 件、禅心剑及两类武器的全部专属源码和二进制资产。
- 恢复 `ShadowflameII`、`AtaraxiaParticles`、禅心剑首次命中音效与玩家侧掉血/粒子结算。
- 继续保留 `GodSlayerDashParticles` 的独立实现，避免冲刺表现重新依赖武器粒子系统。
- 当前验证：`dotnet build` 为 0 警告、0 错误；手写 C# 349 个、空行 0；
  中英文 Hjson 均为 792 条结构路径且差异为 0；`git diff --check` 未发现空白错误。
- 仍需进游戏回归：
  - 三版本下两条链的全部配方、材料数量与制作站。
  - 鸿蒙方舟光束颜色、四枚满伤害群星、环境/四柱/星陨减益与月亮事件增益。
  - 禅心剑主弹、双侧弹、六向针叶弹、两级爆炸、暗影焰、花瓣粒子与首次命中音效。
  - 单机、多人与 PvP 下的弹幕归属、伤害递减、粒子上限和音效触发次数。
## 34. 2026-12-01 北辰鹦哥鱼混合口径移植
- 战斗机制采用 1.3：50 远程伤害、21 帧使用时间、15 弹速、2.25 击退；
  极星弹命中为有效敌人累计一层，10 层分裂、20 层追踪爆炸。
- 极星强化持续刷新 180 帧，持有武器时提供 +2 防御与 +1% 伤害减免；
  切换手持物品或增益结束时清空全部层数。
- 非战斗要素采用现代 2.2.2：36×34 现代贴图、粉色稀有度、20 金价格、
  `IsRangedSpecialistWeapon`、现代 `PolarisShot` 专用音效和单次研究解锁。
- 极星弹与分裂弹使用 1.3 的 6×10 激光纹理；极星强化图标使用 1.3 图标。
- 星辉水域继续只从现代传奇渔获中替换原生同名物品；没有原生同名结果时保留 1.3 的 3% 兜底。
- 当前验证：`dotnet build` 为 0 警告、0 错误；手写 C# 355 个、空行 0；
  中英文 Hjson 均为 800 条结构路径且差异为 0；4 张/份二进制资源与指定来源逐字节一致。
- 仍需进游戏回归：
  - 普通、10 层分裂、20 层追踪爆炸三种射击档位与 1.25 倍分裂弹伤害。
  - 极星强化 180 帧刷新、+2 防御、+1% 减伤，以及切武器和增益过期的清层。
  - 现代、1.4.2.101、CalRD 下星辉水域渔获替换与 3% 兜底。
  - 多人下的增益同步、分裂弹归属、追踪爆炸范围和音效次数。
## 35. 2026-12-01 绝学法杖经典链移植
- `Fabstaff / 绝学法杖` 采用经典 1.4.2.101 的战斗链，用户指定基础伤害为 999；
  保留 50 魔力、20 帧使用时间、5 击退、6 弹速、红色稀有度、五铂金售价和 Item60 音效。
- 名称颜色使用经典绝学法杖的彩虹紫色动态覆盖；法杖贴图为经典 84×84 原件。
- `FabRay` 使用 8×8 判定、20 穿透、100 次额外更新和 600 帧寿命；
  每九次更新生成一个速度为母弹 35% 的 `FabOrb`，并持续生成 Bone Torch 粉色尘埃。
- `FabOrb` 使用 14×14 隐形判定和 300 帧寿命；速度以二为上限缓慢收敛，
  在三百像素内扫描至多二十个有视线敌人，并每约二十五帧向随机目标发射完整伤害追踪弹。
- `FabBolt` 使用 4×4 判定、100 次额外更新和 90 帧寿命，以 Bone Torch 尘埃形成轨迹。
- 配方仅注册到 `CalamityModClassicPreTrailer` 与 `CalRD`：
  彩虹魔杖 + 幻影质×100 + 幻影锭×50 @ 嘉登熔炉；现代 2.2.2 的重做版 Sylvestaff 不混入本实现。
- 持握偏移为 `(-5, 0)`，让法杖相对默认位置向左移动五像素。
- 当前验证：`dotnet build` 为 0 警告、0 错误；手写 C# 361 个、空行 0；
  中英文 Hjson 可严格解析且结构差异为 0；经典法杖贴图与指定原件 SHA-256 一致。
- 仍需进游戏回归：
  - 999 面板下主射线、法球和追踪弹的伤害继承。
  - 100 次额外更新在低性能与多人环境中的粒子和命中负载。
  - 主射线二十次穿透反弹，以及法球的视线筛选和随机目标选择。
  - 两个经典分支的彩虹魔杖前置、材料数量、嘉登熔炉制作条件与持握偏移。
- 三版本配方审计：
  - CalRD 直接弱依赖物品 29/29、工作站 1/1 均存在；CalRD 配方分支共覆盖 89 个物品类。
  - 经典 1.4.2.101 直接弱依赖物品 28/28、工作站 1/1 均存在。
  - 现代 2.2.2 直接弱依赖物品 23/23、工作站 2/2 均存在。
  - 已修正欧米茄环境之刃两个经典分支的灾厄核心数量：由错误的 3 个改回原配方 1 个；
    生命锭、银河奇点各 3 与夜明锭 5 保持不变。
## 36. 2026-12-01 0.1.3.0 版本与说明同步
- 构建版本号提升为 `0.1.3.0`。
- `README.md`、`description.txt`、`description_workshop.txt` 与工程记忆的当前版本同步为 `0.1.3.0`。
- 当前点名武器范围固定为：鸿蒙方舟完整近战链、禅心剑、北辰鹦哥鱼、绝学法杖、速射机枪与 P90。
- 中英文说明同步加入绝学法杖，并明确其采用经典反弹光束、减速法球、追踪弹链与 999 基础伤害。
- 已从公开说明、代码、本地化、音效与资源中完全移除以太流光炮和纳米净化者，不再将其列入当前内容。
- 本次仅进行版本号和说明同步，不改变武器、饰品、药水、配方或本地化游戏数据。
## 37. 2026-12-07 破灭魔王剑完整链
- 按用户指定，完整移植破灭魔王剑链的 `CalamityDemutation` 战斗、配方与掉落结构：
  灾变阔剑、刃冠誓约剑、旧主誓约剑、禁忌誓言之刃、崇高誓言之刃、灾厄之刃与破灭魔王剑。
- 七件物品均恢复原贴图；专属弹幕包括灾变火花、鲜血镰刀、誓约火焰、崇高誓约飞刃、
  银河爆弹、誓约镰刀与恶魔叉。
- 伤害修正为刃冠誓约剑 36、旧主誓约剑 144、禁忌誓言之刃 110、崇高誓言之刃 150、
  破灭魔王剑 520；破灭魔王剑保留 14 帧挥砍、三把±8°誓约镰刀，以及下方三组、
  每组三把的恶魔叉阵。直接近战命中追加 4 倍裸面板伤害。
  禁忌誓言之刃与崇高誓言之刃各追加 2 倍武器伤害。
- 灾厄之刃每次挥砍发射一枚银河爆弹，并从上方召唤四组、每组三枚半伤害星界弹幕。
- 经济数据按现代灾厄口径修正：
  - 灾变阔剑：淡紫、35 金；刃冠誓约剑与旧主誓约剑：橙色、5 金。
  - 禁忌誓言之刃：粉色、20 金；崇高誓言之刃：黄色、60 金。
  - 灾厄之刃：紫色、1 铂金 20 金；破灭魔王剑：`CosmicPurpleRarity`、2 铂金。
- 刃冠誓约剑恢复恶魔普通 1/25、专家/大师 1/20 掉落；
  旧主誓约剑恢复骨蛇头普通 1/25、专家/大师 1/20 掉落。
- 链路配方继续使用本工程七件物品，并分别保留灾厄之刃与破灭魔王剑的现代、
  经典 1.4.2.101 和 CalRD 弱依赖分支。
- 多人/PvP 修正：
  - 追加伤害合并进主命中的 `FlatBonusDamage` / `SourceDamage.Flat`，
    不再二次调用 `StrikeNPC`，也不再清零 PvP 目标的无敌计时。
  - 所有弹幕改为以实际发射玩家的 `whoAmI` 作为归属，避免多人下被记到房主。
  - 银河爆弹明确为近战伤害类型；PvP 暗影焰统一使用本工程可结算的 `ShadowflameII`。
  - 灾变火花、诅咒火焰、鲜血镰刀、誓约镰刀与恶魔叉均补齐 PvP 减益路径。
- 当前验证：`dotnet build` 为 0 警告、0 错误；新增 14 个手写 C# 文件且空行数 0；
  两版 Hjson 均可解析且结构路径完全一致；七张物品贴图与五张弹幕贴图均命中。
- 仍需进游戏回归：
  - 单机、服务器与客户端下三把誓约镰刀和九把恶魔叉的归属、数量与伤害。
  - PvP 下 2 倍/4 倍追加伤害只结算一次，且不会破坏目标原有无敌帧。
  - 银河爆弹高次数额外更新下的四帧爆炸、追踪切换与三轮颜色分支。
  - 恶魔与骨蛇头的本地武器掉落，以及三版本破灭魔王剑配方和工作站。
## 38. 2026-12-10 0.1.3.1 饰品补丁
- 构建版本号与当前说明同步为 `0.1.3.1`。
- `归一心元石`采用16节点动态进度；`幻灭心元石`固定使用最高档面板，两者双向互斥。
- 两者均不再提供最大魔力加成，也不对 `statManaMax2` 做百分比运算；魔力再生与魔力消耗削减保留。
- `幻灭心元石`等级上限25，使用怒气模式实际命中伤害累计；升级仅显示战斗文本，不播放音效或生成光柱/粒子。
- `灼辉金源之翼`移除原 `+8%` 近战攻速，保留通用伤害、暴击、减伤与飞行能力。
- `血神核心`移除原 `+12%` 近战攻速，保留其余面板、阈值增伤、接触减伤与灵魂虹吸光环。
- 公开说明统一为：唯一终局盔甲是魔影；龙蒿、血炎、始源林海、弑神者与古圣金源属于阶段进阶盔甲。
## 39. 2026-12-11 掠夺者遗产套 Beta 1.12 移植
- 按用户明确指定的 `CalamityInheritance Beta 1.12` 移植 Reaver Legacy 七件套：
  战盔、面具、面罩、召唤头盔、盗贼头饰、鳞甲与护胫，全部位于
  `Content/Items/Armors/Reaver`。
- 五顶头部保留原版数据：战盔 12 防御、面具 5、面罩 13、召唤头盔 7、盗贼头饰 10；
  胸甲 19、护胫 14。全部提供液体穿行，胸腿合计提供通用伤害、暴击、生命与移速。
- 战士套提供 33% 荆棘；近战弹幕命中生成 40% 伤害、上限 30 的掠夺者爆炸，10 帧冷却；
  受伤获得 180 帧掠夺者之怒，提供 10% 近战伤害、10% 近战攻速与 10 防御。
- 法师套让魔法命中刷新 180 帧掠夺者之力，并以 90 帧冷却释放十六枚径向孢子；
  单枚伤害为 `DamageSoftCap(15 + 弹幕伤害×15%, 30)`，并施加 120 帧中毒。
  Beta 1.12 的掠夺者之力使用 `manaCost *= 0.80`，即 20% 减耗。
- 射手套每 150 帧蓄能一次，下一次非引导远程射击追加三枚 70% 伤害的追踪火箭。
  召唤套让鞭子攻速和范围再各提高 60%/50%，并生成不占仆从栏的掠夺者宝珠；
  宝珠发射绿色召唤光束并每 50 帧释放 6～7 枚孢子。
- 盗贼套最大潜行值 +115，并让每枚盗贼弹幕每 60 帧生成一枚以 60 基础伤害结算的追踪裂片。
  NPC 与 PvP 均接入爆炸、孢子与中毒路径。
- 经济数据严格采用 Beta 1.12：七件均为 Lime 稀有度、48 金购买价、研究解锁 1 次。
- 三版配方均为秘银砧：
  现代使用 `PerennialBar`，1.4.2.101 与 CalRD 使用原生 `DraedonBar`；
  三版均使用原生 `EssenceofEleum` 与丛林孢子。
  材料数量：战盔/盗贼头饰 8/8/2，法师/射手/胸甲 10/8/2，
  召唤头盔/护胫 5/4/1。
- 当前验证：纯编译与普通增量构建均为 0 警告、0 错误；401 个手写 C# 文件空行 0；
  中英文 Hjson 均为 650 条路径且差异 0；26 份物品、Buff 和弹幕资源与 Beta 1.12 原件
  SHA-256 全部一致。
- 全量 `Rebuild` 的 tMod 打包阶段曾因外部锁无法写入 `CalamityRebirth.tmod` 而中止，
  代码编译目标已单独通过；未结束用户进程。
- 仍需进游戏回归：
  - 五职业套装的实际配方显示、制作站与三版材料分支。
  - 战士爆炸冷却、法师孢子生成节拍、射手 2.5 秒蓄能和三枚火箭追踪。
  - 召唤宝珠跟随、50 帧攻击节拍、增益图标与不占仆从栏行为。
  - 盗贼裂片生成频率、潜行上限和三版盗贼伤害倍率。
  - 单机、服务器、客户端与 PvP 下的弹幕归属、冷却同步和粒子负载。
## 40. 2026-12-11 克希洛克 1.2 套装移植
- 按用户明确指定的 `CalamityModClassic 1.2` 移植 `Xeroc Mask / Plate Mail / Cuisses`，
  位于 `Content/Items/Armors/Xeroc`。
- 基础面板保持 1.2：面具 20 防御、胸甲 27、护胫 24，总防御 71。
  面具提供四职业伤害与暴击各 10%、召唤伤害 10%、+3 仆从栏，
  并免疫岩浆、着火、诅咒、诅咒狱火和冰冻；胸甲提供 +150 生命、+80 魔力、+12% 移速；
  护胫提供四职业暴击 +7% 与 +20% 移速。
- 套装按生命比例使用单一最高档：60%～80% 为每档职业伤害/暴击/召唤伤害/近战攻速 +5%、
  耗魔 ×0.95；40%～60% 为 +10%／×0.90；20%～40% 为 +20%／×0.80；
  ≤20% 改为四职业与召唤伤害、四职业暴击 -5%，并获得 30% 减伤、耗魔 ×0.60 与近战攻速 +25%。
- 生命 ≤50% 持续刷新原版 Wrath 与 Rage；受到伤害获得 240 帧 Xeroc Rage 与 Xeroc Wrath。
  Xeroc Rage 提高五职业伤害 10%；Xeroc Wrath 提高四职业暴击 10%。
- 五职业命中均接入 1.2 宇宙特效：
  魔法生成半伤害追踪法球，并以 `(2% - 命中数×1%)` 生成最伤队友治疗球；
  近战生成固定 60 伤害爆炸；远程生成固定 60 伤害宇宙火；
  盗贼生成同伤害追踪星光；召唤生成半伤害追踪宇宙泡。
- 六个专属弹幕为 `XerocStar / XerocOrb / XerocBubble / XerocFire / XerocBlast / XerocHealOrb`，
  追踪弹幕在 400 像素内寻找有视线敌人；火焰类命中均施加原版着火与诅咒狱火。
- 经济严格采用 1.2：三件均为青色稀有度；
  面具 50 金、胸甲 42 金 50 银、护胫 37 金 50 银；研究解锁 1 次。
- 三版配方均为远古操纵机、9／15／11 枚融合材料：
  现代使用 `MeldConstruct`，1.4.2.101 与 CalRD 使用原生 `MeldiateBar`。
- 当前验证：普通构建 0 警告、0 错误；411 个手写 C# 文件空行 0；
  中英文 Hjson 均为 680 条路径且差异 0；16 份盔甲、Buff 与弹幕资源 SHA-256 全部一致。
- 仍需进游戏回归：
  - 四段低血切换在边界生命值上的精确覆盖与耗魔/减伤叠加。
  - 五职业弹幕生成、400 像素追踪、双火焰减益和治疗球多人路径。
  - 三版融合材料、远古操纵机配方与青色稀有度显示。
## 41. 2026-12-11 Utilities 职责重命名与 ProjUtil 汇总
- `Content/Items/Armors/ReaverLegacy` 已改名为 `Content/Items/Armors/Reaver`；
- 该目录全部文件名、类名、命名空间和本地化键中的 `Revamped` 已删除。
- `Content/Projectiles/Summon/ElementalMinionUtil.cs`、
  `Content/Projectiles/Summon/MechwormSegmentUtil.cs` 与
  `Content/Projectiles/Xeroc/XerocProjectileUtil.cs` 已删除，功能统一并入
  `Utilities/ProjUtil.cs` 的独立静态类 `ProjUtil`。
- `ProjUtil` 现同时承载弹幕碰撞、残影、光束、追踪、通用落点、元素仆从索敌/悬停/动画/
  命中冷却和机械蠕虫节段跟随。
- `Utilities/RogueUtil.cs` 已改名为 `Utilities/DamageUtil.cs`，类型改为独立静态类
  `DamageUtil`，所有盗贼、潜行和伤害适配调用已同步。
- `Utilities/ShatteredCommunityRageUtil.cs` 已改名为 `Utilities/SystemUtil.cs`，
  类型改为 `SystemUtil`，所有碎心怒气系统调用已同步。
- 当前验证：普通构建 0 警告、0 错误；411 个手写 C# 文件空行 0；
  工程中不再存在 `ProjectileUtil`、`RogueUtil`、`ShatteredCommunityRageUtil`
  或三个内容专用 Util 文件。
## 42. 2026-12-11 会话封装
- 本轮完成并封装以下状态：
  - `CalamityInheritance Beta 1.12` 掠夺者五职业七件套及全部专属弹幕、Buff 与资源。
  - `CalamityModClassic 1.2` 克希洛克三件套、低血四阶段、五职业宇宙弹幕与治疗球。
  - 掠夺者目录、类名、贴图路径和本地化键全部去除 `Legacy / Revamped` 临时标记。
  - 内容专用弹幕工具并入 `ProjUtil`；`DamageUtil` 与 `SystemUtil` 完成职责重命名。
- 最终校验：
  - 普通构建与纯编译目标均为 0 警告、0 错误。
  - 411 个手写 C# 文件，空行 0。
  - 中英文 Hjson 均为 680 条结构路径，差异 0。
  - 掠夺者 26 份与克希洛克 16 份二进制资源均和指定原件 SHA-256 一致。
  - 全工程不再存在旧工具文件名、旧类型名或失效调用点。
- 构建版本号保持 `0.1.3.2`；本次封装记忆不擅自升版。
- 当前改动尚未提交，后续发布前仍需完成对应套装的游戏内单机、多人与三版本回归。
## 43. 2026-12-12 蓝色欧米茄套装移植
- 按用户点名完整移植 `蓝色欧米茄套装`，来源为 `CalamityDemutation`：
  - `Content/Items/Armors/OmegaBlue`：头盔、胸甲与护腿三件，全部 18×18 判定；
    6 张物品/装备贴图与原件 SHA-256 一致。
  - `Content/Projectiles/Typeless/OmegaBlueTentacle`：套装维持的触手，
    头部与 5 段身体共 6 张贴图与原件 SHA-256 一致。
- 单件面板：
  - 头盔 19 防御：液体自由移动、通用伤害 +12%、通用暴击 +8、最大仆从 +2。
  - 胸甲 28 防御：通用伤害 +18%、通用暴击 +16、近战攻速 +18%；
    远程武器 25% 概率不消耗弹药；任意直接攻击施加深海重压；完全禁止正面生命再生。
  - 护腿 22 防御：通用伤害 +16%、通用暴击 +12、移速 +30%。
- 套装：护甲穿透 +50；通用伤害与暴击各 +10%；维持 6 条 1500 基础伤害触手，
  环绕半径 50 像素、扑击索敌 600 像素，命中生成原版治疗光球并按 `lifeSteal` 预算结算吸血。
- 深渊疯狂：默认 Y 键，30 秒冷却、持续 5 秒；期间套装增伤与暴击翻倍，
  触手索敌扩大到 900 像素、攻击必定暴击（PvP 改为最终伤害 ×2），并追加狂乱位移与净化粉拖尾。
  冷却只在完整穿着套装时递减，死亡时清零；冷却归零帧散发提示粒子。
- 深海重压按加载版本分发：现代 `HadopelagicPressure`，1.4.2.101 与 CalRD 使用原生 `CrushDepth`，
  三者均为 240 帧；NPC、物品直击、友方弹幕与 PvP 路径共用同一套分发。
- 经济口径按本工程月后档位映射：源 13 档荧光绿 → `PureGreenRarity`；
  三件购买价按源显式价值换算为 1 铂金 75 金、1 铂金 90 金、1 铂金 76 金 25 银。
- 配方覆盖三版本，均在原版远古操纵机制作：
  - 现代：`ReaperTooth/DepthCells/RuinousSoul`，头 3/15/1、胸 5/25/3、腿 4/20/2。
  - 1.4.2.101 与 CalRD：`ReaperTooth/Lumenite/Tenebris/RuinousSoul`，
    头 11/5/5/2、胸 16/8/8/4、腿 13/6/6/3。
  - CalRD 四项材料均已在其参考源码中确认存在，配方分支不是空注册。
- 新增快捷键 `OmegaBlue`（默认 Y），并在中英文本地化补齐三件物品、套装说明、触手与技能名。
- 当前验证：纯编译与普通构建均为 0 警告、0 错误；416 个手写 C# 文件空行 0；
  中英文 Hjson 递归结构完全一致（双方 948 个节点路径，差异 0）；
  隐式贴图 257 个类全部命中，抽象类 14 个按规则跳过；显式资源路径 44/44 命中。
- 仍需进游戏回归：
  - 三版本配方显示、远古操纵机与材料数量。
  - 触手补生成、序号环绕角度、600/900 像素索敌与吸血预算在单机/多人下的表现。
  - 深渊疯狂 30 秒冷却、5 秒窗口、Y 键重绑定显示与死亡清零。
  - 现代/经典/CalRD 三种深海重压的时长、PvP 路径与专家模式延长。
  - 胸甲禁再生与生命光球、直接治疗、套装回复之间的交互。
## 44. 2026-12-12 会话封装
- 本轮完成并封装：
  - `蓝色欧米茄套装`三件套与六条触手，按 `CalamityDemutation` 完整行为移植。
  - 三版本配方、PvP 与 NPC 共用的深海重压分发、25% 省弹、禁止正面生命再生、
    深渊疯狂 30 秒冷却与 5 秒爆发窗口、Y 键与死亡清零。
  - 中英文物品、套装说明、触手与快捷键名全部补齐。
- 最终校验：
  - 纯编译与完整构建均为 0 警告、0 错误。
  - 416 个手写 C# 文件，空行 0。
  - 中英文 Hjson 递归结构完全一致（双方 948 个节点路径，差异 0）。
  - 蓝色欧米茄 12 份二进制资源与指定原件 SHA-256 一致。
  - 隐式贴图 257 个类全部命中，抽象类 14 个按规则跳过；显式资源路径 44/44 命中。
- 构建版本号保持 `0.1.3.2`；本次封装记忆不擅自升版。
- 当前工作区仍未提交，且包含上一轮掠夺者/克希洛克封装留下的未提交改动；
  发布前应统一检查 `git status -sb`、编译结果与本地化结构。
- 新会话优先做游戏内回归：
  1. 三版本蓝色欧米茄配方、远古操纵机与材料数量。
  2. 六条触手的序号环绕、补生成、瞬间扑击、600/900 像素索敌与吸血预算。
  3. 深渊疯狂冷却/窗口、Y 键重绑定显示、死亡清零与多人表现。
  4. 现代 `HadopelagicPressure`、1.4.2.101/CalRD `CrushDepth` 的 240 帧时长与 PvP 路径。
  5. 胸甲禁再生与治疗光球、生命药水、套装回复之间的交互。
- 用户尚未点名下一件移植内容；新会话先等待指令，不自行扩大范围。
## 45. 2026-12-12 鬼妖村正待定混合方案与获取核查
- 本节保留正式移植前的方案与获取核查；最终实现结果见第 46 节。
- 用户初步指定方向：采用大修的待机持握与挥舞动作，搭配遗产 `MurasamaNeweffect` 的刀刃斩击效果。
- 大修持握主体可精简为独立持握控制器：待机时刀鞘位于玩家稳定中心附近并斜抱，
  前臂与后臂约 `70°/110°`；攻击时根据鼠标方向改变刀身和手臂角度，退出攻击后平滑回到怀抱姿势。
- 遗产 `MurasamaNeweffect` 的斩击为 14 帧、每 3 帧推进一帧，主要命中帧为 `10/0/6`；
  应保留其三段挥砍节拍、刀光音效、命中音效、火花和尘埃表现。
- 混合时只能由持握弹幕控制 `heldProj`、`itemRotation`、玩家朝向和双臂合成姿势；
  斩击弹幕只负责刀光、命中窗口、伤害与命中特效，避免两套弹幕互相覆盖朝向和手臂。
- 不应整套照搬大修的升龙、下砸、终结技、阶段成长、Boss 特攻倍率、充能 UI 和外部配置；
  本方案只需要其持握姿态与基础挥舞动作。
- `MurasamaSlashnew1.png` 的 SHA-256 与灾厄 2.1 原生 `MurasamaSlash.png` 完全一致，
  大修也直接引用灾厄原生同名斩击贴图；两套刀光视觉高度同源，差异重点在帧节拍、判定、
  音效与粒子组合，而不是完全不同的贴图。
- 遗产参考获取方式：
  - 默认开启自定义微光转化时，原生 `Murasama` 微光转化为 `MurasamaNeweffect`，
    再继续转化为 `Murasamaold`。
  - 击败犽戎后，遗产的灾厄城镇 NPC 商店以 5 铂金出售 `MurasamaNeweffect`。
  - 关闭自定义微光转化时，可直接用原生 `Murasama` 或 `Murasamaold` 一对一制作，
    不需要制作站。
- `ReferenceMod` 原生村正获取方式：
  - 现代 1.4.4 与 CalRD 1.4.5.7 没有配方、掉落或商店入口，只在世界生成阶段由
    `FillHellLaboratoryChest` 放入地狱实验室首个特殊宝箱，与地狱嘉登日志和加密原理图同箱；
    `hasPlacedMurasama` 保证每个地狱实验室只放一把。
  - 经典 1.4.2.101 同样没有配方或掉落入口，而是在特殊神龛生成阶段以
    `genSwordHut` 保证生成一次地狱石砖剑龛，再由 `SpecialChest(8)` 把村正写入埋藏宝箱。
  - 三个版本都可较早取得物品，但使用门槛不同：现代要求击败神明吞噬者；
    经典 1.4.2.101 与 CalRD 要求击败犽戎，并保留 Jetstream Sam/Samuel Rodrigues 名称例外。
- 大修参考获取方式：原生 `Murasama` 位于地狱实验室结构；大修另以村正模具建立
  Muramasa/Katana 到原生村正的额外制作链。该模具链与本次动画混合无关，暂不考虑恢复。
- 本项目最低成本获取方案：使用原生 `Murasama` 一对一制作，并挂接击败犽戎条件；
  现有 `CalamityCompatUtil.IsYharonDowned()` 已覆盖现代、1.4.2.101 与 CalRD，
  原生村正也可通过三版本弱依赖查找。无需新增材料、Boss 掉落或城镇 NPC。
- 不复制 `ReferenceMod` 的结构生成入口：本工程不能稳定改写已存在的原生结构，
  也没有必要重新生成村正宝箱；直接消费对应灾厄分支已有的原生村正更可靠。
- 原世界生成可行性：
  - 新世界忠实重建可以做，但现代 1.4.4 与 CalRD 1.4.5.7 需要连同
    `Arsenal_Lab_Underworld.csch`、自定义原理图读取/放置逻辑、实验室内全部方块、墙体、
    家具与世界生成顺序一起恢复；若灾厄本身仍加载，还会出现重复生成或抢占结构的问题。
  - 经典 1.4.2.101 的剑龛只使用地狱石砖、地狱石与埋藏宝箱，单独复刻成本明显低得多。
  - 已生成世界不能安全重跑原世界生成；只能在 `PostWorldGen` 或 `OnWorldLoad` 中扫描现有宝箱，
    向尚未被拿走的原生村正宝箱注入或替换一次物品。已经清空的原宝箱无法自动恢复。
  - 推荐实现为幂等的宝箱扫描：新世界在 `PostWorldGen`、旧世界在服务器/单机 `OnWorldLoad`
    处理，并保留一对一配方作为玩家已经取走原村正时的兜底；不复制整座 Hell Lab。
- “只新增、不替换原生物品”同样可行：
  - 村正可由宝箱扫描找到原生 `Murasama` 后，在同一个宝箱的空槽新增本工程版本，
    原生村正保持原样；Hell Lab 首箱与经典剑龛都只有少量物品，容量足够。
  - 射水鱼当前实现是把深渊宝箱中的原生射水鱼替换为本工程版本；改为只新增时，
    应保留原生射水鱼，并在每个命中的深渊宝箱空槽追加一把本工程射水鱼。
  - 新增方案不能以“箱内没有本工程物品”作为是否处理过的判断，否则玩家取走本工程物品后，
    重载世界会再次生成。需要在世界存档中保存“已完成扫描/已注入宝箱”的状态，
    或至少保存一次性完成的全局标记。
  - 世界存档状态优先由本工程 `ModSystem` 的 `SaveWorldData/LoadWorldData` 承载；
    当前工程尚未实现世界级存档系统，后续需要新增。多人仍应只在服务器端修改宝箱，
    客户端依赖服务器同步。
  - 已经取走原生物品的旧世界无法从空气恢复注入；这种情形需要一对一配方或商店兜底。
  - 射水鱼还存在于钓鱼和硫海匣来源；宝箱追加规则不会自动覆盖这些后生成来源，
    若要覆盖全部获取路径，需要另接钓鱼/匣子开启逻辑，工作量高于只处理世界宝箱。
- 不建议直接覆盖三版本原生 `Murasama` 的全局微光映射；改为本工程显式配方，
  可避免与其他转换模组竞争，也便于三版本分别注册和显示条件。
- 待正式移植前仍需用户明确：
  - 大修与遗产各自的目标版本。
  - 获取采用犽戎后一对一配方，还是微光转化。
  - 是否保留遗产商店购买作为备用获取。
  - 是否移植 Sam/Samuel Rodrigues 名称解锁彩蛋。
## 46. 2026-12-12 鬼妖村正 Revamped 混合移植
- 用户指定组合：持握与基础挥舞采用 `CalamityOverhaul 0.4.0.3.5`，
  斩击采用 `CalamityInheritance Beta 1.12` 的 `MurasamaNeweffect`；
  用户允许大修在 0.4.0.1.3 与 0.4.0.3.5 之间选择，本次采用较新的 0.4.0.3.5。
- 物品 `Content/Items/Weapons/Melee/MurasamaNewEffect.cs`：
  - 面板 56×134，基础伤害 `20001`，真实近战无攻速缩放职业，使用时间 5、
    动画时间 25、击退 6.5、弹速 24、持续引导，额外暴击 +30%。
  - 按用户要求改为击败神明吞噬者后可使用，并保留
    `Jetstream Sam` 与 `Samuel Rodrigues` 名称例外。
  - 未解锁显示入鞘贴图，解锁后显示十三帧刀身与辉光动画。
- 弹幕已改名并独立：
  - `MurasamaRebirthHeld`：零伤害持握控制器，待机刀身约 70°，
    前臂/后臂约 70°/110°；攻击刀身约 110°，前臂 60°、
    后臂以 45° 周期正弦摆动。正反重力、左右翻转与行走摆动均已接入。
  - `MurasamaRebirthSlash`：十四帧斩击，每 3 帧推进一帧，
    `10/0/6` 三帧开启伤害，基础命中框 216 像素，三拍分别扩张 100/100/130 像素，
    六帧静态 NPC 免疫并使用真实近战无攻速缩放伤害。
- 待机时持握控制器占用 `heldProj` 并驱动刀鞘和双臂；斩击存活后改由斩击弹幕接管
  `heldProj`、`itemRotation`、`itemTime` 和 `itemAnimation`，与 0.4.0.3.5 的分权结构一致。
- 命中表现完整落地：
  - 四种村正音效已本地化为 `Sounds/Item/Murasama*.ogg`。
  - 新增村正专用 `MurasamaParticles`，独立承载闪星、普通火花和加法线状火花，
    不借用禅心剑或冲刺粒子池。
  - 复现三枚闪星、随命中次数递减的交替火花以及 12～25 枚四类暗红尘埃；
    NPC 与 PvP 均接入同一套命中表现。
- 精确资源：
  - 十三帧物品、入鞘、辉光和十四帧斩击来自 Beta 1.12。
  - 两张持握贴图来自大修 0.4.0.3.5。
  - 闪星、辉光与线状粒子纹理以及四种音效来自灾厄现代参考资源。
  - 13 份新增二进制资源均按原件复制，未重绘或近似替换。
- 获取方式采用“只新增、不替换”：
  - `CalamityRebirthSystem` 在 `PostWorldGen` 与服务器/单机 `OnWorldLoad` 扫描宝箱。
  - 找到含任一灾厄分支原生 `Murasama` 的宝箱后，在首个空槽追加
    `MurasamaNewEffect`，原生村正保持不动。
  - `murasamaChestInjected` 通过 `SaveWorldData/LoadWorldData` 持久化，
    避免玩家取走追加版本后重载世界再次生成；世界卸载时重置运行时状态。
  - 已取走原生村正的旧世界无法定位目标宝箱，本次未额外添加一对一配方。
- 经济检查：
  - 本地可用的现代灾厄 2.2.4 原生村正使用 `CosmicPurple`，售价 2 铂金；
    CalRD 与经典 1.4.2.101 原生村正仍为 2 铂金 50 金。
  - 用户要求经济要素与现代版对照，因此本工程使用本地 `CosmicPurpleRarity` 与统一的 2 铂金售价，
    不保留 Beta 1.12 的 CatalystViolet、2 铂金 40 金口径。
- 本地化已补齐物品、稀有度、持握弹幕和斩击弹幕的中英文名称及说明。
- 当前验证：普通构建与完整 `Rebuild` 均为 0 警告、0 错误；新增 C# 文件空行数 0。
- 输入占用修复：完整对齐持握源码后，持握弹幕只在待机时占用 `heldProj`，
  不写 `itemTime` / `itemAnimation`；斩击存活期间才由斩击弹幕接管这些物品使用字段。
  手持物品改变时持握弹幕立即销毁，避免待机状态持续占用而锁死热键切换。
- 仍需进游戏回归：
  - 待机怀抱、攻击切换、反向重力、上坡移动摆动和松键回位。
  - 十四帧动画与 `10/0/6` 命中窗口、三档命中框及六帧 NPC 免疫。
  - 命中音、闪星、线状火花和尘埃密度在单机、多人与 PvP 下的表现。
  - 新世界宝箱追加、旧世界载入追加、原生村正保留及重载不重复生成。
  - 神明吞噬者解锁、名称例外和未解锁入鞘显示。
## 47. 2026-12-12 光阴时流伞预研与临时封装
- 当前仅完成原生版本对比，未开始移植，未新增物品、弹幕、资源、配方或本地化，
  明天开始前仍需用户明确采用现代版还是旧版战斗结构。
- 版本存在情况：
  - 现代 `CalamityMod 2.2.4`、2.1 与 1.4.4 均存在 `TemporalUmbrella`。
  - CalRD 1.4.5.7 与 1.3 使用旧类名 `BensUmbrella`，显示名仍为 Temporal Umbrella。
  - 经典 1.4.2.101 未找到该武器。
- 物品面板对比：
  - 现代 2.2.4：74×72、193 伤害、1 击退、99 魔力、24 使用时间、占用 5 仆从栏、
    HotPink 稀有度、2 铂金 80 金，并带开发武器标记。
  - CalRD 1.4.5.7：74×72、963 伤害、1 击退、99 魔力、10 使用时间、占用 5 仆从栏、
    物品专属稀有度、5 铂金。
  - 1.3：74×72、193 伤害、1 击退、99 魔力、10 使用时间、占用 5 仆从栏、
    HotPink 稀有度、2 铂金 80 金，并带开发武器标记。
  - 三版物品贴图 SHA-256 完全一致，但弹幕贴图不同，不能混用。
- 旧版 1.3/CalRD 战斗结构：
  - 一顶魔法帽固定在玩家头顶，范围 1500 像素，同一时间只允许一套。
  - 有敌人时约每 5 帧随机生成一枚临时工具，来源为魔法伞、魔法步枪、魔法锤、
    魔法斧和魔法鸟；旧弹幕寿命约 180 帧。
  - 魔法伞穿透 10 次并在命中时生成魔法蝙蝠；魔法锤穿透 6 次；魔法斧无限穿透；
    魔法步枪发射魔法子弹；魔法鸟追踪目标。
- 现代 2.2.4 战斗结构：
  - 召唤时一次性生成五件常驻工具：箭、锤、斧、伞、步枪，不再随机发射旧版临时武器。
  - 帽子仍固定在玩家头顶，范围 1500 像素，占用 5 仆从栏且只允许一套。
  - 箭使用 2 倍帽子伤害；锤使用 3 倍；斧、伞与步枪为 1 倍。
  - 斧每累计 20 次有效命中，从目标上方召唤 10 倍伤害的魔法树；
    树坠落时生成魔法兔和魔法鸟。
  - 步枪交替发射普通魔法弹和 2 倍伤害的大型穿透弹。
  - 魔法弹可追加 Betsy 诅咒、灵液、死亡标记、护甲碎裂和低语死亡。
  - 魔法帽保留染料染色、隐身和 50% 以上潜行时的替代贴图。
- 现代版完整移植至少涉及 `MagicHat`、箭、锤、斧、伞、步枪、普通/大型魔法弹、
  魔法树、魔法兔、魔法鸟、增益、树贴图与树叶 Gore，并依赖拖影 shader、
  玩家魔法帽状态和外部减益分发；规模明显高于普通召唤武器。
- 配方对比：
  - 现代 2.2.4：`ViridVanguard + SarosPossession + Umbrella + TopHat + ShadowspecBar×5`
    @ 嘉登熔炉。
  - CalRD 1.4.5.7：`SpikecragStaff + SarosPossession + Umbrella + TopHat + ShadowspecBar×4`
    @ 嘉登熔炉。
  - 1.3：`SpikecragStaff + SarosPossession + Umbrella + TopHat + ShadowspecBar×5`
    @ 嘉登熔炉。
  - 1.4.2.101 同时缺少该武器和 `SarosPossession`，迁移时必须明确替代获取规则；
    不得在本工程新增同名材料补位。
- 明天开始前待用户确认：
  - 采用现代 2.2.4 五件常驻工具结构，还是 CalRD 1.4.5.7 旧随机工具结构。
  - 若采用现代版，1.4.2.101 分支的配方与获取如何覆盖。
  - 经济采用现代 HotPink/2 铂金 80 金，还是旧版 5 铂金口径。
## 49. 2026-12-13 光阴时流伞链逐件恢复：太阳精灵法杖
- 用户确定采用 CalRD 1.4.5.7 路线，并要求逐件移植、每完成一件暂停汇报。
  本次只完成链条最下位的 `SunSpiritStaff` 独立闭环，后续太阳神法杖尚未开始。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/SunSpiritStaff.cs`
  - `Content/Projectiles/Summon/SolarPixie.cs`
  - `Content/ModBuffs/Buffs/SolarSpirit.cs`
- 战斗行为按 1.4.5.7：
  - 12 召唤伤害、10 魔力、35 帧使用时间、1.15 击退，重复使用会清除旧太阳精灵并只保留一只。
  - 太阳精灵占用 1 个仆从栏，悬浮于玩家头顶 60 像素，以 50 帧间隔向 700 像素内目标发射
    原版热射线；本体无接触伤害，并包含反重力位置、光源、生成太阳焰尘和固定发光绘制。
  - 动态召唤伤害刷新只记录生成时的投影伤害与通用/召唤加算倍率，再按倍率比例更新，
    避免装备变化后重复乘算。
- 经济采用现代对应口径：原版蓝色稀有度、1 金售价、研究解锁 1 次。
- 三版本配方只在材料可用时注册：
  - 现代：砂岩砖×20 + 原生 `StormlionMandible`×2 @ 铁砧。
  - 经典 1.4.2.101 与 CalRD：砂岩砖×20 + 各自原生 `DesertFeather`×2 @ 铁砧。
- 经济与配方复核：蓝色稀有度在现代源码中对应 `RarityBlueBuyPrice`，即 1 金，与本工程一致；
  现代 1.4.4 曾使用琥珀、蚁狮上颚和棕榈木，但 2.1 源码及本机 `2026.6.3.4` 包均采用
  砂岩砖与风暴蚁狮上颚，因此不沿用旧版现代配方。
- 物品、弹幕和 Buff 三张贴图与 CalRD 1.4.5.7 原件 SHA-256 完全一致：
  - `SunSpiritStaff.png`：`4085587066A7AE5ED114A92CF3D74448769170D9512AE80320C194CF4333FDC7`
  - `SolarPixie.png`：`D450463D1B957FB6752276E62508E4708C38FC32D021B6723ED707B0290721ED`
  - `SolarSpirit.png`：`18A76C0D1098FF3ADF3FF1AB6FC30604B7EA82CF778A663A08062A64F0F36AD2`
- 中英文均补齐物品名、说明、弹幕名和 Buff 名；Hjson 严格解析后双方均为 698 条路径，
  差异为 0。
- 当前验证：完整构建 0 警告、0 错误；新增 3 个 C# 文件空行数 0；
  263 个隐式同名贴图类全部命中；完整构建已重新生成 `CalamityRebirth.tmod`。
- 本次改动尚未提交，按要求在此暂停，等待下一件物品 `SunGodStaff`。
## 50. 2026-12-13 光阴时流伞链逐件恢复：太阳神法杖
- 已在硬原则中加入“移植完毕后要素核查”，本次按该原则完成 `SunGodStaff` 独立闭环；
  后续天狼星尚未开始。
- 新增 4 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/SunGodStaff.cs`
  - `Content/Projectiles/Summon/SolarGod.cs`
  - `Content/Projectiles/Summon/SolarBeam.cs`
  - `Content/ModBuffs/Buffs/SolarSpiritGod.cs`
- 战斗行为按 CalRD 1.4.5.7：
  - 60 召唤伤害、10 魔力、25 帧使用时间、1.25 击退；重复使用会清除旧太阳神精灵并只保留一只。
  - 太阳神精灵占用 1 个仆从栏，悬浮于玩家头顶 60 像素，以 30 帧间隔向 700 像素内目标发射光束。
  - 光束为 4×4、15 速度、220 额外更新、200 帧寿命和单次穿透，并连续生成四枚太阳尘。
  - 保留反重力位置修正、强光、生成太阳焰尘、固定发光绘制和动态召唤伤害刷新。
- 经济按现代后继 `VengefulSunStaff`：浅紫色稀有度、35 金售价、研究解锁 1 次。
- 三版本配方只在本工程太阳精灵法杖和对应原生精华存在时注册：
  - 现代：太阳精灵法杖 + `EssenceofSunlight`×5 + 三王魂各×3 @ 秘银砧。
  - 经典 1.4.2.101 与 CalRD：太阳精灵法杖 + 各自 `EssenceofCinder`×5 + 三王魂各×3 @ 秘银砧。
- 物品、太阳神精灵与 Buff 三张贴图尺寸分别为 64×64、74×90、32×32，
  SHA-256 均与 CalRD 1.4.5.7 原件一致：
  - `SunGodStaff.png`：`30EEE4C2B909439D5D81FC3924E37A246BF2AC206B694718A92D27F51C6F54E3`
  - `SolarGod.png`：`F8111C521D53DE1D16BE8641BBBCD0785CED03E3D7B1C04FCF96EDD4EAC13F9F`
  - `SolarSpiritGod.png`：`144CBD138438580E688BD77D09775CAE02BC86ABF6717EBFEE02ACF69708B093`
- 中英文补齐物品、弹幕与 Buff 节点；严格解析均为 704 条路径，差异为 0。
- 联网与 PvP 路径已核查：仆从设置 `netImportant`，生成与索敌由所属客户端执行，光束登记为召唤弹幕，
  目标筛选仅接受可追踪 NPC；该武器没有额外自定义 PvP 伤害入口。
- 当前验证：完整构建 0 警告、0 错误；新增 4 个 C# 文件空行数 0；
  267 个隐式同名贴图类全部命中；完整构建已重新生成 `CalamityRebirth.tmod`。
- 本次改动尚未提交，按要求在此暂停，等待下一件物品 `Sirius`。
## 51. 2026-12-13 光阴时流伞链逐件恢复：天狼星
- 已完成 `Sirius` 独立闭环；后续萨罗斯附身尚未开始。
- 新增 5 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/Sirius.cs`
  - `Content/Projectiles/Summon/SiriusMinion.cs`
  - `Content/Projectiles/Summon/SiriusBeam.cs`
  - `Content/Projectiles/Summon/SiriusExplosion.cs`
  - `Content/ModBuffs/Buffs/SiriusBuff.cs`
- 战斗行为按 CalRD 1.4.5.7，并按用户后续修正固定栏位与基础伤害：
  - 600 召唤伤害、60 魔力、10 帧使用时间、3 击退；使用时固定消耗 3 个仆从栏。
  - 天狼星仆从悬浮于玩家头顶 60 像素，以 30 帧间隔向 7000 像素内目标发射 15 速度贯穿光束。
  - 光束寿命 1000 帧、220 额外更新、十帧本地命中冷却；伤害按固定三栏的
    `log(3)+1` 放大，贯穿次数固定为 3。
  - 命中施加五秒夜灼并生成六十帧星形爆炸；爆炸死亡帧临时扩展至 60×60 范围结算一次伤害，
    对范围目标施加两秒夜灼。
- 经济采用现代 `Sirius`：`PureGreenRarity`、1 铂金 75 金、研究解锁 1 次。
- 三版本配方只在本工程太阳神法杖与原生材料存在时注册：
  - 现代：`Lumenyl`×5 + `RuinousSoul`×2 + `ExodiumCluster`×12 @ 秘银砧。
  - 经典 1.4.2.101 与 CalRD：`Lumenite`×5 + `RuinousSoul`×2 +
    `ExodiumClusterOre`×12 @ 月亮事件制作站。
- 四份二进制资源均与 CalRD 1.4.5.7 原件 SHA-256 一致：
  - `Sirius.png`：`5AD82622DC4AA3ED816ADA40A3178AAED145E7362659EDD5597719A5ACA669B9`
  - `SiriusMinion.png`：`ACA09D3008CAECF9880BA3C48E0CF76404AB93D4F8FC521C57C7FEDC5968380E`
  - `SiriusBuff.png`：`B1D079288F94EC3AFC0DBFB649B42D3A1493DE8D08EC97F729FDAB877C88C65F`
  - `StarProj.png`：`31A1D12BE94E3A3FF42FDCAC6079C61199C5E9D47E63336D04A3BDDC30FDDD95`
- 中英文补齐物品、三个战斗弹幕与 Buff 节点；严格解析均为 711 条路径，差异为 0。
- 复用并补强公共逻辑：新增三分支 NPC 减益分发 `TryAddCalamityBuff`；
  同时修正太阳精灵与太阳神精灵原版设置中的 `timeLeft *= 5`，避免初始寿命少于目标版本。
- 联网与 PvP 路径已核查：仆从 `netImportant`、召唤和索敌由所属客户端执行，光束为本地命中冷却；
  爆炸范围伤害只在所属客户端结算，目标筛选仅接受 NPC。
- 构建首次因七个原版尘 ID 使用数字产生分析器警告，已改为
  `DustID.PurificationPowder` 与 `DustID.RainbowMk2`；重新完整构建 0 警告、0 错误。
- 新增 5 个 C# 文件空行数 0；272 个隐式同名贴图类全部命中；
  工程手写 C# 总数为 432；完整构建已重新生成 `CalamityRebirth.tmod`。
- 本次改动尚未提交，按要求在此暂停，等待下一件物品 `SarosPossession`。
## 52. 2026-12-13 光阴时流伞链逐件恢复：萨罗斯附身
- 已完成 `SarosPossession` 独立闭环；光阴时流伞本体与魔法工具尚未开始。
- 新增 5 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/SarosPossession.cs`
  - `Content/Projectiles/Summon/RadiantResolutionAura.cs`
  - `Content/Projectiles/Summon/RadiantResolutionFire.cs`
  - `Content/Projectiles/Summon/RadiantResolutionOrb.cs`
  - `Content/ModBuffs/Buffs/RadiantResolutionBuff.cs`
- 战斗行为按 CalRD 1.4.5.7，并按用户后续修正固定栏位与基础伤害：
  - 681 召唤伤害、100 魔力、10 帧使用时间、4 击退；使用时固定消耗 4 个仆从栏。
  - 荣耀光环固定于玩家中心上方 16 像素，1600 像素索敌，并按固定四栏加快旋转。
  - 太阳伤害倍率按 `log(4, 3)+1` 计算；最终伤害上限 10000。
  - 每 35 帧发射两枚 15 速度追踪火焰；按 `130×0.9^4` 的间隔生成追踪太阳，
    最短七帧，并额外呈扇形发射三枚 19 速度火焰。
  - 火焰追踪半径 1750 像素，消失时扩展至 60×60 并按三分之一显示伤害结算；
    太阳追踪半径 2000 像素，六帧动画、前三十帧加速、600 帧寿命和四帧本地命中冷却。
- 经济采用现代 `BurnishedAuricRarity`，即 2 铂金 40 金；研究解锁 1 次。
- 三版本配方均使用本工程天狼星 + 原生 `DarksunFragment`×50 @ 对应终局熔炉；
  现代优先星宇砧/嘉登熔炉查询规则，经典两版使用嘉登熔炉。
- 四份资源与 CalRD 1.4.5.7 原件 SHA-256 一致：
  - `SarosPossession.png`：`5F508BC35E2D86BA99C162DD40352D72344AA9057FC7D21BA5DF7466E211A470`
  - `RadiantResolutionAura.png`：`4D97239285B052CA16E0B74A0EE2888C34533683ABA455C36C13A1E919AD7FF2`
  - `RadiantResolutionOrb.png`：`888D839D4ECE45F883E146AE3094FB7F6702A8CC1D1F34CD6CC75E44D6D43819`
  - `RadiantResolutionBuff.png`：`4461B6361A97EB35153A2E5E38CCA55B4A982E7B339E17F928F878AE6A3C86FF`
- 中英文补齐物品、三个弹幕与 Buff 节点；严格解析均为 718 条路径，差异为 0。
- 公共 `ProjUtil` 新增保持中心不变的 `ExpandHitboxBy`；光环动画按原版
  `frameCounter > 8` 的节拍使用每帧计数 8 的参数，避免动画慢一帧。
- 联网与 PvP 路径已核查：光环 `netImportant`，生成、索敌和攻击只在所属客户端执行；
  火焰范围伤害只在所属客户端结算；所有追踪目标仅接受 NPC。
- 首次构建发现太阳弹幕缺少 XNA 命名空间，补齐后完整构建为 0 警告、0 错误。
- 新增 5 个 C# 文件空行数 0；277 个隐式同名贴图类全部命中；
  工程手写 C# 总数为 437；完整构建已重新生成 `CalamityRebirth.tmod`。
- 本次改动尚未提交，按要求在此暂停，等待下一件物品 `TemporalUmbrella`。
## 53. 2026-12-13 光阴时流伞链逐件恢复：尖刺岩法杖
- 在恢复光阴时流伞本体前发现其配方依赖本地尖刺岩法杖；本次先补齐该阻塞依赖，
  因此当前尚未开始光阴时流伞与魔法工具。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/SpikecragStaff.cs`
  - `Content/Projectiles/Summon/Spikecrag.cs`
  - `Content/Projectiles/Summon/SpikecragSpike.cs`
- 战斗行为按 CalRD 1.4.5.7：
  - 56 哨兵伤害、10 魔力、20 帧使用时间、2 击退；在鼠标位置生成哨兵并刷新哨兵上限。
  - 尖刺岩使用四帧动画，按原版 `frameCounter > 4` 的节拍更新；受重力落地后贴附方块。
  - 生成后先等待 120 帧，再向 1000 像素内、有视线目标每十帧发射 5–7 枚尖刺。
  - 尖刺使用六像素 Arrow AI、600 帧寿命、单次穿透和每帧 0.1 的重力。
- 经济采用现代口径：原版黄色稀有度、60 金售价、研究解锁 1 次；该武器没有合成配方。
- 获取按三版本原位替换，不额外追加第二次抽取：
  - 现代与 CalRD 的掠夺者主体为 `RavagerBody`；经典 1.4.2.101 为 `ScavengerBody`。
  - 普通模式武器池和 `RavagerBag` 中的原生 `SpikecragStaff` 均递归替换为本地类型，
    保留原概率、条件与选项权重。
- 掉落递归修复：两份通用替换器遍历 `IEnumerable` 时改为先复制对象快照，
  避免修改掉落字典期间触发 `Collection was modified`。
- 三份资源与 CalRD 1.4.5.7 原件 SHA-256 一致：
  - `SpikecragStaff.png`：`0F0E204A8802D2EDA7616CDAD65DE36AAC5EA1055DD8BECF4B8DB76536F383D9`
  - `Spikecrag.png`：`8A25EB7A98F563610B534B13D8CE3B64177F25C463514266FECA04727364DA4C`
  - `SpikecragSpike.png`：`33F8EF421E1BE3E1B1B8EF9DA3D4D3F7FB7C2DD62AF61B794A71A4B08C827E67`
- 中英文补齐物品与两个弹幕节点；严格解析均为 722 条路径，差异为 0。
- `ProjUtil` 新增精确贴地检测；动态召唤伤害、四帧动画和所属客户端攻击路径均复用现有公共能力。
- 当前验证：完整构建 0 警告、0 错误；新增 3 个 C# 文件空行数 0；
  280 个隐式同名贴图类全部命中；工程手写 C# 总数为 440；
  完整构建已重新生成 `CalamityRebirth.tmod`。
- 尚未进游戏回归普通/专家掠夺者掉落入库与尖刺碰撞；本次改动尚未提交。
- 本地尖刺岩、萨罗斯附身、天狼星、太阳神与太阳精灵前置现已齐全，
  下一件满足依赖的物品为 `TemporalUmbrella`。
## 54. 2026-12-13 光阴时流伞 1.4.5.7 完整武器链完成（随后按用户要求移除）
- 注意：本节记录的是当时完成的实现；该物品及专属资源已因实机卡顿在下一节完整移除。
- 已完成 `TemporalUmbrella` 本体、魔法帽、八类工具、Buff、获取替换与配方闭环；
  至此点名恢复链的六件武器全部完成：太阳精灵法杖、太阳神法杖、天狼星、萨罗斯附身、
  尖刺岩法杖与光阴时流伞。
- 新增 10 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/TemporalUmbrella.cs`
  - `Content/Projectiles/Summon/MagicHat.cs`
  - `Content/Projectiles/Summon/MagicUmbrella.cs`
  - `Content/Projectiles/Summon/MagicRifle.cs`
  - `Content/Projectiles/Summon/MagicBullet.cs`
  - `Content/Projectiles/Summon/MagicHammer.cs`
  - `Content/Projectiles/Summon/MagicAxe.cs`
  - `Content/Projectiles/Summon/MagicBird.cs`
  - `Content/Projectiles/Summon/MagicBat.cs`
  - `Content/ModBuffs/Buffs/MagicHatBuff.cs`
- 光阴时流伞按 CalRD 1.4.5.7：
  - 963 召唤伤害、99 魔力、10 帧使用时间、1 击退；占用并提示 5 个仆从栏。
  - 同时只能存在一顶本地魔法帽；魔法帽锁定 1500 像素范围，每 5 帧随机生成
    魔法伞、步枪、锤、斧或鸟，所有临时工具持续 180 帧。
  - 魔法伞十次穿透，四分之一命中概率生成一至两枚棒球棍。
  - 魔法步枪九十帧射击循环，每发 6 速度魔法子弹，并使用低音量枪响与主枪响。
  - 魔法子弹施加 Betsy 诅咒、灵液、死亡标记、护甲碎裂、战争撕裂与低语死亡；
    灾厄减益只在目标原本未携带时施加，避免缩短已有长时减益。
  - 魔法锤六次穿透并以 0.25 转向率追踪；魔法斧无限穿透，命中施加灾厄、冰河、
    瘟疫与圣火；魔法鸟七帧动画、三十帧后追踪；棒球棍保持原版中心绘制。
- 经济采用现代对应武器：`HotPinkRarity`、2 铂金 80 金、研究解锁 1 次。
- 三版本配方只在本工程尖刺岩法杖、萨罗斯附身、原生 `ShadowspecBar` 和终局熔炉齐全时注册：
  尖刺岩法杖 + 萨罗斯附身 + 原版雨伞 + 原版礼帽 + `ShadowspecBar`×4 @ 终局熔炉。
- 获取替换：现代与 CalRD 的至尊灾厄终局武器池中，原生 `TemporalUmbrella/BensUmbrella`
  原位替换为本地版本；经典 1.4.2.101 缺少原生物品时安全跳过。
- 十份二进制资源与 CalRD 1.4.5.7 原件 SHA-256 一致：
  - `TemporalUmbrella.png`：`B3342410AC2A53067BDB8463E9F242846A0E5DC0DC35740E1548F6D075678C48`
  - `MagicHat.png`：`C26C0775EF18E4FA7E6E8BE48192DC52C7B0ED9929874711E1927EF386D5CACA`
  - `MagicUmbrella.png`：`E1C4D1C78E24A5BD6E97E13B3955C96E86E0A85FA9475EFC2D09878ABE0867D3`
  - `MagicRifle.png`：`48A835D9C319421976A135A37373BC2527176F634D0A516536CC036CD2F9CDD2`
  - `MagicHammer.png`：`9BF56CA253456DD6F0AD166B47D22F5F5E39EF0808420D22D31A773654242B60`
  - `MagicAxe.png`：`82365AAFA0C9975A0F14DF3617991BE28A4E075392061F753E15E4AFA8F5E09E`
  - `MagicBird.png`：`C7C7E2F24DAB8CDB16ECBC4FB03E6303E627A69E11B8C6D3C5C240F322100A61`
  - `BloodClotFriendly.png`：`7143D77608E914F7FA9B260CC38BD272F827F8B49EF81B370364C8BDB28900FD`
  - `MagicBat.png`：`E56FC950D189CF1BE08AE4AD5F00C34FCC19615359C6D3CFBC4A80DA08E1B378`
  - `MagicHatBuff.png`：`E565B6B17F9880736403CC7712BAACFCA8A23454CD5F57108C1144ACF99226FB`
- 公共工具补齐 `MinionHoming`、`MinionAntiClump` 与旧版 `ChargingMinionAI`；
  `CalamityCompatUtil` 补齐 NPC/PvP 三分支减益分发和“仅在缺失时施加”入口。
- 中英文补齐物品、Buff 与八个弹幕节点；严格解析均为 734 条路径，差异为 0。
- 动画节拍按原版修正：魔法鸟使用 `frameCounter > 6` 参数 6，魔法帽和所有太阳类
  召唤物均补回原版 `timeLeft *= 5`。
- 联网与 PvP 路径已核查：魔法帽和主要工具设置 `netImportant`，攻击生成只在所属客户端执行；
  魔法伞、魔法斧和魔法子弹拥有独立 PvP 减益入口；索敌只接受 NPC。
- 当前验证：完整构建 0 警告、0 错误；新增 10 个 C# 文件空行数 0；
  290 个隐式同名贴图类全部命中；工程手写 C# 总数为 450；
  完整构建已重新生成 `CalamityRebirth.tmod`。
- 仍需进游戏回归：
  - 三版本魔法帽召唤与五栏占用、随机工具节拍、唯一性与重载。
  - 魔法伞棒球棍、步枪六种减益、锤斧穿透和鸟的追踪。
  - 三版本配方与嘉登熔炉/宇宙砧显示。
  - 至尊灾厄武器池原位替换、权重和其他终局武器不掉落。
  - 单机、多人、PvP 下的工具同步、伤害归属与减益分发。
- 本次全部改动尚未提交；六件武器链已完成代码和静态/构建闭环。
## 55. 2026-12-13 按用户要求移除光阴时流伞
- 用户实机观察到移植后再次出现卡顿，要求先删除光阴时流伞这一件物品。
  本次只移除光伞专属闭环，保留太阳精灵法杖、太阳神法杖、天狼星、萨罗斯附身与尖刺岩法杖。
- 删除 20 个文件：
  - `TemporalUmbrella` 本体及贴图。
  - `MagicHat`、`MagicUmbrella`、`MagicRifle`、`MagicBullet`、`MagicHammer`、
    `MagicAxe`、`MagicBird`、`MagicBat` 及对应贴图。
  - `MagicHatBuff` 及图标。
  - 魔法子弹专用 `BloodClotFriendly.png`。
- 移除光伞专属共享代码：`MinionHoming`、`MinionAntiClump`、`ChargingMinionAI`、
  PvP 三分支减益入口及“仅缺失时施加”减益入口。
- 移除至尊灾厄终局武器池的 `TemporalUmbrella/BensUmbrella` 原位替换。
- 移除物品、Buff 与八个魔法弹幕的全部中英文节点。
- 移除前备份：
  `C:\Users\28155\AppData\Local\Temp\CalamityRebirth_umbrella_removed_20261213_163738.zip`。
- 删除后核查：
  - 可执行代码、掉落 Hook 和本地化中无光伞及魔法工具残留引用。
  - 中英文均为 722 条本地化路径，差异为 0。
  - 280 个隐式同名贴图类全部命中。
  - 工程恢复为 440 个手写 C# 文件，新增文件空行数 0。
  - 完整构建 0 警告、0 错误，`CalamityRebirth.tmod` 已重新生成。
- 当前仍需由用户进游戏确认卡顿是否消失；尚未重新加入光伞。
## 56. 2026-12-13 按遗产版行为恢复光阴时流伞
- 用户指定采用 `CalamityInheritance-Beta2.0` 的遗产版随机工具体系，配方按 CalRD 1.4.5.7，
  本体基础伤害固定 963，删除全部天顶种子内容，并且不接入至尊灾厄掉落替换。
- 新增 10 个手写 C# 文件：
  - `Content/Items/Weapons/Summon/TemporalUmbrella.cs`
  - `Content/Projectiles/Summon/MagicHat.cs`
  - `Content/Projectiles/Summon/MagicUmbrella.cs`
  - `Content/Projectiles/Summon/MagicRifle.cs`
  - `Content/Projectiles/Summon/MagicBullet.cs`
  - `Content/Projectiles/Summon/MagicHammer.cs`
  - `Content/Projectiles/Summon/MagicAxe.cs`
  - `Content/Projectiles/Summon/MagicBird.cs`
  - `Content/Projectiles/Summon/MagicBat.cs`
  - `Content/ModBuffs/Buffs/MagicHatBuff.cs`
- 本体采用 HotPink 稀有度、2 铂金 80 金、99 魔力、10 帧使用时间、1 击退与 5 栏占用；
  不包含配置伤害、Zenith 伤害、Zenith 配方或 `CalamitousEssence` 直接制作路径。
- 三版本配方统一在本地尖刺岩法杖、萨罗斯附身、原生 `ShadowspecBar` 和终局熔炉齐全时注册：
  尖刺岩法杖 + 萨罗斯附身 + 原版雨伞 + 原版礼帽 + `ShadowspecBar`×4 @ 终局熔炉。
- 战斗行为按遗产版：
  - 魔法帽固定于玩家头顶，1500 像素索敌，每 5 帧随机释放一件魔法工具。
  - 随机工具为魔法伞、魔法步枪、魔法锤、魔法斧与魔法鸟，寿命均为 180 帧。
  - 魔法伞十次穿透，四分之一命中概率生成一至两枚棒球棍。
  - 魔法步枪九十计数射击循环，弹速 6，并使用低音量枪响与主枪响。
  - 魔法子弹施加 Betsy 诅咒、灵液、死亡标记与两次护甲碎裂。
  - 魔法锤六次穿透并以 0.25 转向率追踪；魔法斧无限穿透并施加灾厄、冰河、瘟疫与圣火。
  - 魔法鸟七帧动画、三十帧后追踪；棒球棍维持遗产版盗贼伤害分类与中心绘制。
- 十份二进制资源与 `CalamityInheritance-Beta2.0` 原件 SHA-256 完全一致：
  - `TemporalUmbrella.png`：`B3342410AC2A53067BDB8463E9F242846A0E5DC0DC35740E1548F6D075678C48`
  - `MagicHat.png`：`C26C0775EF18E4FA7E6E8BE48192DC52C7B0ED9929874711E1927EF386D5CACA`
  - `MagicUmbrella.png`：`E1C4D1C78E24A5BD6E97E13B3955C96E86E0A85FA9475EFC2D09878ABE0867D3`
  - `MagicRifle.png`：`48A835D9C319421976A135A37373BC2527176F634D0A516536CC036CD2F9CDD2`
  - `MagicBullet.png`：`7143D77608E914F7FA9B260CC38BD272F827F8B49EF81B370364C8BDB28900FD`
  - `MagicHammer.png`：`9BF56CA253456DD6F0AD166B47D22F5F5E39EF0808420D22D31A773654242B60`
  - `MagicAxe.png`：`82365AAFA0C9975A0F14DF3617991BE28A4E075392061F753E15E4AFA8F5E09E`
  - `MagicBird.png`：`C7C7E2F24DAB8CDB16ECBC4FB03E6303E627A69E11B8C6D3C5C240F322100A61`
  - `MagicBat.png`：`E56FC950D189CF1BE08AE4AD5F00C34FCC19615359C6D3CFBC4A80DA08E1B378`
  - `MagicHatBuff.png`：`E565B6B17F9880736403CC7712BAACFCA8A23454CD5F57108C1144ACF99226FB`
- 公共工具重新补齐 `MinionAntiClump`、旧版 `ChargingMinionAI` 与 PvP 三支减益入口；
  随机工具类型数组改为在静态初始化时缓存，避免每次生成时重复分配。
- 中英文节点严格通过 Hjson 解析，双方均为 734 条叶子路径，差异为 0。
- 联网与 PvP 路径已核查：帽子、伞、步枪与斧设置 `netImportant`，生成和索敌由所属客户端执行；
  魔法伞、魔法斧和魔法子弹拥有 PvP 命中入口，索敌只接受 NPC。
- 当前验证：全量重建 0 警告、0 错误；新增 10 个 C# 文件空行数为 0；
  新增 10 个隐式同名贴图全部命中；工程手写 C# 总数为 450；
  `CalamityRebirth.tmod` 已重新生成。
- 未接入至尊灾厄掉落替换；仍需进游戏回归三版本配方、随机工具密度、减益分发、多人同步与 PvP。
## 57. 2026-12-14 临时会话记忆：光噬者链与超新星预研
- 本次因突发任务临时封装。当前修改全部未提交、未推送；工作区原本已有召唤物链等用户改动，
  后续不得擅自提交、回滚或覆盖这些无关文件。
- 本轮工作口径：
  - 武器战斗行为、弹幕、动画、贴图、音效与目标配方结构优先取自 CalRD 1.4.5.7。
  - 经济要素核查改看 `D:\Game\Terraria\ReferenceMod\CalamityModPublic-1.4.4-release`，
    不再以现代 2.1 作为经济依据。
  - 材料尽量软依赖外部灾厄，只本地移植用户点名的武器及其专属弹幕；不得顺手复刻整条材料体系。
  - 空贴图弹幕统一复用现有 `CalamityRebirth/Content/Projectiles/InvisibleProj`，
    不得再新增同名或新的空贴图文件。
- `Photoviscerator` 1.4.5.7 武器链已全部完成：
  - `Terra Flameburster`：用户指定伤害 78；当前为黄色/80 金（1.4.5.7 经济，尚待按现代 1.4.4 补核）；
    弹幕 `TerraFireGreen`；现代配方映射 Wildfire Bloom，经典配方为生命碎片×7 + 炽热精华×5。
  - `Meowthrower`：用户指定伤害 48；当前为浅红/12 金（1.4.5.7 经济，尚待现代 1.4.4 补核）；
    蓝粉双焰 `MeowFire/MeowFire2`；血肉墙原生普通与专家袋掉落已原位替换。
  - `Mephetic Sprayer`：伤害 110；当前为黄色/80 金（1.4.5.7 经济，尚待现代 1.4.4 补核）；
    无省弹；`CorossiveFlames`；经典分支替换瘟疫使者歌莉娅掉落，现代分支补其合成路径。
  - `Brimstone Flamesprayer`：用户指定伤害 74；当前为青柠/60 金（1.4.5.7 经济，尚待现代 1.4.4 补核）；
    无省弹；`BrimstoneFireFriendly`；三个分支灾难逻辑同名掉落已原位替换。
  - `Elemental Eruption`：用户指定伤害 127；绿松石 `TurquoiseRarity`、1 铂金 20 金
    （仍为 1.4.5.7 经济口径，需按现代 1.4.4 复核）；弹幕 `TerraFireGreen2`；
    经典分支吞四把底层喷火器 + 银河奇点×5 + 夜明锭×5，现代分支按对应重命名路线注册。
  - `Cleansing Blaze`：用户指定伤害 290；战斗与资产取 1.4.5.7，经济按现代 1.4.4 为
    `CosmicPurpleRarity`、2 铂金；旧版 `EssenceFire`；已新增手持发光层
    `Systems/Graphic/CleansingBlazeHeldGlowLayer.cs`；三版本配方分别注册。
  - `Halley's Inferno`：伤害 1666；战斗取 1.4.5.7 单发彗星，经济按现代 1.4.4 为
    `PureGreenRarity`、1 铂金 75 金；`HalleysComet` 保留 NPC 与 PvP 的 `Nightwither`。
  - `Photoviscerator`：用户指定伤害 495；战斗取 1.4.5.7；经济按现代 1.4.4 为
    `ExoticRainbowRarity`、2 铂金 40 金；已恢复左键双发 `ExoFire`、光弹成对判定、
    `ExoLightBomb`、`ExoSpark`、右键 `ExoLightBurst`、五枚环绕 `ExoLight`、旧版外神减益组与 PvP。
- 新增经济稀有度 `Content/Rarities/ExoticRainbowRarity.cs`。其当前是工程内轻量三色循环实现，
  价格显式为 2 铂金 40 金；若后续要求逐像素复刻 1.4.4 tooltip 离屏泛光，再单独补强。
- 运行日志位置：
  `D:\Game\Steam\steamapps\common\tModLoader\tModLoader-Logs\client.log`。
  最近一次运行曾因 `ExoLight`、`ExoLightBomb`、`ExoLightBurst` 未覆盖 `Texture` 而报告
  `AssetLoadException` / `MissingResourceException`；已全部改为复用现有 `InvisibleProj`，
  未新增空贴图。`ExoSpark` 继续使用正式 28×42 三帧贴图。
- 最新完整构建为 0 警告、0 错误，`CalamityRebirth.tmod` 已重新生成；尚未再次进游戏读取
  修复后的日志，也未提交。
- 下一项 `Supernova / 超新星` 仅完成预研，未写代码，用户尚未点名目标版本：
  - 若后续延续当前习惯，应默认候选为“1.4.5.7 战斗与资产 + 现代 1.4.4 经济”，但移植前仍需用户明确版本。
  - 1.4.5.7 物品：34×36、伤害 2250、使用 24、击退 8、弹速 16、红底 + Violet 自定义稀有度、
    2 铂金 50 金；投掷 `SupernovaBomb`，潜行攻击飞行中每 8 帧产生追踪能量。
  - 1.4.5.7 弹幕族：`SupernovaBomb`、`SupernovaBoom`、`SupernovaHoming`、`SupernovaSpike`。
    `SupernovaBomb` 复用武器贴图；`SupernovaBoom.png` 为 2040×1640（5×4 帧，每帧 408×410）；
    `SupernovaHoming` 可用现有 `InvisibleProj`；`SupernovaSpike` 需要 `BallisticPoisonBombSpike` 贴图。
  - 1.4.5.7 配方是六件盗贼武器/投掷物 + 圣金源锭×4：
    `Totality Breakers + Ballistic Poison Bomb + Shock Grenade×200 + Penumbra
     + Star of Destruction + Sealed Singularity + Auric Bar×4 @ 嘉登熔炉`。
  - 完整下位武器链共 12 件：`Supernova`、`TotalityBreakers`、`BallisticPoisonBomb`、
    `ShockGrenade`、`Penumbra`、`StarofDestruction`、`SealedSingularity`、
    `ConsecratedWater`、`DesecratedWater`、`SpentFuelContainer`、`SeafoamBomb`、`DuststormInABottle`。
  - 分支关系：`TotalityBreakers = 燃烧瓶×50 + Solar Veil×10 + ConsecratedWater + DesecratedWater
     + SpentFuelContainer`；`BallisticPoisonBomb = SeafoamBomb + DepthCells×10 + SulphurousSand×20
     + Tenebris×10`；`SealedSingularity = DuststormInABottle + DarkPlasma×3`；
    `DuststormInABottle` 继续消耗 `GrandScale`（材料，不是武器）。
  - 现代 1.4.4 已将 `Supernova` 重做成 106×112、伤害 5200、70 帧周期、右键持握蓄力、
    专属爆炸/蓄力音效的新武器，经济为 `ExoticRainbow`、2 铂金 40 金。
  - 当前工程中上述 12 件均未实现。本次突发任务结束后，第一件事应是向用户确认
    `Supernova` 目标版本，或按用户新指示处理突发任务。
## 58. 2026-12-14 Supernova 链逐件恢复：Seafoam Bomb
- 用户确认走 CalRD 1.4.5.7 路线并从最底层逐件移植；本件为链内第一件，其余 11 件尚未实现。
- 新增三分支盗贼潜行公共能力：
  - `Utilities/IStealthStrikeProjectile.cs` 为本地潜行弹幕提供统一标记接口。
  - `DamageUtil.StealthStrikeAvailable(Player)`：现代与 CalRD 调用原生方法，经典 1.4.2.101
    按当前潜行达到上限判断。
  - `DamageUtil.MarkStealthStrike(Projectile)`：写入本工程接口，并反射同步现代与 CalRD 的
    `CalamityGlobalProjectile.stealthStrike`；经典 1.4.2.101 无该字段时安全跳过。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/SeafoamBomb.cs`
  - `Content/Projectiles/Rogue/SeafoamBombProj.cs`
  - `Content/Projectiles/Rogue/SeafoamBubble.cs`
- 战斗行为与资产按 1.4.5.7：12 伤害、25 帧、绿色稀有度、2 金；普通爆炸生成一个海沫泡，
  潜行投掷速度 ×4/3、256 范围并生成五个随机偏移海沫泡；海沫泡每 60 拍伤害翻倍。
- 经济按现代 1.4.4 复核：绿色、2 金、非专家、研究解锁 1 次，当前实现一致。
- 配方三版本分别注册：CalRD 与 Classic 为炸弹×25 + SeaPrism×10 @ 铁砧；
  Modern 1.4.4 另加 Pearl Shard。
- 三份贴图 SHA-256 与 CalRD 1.4.5.7 原件一致：
  - `SeafoamBomb.png` 26×44：`154CED436FA828364627E54F985B04800D8B36DB1998823F37703DC6BA822620`
  - `SeafoamBombProj.png` 14×20：`BFABBFE5C3E59A6E63A6DECF6FCB32ECAEFCD46A59FC0D07AE23DB82898209E3`
  - `CoralBubble.png` 28×28：`0AC5159AD1F5A00D2B6C27004EF93D4DBAC752548CCDE9773F4334F93B9AC1F1`
- 完整构建 0 警告、0 错误；新增 C# 文件无空行；改动未提交、未推送。
## 59. 2026-12-14 Supernova 链逐件恢复：Ballistic Poison Bomb
- 本件为 `Supernova` 链第二件，依赖本地 `Seafoam Bomb` 已完成。
- 新增 4 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/BallisticPoisonBomb.cs`
  - `Content/Projectiles/Rogue/BallisticPoisonBombProj.cs`
  - `Content/Projectiles/Rogue/BallisticPoisonBombSpike.cs`
  - `Content/Projectiles/Rogue/BallisticPoisonCloud.cs`
- `ProjUtil` 新增 `RandomVelocity`；复用已有 `StickToTiles` 与 `ExpandHitboxBy`。
- 战斗行为按 CalRD 1.4.5.7：伤害 50、26 帧、普通单发；潜行攻击一次扇形投出 3 枚；
  主弹粘附方块并重力下坠，爆炸生成 3–4 枚半伤毒刺与 8–12 个四分之一伤毒云；
  毒刺与毒云对 NPC/PvP 均施加 240 帧矿毒。
- 经济按现代 1.4.4 复核并应用：青柠色、45 金、非专家、研究解锁 1 次。
- 三版本配方分别注册：
  - CalRD：本工程 Seafoam Bomb + DepthCells×10 + SulphurousSand×20 + Tenebris×10 @ 秘银砧。
  - Modern 1.4.4：Seafoam Bomb + SulphurousSand×10 + Voidstone×10 + DepthCells×20 @ 秘银砧。
  - Classic 1.4.2.101：DepthCells×10 + SulphurousSand×20 + Tenebris×10 @ 秘银砧。
- 四张正式贴图与 CalRD 1.4.5.7 原件 SHA-256 一致：
  - `BallisticPoisonBomb.png` 30×38：`02BF70D710471434CB0E8F7BCF0E044DBB92A2CB2B08AA0E7C2135CD2738D2AD`
  - `BallisticPoisonBombProj.png` 20×26：`11F832A68DB1D06B98D6A21F08EF1F58D3D488DAF77AA2EC441A1D856C58C6A5`
  - `BallisticPoisonBombSpike.png` 10×24：`A37E22269A949437FAC484D86BF1492AB25960B3057AF1F93320AAD39968446B`
  - `BallisticPoisonCloud.png` 40×560：`EEF0A7F91FA6A493E653814FD261BB6361DCFD4B49BB7BAEEE9CC686A66E8356`
- `BallisticPoisonBombSpike.png` 后续由 `SupernovaSpike` 共享，不得重复导入。
- 完整构建 0 警告、0 错误；新增 C# 文件无空行；改动未提交、未推送。
- Supernova 链已完成 2/12，下一件可按支流移植 `Duststorm in a Bottle`。
## 60. 2026-12-14 Supernova 链逐件恢复：Duststorm in a Bottle
- 本件为 `Supernova` 链第三件，是 `Sealed Singularity` 的直接前置；已完成。
- 新增 4 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/DuststormInABottle.cs`
  - `Content/Projectiles/Rogue/DuststormInABottleProj.cs`
  - `Content/Projectiles/Rogue/DuststormCloud.cs`
  - `Content/Projectiles/Rogue/DuststormCloudStealth.cs`
- 战斗行为按 CalRD 1.4.5.7，用户指定基础伤害 110；25 帧周期、击退 5、弹速 12。
  普通爆炸生成 20–30 个普通沙尘云，潜行翻倍并改用冷却 4 帧、衰减 0.998、淡出更慢的潜行沙尘云。
- 经济按现代 1.4.4 复核并应用：青柠色、45 金、非专家、研究解锁 1 次。
- 三版本配方：
  - CalRD 与 Classic 1.4.2.101：Holy Water×20 + GrandScale + 原版 Sandstorm in a Bottle @ 秘银砧。
  - Modern 1.4.4：LemonNade + AncientCloth×2 + GrandScale @ 秘银砧。
- 两张正式贴图 SHA-256 均与 CalRD 1.4.5.7 原件一致：
  - `DuststormInABottle.png` 20×24：`03A0B9957F4A647B939AD5DAF9DBEA9C6434D6BBD4DC089B0037CFAD80C9EE6B`
  - `DuststormCloud.png` 38×56：`59CE4BAB652110091EFAF70F2E6CFC4E97056B4C18E5FB0103684912759E8989`
- `DuststormInABottleProj` 复用物品贴图，`DuststormCloudStealth` 复用普通云贴图；未新增空贴图。
- 完整构建 0 警告、0 错误；新增 C# 文件无空行；改动未提交、未推送。
- Supernova 链已完成 3/12，下一件可直接移植 `Sealed Singularity`。
## 61. 2026-12-14 Supernova 链逐件恢复：Sealed Singularity
- 本件为 `Supernova` 链第四件，依赖本地 `Duststorm in a Bottle` 已完成。
- 新增 4 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/SealedSingularity.cs`
  - `Content/Projectiles/Rogue/SealedSingularityProj.cs`
  - `Content/Projectiles/Rogue/SealedSingularityGore.cs`
  - `Content/Projectiles/Rogue/SealedSingularityBlackhole.cs`
- 战斗行为按 CalRD 1.4.5.7，用户指定基础伤害 260；25 帧周期、击退 5、弹速 12，
  主弹 34×34、一次穿透、180 帧寿命，前 70 帧旋转且之后每帧减速 0.96。
- 主弹消失时由所属客户端播放碎裂音效并生成黑洞与 3 枚四分之一伤碎片；
  碎片 25×25、300 帧寿命，受 0.27 重力且竖直速度上限 16，按 `ai[0]` 使用三张碎片贴图。
- 黑洞 7 帧动画、88×90 判定、5 帧同类静态受击免疫；普通范围 500、吸力 0.1，
  潜行范围 1000、吸力 0.25，初始 `ai[0] = -180` 额外延长 180 帧；
  超过 300 帧后缩放与不透明度每帧乘 0.95，缩放不大于 0.05 时销毁；PvP 命中施加 300 帧 `Blackout`。
- 黑洞潜行标志通过额外 AI 数据同步到各端，并在接收端镜像当前加载灾厄分支的潜行标记；
  主弹生成潜行黑洞后设置 `netUpdate` 确保同步。
- `CalamityCompatUtil` 新增 `ShouldAffectNPC`：已加载现代或 CalRD 时缓存并调用其原生静态判定，
  单独运行或 Classic 1.4.2.101 缺少该方法时使用原版敌怪过滤兜底；`SuperDummyNPC` 按类型名弱依赖识别。
- `DamageUtil` 新增经典分支盗贼武器面板、暴击与 CalRD 使用速度倍率接口；本件已接入，
  Supernova 链前三件尚未回改这项基类结算。
- 经济按现代 1.4.4 复核并应用：`TurquoiseRarity` 绿松石稀有度、1 铂金 50 金、非专家、研究解锁 1 次。
- 三版本配方：
  - CalRD 1.4.5.7：本工程 `Duststorm in a Bottle` + `DarkPlasma×3` @ 远古操纵机。
  - Modern 1.4.4：本工程 `Duststorm in a Bottle` + `DarkPlasma×3` @ 秘银砧。
  - Classic 1.4.2.101：无原生武器，使用本工程前置 + 原生 `DarkPlasma×3` @ 远古操纵机。
- 五张正式贴图 SHA-256 与 CalRD 1.4.5.7 原件一致：
  - `SealedSingularity.png` 34×34：`AB6FC9443B419C6F6CB42619C3155EAA2D0757B38DA52A5AFF2D7B8FEA2B6EA5`
  - `SealedSingularityBlackhole.png` 88×630：`449C31E40C81F60B1DFB80EA4AEFAE3ABDE53D0003E9D49680B64278EEC14A7C`
  - `SealedSingularityGore.png` 26×24：`704121039CB2B16F78399C81D6E9B93F38D1F46155B8F309F43E9DF199A9421F`
  - `SealedSingularityGore2.png` 14×26：`60EE52CC2666AD03469AE01ABC2E12C490EB15619B5D2E83E7694179A4051639`
  - `SealedSingularityGore3.png` 26×16：`8135C451EDF17545D476302211A98687701B50E9F2CAA22F907539EA5E290C5C`
- `SealedSingularityProj` 复用物品贴图；碎片与黑洞使用五张正式图中的四张，未新增空贴图。
- 完整构建 0 警告、0 错误；新增 C# 文件无空行；改动未提交、未推送。
- Supernova 链已完成 4/12，下一件可按链路检查 `Consecrated Water`。
## 62. 2026-12-14 会话封装：暂停在 Supernova 链第四件之后
- 当前分支 `master`，HEAD 为 `b3c043f`；本轮所有改动均未提交、未推送。
- 工作区原本已包含光噬者链、Supernova 前三件、召唤物链等大量未提交改动，均须保留，
  新会话不得回滚、清理或顺手提交无关文件。
- 本会话已完成 `Sealed Singularity` 第四件并停止；目标版本为 CalRD 1.4.5.7 战斗行为，
  经济采用现代 `CalamityModPublic-1.4.4-release` 的绿松石稀有度与 1 铂金 50 金，
  用户指定基础伤害 260。
- 本会话新增：封印奇点物品、主弹、碎片、黑洞四个 C# 文件及五张对应贴图；
  修改 `CalamityCompatUtil.cs`、`DamageUtil.cs`、`CalamityRebirth.cs`、双语本地化与工程记忆。
- `SealedSingularity` 已完成静态核查与完整构建：0 警告、0 错误；新 C# 文件无空行；
  五张贴图尺寸与 SHA-256 均与 CalRD 原件一致；未新增空贴图。
- 尚未进行进游戏回归：黑洞对多类敌怪的牵引过滤、普通/潜行吸力差异、多人同步与 PvP `Blackout`
  仍只完成源码核对和编译验证。
- 已知后续口径：`DamageUtil` 新增的经典分支盗贼伤害、暴击与 CalRD 使用速度倍率仅接入本件，
  Supernova 前三件尚未回改；若要求四件行为完全一致，需由用户确认后再统一补核。
- 早先 `Photoviscerator` 链的 `ExoLight`、`ExoLightBomb`、`ExoLightBurst` 已改用现有
  `Content/Projectiles/InvisibleProj`，但修复后尚未重新读取游戏客户端日志确认。
- 新会话恢复时：Supernova 链完成 4/12，下一步先检查第 5 件 `Consecrated Water`；
  保持“先检查、经用户确认后再移植，移植后按现代 1.4.4 核查经济”的节奏。
## 63. 2026-12-14 Supernova 链逐件恢复：Consecrated Water
- 本件为 `Supernova` 链第五件，沿用户已确认的 CalRD 1.4.5.7 战斗与资产路线恢复，
  经济按现代 1.4.4 复核；本件完成后暂停，未继续移植后续物品。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/ConsecratedWater.cs`
  - `Content/Projectiles/Rogue/ConsecratedWaterProjectile.cs`
  - `Content/Projectiles/Rogue/BlueFlamePillar.cs`
- 战斗行为按 1.4.5.7：四十八点盗贼伤害、二十九帧周期、四点五击退与十五基础弹速；
  瓶子判定二十二乘三十四、一次穿透、二百帧寿命，前七十五帧匀速旋转，之后竖直速度低于十时
  每帧增加零点一五。消失时生成三十粒蓝色水晶尘并播放碎裂音效，从顶部向下搜索最多八十格；
  命中实心物块时以图格左上角为位置生成等伤害、二点击退的火柱。潜行打击会写入次 AI 参数并
  标记潜行状态，在顶部左右各随机偏移五十六至一百零八像素后生成三道火柱。
- 火柱判定八十乘三百二十二、无限穿透、一百八十帧寿命且关闭物块碰撞；三列六行共十八帧，
  每七次更新推进一格，播放完后销毁；首帧上移半个高度，使中心对齐地面落点，并以固定白色与
  原尺寸从整张图集中裁剪绘制。
- 经济按现代 1.4.4 复核并应用：原版粉色稀有度、二十金、研究解锁 1 次。
- 三版本配方按实际加载分支注册：
  - Modern 1.4.4：`HolyWater×100 + AnyAdamantiteBar×5 + CrystalShard×10 + SoulofLight×7`
    @ 秘银砧。
  - CalRD 1.4.5.7：`HolyWater×100 + HallowedBar×5 + CrystalShard×20 + SoulofLight×7`
    @ 秘银砧。
  - Classic 1.4.2.101：无原生物品，采用与 CalRD 相同的原版材料结构
    `HolyWater×100 + HallowedBar×5 + CrystalShard×20 + SoulofLight×7` @ 秘银砧。
- 两张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `ConsecratedWater.png` 22×34：`F958572622F87B278AF8B483522EF6184C9023863946A9F225C607C9825062E7`
  - `BlueFlamePillar.png` 240×1932：`FB1D666A63BAD8A341A3D92F7E75AB4213304D2AB1352C4C38412D8DBBBB11A6`
- `ConsecratedWaterProjectile` 复用物品贴图，未新增空贴图；火柱贴图为三列六行原始图集。
- 联网与 PvP 路径已核查：潜行状态写入可同步的 `ai[1]`，并同步兼容接口与已加载灾厄分支的
  潜行标记；仅所属客户端生成火柱，避免服务端重复生成；瓶子和火柱均保持友方盗贼伤害，
  可以命中 PvP 玩家，没有额外减益结算。
- 中英文补齐物品、投掷物与火柱节点；严格解析后双方均为 786 条结构路径，类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增 3 个 C# 文件
  空行数为 0；工程手写 C# 总数为 493。
- 尚未进游戏回归：普通与潜行命中/撞墙/超时三种消失路径、无地面不生成火柱、三根火柱的
  随机偏移范围、三人称同步、PvP 伤害与三版本配方显示。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 5/12，下一件可继续补
  `DesecratedWater` 或 `SpentFuelContainer`。
## 64. 2026-12-14 Supernova 链逐件恢复：Desecrated Water
- 本件为 `Supernova` 链第六件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产，
  经济按现代 1.4.4 复核；本件完成后继续暂停，未开始后续物品。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/DesecratedWater.cs`
  - `Content/Projectiles/Rogue/DesecratedWaterProj.cs`
  - `Content/Projectiles/Rogue/DesecratedBubble.cs`
- 战斗行为按 1.4.5.7：五十五点盗贼伤害、二十九帧周期、四点五击退与十二基础弹速；
  普通攻击沿用默认单发，潜行攻击生成一枚主弹并写入潜行标记。主弹判定二十五乘二十五、
  一次穿透、三百帧寿命，并使用飞刀类投掷 AI。
- 主弹消失时播放碎裂音效并生成十粒暗色尘与二十组双速紫色魔尘；普通形态生成五至十枚魔泡，
  潜行形态生成十至十五枚，每枚造成主弹一半伤害与一点击退，并在次 AI 参数写入起始延迟标记。
- 魔泡判定二十乘二十、一次穿透、一百二十帧寿命且关闭物块碰撞；每帧放大零点零零二，
  透明度高于五十时每帧减二十，降至五十以下后保持当前值；剩余时间超过一百帧时每帧减速
  百分之零点五。剩余时间不超过一百帧后清除延迟标记，所属玩家存活时追踪六百像素内首个合法目标，
  追踪速度八、惯性权重二十，并把目标宽高的一半计入搜索半径及使用中心碰撞视线检测。
- 魔泡在剩余时间不少于一百帧时不能命中 NPC，PvP 命中同样要求剩余时间少于一百帧；
  潜行魔泡命中 NPC 或 PvP 玩家时施加一百八十帧灵液与诅咒狱火。魔泡消失时播放水泡音效并生成
  五至八粒向中心汇聚的紫色魔尘。
- `ProjUtil` 新增 `HomeInNPCFirstTarget`，保留按 NPC 数组顺序选择首个合法目标、附加目标半宽高、
  中心碰撞检测与惯性权重转向的完整公式；原 `HomeInNPC` 的最优距离行为未改动。
- 经济按现代 1.4.4 复核并应用：原版粉色稀有度、二十金、研究解锁 1 次。
- 三版本配方按实际加载分支注册：
  - Modern 1.4.4：`AnyEvilWater×100 + AnyAdamantiteBar×5 + CursedFlameIchor×5 + SoulofNight×7`
    @ 秘银砧。
  - CalRD 1.4.5.7：`AnyEvilWater×100 + HallowedBar×5 + CursedFlameIchor×5 + SoulofNight×7`
    @ 秘银砧。
  - Classic 1.4.2.101：该分支没有两个邪恶材料配方组，展开为
    `(UnholyWater / BloodWater)×100 + HallowedBar×5 + (CursedFlame / Ichor)×5 + SoulofNight×7`
    的四条组合配方 @ 秘银砧。
- 两张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `DesecratedWater.png` 22×34：`AAD728694AD6893D85F615ABA54F9A02C7919010FFD80B81FBC707764BB8887E`
  - `DesecratedBubble.png` 20×20：`CE670EC07DDDEDFB0F8E3E5727DC13DC9FD1A36409F808F9856F742668322ADA`
- `DesecratedWaterProj` 复用物品贴图，魔泡使用同名正式贴图，未新增空贴图。
- 联网与 PvP 路径已核查：主弹潜行状态通过 `SendExtraAI` 同步并在各端恢复兼容标记；魔泡的
  潜行、延迟与减益状态写入由生成端同步的 `ai[0]` / `ai[1]`；只有所属客户端生成魔泡；
  NPC 与 PvP 命中均经过一百帧门槛并分别施加灵液与诅咒狱火。
- 中英文补齐物品、主弹与魔泡节点；严格解析后双方均为 790 条结构路径，类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增 3 个 C# 文件与
  修改后的 `ProjUtil` 均无空行和尾随空白；工程手写 C# 总数为 496。
- 尚未进游戏回归：五至十五枚魔泡数量区间、半伤与一点击退、飞天/穿墙/落地生成、透明度和减速、
  一百帧不可命中门槛、首个目标追踪与物块遮挡、潜行减益、多人同步及三版本配方显示。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 6/12，下一件应补 `SpentFuelContainer`，
  之后即可满足 `TotalityBreakers` 的本地前置链。
## 65. 2026-12-14 Supernova 链逐件恢复：Spent Fuel Container
- 本件为 `Supernova` 链第七件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产，
  经济按现代 1.4.4 复核；本件完成后继续暂停，未开始后续物品。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/SpentFuelContainer.cs`
  - `Content/Projectiles/Rogue/SpentFuelContainerProjectile.cs`
  - `Content/Projectiles/Rogue/SulphuricNukesplosion.cs`
- 武器本体为五十盗贼伤害、三十五帧周期、四点五击退、十五弹速；
  普通与潜行都生成判定二十二乘三十四、一次穿透、二百帧寿命的主弹，潜行状态写入首 AI 参数。
  主弹前七十五帧匀速旋转，之后竖直速度低于十时每帧增加零点一五。
- 主弹消失时生成三十粒硫海酸尘并播放碎裂音效；所属客户端从顶部向下搜索最多八十格，
  命中实心物块后生成等伤害、二点击退的核爆。潜行状态随主弹与核爆通过额外 AI 同步。
- `SulphuricNukesplosion` 判定一百四十乘二百九十、无限穿透、三百帧寿命、关闭物块碰撞、
  初始透明度二百五十五，并启用每十一帧同类静态受击冷却。贴图为两列七行共十四帧，
  每六次更新推进一格，首帧上移半个高度使爆炸中心对齐地面；普通形态播放完即销毁。
- 潜行核爆使用同步的潜行标记进入持续区：动画播放完后把剩余寿命设为九十九帧、位置重新居中、
  静态受击冷却降为九帧，并在每帧前逻辑调用 `Projectile.Damage()`。持续区最后十五帧逐帧减少尘量；
  动画后半段每帧增加一或二点尘量，按速度五至二十四、缩放零点五至一点五向四周喷射带
  `(49, 180, 142)` 颜色的无重力硫海酸尘。
- 核爆按中心到目标矩形四角的最短距离判断两百像素命中范围，NPC 与 PvP 均生效；
  命中施加外部 `Irradiated`，普通形态六百帧、潜行形态一千二百帧，继续通过
  `CalamityCompatUtil.TryAddCalamityBuff` 在三版本间弱依赖查找。
- `CalamityCompatUtil` 新增外部尘类型缓存与 `GetFirstAvailableDustType`，并在卸载时清空缓存；
  本件优先使用当前灾厄分支的 `SulfurousSeaAcid` 尘，三分支均缺失时才回退普通绿色尘。
- `DamageUtil` 新增 `MarkRogueProjectile`，把本工程主弹和核爆同步标记到 CalRD 与经典分支的
  `CalamityGlobalProjectile.rogue` 字段；现代分支由自定义盗贼伤害职业处理，缺失字段时安全跳过。
- 经济按现代 1.4.4 复核并应用：原版粉色稀有度、二十金、研究解锁 1 次。
- 三版本获取路径：
  - Modern 与 CalRD：在 `CalamityRebirthGlobalNPC` 中递归替换 `CragmawMire` 原生
    `SpentFuelContainer` 掉落，保留各分支原有的固定、条件、概率与选项权重结构。
  - CalRD：在 `CalamityRebirthGlobalItem` 中递归替换 `AbyssalCrate` 武器池里的原生物品；
    现代若存在 `HydrothermalCrate` 且其掉落表含同名原生物品，也原位替换并保留权重。
  - Classic 1.4.2.101：该分支不存在 `CragmawMire`、对应匣子与原生物品，因此仅在该分支注册
    `HallowedBar×5 + SoulofNight×7 + (CursedFlame / Ichor)×5 @ MythrilAnvil` 两条兼容配方。
- 两张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `SpentFuelContainer.png` 22×34：`60D2D71B99C702D678929AF0CF51BA241E8A0D84B0A56A514BCE0E9A957B87F2`
  - `SulphuricNukesplosion.png` 280×2030：`DEDE63E6D4D98DEAEF144B9A2E1979E1A1089E10AC65B105E2811E3974B16C94`
- 主弹复用物品贴图，核爆使用同名正式图集；`Irradiated` 不重复造本地同名 Buff，未新增空贴图。
- 联网与 PvP 路径已核查：主弹和核爆的潜行状态通过 `SendExtraAI` / `ReceiveExtraAI` 同步，
  只有所属客户端生成核爆；`Projectile.Damage()`、静态命中冷却与角点距离范围均在本地循环中复现；
  NPC 与 PvP 命中都施加外部辐射减益。
- 中英文补齐物品、主弹与核爆节点；严格解析后双方均为 794 条结构路径，类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件
  均无空行和尾随空白；工程手写 C# 总数为 499。
- 尚未进游戏回归：普通/潜行核爆动画、Hide 后持续区、每帧伤害间隔、酸尘密度与颜色、
  两百像素角点命中、六百/一千二百帧辐射、CragmawMire 与 AbyssalCrate/HydrothermalCrate 替换、
  Classic 兼容配方、多人同步及 PvP 路径。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 7/12。`TotalityBreakers` 所需三个本地前置
  `ConsecratedWater`、`DesecratedWater`、`SpentFuelContainer` 已齐全，下一件可按链路检查
  `TotalityBreakers`。
## 66. 2026-12-14 Supernova 链逐件恢复：Totality Breakers
- 本件为 `Supernova` 链第八件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产，
  经济按现代 1.4.4 复核；本件完成后继续暂停，未开始后续物品。
- 新增 5 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/TotalityBreakers.cs`
  - `Content/Projectiles/Rogue/TotalityFlask.cs`
  - `Content/Projectiles/Rogue/TotalityTar.cs`
  - `Content/Projectiles/Rogue/TotalityFire.cs`
  - `Content/Projectiles/Rogue/TotalMeltdown.cs`
- 武器本体基础伤害后续按用户要求由五十五调整为六十四，其余为二十八帧周期、五点击退、十二弹速；
  普通攻击走默认单发生成，潜行攻击手动生成药瓶并同步潜行标记。
- `TotalityFlask` 判定二十乘二十、一次穿透、一百八十帧寿命，使用燃烧瓶投掷 AI；
  潜行形态每十帧在所属客户端原地生成一份百分之六十伤害焦油。药瓶每帧按局部偏移点
  生成火炬尘，消失时仅在所属客户端播放碎裂音效、生成等伤害 `TotalMeltdown`，
  并喷发暗色尘、烟雾与高速火炬尘，再散射二至三个百分之三十伤害焦油团。
- `TotalityTar` 判定十四乘十四、无限穿透、三十帧寿命与十帧本地 NPC 受击冷却；
  前五帧逐步施加重力，贴地时水平速度每帧乘零点九七，低速上升阶段额外乘零点八，
  下落速度上限十六。命中 NPC 时解除浸油免疫并施加六百帧浸油与二百四十帧着火；
  PvP 只施加二百四十帧着火。消失时跨端播放火焰音效与尘雾，所属客户端再散射
  二至三团等伤害火焰。
- `TotalityFire` 判定十四乘十四、无限穿透、一百二十帧寿命，注册三帧动画、两格历史位置缓存
  和零号拖尾模式；首帧随机选择动画帧，后续每七次更新推进一格，按抛射或下降状态更新朝向，
  保留重力、阻尼与速度上限公式。撞到物块时把朝向计时设为十帧且不销毁，命中 NPC 或
   PvP 玩家时施加一百二十帧着火。绘制按全部历史位置线性衰减透明度并叠加残影。
- `TotalMeltdown` 判定一百二十乘一百二十二、无限穿透、六十五帧寿命与三十帧本地命中冷却，
  注册十三帧动画和 `MinionShot` 标记，每五帧推进一格；命中 NPC 或 PvP 玩家时施加三百帧着火。
  四个新弹幕均通过 `DamageUtil.MarkRogueProjectile` 在首帧同步经典灾厄分支的盗贼全局标记。
- 经济按现代 1.4.4 复核并应用：青柠色稀有度、四十五金、研究解锁 1 次。
- 三版本配方按实际加载分支注册：
  - Modern 1.4.4：`MolotovCocktail×50 + SolarVeil×10 @ MythrilAnvil`。
  - CalRD 1.4.5.7：`MolotovCocktail×50 + SolarVeil×10 + ConsecratedWater
    + DesecratedWater + SpentFuelContainer @ MythrilAnvil`。
  - Classic 1.4.2.101：该分支不存在原生物品与 `SolarVeil`，使用
    `MolotovCocktail×50 + Ectoplasm×10 + ConsecratedWater + DesecratedWater
    + SpentFuelContainer @ MythrilAnvil` 的兼容配方。
- 四张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `TotalityBreakers.png` 30×40：`020D6E7BEB666255793E1E1BCE478A2C4E3D18D20A185E59220BE7A13DAC1C74`
  - `TotalityTar.png` 14×14：`33C6EAD30FF1A1E5771532C9BB0E60921BE9B401AF972D85DF897F60BE155B2D`
  - `TotalityFire.png` 28×42：`89D1CC5FAF42093B47D5419CCD9A46BD20D67E2AD2A6BEE4460B4ABF0AE3713B`
  - `TotalMeltdown.png` 120×1586：`788991E444C6FD6A70A8C8F5BA7508178D0B5D240FB4FDA6A92136FC8A77776F`
- `TotalityFlask` 复用物品贴图，焦油、火焰和爆炸核心使用同名正式资源，未新增空贴图。
- 联网与 PvP 路径已核查：药瓶潜行状态通过 `SendExtraAI` / `ReceiveExtraAI` 同步，潜行滴油、
  爆炸音效与爆炸核心只在所属客户端生成；焦油和火焰弹幕的生成端各自唯一；所有新建弹幕
  保持友方盗贼伤害，NPC 与 PvP 命中分别执行对应的着火/浸油规则。
- 中英文补齐物品、药瓶、焦油、火焰与爆炸核心节点；严格解析后双方均为 800 条结构路径，
  类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增 5 个 C# 文件
  均无空行和尾随空白；工程手写 C# 总数为 504。
- 尚未进游戏回归：潜行滴油节拍与数量、药瓶落地散射、焦油铺地与浸油、火焰碰撞不销毁、
  三帧与十三帧动画、火焰残影绘制、全部着火时长、三版本配方显示以及多人/PvP 路径。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 8/12，剩余 `ShockGrenade`、`Penumbra`、
  `StarofDestruction` 与 `Supernova`，下一件可按配方依赖先检查 `ShockGrenade`。
## 67. 2026-12-14 Supernova 链逐件恢复：Shock Grenade
- 本件为 `Supernova` 链第九件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产；
  经济以现代 1.4.4 中 `LegacyName("ShockGrenade")` 的对应物品 `DoomsdayDevice` 核查。
  本件完成后继续暂停，未开始后续物品。
- 新增 5 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/ShockGrenade.cs`
  - `Content/Projectiles/Rogue/ShockGrenadeProjectile.cs`
  - `Content/Projectiles/Rogue/ShockGrenadeBolt.cs`
  - `Content/Projectiles/Rogue/ShockGrenadeExplosion.cs`
  - `Content/Projectiles/Rogue/ShockTeslaAura.cs`
- 武器本体为九十盗贼伤害、十八帧周期、一点击退、七点五弹速；作为消耗品堆叠九百九十九枚，
  普通攻击走默认单发，潜行攻击手动生成并在各端同步潜行标记。
- 依据 CalRD 盗贼武器基类补充 `DamageUtil.ConsumeRogueItem`，读取 `throwingAmmoCost`
  与一次浮点随机数比较；现代与经典分支缺少该字段时保持默认必定消耗。
- `ShockGrenadeProjectile` 使用十像素判定、一次穿透、一百八十帧寿命；每帧重力增加零点一
  且上限十六，并沿朝向旋转零点二弧度。撞墙时播放碎块碰撞、把水平/竖直反弹符号写入本地 AI，
  随后立即销毁。绘制保留本体中心定位与独立十四乘三十发光层。
- 手雷消失时播放爆炸音效并由所属客户端散射五至十枚半伤追踪电击弹，弹速方向会按撞墙符号翻转、
  叠加并归一化到十；潜行形态额外播放充能音效并生成四分之一伤害的电击光环，最后生成等伤害范围爆炸。
- `ShockGrenadeBolt` 使用十像素判定、三次穿透、一百二十帧寿命与四帧动画，每七次更新推进一格，
  剩余寿命低于五十五帧后启用物块碰撞；潜行电击弹持续寻找最近合法敌怪，每帧追加二次追踪速度
  并把速度限制为十。命中 NPC 或 PvP 玩家时施加一百八十帧带电；贴图按首 AI 参数选择
  `ShockGrenadeBolt` 或 `ShockGrenadeBolt2`，消失时生成五粒电弧尘。
- `ShockGrenadeExplosion` 复用现有 `InvisibleProj` 贴图，使用三百二十像素载体但按中心到目标
  四角的最短距离执行一百像素范围命中；十帧寿命、一次命中、关闭物块碰撞并免疫水阻，
  前两帧每帧喷发五十粒八速度蓝色/亮黄色电尘，命中 NPC 或 PvP 玩家施加三百帧带电。
- `ShockTeslaAura` 使用共享 `TeslaAura` 图集，三列六行十八帧、二百四十帧寿命、九十八像素半径
  与二十帧本地 NPC 命中冷却；最后二十帧按剩余寿命淡出并补足环向电尘。命中 NPC 施加三百帧带电，
  并对可受击退的合法目标按方向执行 `Projectile.knockBack - (1 - knockBackResist)` 径向推力，
  负数截为零；PvP 命中只施加三百帧带电。
- 四个新弹幕均在首帧通过 `DamageUtil.MarkRogueProjectile` 标记经典灾厄分支的盗贼全局字段。
- 经济按现代对应物品 `DoomsdayDevice` 复核并应用：黄色稀有度、六十金、研究解锁 1 次。
- 三版本配方相同：`Grenade×10 + MartianConduitPlating×2 + Nanites×1 @ WorkBenches`，
  每次产出十枚；没有加载任何支持分支时不注册。
- 三版本获取路径：
  - CalRD：递归替换火星暴乱掉落中的原生 `ShockGrenade`，保留军官与六类步兵的普通/专家概率、
    数量范围与条件结构。
  - Modern：递归替换对应物品 `DoomsdayDevice` 的掉落，保留现代火星军官与步兵的原概率和数量。
  - Classic：该分支既无电击手雷也无现代重命名项，为火星军官追加专家 1/3、普通 1/4 的
    三至八枚掉落，为脑扰乱者、灰咕噜、巨型电击器、火星工程师、射线枪手与鳞甲骑手追加
    专家 1/4、普通 1/5 的一至四枚掉落。
- 五张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `ShockGrenade.png` 14×30：`9B91B9A4F6CBC8413833647BF324D991AAF8CDEC891E8BBA558A5A282F9BBA8A`
  - `ShockGrenadeGlow.png` 14×30：`2003DC30F5F64460C85470D5CD7F0816BACCD9665BD36B2FD0D38C7039B46174`
  - `ShockGrenadeBolt.png` 12×104：`E51493CDF945E963FFE8BB3A5F1FD792AE3F01D634D39D863DCE307840E5029C`
  - `ShockGrenadeBolt2.png` 12×104：`54C64A4E490B6EC5183F61092C3209C54AA13120672574D2D706A600D4E54C6F`
  - `TeslaAura.png` 654×1308：`7EE5FE198A409ED1568E447517526ABE1E4E62E1B6208A206F4FC2B334CB176C`
- 主弹复用物品贴图，爆炸复用工程现有 `InvisibleProj`，光环复用共享 `TeslaAura`，未新增空贴图。
- 联网与 PvP 路径已核查：主弹潜行状态通过 `SendExtraAI` / `ReceiveExtraAI` 同步；电击弹、
  光环和爆炸只由所属客户端生成，避免服务端重复；全部弹幕保持友方盗贼伤害，NPC 与 PvP
  分别执行带电、击退与光环推力规则。
- 中英文补齐物品、主弹、电击弹、爆炸与光环节点；严格解析后双方均为 806 条结构路径，
  类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件
  均无空行和尾随空白；工程手写 C# 总数为 509。
- 尚未进游戏回归：撞墙方向翻转、五至十枚电击弹、潜行追踪与光环、两次命中冷却、范围角点、
  火星掉落替换、工作台一次产出十枚、盗贼弹药消耗概率、多人同步及 PvP 路径。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 9/12，剩余 `Penumbra`、
  `StarofDestruction` 与 `Supernova`，下一件可按链路检查 `Penumbra`。
## 68. 2026-12-14 Supernova 链逐件恢复：Penumbra 与基础伤害调整
- 先按用户要求把 `TotalityBreakers` 的基础伤害从五十五调整为六十四，只修改物品
  `Item.damage` 与同步文档，其余战斗数值不变。
- `Penumbra` 为 `Supernova` 链第十件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产，
  经济按现代 1.4.4 复核；本件完成后继续暂停。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/Penumbra.cs`
  - `Content/Projectiles/Rogue/PenumbraBomb.cs`
  - `Content/Projectiles/Rogue/PenumbraSoul.cs`
- `Penumbra` 本体使用一千六百盗贼伤害、四十帧周期、十六点额外暴击、八击退、八点基础弹速、
  四十六乘三十二面板与 `SoundID.Item103`；普通攻击走默认单发，潜行攻击根据玩家中心与
  鼠标世界位置（含反转重力）计算落点，在光标附近以 `(0, -0.5)` 生成炸弹并写入次 AI 参数一。
- 经济按现代 1.4.4 的 `Penumbra` 复核并应用：`CosmicPurpleRarity` 宇宙紫稀有度、
  二铂金、研究解锁 1 次。
- 三版本配方：
  - Modern 1.4.4：`CosmiliteBar×8 + NightmareFuel×20 + RuinousSoul×6 @ CosmicAnvil`。
  - CalRD 1.4.5.7：`CosmiliteBar×6 + NightmareFuel×24 + RuinousSoul×6 @ DraedonsForge`。
  - Classic 1.4.2.101：缺少原生专属物品但材料与嘉登熔炉齐全，使用
    `CosmiliteBar×6 + NightmareFuel×24 + RuinousSoul×6 @ DraedonsForge`。
- `PenumbraBomb` 使用三十二像素判定、一百五十帧寿命、三倍更新频率、关闭物块碰撞、
  忽略水阻与全透明起始；逐帧从二百五十五淡入到十，按速度方向翻转并旋转，
  每二帧（潜行四帧）生成暗影尘，潜行同时追加随机速度的第二团暗影尘。
- 炸弹消失时所属客户端按六十度步长释放六枚普通灵魂（主弹百分之十五伤害、击退三），
  或按四十度步长释放九枚潜行灵魂（百分之八伤害）；初始向量 `(13, 13)` 整体附加
  负三十至正三十度随机旋转。随后各端喷发七十或一百粒缩放一点六的暗影尘、播放爆炸音效，
  命中框原地扩为一百一十像素并设置无限穿透与十帧本地冷却，最终以一半伤害执行一次范围命中。
  PvP 命中施加三百帧失明。
- `PenumbraSoul` 使用十八像素判定、两次穿透、一百五十帧寿命、双倍更新频率、八十初始透明度、
  十帧本地 NPC 受击冷却与关闭物块碰撞；每帧生成一粒跟随速度的暗影尘，
  次 AI 为零时调用 `ProjUtil.HomeInNPCFirstTarget`，以四百像素范围、十二追踪速度、
  三十五惯性权重和中心碰撞视线寻找首个合法目标。
- 灵魂命中 NPC 后把速度乘零点四、停止后续追踪、透明度增加二十并封顶二百五十五，
  再喷发六至十粒暗影尘；消失时喷发三十至四十粒暗影尘。两个弹幕的绘制层均按全部历史位置
  从百分之百到约百分之五线性衰减透明度并叠加残影。
- `ProjUtil` 新增 `DrawAllAfterimagesCentered`，统一承载全部历史槽位的中心化残影公式，
  由 `PenumbraBomb` 与 `PenumbraSoul` 共用；既有 `DrawAfterimages` 行为未修改。
- 三个新弹幕均通过 `DamageUtil.MarkRogueProjectile` 在首帧写入经典分支盗贼全局标记；
  炸弹的潜行状态通过 `SendExtraAI` / `ReceiveExtraAI` 同步，灵魂只由所属客户端生成。
- 两张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `Penumbra.png` 46×32：`FD18EE0C29113613ADB4E8D5AC1AB40DB243026C1EDADFDFC86FCD09E288C64E`
  - `PenumbraSoul.png` 18×38：`53CC74CA899914665FA42C3CDF8DCCC25EE2A64E542635F98DD495A0C26E73E8`
- `PenumbraBomb` 复用物品贴图，灵魂使用同名正式贴图，未新增空贴图。
- 中英文补齐物品、炸弹与灵魂节点；严格解析后双方均为 810 条结构路径，类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件
  均无空行和尾随空白；工程手写 C# 总数为 512。
- 尚未进游戏回归：`TotalityBreakers` 的六十四面板、反转重力光标落点、六/九枚灵魂扇面与随机旋转、
  炸弹淡入和残影、灵魂追踪与两次穿透、范围半伤、PvP 失明、三版本配方及多人同步。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 10/12，剩余 `StarofDestruction` 与
  `Supernova`，下一件应检查 `StarofDestruction`。
## 69. 2026-12-14 Supernova 链逐件恢复：Star of Destruction
- 本件为 `Supernova` 链第十一件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产，
  经济按现代 1.4.4 复核；本件完成后继续暂停，未开始最终 `Supernova`。
- 新增 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/StarofDestruction.cs`
  - `Content/Projectiles/Rogue/DestructionStar.cs`
  - `Content/Projectiles/Rogue/DestructionBolt.cs`
- `StarofDestruction` 本体基础伤害后续按用户要求由一百五十调整为四百三十八，其余为三十八帧周期、十击退、五点基础弹速、
  九十四乘九十四面板与 `SoundID.Item1`；普通攻击走默认单发，潜行攻击手动生成星体并写入
  次 AI 参数一和同步潜行标记。
- 经济按现代 1.4.4 复核并应用：原版红色稀有度、一铂金、研究解锁 1 次。
- 三版本配方：
  - Modern 1.4.4：原生 `MeldBlob×18 @ LunarCraftingStation`。
  - CalRD 1.4.5.7：原生 `MeldiateBar×10 @ LunarCraftingStation`。
  - Classic 1.4.2.101：缺少专属物品但材料与制作站齐全，使用
    `MeldiateBar×10 @ LunarCraftingStation`。
- `DestructionStar` 使用九十四像素绘制尺寸、四十七像素圆形判定、十六次穿透、十帧本地
  NPC 受击冷却、三百帧寿命，并忽略水阻与物块碰撞；每八次更新有八分之一概率生成跟随一半
  速度的暗色尘，并按水平速度符号每帧旋转八度。命中 NPC 或 PvP 玩家时累计目标数，
  潜行形态或计数超过十六时固定为十六。
- 星体消失时播放爆炸音效并生成十团扩张烟雾；所属客户端按当前命中数释放等量毁灭弹，
  每枚造成星体一半伤害、零击退，并以方向范围一百、速度七至十的随机速度飞出。
  普通形态未命中目标时不生成毁灭弹，潜行形态固定生成十六枚。
- `DestructionBolt` 使用十二像素判定、一次穿透、双倍更新频率、三百帧寿命并关闭物块碰撞；
  初始透明度二百五十五，每帧减少八，透明度低于一百二十八后才允许造成伤害。
- 毁灭弹在透明度低于一百二十八后以五帧周期扫描三百像素内首个有视线的合法 NPC；
  四像素内直接自毁，锁定后以三十权重把速度平滑转向目标中心方向的六点速度，
  目标失效时重置搜索，接近到十像素内时自毁；目标索引写入首 AI 参数并经 `netUpdate` 同步。
- 毁灭弹消失时保持中心不变，把命中框扩成五十像素、设置无限穿透与十帧本地冷却，
  执行一次范围伤害并播放爆炸音效；随后生成二十粒高扩散烟雾、四十五轮双速暗尘与九轮
  四向烟雾 Gore，保留旧式速度倍率和烟雾缩放流程。
- `DestructionBolt` 保留十格历史位置缓存与一号拖尾模式，并按两步取样绘制残影；
  `DestructionStar` 保留物品贴图中心绘制；两者均在首帧写入经典分支盗贼全局标记。
- 两张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `StarofDestruction.png` 94×94：`7F5CB761EB43CA761CDAC22DBB61DCC1B98B1B93C4DF5FF0BB6040CEB8E574CE`
  - `DestructionBolt.png` 30×106：`F56337E3A311BD756BD8F6AF6641F01C63998619E341859410DFB445F851E3D7`
- 星体复用物品贴图，毁灭弹使用同名正式贴图，未新增空贴图。
- 中英文补齐物品、星体与毁灭弹节点；严格解析后双方均为 814 条结构路径，类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件
  均无空行和尾随空白；工程手写 C# 总数为 515。
- 尚未进游戏回归：命中计数上限、潜行十六弹、毁灭弹显形与锁定目标、三十权重转向、
  接近自毁、五十像素爆炸、Gore 与残影、PvP 计数、三版本配方及多人同步。
- 本次改动尚未提交、未推送；`Supernova` 链已完成 11/12，仅剩最终 `Supernova`。
## 70. 2026-12-14 Supernova 链完成：Supernova
- 本件为 `Supernova` 链第十二件，沿既有口径恢复 CalRD 1.4.5.7 战斗与资产，
  经济按现代 1.4.4 复核；完成后 `Supernova` 链 12/12 件本地闭环全部齐备。
- 新增 5 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/Supernova.cs`
  - `Content/Projectiles/Rogue/SupernovaBomb.cs`
  - `Content/Projectiles/Rogue/SupernovaBoom.cs`
  - `Content/Projectiles/Rogue/SupernovaHoming.cs`
  - `Content/Projectiles/Rogue/SupernovaSpike.cs`
- `Supernova` 本体使用二千二百五十盗贼伤害；攻击周期后续按用户要求由二十四帧调整为十九帧，基础弹速由十六调整为二十，八击退、
  三十四乘三十六面板与 `SoundID.Item15`；普通攻击走默认单发，潜行攻击手动生成炸弹并同步标记。
- 经济按现代 1.4.4 复核并应用：`ExoticRainbowRarity` 虹彩稀有度、二铂金四十金、研究解锁 1 次。
- 三版本配方：
  - Modern 1.4.4：本工程 `SealedSingularity + StarofDestruction + TotalityBreakers
    + BallisticPoisonBomb`，加原生 `MiracleMatter` @ 嘉登熔炉。
  - CalRD 1.4.5.7：本工程 `TotalityBreakers + BallisticPoisonBomb + ShockGrenade×200
    + Penumbra + StarofDestruction + SealedSingularity`，加原生 `AuricBar×4` @ 嘉登熔炉。
  - Classic 1.4.2.101：保留六个本地前置，按既有 `CRUtil.TryAddClassicAuricBar` 规则
    把四块圣金源锭换算为二十金源矿与四份龙魂碎片 @ 嘉登熔炉。
- `SupernovaBomb` 使用三十四像素判定、一次穿透、二百帧寿命并保留物块碰撞；每帧生成
  三型能量尘与半强度彩虹灯光，十拍后施加重力并把贴地水平速度每帧乘零点九七。
  潜行形态每八帧由所属客户端在正上方生成一枚八成伤害追踪能量。
- 炸弹消失时原地扩为一百二十八像素、播放爆炸音效；所属客户端生成等伤害范围爆炸、
  三至四枚六成伤害尖刺，以及沿速度方向按六十度扇面成对伸出的六枚五成伤害追踪能量。
  各端再喷发随机能量尘、九轮双速火炬尘与三轮爆炸烟雾 Gore。
- `SupernovaBoom` 使用五列四行共二十帧动画、四百零八乘四百一十绘制尺寸、二百零四点五像素
  角点半径与十六帧本地 NPC 受击冷却；每四帧推进一格并沿中心添加半强度彩虹灯光。
- `SupernovaHoming` 使用八像素判定、一次穿透，前八十九拍速度每帧乘零点九八且不可命中；
  九十拍起开启额外更新，以五百像素加目标半宽高、中心碰撞视线、首个合法目标、
  二十惯性权重与十二期望速度追踪，无目标立即消散。消失时扩成二十四像素并生成
  `DustID.BoneTorch` 色的三十六粒椭圆爆发尘。
- `SupernovaSpike` 使用十像素 Nail 判定、三次穿透、三倍更新频率与五帧本地 NPC 冷却，
  逐帧淡入并循环推进六段十五步彩虹色及对应灯光；消失时扩成三十二像素并生成能量尘与
  两轮带当前红色通道的彩色火炬尘。
- `BuffUtil` 新增 NPC 与 PvP 玩家两份 `ApplyExoDebuffs`：原版灵液、诅咒狱火、霜燃、着火
  各一百二十帧，外部 `ExoFreeze` 三十帧，`BrimstoneFlames`、`GlacialState`、`Plague`、
  `HolyFlames` 各一百二十帧；缺失的外部减益安全跳过。
- `ProjUtil` 新增 `GetSupernovaDustType`，固定先二选一、再四分之一替换为第三型彩虹尘的
  随机顺序；`SupernovaBomb` 等弹幕均复用该入口。
- 两张正式贴图与 CalRD 1.4.5.7 原件逐字节一致：
  - `Supernova.png` 34×36：`A1B8177C5B6180420E9225F75CB1876C059558B45AECD74CFB2C81C05B5638EB`
  - `SupernovaBoom.png` 2040×1640：`6863E5D65A09253E427A4403EE4AF94EF9220EEFDB3D27CF6E6500F1BE8EF620`
- 炸弹复用物品贴图，追踪能量复用现有 `InvisibleProj`，尖刺复用现有
  `BallisticPoisonBombSpike`，未新增空贴图。
- 中英文补齐物品、炸弹、爆炸、追踪能量与尖刺节点；严格解析后双方均为 820 条结构路径，
  类型与路径差异为 0。
- 当前验证：完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件
  均无空行和尾随空白；工程手写 C# 总数为 520。
- 尚未进游戏回归：潜行飞行能量、炸弹爆炸扇面、追踪能量显形与追踪、二十帧大型爆炸、
  彩虹尖刺色相与光效、外神减益组、三版本全链配方及多人/PvP 路径。
- 本次改动尚未提交、未推送；`Supernova` 链 12/12 件已齐备：
  `Supernova`、`TotalityBreakers`、`BallisticPoisonBomb`、`ShockGrenade`、`Penumbra`、
  `StarofDestruction`、`SealedSingularity`、`ConsecratedWater`、`DesecratedWater`、
  `SpentFuelContainer`、`SeafoamBomb`、`DuststormInABottle`。
## 71. 2026-12-14 按用户要求移除 Supernova 以便排查卡顿
- 用户反馈游戏再次卡住，要求先删掉 `Supernova` 做隔离测试；本次只移除该武器及其专属链，
  保留其余 11 件本地前置与所有无关改动。
- 删除 5 个 C# 文件：
  - `Content/Items/Weapons/Rogue/Supernova.cs`
  - `Content/Projectiles/Rogue/SupernovaBomb.cs`
  - `Content/Projectiles/Rogue/SupernovaBoom.cs`
  - `Content/Projectiles/Rogue/SupernovaHoming.cs`
  - `Content/Projectiles/Rogue/SupernovaSpike.cs`
- 删除 2 张专属贴图：
  - `Content/Items/Weapons/Rogue/Supernova.png`
  - `Content/Projectiles/Rogue/SupernovaBoom.png`
- 移除中英文物品、炸弹、爆炸、追踪能量与尖刺共 6 条本地化节点；
  严格解析后双方均为 814 条结构路径，类型与路径差异为 0。
- 移除仅由超新星使用的公共辅助：
  - `BuffUtil.ApplyExoDebuffs(NPC)` 与 `BuffUtil.ApplyExoDebuffs(Player)`。
  - `ProjUtil.GetSupernovaDustType` 及其三个私有尘类型常量。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；源码检索无 `Supernova` 类型引用，
  编译后 `CalamityRebirth.dll` 中也不含 `SupernovaBomb`、`SupernovaBoom`、`SupernovaHoming`
  或 `SupernovaSpike` 符号；工程手写 C# 总数回到 515。
- 当前 `Supernova` 链状态回到 11/12，仅最终 `Supernova` 本体及四个专属弹幕不在工作区。
  若隔离测试仍卡顿，则问题不在当前本地超新星实现；若测试正常，再按本记录恢复或重做。
- 本次删除未提交、未推送。
## 72. 2026-12-14 按用户要求移除整条 Supernova 链并保存备份
- 用户要求完整移除 `Supernova` 链并先保存备份；活动工程现不再包含该链的任何武器、
  专属弹幕、贴图、本地化、掉落替换或链专用公共辅助。
- 全链备份位于工程同级目录：
  `C:\Users\28155\Documents\My Games\Terraria\tModLoader\ModSources\CalamityRebirth-Backups\SupernovaChain_2026-12-14_234559.zip`
  - 压缩包 SHA-256：`1C2B9D2BFEF8B6E929721581CC33CE5224BBCAC5208833D6A94AE8922761A485`，389,369 字节。
  - 共 89 个条目：74 个当时活动工程中的链文件（41 个 C#、33 个 PNG/资源）、
    9 个共享文件快照、`README.txt` 与 `manifest.txt`。
  - 共享快照包含移除前的 `AGENTS.md`、`CalamityRebirth.cs`、`CalamityCompatUtil.cs`、
    `DamageUtil.cs`、`ProjUtil.cs`、`CalamityRebirthGlobalNPC.cs`、`CalamityRebirthGlobalItem.cs`
    与中英文 Hjson，便于后续参考或恢复。
  - 备份包含除先前已单独移除的 `Supernova` 本体及其四个弹幕之外的其余 11 件本地链物品；
    最终 `Supernova` 本身不在该压缩包内。
- 本次删除 74 个活动文件：
  - 11 个链物品及其贴图/发光贴图与 4 个专属弹幕源码。
  - 33 个专属 PNG 资源与共享的 `Content/Projectiles/Typeless/TeslaAura.png`。
  - `Utilities/IStealthStrikeProjectile.cs`。
- 清理 51 条双语本地化结构路径：11 个物品块与 29 个弹幕显示名；严格解析后中英文均为
  763 条结构路径，差异为 0。
- 清理链专用共享代码：
  - `CalamityCompatUtil` 的 `ShouldAffectNPC`、`IsSuperDummyNPC`、NPC 过滤缓存、
    外部尘类型缓存与对应清理方法。
  - `ProjUtil` 的 `RandomVelocity`、`HomeInNPCFirstTarget`、`DrawAllAfterimagesCentered`。
  - `DamageUtil` 的链专用盗贼武器倍率/暴击/速度、盗贼消耗概率、潜行标记、
    盗贼全局弹幕字段与相关初始化。
  - `CalamityRebirthGlobalNPC` 的乏燃料容器、电击手雷/DoomsdayDevice 掉落替换。
  - `CalamityRebirthGlobalItem` 的乏燃料容器匣子替换。
  - `CalamityRebirth.Unload` 中对应的尘/NPC 缓存清理调用。
- 已保留与本链无关的 `AbyssalMirrorProjectile`、`EclipseMirrorBurst`、`NanotechBlade`、
  `ReaverLifeShard` 等盗贼相关文件。
- 完整构建 0 警告、0 错误，`CalamityRebirth.tmod` 重新生成为 3,639,617 字节；
  源码检索与程序集符号检索均无任何链内类型残留，工程手写 C# 总数为 474。
- 备份已移到工程目录之外，避免 tModLoader 把 ZIP 打进活动 `.tmod`。
- 本次移除与备份未提交、未推送。
## 73. 2026-12-15 按用户要求逐件恢复 Supernova 链：Seafoam Bomb
- 用户要求恢复整条 `Supernova` 链，但采用“恢复一件、用户进游戏测试一件”的方式定位卡顿原因；
  本次只恢复链内第一件 `Seafoam Bomb / 海沫炸弹`，其余 11 件继续保持移除状态。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 3 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/SeafoamBomb.cs`
  - `Content/Projectiles/Rogue/SeafoamBombProj.cs`
  - `Content/Projectiles/Rogue/SeafoamBubble.cs`
- 只恢复该件所需的最小潜行兼容能力：
  - 新增 `Utilities/IStealthStrikeProjectile.cs`，供本地弹幕保存潜行分支状态。
  - `DamageUtil` 重新加入 `StealthStrikeAvailable`、`MarkStealthStrike` 和外部全局弹幕布尔字段写入；
    现代版与 CalRD 读取各自原生潜行状态和 `CalamityGlobalProjectile` 字段，经典 1.4.2.101
    按当前潜行达到上限判断并保留本地接口标记。
  - 没有恢复后续链条使用的 `MarkRogueProjectile`、`RandomVelocity`、`HomeInNPCFirstTarget`、
    内置盗贼倍率或对 DoomsdayDevice 等物品的替换，避免把其他件的变量带进首件测试。
- 战斗行为保持原恢复记录：十二点盗贼伤害、二十五帧周期、八点击退与弹速；普通爆炸生成一个
  海沫泡，潜行投掷加速至四分之三倍并生成五个随机偏移海沫泡；海沫泡每六十拍伤害翻倍。
- 三版本配方保持原口径：现代 `Bomb×25 + SeaPrism×10 + PearlShard @ Anvils`；
  经典 1.4.2.101 与 CalRD 为 `Bomb×25 + SeaPrism×10 @ Anvils`。
- 三张二进制资源恢复后与备份逐字节一致：
  - `SeafoamBomb.png`：`154CED436FA828364627E54F985B04800D8B36DB1998823F37703DC6BA822620`
  - `SeafoamBombProj.png`：`BFABBFE5C3E59A6E63A6DECF6FCB32ECAEFCD46A59FC0D07AE23DB82898209E3`
  - `CoralBubble.png`：`0AC5159AD1F5A00D2B6C27004EF93D4DBAC752548CCDE9773F4334F93B9AC1F1`
- 中英文 Hjson 严格解析成功，双方均为 767 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件空行数为 0；
  工程手写 C# 总数变为 478。
- 本次改动未提交、未推送；等待用户只测试海沫炸弹的合成、普通投掷、潜行投掷、海沫泡伤害翻倍、
  多人同步与卡顿表现，再决定是否恢复第二件。
## 74. 2026-12-15 逐件恢复 Supernova 链：Ballistic Poison Bomb
- 用户已测试海沫炸弹，确认它不是卡顿原因；本次继续恢复链内第二件
  `Ballistic Poison Bomb / 弹道毒弹`，其余 10 件继续保持移除状态。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 4 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/BallisticPoisonBomb.cs`
  - `Content/Projectiles/Rogue/BallisticPoisonBombProj.cs`
  - `Content/Projectiles/Rogue/BallisticPoisonBombSpike.cs`
  - `Content/Projectiles/Rogue/BallisticPoisonCloud.cs`
- 共享逻辑只新增本件所需的 `ProjUtil.RandomVelocity`；继续复用上一件已恢复的
  `StealthStrikeAvailable`、`MarkStealthStrike`、`IStealthStrikeProjectile`，以及现有
  `StickToTiles` 与 `ExpandHitboxBy`；未恢复后续链条专用的 `HomeInNPCFirstTarget`、
  `MarkRogueProjectile` 或掉落替换。
- 战斗行为保持原恢复记录：五十点盗贼伤害、二十六帧周期、六点五击退与十二基础弹速；
  普通投掷单发，潜行攻击按逐步递减的散布扇形投出三枚。主弹粘附方块并受重力下坠，
  消失时按一百二十八像素范围爆炸，生成三至四枚半伤毒刺与八至十二个四分之一伤毒云；
  毒刺与毒云对 NPC/PvP 均施加二百四十帧毒液。
- 配方按三分支注册：Modern 1.4.4 为本工程海沫炸弹 + `SulphurousSand×10 + Voidstone×10
  + DepthCells×20 @ MythrilAnvil`；CalRD 1.4.5.7 为本工程海沫炸弹 + `DepthCells×10
  + SulphurousSand×20 + Tenebris×10 @ MythrilAnvil`；Classic 1.4.2.101 不含海沫炸弹前置，
  只消耗 `DepthCells×10 + SulphurousSand×20 + Tenebris×10 @ MythrilAnvil`。
- 四张贴图恢复后尺寸与 SHA-256 均与备份一致：
  - `BallisticPoisonBomb.png` 30×38：`02BF70D710471434CB0E8F7BCF0E044DBB92A2CB2B08AA0E7C2135CD2738D2AD`
  - `BallisticPoisonBombProj.png` 20×26：`11F832A68DB1D06B98D6A21F08EF1F58D3D488DAF77AA2EC441A1D856C58C6A5`
  - `BallisticPoisonBombSpike.png` 10×24：`A37E22269A949437FAC484D86BF1492AB25960B3057AF1F93320AAD39968446B`
  - `BallisticPoisonCloud.png` 40×560：`EEF0A7F91FA6A493E653814FD261BB6361DCFD4B49BB7BAEEE9CC686A66E8356`
- 中英文 Hjson 严格解析成功，双方均为 772 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件空行数为 0；
  工程手写 C# 总数变为 482。
- 本次改动未提交、未推送；等待用户只测试弹道毒弹的三版本配方、粘墙与爆炸、毒刺/毒云数量与
  伤害、二百四十帧毒液、普通与潜行投掷、多人/PvP 以及卡顿表现，再决定是否恢复第三件。
## 75. 2026-12-15 逐件恢复 Supernova 链：Duststorm in a Bottle
- 用户已测试弹道毒弹，确认它不是卡顿原因；本次继续恢复链内第三件
  `Duststorm in a Bottle / 瓶中沙尘暴`，其余 9 件继续保持移除状态。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 4 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/DuststormInABottle.cs`
  - `Content/Projectiles/Rogue/DuststormInABottleProj.cs`
  - `Content/Projectiles/Rogue/DuststormCloud.cs`
  - `Content/Projectiles/Rogue/DuststormCloudStealth.cs`
- 本件没有新增共享代码：继续复用上一件恢复的 `ProjUtil.RandomVelocity`，以及前两件已经恢复的
  `StealthStrikeAvailable`、`MarkStealthStrike` 和 `IStealthStrikeProjectile`。
- 战斗行为保持原恢复记录：用户指定的 110 点盗贼伤害、25 帧周期、5 点击退与 12 基础弹速；
  投掷物使用飞刀 AI、20 像素判定和 180 帧寿命，消失时生成十五粒沙尘。普通爆炸生成 20–30 个
  普通沙尘云；潜行爆炸数量翻倍，并改用命中冷却 4 帧、速度衰减 0.998、淡出更慢的潜行沙尘云。
- 三版本配方：CalRD 与 Classic 1.4.2.101 使用 `HolyWater×20 + GrandScale
  + SandstorminaBottle @ MythrilAnvil`；Modern 1.4.4 使用 `LemonNade + AncientCloth×2
  + GrandScale @ MythrilAnvil`。
- 两张二进制资源恢复后尺寸与 SHA-256 均与备份一致：
  - `DuststormInABottle.png` 20×24：`03A0B9957F4A647B939AD5DAF9DBEA9C6434D6BBD4DC089B0037CFAD80C9EE6B`
  - `DuststormCloud.png` 38×56：`59CE4BAB652110091EFAF70F2E6CFC4E97056B4C18E5FB0103684912759E8989`
- 中英文 Hjson 严格解析成功，双方均为 777 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增 C# 文件空行数为 0；
  工程手写 C# 总数变为 486。
- 本次改动未提交、未推送；等待用户只测试瓶中沙尘暴的三版本配方、普通与潜行云数量、淡出与
  命中冷却、持续连投时云体累积、多人/PvP 以及卡顿表现，再决定是否恢复第四件。
## 76. 2026-12-15 逐件恢复 Supernova 链：Sealed Singularity
- 用户已测试瓶中沙尘暴，确认它没有问题，并提醒移植时继续严格注意链条。本次恢复链内第四件
  `Sealed Singularity / 封印奇点`；其本地直接前置为已恢复的 `Duststorm in a Bottle`。
  `Totality Breakers` 仍缺圣化之水、亵渎之水与乏燃料容器三件本地前置，没有提前恢复。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 4 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/SealedSingularity.cs`
  - `Content/Projectiles/Rogue/SealedSingularityProj.cs`
  - `Content/Projectiles/Rogue/SealedSingularityGore.cs`
  - `Content/Projectiles/Rogue/SealedSingularityBlackhole.cs`
- 只恢复本件所需的两组共享能力：
  - `DamageUtil` 新增 `ApplyRogueWeaponDamage`、`GetRogueWeaponCritBonus` 与
    `GetRogueWeaponUseSpeedMultiplier`，为经典两个分支补上独立盗贼面板、暴击和 CalRD 使用速度修正；
    没有恢复后续乏燃料容器所需的消耗品判定，也没有恢复后续件的 `MarkRogueProjectile`。
  - `CalamityCompatUtil` 新增 `ShouldAffectNPC`、`IsSuperDummyNPC`、原生 NPC 牵引过滤委托缓存、
    超级假人类型缓存和原版兜底筛选；`CalamityRebirth.Unload` 同步调用 `ClearNpcBindings`。
- 战斗行为保持原恢复记录：用户指定 260 点盗贼伤害、25 帧周期、5 点击退与 12 基础弹速；
  主弹 34×34、一次穿透、180 帧寿命，前 70 帧旋转，之后每帧减速至百分之九十六。主弹消失时生成
  黑洞与 3 枚四分之一伤害碎片；碎片 25×25、300 帧寿命，每帧重力 0.27、竖直速度上限 16，
  并分别使用三张碎片贴图。
- 黑洞为七帧动画、88×90 判定与五帧同类静态受击免疫；普通范围 500、吸力 0.1，潜行范围 1000、
  吸力 0.25，并以初始 `ai[0] = -180` 延长 180 帧。活动超过 300 帧后缩放与不透明度每帧乘 0.95，
  缩放不大于 0.05 时销毁；PvP 命中施加 300 帧原版 `Blackout`。
- 配方按三分支注册：CalRD 1.4.5.7 为本工程瓶中沙尘暴 + `DarkPlasma×3 @ LunarCraftingStation`；
  Modern 1.4.4 为本工程瓶中沙尘暴 + `DarkPlasma×3 @ MythrilAnvil`；Classic 1.4.2.101 没有原生
  对应物，使用本工程前置 + `DarkPlasma×3 @ LunarCraftingStation`。
- 五张二进制资源恢复后尺寸与 SHA-256 均与备份一致：
  - `SealedSingularity.png` 34×34：`AB6FC9443B419C6F6CB42619C3155EAA2D0757B38DA52A5AFF2D7B8FEA2B6EA5`
  - `SealedSingularityBlackhole.png` 88×630：`449C31E40C81F60B1DFB80EA4AEFAE3ABDE53D0003E9D49680B64278EEC14A7C`
  - `SealedSingularityGore.png` 26×24：`704121039CB2B16F78399C81D6E9B93F38D1F46155B8F309F43E9DF199A9421F`
  - `SealedSingularityGore2.png` 14×26：`60EE52CC2666AD03469AE01ABC2E12C490EB15619B5D2E83E7694179A4051639`
  - `SealedSingularityGore3.png` 26×16：`8135C451EDF17545D476302211A98687701B50E9F2CAA22F907539EA5E290C5C`
- 中英文 Hjson 严格解析成功，双方均为 782 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件空行数为 0；
  工程手写 C# 总数变为 490；当前 Supernova 链已恢复 4/12。
- 本次改动未提交、未推送；等待用户只测试封印奇点的三版本配方、普通/潜行黑洞的时长与吸力、
  NPC 过滤与视线、碎片重力/三贴图、缩放消失、多人同步、PvP 失明和卡顿表现，再恢复下一条
  符合依赖关系的支流前置。
## 77. 2026-12-15 逐件恢复 Supernova 链：Consecrated Water
- 用户已测试封印奇点，确认它没有问题；本次按依赖关系继续恢复 `Totality Breakers` 的第一件
  本地前置 `Consecrated Water / 圣化之水`。本件没有额外本地武器前置，使用原版材料与已加载的
  灾厄分支材料；`Totality Breakers` 仍缺亵渎之水与乏燃料容器，没有提前恢复。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 3 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/ConsecratedWater.cs`
  - `Content/Projectiles/Rogue/ConsecratedWaterProjectile.cs`
  - `Content/Projectiles/Rogue/BlueFlamePillar.cs`
- 本件没有新增共享代码：继续复用已恢复的 `StealthStrikeAvailable`、`MarkStealthStrike`、
  `IStealthStrikeProjectile` 与经典分支盗贼面板/暴击/使用速度接口。
- 战斗行为保持原恢复记录：四十八点盗贼伤害、二十九帧周期、四点五击退与十五基础弹速；
  投掷物 22×34、一次穿透、二百帧寿命，前七十五帧旋转，之后竖直速度低于十时每帧增加零点一五。
  消失时生成三十粒蓝色水晶尘并播放碎裂音效，从顶部向下搜索最多八十格，命中实心物块时以
  图格左上角为位置生成等伤害、二点击退的火柱。
- 普通投掷生成一道火柱，潜行打击把状态写入次 AI 参数并在顶部左右偏移五十六至一百零八像素后
  生成三道火柱；状态通过 `SendExtraAI`/`ReceiveExtraAI` 同步并恢复外部潜行标记。火柱
  80×322、无限穿透、180 帧寿命、关闭物块碰撞，三列六行共十八帧，每七次更新推进一格，
  首帧上移半个高度对齐地面；绘制采用固定白色与原尺寸裁剪。
- 经济按现代 1.4.4 为粉色稀有度、二十金、研究解锁 1 次。
- 三版本配方按实际加载分支注册：Modern 1.4.4 为 `HolyWater×100 + AnyAdamantiteBar×5
  + CrystalShard×10 + SoulofLight×7 @ MythrilAnvil`；CalRD 1.4.5.7 与 Classic 1.4.2.101
  为 `HolyWater×100 + HallowedBar×5 + CrystalShard×20 + SoulofLight×7 @ MythrilAnvil`。
- 两张二进制资源恢复后尺寸与 SHA-256 均与备份一致：
  - `ConsecratedWater.png` 22×34：`F958572622F87B278AF8B483522EF6184C9023863946A9F225C607C9825062E7`
  - `BlueFlamePillar.png` 240×1932：`FB1D666A63BAD8A341A3D92F7E75AB4213304D2AB1352C4C38412D8DBBBB11A6`
- 中英文 Hjson 严格解析成功，双方均为 786 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增 C# 文件空行数为 0；
  工程手写 C# 总数变为 493；当前 Supernova 链已恢复 5/12。
- 本次改动未提交、未推送；等待用户只测试圣化之水的三版本配方、普通/潜行火柱数量、落地与
  无地面场景、随机偏移、动画、多人同步、PvP 以及卡顿表现，再恢复下一条支流前置。
## 78. 2026-12-15 逐件恢复 Supernova 链：Desecrated Water
- 用户已测试圣化之水，确认没有问题；本次继续恢复 `Totality Breakers` 的第二件本地前置
  `Desecrated Water / 亵渎之水`。当前该合成公式仍缺 `Spent Fuel Container`，所以没有恢复
  `Totality Breakers`；其余后续 `Shock Grenade`、`Penumbra`、`StarofDestruction` 与最终
  `Supernova` 也继续保持移除。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 3 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/DesecratedWater.cs`
  - `Content/Projectiles/Rogue/DesecratedWaterProj.cs`
  - `Content/Projectiles/Rogue/DesecratedBubble.cs`
- `ProjUtil` 只新增本件依赖的 `HomeInNPCFirstTarget`：按 NPC 数组顺序选首个合法目标，把目标
  半宽高计入范围，按中心碰撞检测物块视线，并用惯性权重转向；原 `HomeInNPC` 的最优距离行为
  保持不变。其他潜行、面板、暴击、使用速度与外部模组查询继续复用现有实现。
- 战斗行为保持原恢复记录：五十五点盗贼伤害、二十九帧周期、四点五击退与十二基础弹速；
  主弹 25×25、一次穿透、三百帧寿命并使用飞刀类投掷 AI。消失时播放碎裂音效、生成十粒暗色尘
  与二十轮双速紫色魔尘；普通形态生成五至十枚魔泡，潜行形态生成十至十五枚，每枚半伤、一点击退。
- 魔泡 20×20、一次穿透、一百二十帧寿命且关闭物块碰撞；每帧放大 0.002，透明度高于五十时
  每帧减少二十，剩余时间超过一百帧时每帧减速至 99.5%。进入最后一百帧后清除延迟标记并在
  所属玩家存活时追踪六百像素内首个目标，追踪速度八、惯性权重二十。剩余时间不少于一百帧时
  不可命中 NPC 或 PvP 玩家；潜行魔泡命中后对 NPC/PvP 施加一百八十帧灵液与诅咒狱火。
- 经济按现代 1.4.4 为粉色稀有度、二十金、研究解锁 1 次。
- 三版本配方按实际加载分支注册：
  - Modern 1.4.4：`AnyEvilWater×100 + AnyAdamantiteBar×5 + CursedFlameIchor×5
    + SoulofNight×7 @ MythrilAnvil`。
  - CalRD 1.4.5.7：`AnyEvilWater×100 + HallowedBar×5 + CursedFlameIchor×5
    + SoulofNight×7 @ MythrilAnvil`。
  - Classic 1.4.2.101：将邪恶水与邪恶材料展开为 `(UnholyWater / BloodWater)×100
    + HallowedBar×5 + (CursedFlame / Ichor)×5 + SoulofNight×7` 的四条组合配方。
- 两张二进制资源恢复后与备份逐字节一致：
  - `DesecratedWater.png` 22×34：`AAD728694AD6893D85F615ABA54F9A02C7919010FFD80B81FBC707764BB8887E`
  - `DesecratedBubble.png` 20×20：`CE670EC07DDDEDFB0F8E3E5727DC13DC9FD1A36409F808F9856F742668322ADA`
- 中英文 Hjson 严格解析成功，双方均为 790 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件空行数为 0；
  工程手写 C# 总数变为 496；当前 Supernova 链已恢复 6/12。
- 本次改动未提交、未推送；等待用户只测试亵渎之水的三版本配方、普通/潜行魔泡数量、半伤与
  延迟门槛、追踪与物块遮挡、潜行减益、多人/PvP 与卡顿表现，再恢复第三件 `Totality Breakers`
  前置 `Spent Fuel Container`。
## 79. 2026-12-15 逐件恢复 Supernova 链：Spent Fuel Container
- 用户已测试亵渎之水，确认没有问题；本次恢复 `Totality Breakers` 的第三件本地前置
  `Spent Fuel Container / 乏燃料容器`。至此 `ConsecratedWater`、`DesecratedWater` 与
  `SpentFuelContainer` 三个本地前置均已闭合，下一件才可恢复 `Totality Breakers`；其后的
  `Shock Grenade`、`Penumbra`、`StarofDestruction` 与 `Supernova` 仍未恢复。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 3 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/SpentFuelContainer.cs`
  - `Content/Projectiles/Rogue/SpentFuelContainerProjectile.cs`
  - `Content/Projectiles/Rogue/SulphuricNukesplosion.cs`
- 恢复本件所需的共享能力：
  - `CalamityCompatUtil` 增加外部尘类型缓存、`GetDustType`、`GetFirstAvailableDustType`
    与 `ClearDustTypeCache`；`CalamityRebirth.Unload` 调用清空尘缓存。硫海酸尘按
    `CalamityMod → CalRD → CalamityModClassicPreTrailer` 查找，三分支均缺失时回退普通绿色尘。
  - `DamageUtil` 增加 `MarkRogueProjectile`，只同步 CalRD 与经典 1.4.2.101 的
    `CalamityGlobalProjectile.rogue` 字段；同时保留此前已有的潜行标记与经典盗贼面板接口。
  - `CalamityRebirthGlobalNPC` 增加 `ReplaceSpentFuelContainerDrop`，在现有掉落表内递归替换
    `CragmawMire` 的原生乏燃料容器并保留条件与权重；经典分支缺少原生物品时补常见固定掉落。
  - `CalamityRebirthGlobalItem` 增加 `ReplaceSpentFuelContainerCrateLoot`，原位替换 Modern
    `HydrothermalCrate` 与 CalRD `AbyssalCrate` 中的原生乏燃料容器，不覆盖现有弓鱼匣子替换。
  - 临时首次构建因两个掉落文件缺少 Rogue 武器命名空间导入失败，已补
    `using CalamityRebirth.Content.Items.Weapons.Rogue`，重新完整构建通过。
- 战斗行为保持原记录：五十盗贼伤害、三十五帧周期、四点五击退与十五基础弹速；普通与潜行
  主弹均为 22×34、一次穿透、二百帧寿命并启用物块碰撞，潜行状态写入首 AI 参数并同步。
  主弹消失时生成三十粒硫海酸尘并播放碎裂音效；所属客户端向下搜索最多八十格，命中实心物块
  后生成等伤害、二点击退的核爆。
- `SulphuricNukesplosion` 为 140×290、无限穿透、三百帧寿命、关闭物块碰撞与十一帧同类静态
  受击冷却，两列七行十四帧动画每六次更新推进一格，首帧上移半个高度对齐地面。潜行核爆动画
  结束后进入九十九帧持续区，重新居中、静态冷却降为九帧，每帧调用 `Projectile.Damage()`；
  最后十五帧减少尘量，动画后半段按公式喷发硫海酸尘并染为 `(49, 180, 142)`。命中 NPC/PvP
  施加外部 `Irradiated`，普通 600 帧、潜行 1200 帧；范围按中心到目标四角的最短距离 200 像素判定。
- 经济按现代 1.4.4 为粉色稀有度、二十金、研究解锁 1 次。
- 获取与配方：
  - Modern 1.4.4 与 CalRD 1.4.5.7 使用各自 `CragmawMire` 与对应匣子的原位替换掉落。
  - Classic 1.4.2.101 没有对应首领、匣子与原生武器，仅注册
    `HallowedBar×5 + SoulofNight×7 + (CursedFlame / Ichor)×5 @ MythrilAnvil` 两条兼容配方。
- 两张二进制资源恢复后尺寸与 SHA-256 均与备份一致：
  - `SpentFuelContainer.png` 22×34：`60D2D71B99C702D678929AF0CF51BA241E8A0D84B0A56A514BCE0E9A957B87F2`
  - `SulphuricNukesplosion.png` 280×2030：`DEDE63E6D4D98DEAEF144B9A2E1979E1A1089E10AC65B105E2811E3974B16C94`
- 中英文 Hjson 严格解析成功，双方均为 794 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件空行数为 0；
  工程手写 C# 总数变为 499；当前 Supernova 链已恢复 7/12。
- 本次改动未提交、未推送；等待用户只测试乏燃料容器的三版本获取、Classic 兼容配方、普通/潜行
  核爆与持续区、动画与酸尘、600/1200 帧辐射、掉落/匣子替换、多人/PvP 和卡顿表现，再恢复
  已满足全部本地前置的 `Totality Breakers`。
## 80. 2026-12-15 逐件恢复 Supernova 链：Totality Breakers
- 用户已测试乏燃料容器，确认没有问题；其本地三件前置 `ConsecratedWater`、
  `DesecratedWater` 与 `SpentFuelContainer` 已齐全，因此本次按链条恢复
  `Totality Breakers / 终焉破灭者`。后续 `Shock Grenade`、`Penumbra`、
  `StarofDestruction` 与最终 `Supernova` 继续保持移除。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 5 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/TotalityBreakers.cs`
  - `Content/Projectiles/Rogue/TotalityFlask.cs`
  - `Content/Projectiles/Rogue/TotalityTar.cs`
  - `Content/Projectiles/Rogue/TotalityFire.cs`
  - `Content/Projectiles/Rogue/TotalMeltdown.cs`
- 本件没有新增共享代码：随机速度、潜行标记、经典盗贼面板/暴击/使用速度与外部盗贼弹幕标记
  全部复用前七件已恢复的实现。
- 战斗行为保持原记录：武器六十四盗贼伤害、二十八帧周期、五点击退与十二基础弹速；普通单发，
  潜行手动生成药瓶并同步标记。`TotalityFlask` 20×20、一次穿透、180 帧寿命与燃烧瓶 AI；
  潜行形态每 10 帧由所属客户端生成一份百分之六十伤害焦油。药瓶消失时仅所属客户端播放碎裂
  音效、生成等伤害 `TotalMeltdown`，并喷发暗色尘、烟雾、高速火炬尘及二至三个百分之三十伤害
  焦油团。
- `TotalityTar` 14×14、无限穿透、30 帧寿命与 10 帧本地 NPC 受击冷却；前五帧逐步施加重力，
  贴地水平速度每帧乘 0.97，低速上升额外乘 0.8，下落上限 16。命中 NPC 时解除浸油免疫并施加
  600 帧浸油与 240 帧着火；PvP 只施加 240 帧着火。消失时跨端播放火焰音效与尘雾，所属客户端
  再散射二至三团等伤害火焰。
- `TotalityFire` 14×14、无限穿透、120 帧寿命与一次性本地受击冷却；三帧动画、两格残影缓存，
  首帧随机选帧后每七次更新推进一格；撞墙不销毁并把朝向计时设为 10 帧。命中 NPC/PvP 施加
  120 帧着火；绘制按全部历史位置线性衰减透明度。`TotalMeltdown` 120×122、无限穿透、65 帧
  寿命与 30 帧本地 NPC 冷却，注册十三帧动画和 `MinionShot`，每五帧推进一格，命中施加
  300 帧着火。四个新弹幕首帧均同步外部盗贼全局标记。
- 经济按现代 1.4.4 为青柠色、四十五金、研究解锁 1 次。
- 三版本配方按实际加载分支注册：
  - Modern 1.4.4：`MolotovCocktail×50 + SolarVeil×10 @ MythrilAnvil`。
  - CalRD 1.4.5.7：`MolotovCocktail×50 + SolarVeil×10 + 本工程 ConsecratedWater
    + DesecratedWater + SpentFuelContainer @ MythrilAnvil`。
  - Classic 1.4.2.101：`MolotovCocktail×50 + Ectoplasm×10 + 本工程 ConsecratedWater
    + DesecratedWater + SpentFuelContainer @ MythrilAnvil`。
- 四张二进制资源恢复后尺寸与 SHA-256 均与备份一致：
  - `TotalityBreakers.png` 30×40：`020D6E7BEB666255793E1E1BCE478A2C4E3D18D20A185E59220BE7A13DAC1C74`
  - `TotalityTar.png` 14×14：`33C6EAD30FF1A1E5771532C9BB0E60921BE9B401AF972D85DF897F60BE155B2D`
  - `TotalityFire.png` 28×42：`89D1CC5FAF42093B47D5419CCD9A46BD20D67E2AD2A6BEE4460B4ABF0AE3713B`
  - `TotalMeltdown.png` 120×1586：`788991E444C6FD6A70A8C8F5BA7508178D0B5D240FB4FDA6A92136FC8A77776F`
- 中英文 Hjson 严格解析成功，双方均为 800 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增 C# 文件空行数为 0；
  工程手写 C# 总数变为 504；当前 Supernova 链已恢复 8/12。
- 本次改动未提交、未推送；等待用户只测试终焉破灭者的三版本配方与本地前置消耗、普通/潜行
  药瓶、滴油节拍、爆炸核心、焦油铺地与浸油、火焰动画/残影/撞墙、全部着火时长、多人/PvP 与
  卡顿表现，再恢复后续支流 `Shock Grenade`。
## 81. 2026-12-15 逐件恢复 Supernova 链：Shock Grenade
- 用户已测试终焉破灭者，确认没有问题；本次恢复后续独立支流
  `Shock Grenade / 电击手雷`。它不依赖本地前置，供给最终 `Supernova`；剩余
  `Penumbra`、`StarofDestruction` 与 `Supernova` 继续保持移除。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 5 个手写 C# 文件，内容与备份逐行一致：
  - `Content/Items/Weapons/Rogue/ShockGrenade.cs`
  - `Content/Projectiles/Rogue/ShockGrenadeProjectile.cs`
  - `Content/Projectiles/Rogue/ShockGrenadeBolt.cs`
  - `Content/Projectiles/Rogue/ShockGrenadeExplosion.cs`
  - `Content/Projectiles/Rogue/ShockTeslaAura.cs`
- 恢复本件所需的共享能力：
  - `DamageUtil` 增加 CalRD `throwingAmmoCost` 字段绑定与 `ConsumeRogueItem`；CalRD 按
    `Main.rand.NextFloat() <= throwingAmmoCost` 决定是否消耗，现代与 Classic 缺少字段时保持必耗。
  - `CalamityRebirthGlobalNPC` 增加 `ReplaceNativeShockGrenadeDrops`：CalRD 递归替换火星掉落中的
    原生 `ShockGrenade`，Modern 递归替换 `DoomsdayDevice`，保留原概率、数量与条件结构。
  - 增加 `AddClassicShockGrenadeDrops` 与 `AddShockGrenadeDropRule`：Classic 1.4.2.101 独占加载时，
    火星军官专家 1/3、普通 1/4，掉落 3–8 枚；六类火星步兵专家 1/4、普通 1/5，掉落 1–4 枚。
- 战斗行为保持原记录：九十盗贼伤害、十八帧周期、一点击退、七点五基础弹速；消耗品堆叠
  999、黄色稀有度、六十金、研究解锁 1 次。普通默认单发，潜行手动生成并同步标记。主弹
  10 像素判定、一次穿透、180 帧寿命，每帧重力 +0.1 且上限 16，沿朝向旋转 0.2；撞墙记录
  水平/竖直反弹符号后立即销毁。
- 手雷消失时播放音效并由所属客户端散射 5–10 枚半伤电击弹，方向会按撞墙符号翻转后叠加并
  归一化到速度 10；潜行额外生成四分之一伤害光环，随后生成等伤害范围爆炸。
- `ShockGrenadeBolt` 10 像素判定、三次穿透、120 帧寿命与四帧动画（每七次更新推进一格），
  剩余寿命低于 55 帧才启用物块碰撞；潜行形态每帧向 999 像素内最近合法敌怪追加二次追踪速度
  并把速度限制到 10。命中 NPC/PvP 施加 180 帧带电；两张电弧贴图由首 AI 参数选择，消散生成
  五粒电弧尘。
- `ShockGrenadeExplosion` 复用 `InvisibleProj`，320 像素载体按中心到目标四角的最短距离执行
  100 像素范围命中；10 帧寿命、一次命中，前两帧每帧 50 粒速度 8 的蓝色/亮黄色电尘，命中施加
  300 帧带电。`ShockTeslaAura` 使用共享 `TeslaAura` 三列六行图集，240 帧寿命、98 像素半径、
  20 帧本地冷却；最后 20 帧淡出并补尘，命中 NPC 施加 300 帧带电并对可受击退合法目标施加
  `Projectile.knockBack - (1 - knockBackResist)` 的径向推力（负值截零），PvP 只施加带电。
- 四个新弹幕首帧均同步外部盗贼全局标记。
- 三版本配方相同：`Grenade×10 + MartianConduitPlating×2 + Nanites×1 @ WorkBenches`，
  每次产出 10 枚；未加载任何支持分支时不注册。
- 五张二进制资源恢复后尺寸与 SHA-256 均与备份一致：
  - `ShockGrenade.png` 14×30：`9B91B9A4F6CBC8413833647BF324D991AAF8CDEC891E8BBA558A5A282F9BBA8A`
  - `ShockGrenadeGlow.png` 14×30：`2003DC30F5F64460C85470D5CD7F0816BACCD9665BD36B2FD0D38C7039B46174`
  - `ShockGrenadeBolt.png` 12×104：`E51493CDF945E963FFE8BB3A5F1FD792AE3F01D634D39D863DCE307840E5029C`
  - `ShockGrenadeBolt2.png` 12×104：`54C64A4E490B6EC5183F61092C3209C54AA13120672574D2D706A600D4E54C6F`
  - `Content/Projectiles/Typeless/TeslaAura.png` 654×1308：`7EE5FE198A409ED1568E447517526ABE1E4E62E1B6208A206F4FC2B334CB176C`
- 中英文 Hjson 严格解析成功，双方均为 806 条叶子路径，差异为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`；新增与修改的 C# 文件空行数为 0；
  工程手写 C# 总数变为 509；当前 Supernova 链已恢复 9/12。
- 本次改动未提交、未推送；等待用户只测试电击手雷的配方产出、消耗概率、普通/潜行手雷、撞墙
  翻转、电击弹追踪与带电、光环推力/淡出、范围爆炸角点、火星人掉落替换、多人/PvP 与卡顿，
  再恢复 `Penumbra`。
## 82. 2026-12-15 恢复 Shock Grenade 并修复加载卡顿
- 用户反馈删除电击手雷后 TML 立即恢复流畅；检查确认武器本体不是拖慢 Roslyn 的原因，
  真正开销来自其接入的全局 NPC 掉落替换 Hook。`ModifyNPCLoot` 会对每一种 NPC 调用，
  原实现却无条件为 CalRD 与现代分支各递归扫描一次完整掉落规则树，并在
  `ReplaceDropItemTypes` 中对每个可枚举对象执行反射字段遍历与 `Cast<object>().ToArray()`，
  导致模组构建/重载与内容注册阶段被大量无关规则扫描阻塞。
- 恢复电击手雷本体、四个弹幕、五张资产、本地化、配方、经济与现有战斗逻辑，不改配方或
  经济；配方仍为 `Grenade×10 + MartianConduitPlating×2 + Nanites×1 @ WorkBenches`
  每次产出十枚，经济仍为黄色稀有度、六十金、研究解锁一次。
- `CalamityRebirthGlobalNPC` 增加 `IsShockGrenadeDropCarrier`，仅允许火星军官与六类火星步兵
  （脑扰乱者、灰咕噜、巨型电击器、火星工程师、射线枪手、鳞甲骑手）进入原生电击手雷 /
  `DoomsdayDevice` 的掉落替换流程；`AddClassicShockGrenadeDrops` 也先执行同一过滤，
  避免无关 NPC 调用模组探测与规则构造。过滤前后的目标掉落概率、数量和条件规则不变。
- 五张贴图尺寸与 SHA-256 核对一致；修改与相关 C# 文件空行数均为 0。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`（3765530 字节，
  SHA-256 `3455BB9C387DE81DC7A9E00749C4B868F7509CC3A6AA8F83374F03DDA34EFF36`）。
- 本次改动未提交、未推送；等待用户重新检查 TML 构建/重载是否已无卡顿，并继续回归电击手雷。
## 83. 2026-12-15 继续恢复 Supernova 链：Penumbra
- 用户明确指定继续当前链条并采用 CalRD 1.4.5.7，因此本次恢复第十件
  `Penumbra / 半影`。后续 `Star of Destruction` 与最终 `Supernova` 仍保持移除。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 3 个手写 C# 文件，内容与备份去尾换行后
  逐行一致：
  - `Content/Items/Weapons/Rogue/Penumbra.cs`
  - `Content/Projectiles/Rogue/PenumbraBomb.cs`
  - `Content/Projectiles/Rogue/PenumbraSoul.cs`
- 从 CalRD 1.4.5.7 原件恢复两张正式贴图：`Penumbra.png` 46×32，
  SHA-256 `FD18EE0C29113613ADB4E8D5AC1AB40DB243026C1EDADFDFC86FCD09E288C64E`；
  `PenumbraSoul.png` 18×38，SHA-256
  `53CC74CA899914665FA42C3CDF8DCCC25EE2A64E542635F98DD495A0C26E73E8`。
  `PenumbraBomb` 复用物品贴图，未新增空贴图。
- `Utilities/ProjUtil.cs` 恢复 `DrawAllAfterimagesCentered`，按全部历史槽位从约百分之百到
  约百分之五线性衰减透明度并绘制中心化残影；既有 `DrawAfterimages` 行为不变。
- 本体保持一千六百盗贼伤害、四十帧周期、十六点额外暴击、八击退、八点基础弹速、
  四十六乘三十二面板与 `SoundID.Item103`；普通单发，潜行打击按玩家中心与鼠标世界位置
  （含反转重力）计算光标落点，生成 `(0, -0.5)` 炸弹并同步潜行标记与次 AI 参数。
- 经济保持宇宙紫稀有度、二铂金、研究解锁一次。三版本配方保持原记录：
  Modern `CosmiliteBar×8 + NightmareFuel×20 + RuinousSoul×6 @ CosmicAnvil`；
  CalRD 与 Classic `CosmiliteBar×6 + NightmareFuel×24 + RuinousSoul×6 @ DraedonsForge`。
- `PenumbraBomb` 保持三十二像素判定、一百五十帧寿命、三倍更新、关闭物块碰撞与忽略水阻；
  逐帧淡入到十透明度，按速度翻转并旋转，普通每两帧、潜行每四帧生成暗影尘。消失时所属
  客户端释放六枚普通（主弹百分之十五、击退三）或九枚潜行（百分之八）追踪灵魂，
  初始向量 `(13, 13)` 整体附加负三十至正三十度随机旋转；各端喷发七十或一百粒暗影尘、
  播放爆炸音效，随后以一百一十像素框、无限穿透与十帧本地冷却结算一半伤害，PvP 施加
  三百帧失明。
- `PenumbraSoul` 保持十八像素判定、两次穿透、一百五十帧寿命、双倍更新、八十初始透明度、
  十帧本地 NPC 受击冷却；每帧拖出暗影尘，在四百像素内以十二期望速度与三十五惯性权重
  调用 `ProjUtil.HomeInNPCFirstTarget` 寻找首个合法目标；命中后速度乘零点四、停止追踪、
  透明度加二十并封顶二百五十五，生成六至十粒暗影尘；消失时生成三十至四十粒暗影尘。
  两个弹幕均在首帧同步外部盗贼全局标记，炸弹潜行状态经 `SendExtraAI` / `ReceiveExtraAI`
  同步，灵魂只由所属客户端生成。
- 中英文补齐 `Penumbra`、`PenumbraBomb` 与 `PenumbraSoul` 节点；全部新增或修改的 C# 文件
  空行与尾随空白均为 0，工程手写 C# 总数变为 512。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`（3769501 字节，
  SHA-256 `624A4E2ED539AE11EF1E7962122BC1A6426A8E31710E35473D769E6CD9D4C40C`）；
  当前 Supernova 链已恢复 10/12。
- 本次改动未提交、未推送；等待用户回归半影的三版本配方、光标落点与反转重力、普通/潜行
  炸弹、六/九灵魂扇面、追踪与穿透、重置冷却、半伤范围、PvP 失明与多人同步，再恢复
  `Star of Destruction`。
## 84. 2026-12-15 继续恢复 Supernova 链：Star of Destruction
- 用户确认半影无问题，并要求直接恢复此前移植版本，因此本次按备份恢复第十一件
  `Star of Destruction / 毁灭之星`；保留此前用户指定的四百三十八基础伤害、红色稀有度、
  一铂金售价与三版本配方，不退回 CalRD 原件的原始数值。最终 `Supernova` 仍保持移除。
- 从 `SupernovaChain_2026-12-14_234559.zip` 恢复 3 个手写 C# 文件，去尾换行后与备份逐行一致：
  - `Content/Items/Weapons/Rogue/StarofDestruction.cs`
  - `Content/Projectiles/Rogue/DestructionStar.cs`
  - `Content/Projectiles/Rogue/DestructionBolt.cs`
- 本件未新增共享代码；继续复用 `ProjUtil.RandomVelocity`、`ProjUtil.DrawAfterimages`、
  盗贼伤害与潜行同步工具及三版本配方解析。
- 本体保持四百三十八盗贼伤害、三十八帧周期、十击退、五点基础弹速、九十四乘九十四面板与
  `SoundID.Item1`；普通攻击默认单发，潜行攻击手动生成星体并写入次 AI 参数一和潜行标记。
  三版本配方保持 Modern `MeldBlob×18 @ LunarCraftingStation`，CalRD 与 Classic
  `MeldiateBar×10 @ LunarCraftingStation`。
- `DestructionStar` 保持四百三十八面板传递后的星体形态：九十四像素绘制尺寸、四十七像素
  圆形判定、十六次穿透、十帧本地 NPC 冷却、三百帧寿命与开关碰撞属性同原记录；每八次更新
  有八分之一概率生成跟随一半速度的暗色尘，每帧按水平速度符号旋转八度；潜行或命中数超过
  十六时固定为十六。消失时播放爆炸音效并生成十团扩张烟雾，所属客户端按命中数生成等量
  半伤、零击退毁灭弹，随机方向范围一百、速度七至十，潜行固定十六枚。
- `DestructionBolt` 保持十二像素判定、一次穿透、双倍更新、三百帧寿命与全透明起始；
  每帧透明度减八，显形过半后才可伤害；所属客户端以五帧周期搜索三百像素内首个有视线的
  合法 NPC，四像素内直接自毁，锁定后按三十权重转向目标方向六点速度，目标失效时重置搜索，
  接近十像素内自毁。销毁时以中心扩为五十像素、无限穿透与十帧本地冷却执行范围伤害，
  随后生成二十粒烟雾、四十五轮双速暗尘与九轮四向烟雾 Gore；绘制使用十格历史缓存、一号
  模式与两步取样残影。
- 两张正式贴图从 CalRD 1.4.5.7 原件恢复并核对一致：
  - `StarofDestruction.png` 94×94：`7F5CB761EB43CA761CDAC22DBB61DCC1B98B1B93C4DF5FF0BB6040CEB8E574CE`
  - `DestructionBolt.png` 30×106：`F56337E3A311BD756BD8F6AF6641F01C63998619E341859410DFB445F851E3D7`
- 中英文补齐 `StarofDestruction`、`DestructionStar` 与 `DestructionBolt` 节点；新增文件
  空行与尾随空白均为 0，工程手写 C# 总数变为 515。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`（3775798 字节，
  SHA-256 `E38D8242050F7D8BBE79057CF3ACA9C32FF3F5607D5927D99191CD156B915974`）；
  当前 Supernova 链已恢复 11/12，仅剩最终 `Supernova`。
- 本次改动未提交、未推送；等待用户回归三版本配方、命中计数上限、潜行十六弹、毁灭弹显形
  与锁定、三十权重转向、接近自毁、五十像素范围爆炸、Gore 与残影、PvP 和多人同步，再处理
  `Supernova`。
## 85. 2026-12-15 Supernova 链最终件：Supernova
- 用户确认 `Star of Destruction` 无问题后要求恢复最后一件 `Supernova / 超新星`。
  主备份压缩包建立于此前单独移除 `Supernova` 之后，包内没有最终五件；本次依据
  CalRD 1.4.5.7 原件、`CalamityDemutation` 的现有适配实现与工程第 70 节已确认规格重建，
  保留此前用户指定的二千二百五十盗贼伤害、十九帧周期、二十基础弹速、彩虹稀有度与既定配方。
- 恢复 5 个手写 C# 文件：
  - `Content/Items/Weapons/Rogue/Supernova.cs`
  - `Content/Projectiles/Rogue/SupernovaBomb.cs`
  - `Content/Projectiles/Rogue/SupernovaBoom.cs`
  - `Content/Projectiles/Rogue/SupernovaHoming.cs`
  - `Content/Projectiles/Rogue/SupernovaSpike.cs`
- `Supernova` 本体为三十四乘三十六面板、二千二百五十盗贼伤害、十九帧使用与动画周期、
  八击退、二十基础弹速、`SoundID.Item15`、终局异彩稀有度、二铂金四十金、研究解锁一次。
  普通攻击默认单发；潜行攻击手动生成炸弹并写入同步标记。
- 三版本配方恢复：
  - Modern：`SealedSingularity + StarofDestruction + TotalityBreakers
    + BallisticPoisonBomb + MiracleMatter @ DraedonsForge`。
  - CalRD：`TotalityBreakers + BallisticPoisonBomb + ShockGrenade×200 + Penumbra
    + StarofDestruction + SealedSingularity + AuricBar×4 @ DraedonsForge`。
  - Classic 1.4.2.101：保留上述六件本地前置，经 `CRUtil.TryAddClassicAuricBar(recipe, 4)`
    换算为二十份金源矿与四份龙魂碎片，在嘉登熔炉制作。
- `SupernovaBomb` 使用三十四像素判定、一次穿透、二百帧寿命与物块碰撞，潜行状态经
  `IStealthStrikeProjectile`、`SendExtraAI` / `ReceiveExtraAI` 同步；每个 AI 更新生成
  三型彩虹能量尘与照明，十拍后施加重力，贴地水平速度每帧乘零点九七。潜行形态每八帧由
  所属客户端在正上方生成一枚八成伤害追踪能量。消失时扩为一百二十八像素，所属客户端生成
  等伤害 `SupernovaBoom`、三至四枚六成伤害 `SupernovaSpike` 与六枚五成伤害
  `SupernovaHoming`，各端喷发彩虹尘、九轮双速火炬尘并生成三轮烟雾 Gore。
- `SupernovaBoom` 使用五列四行二十帧动画，逐帧推进规则与原记录一致，四百零八乘四百一十
  原生尺寸绘制，半径二百零四点五像素角点判定，十六帧本地 NPC 冷却；命中 NPC/PvP 均施加
  混合元素减益。
- `SupernovaHoming` 使用八像素判定、一次穿透，前八十九拍每帧速度乘零点九八且不可伤害，
  第九十拍开启额外更新，在五百像素加目标半宽高、中心碰撞视线条件下选择首个合法目标，
  按二十权重与十二期望速度插值，无目标即消散；消失时扩为二十四像素并生成三十六粒
  `DustID.BoneTorch` 椭圆爆发尘。
- `SupernovaSpike` 使用十像素判定、三次穿透、三倍更新频率与原版钉子 AI，五帧本地 NPC
  冷却；逐帧淡入并循环推进红、黄、绿、青、蓝、紫六段十五步彩虹色，生成彩虹能量尘与
  当前红色通道的火炬尘，命中 NPC/PvP 施加混合元素减益。
- `BuffUtil` 恢复 NPC 与 PvP 玩家两份 `ApplyExoDebuffs`：原版灵液、诅咒狱火、霜燃、着火
  各一百二十帧，外部 `ExoFreeze` 三十帧，外部 `BrimstoneFlames`、`GlacialState`、`Plague`、
  `HolyFlames` 各一百二十帧，缺失分支安全跳过。`ProjUtil` 恢复
  `GetSupernovaDustType`，先二选一、再以四分之一替换为第三型彩虹尘。
- 两张正式贴图从 CalRD 1.4.5.7 原件恢复并核对一致：
  - `Supernova.png` 34×36：`A1B8177C5B6180420E9225F75CB1876C059558B45AECD74CFB2C81C05B5638EB`
  - `SupernovaBoom.png` 2040×1640：`6863E5D65A09253E427A4403EE4AF94EF9220EEFDB3D27CF6E6500F1BE8EF620`
- 中英文补齐 `Supernova`、`SupernovaBomb`、`SupernovaBoom`、`SupernovaHoming` 与
  `SupernovaSpike` 节点；全部新增或修改的 C# 文件无空行与尾随空白，工程手写 C# 总数 520。
- 完整构建 0 警告、0 错误并重新生成 `CalamityRebirth.tmod`（3849689 字节，
  SHA-256 `B0458558A83DA039DBDE4B8AACBA4EED5CA00DB4D5DCAC0D2C65D642E4AFA2DA`）；
  `Supernova` 链 12/12 件已齐备。
- 本次改动未提交、未推送；等待用户回归超新星三版本全链配方、普通/潜行炸弹、飞行能量、
  爆炸扇面、尖刺彩虹动画、追踪延迟与自毁、混合元素减益、多人/PvP 与卡顿表现。
