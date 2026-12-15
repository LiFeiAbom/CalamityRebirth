namespace CalamityRebirth.Utilities
{
    /// <summary>
    /// 标记本工程弹幕是否由潜行攻击生成，供三分支兼容层和弹幕自身读取。
    /// </summary>
    internal interface IStealthStrikeProjectile
    {
        /// <summary>当前弹幕是否使用潜行打击分支。</summary>
        bool StealthStrike { get; set; }
    }
}
