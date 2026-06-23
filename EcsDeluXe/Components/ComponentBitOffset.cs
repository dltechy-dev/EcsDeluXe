namespace EcsDeluXe.Components;

internal static class ComponentBitOffset<T>
    where T : struct, IEcsComponent
{
    public static int BitOffset { get; } = ComponentRegistry.ComponentBitOffsets[typeof(T)];
}
