using Terraria.Audio;
namespace CalamityRebirth.Sounds
{
    /// <summary>
    /// 本模组集中注册的自定义音效。
    /// 通过静态 SoundStyle 复用同一资源，避免每次播放时重复创建配置对象。
    /// </summary>
    internal static class CalamityRebirthSounds
    {
        /// <summary>北辰鹦哥鱼每次发射彩色极星弹时播放的现代专用射击音效。</summary>
        public static readonly SoundStyle PolarisShot =
            new("CalamityRebirth/Sounds/Item/PolarisShot") { Volume = 0.6f };
        /// <summary>
        /// 禅心剑近战首次命中时播放的短促投掷音效。
        /// 每次播放带有随机音高，并允许不同玩家同时触发。
        /// </summary>
        public static readonly SoundStyle CursedDaggerThrow =
            new("CalamityRebirth/Sounds/Item/CursedDaggerThrow")
            {
                Volume = 0.5f,
                Pitch = 0.9f,
                PitchVariance = 0.2f,
                MaxInstances = -1
            };
        /// <summary>宇宙冲刺爆炸使用的体节碎裂低频冲击。</summary>
        public static readonly SoundStyle DevourerSegmentBreak =
            new("CalamityRebirth/Sounds/Custom/DevourerSegmentBreak1") { Volume = 0.3f };
        /// <summary>神圣爆破撞击使用的高能冲击音。</summary>
        public static readonly SoundStyle ProvidenceHolyBlastImpact =
            new("CalamityRebirth/Sounds/Custom/ProvidenceHolyBlastImpact") { Volume = 0.6f };
    }
}
