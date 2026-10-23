using System.Runtime.CompilerServices;

namespace EcsDeluXe.Components;

[InlineArray(16)]
public struct SignatureBlocks
{
    public static readonly int BlockSize = 16;

    private ulong _block;
}
