using System;

namespace EcsDeluXe.Common;

public static class EcsConstants
{
    public const float Epsilon = 1e-4f;
    public const float EpsilonSquared = Epsilon * Epsilon;

    public static readonly TimeSpan MaxEmptyTime = new(0, 0, 10);
}
