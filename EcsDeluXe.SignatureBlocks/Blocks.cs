using System.Runtime.CompilerServices;

namespace EcsDeluXe.SignatureBlocks;

[InlineArray(16)]
public struct Blocks
{
    public static readonly int BlockSize = 16;

    private ulong _block;
}
