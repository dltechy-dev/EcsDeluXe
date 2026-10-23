using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Components;

public readonly struct ComponentSignature : IEquatable<ComponentSignature>
{
    public static ComponentSignature Empty { get; } = new();

    private readonly SignatureBlocks _blocks;

    private Span<ulong> BlocksSpan => GetBlocksSpan(ref Unsafe.AsRef(in _blocks));
    private ReadOnlySpan<ulong> BlocksReadOnlySpan => GetBlocksReadOnlySpan(ref Unsafe.AsRef(in _blocks));

    private static Span<ulong> GetBlocksSpan(ref SignatureBlocks blocks)
    {
        return MemoryMarshal.CreateSpan(ref Unsafe.As<SignatureBlocks, ulong>(ref blocks), SignatureBlocks.BlockSize);
    }

    private static ReadOnlySpan<ulong> GetBlocksReadOnlySpan(ref SignatureBlocks blocks)
    {
        return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<SignatureBlocks, ulong>(ref blocks), SignatureBlocks.BlockSize);
    }

    private ComponentSignature(SignatureBlocks blocks)
    {
        _blocks = blocks;
    }

    public ComponentSignature(params ReadOnlySpan<Type> componentTypes)
    {
        Span<ulong> blocks = BlocksSpan;

        for (int componentIndex = 0; componentIndex < componentTypes.Length; componentIndex++)
        {
            Type componentType = componentTypes[componentIndex];
            int componentBitOffset = ComponentRegistry.ComponentBitOffsets[componentType];

            int blockIndex = componentBitOffset / 64;
            ulong bitMask = 1UL << (componentBitOffset % 64);

            blocks[blockIndex] |= bitMask;
        }
    }

    public bool Contains<T>()
        where T : struct, IEcsComponent
    {
        return Contains(ComponentBitOffset<T>.BitOffset);
    }

    public bool Contains(params ReadOnlySpan<Type> componentTypes)
    {
        ReadOnlySpan<ulong> blocks = BlocksReadOnlySpan;

        for (int componentIndex = 0; componentIndex < componentTypes.Length; componentIndex++)
        {
            int componentBitOffset = ComponentRegistry.ComponentBitOffsets[componentTypes[componentIndex]];

            int blockIndex = componentBitOffset / 64;
            ulong bitMask = 1UL << (componentBitOffset % 64);

            if ((blocks[blockIndex] & bitMask) == 0)
            {
                return false;
            }
        }

        return true;
    }

    public bool Contains(int componentBitOffset)
    {
        int blockIndex = componentBitOffset / 64;
        ulong bitMask = 1UL << (componentBitOffset % 64);

        return (BlocksReadOnlySpan[blockIndex] & bitMask) > 0;
    }

    public bool Contains(ComponentSignature other)
    {
        ReadOnlySpan<ulong> blocks = BlocksReadOnlySpan;
        ReadOnlySpan<ulong> otherBlocks = other.BlocksReadOnlySpan;

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            if ((blocks[blockIndex] & otherBlocks[blockIndex]) != otherBlocks[blockIndex])
            {
                return false;
            }
        }

        return true;
    }

    public bool Excludes(ComponentSignature other)
    {
        ReadOnlySpan<ulong> blocks = BlocksReadOnlySpan;
        ReadOnlySpan<ulong> otherBlocks = other.BlocksReadOnlySpan;

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            if ((blocks[blockIndex] & otherBlocks[blockIndex]) != 0UL)
            {
                return false;
            }
        }

        return true;
    }

    public static ComponentSignature operator |(ComponentSignature a, ComponentSignature b)
    {
        ReadOnlySpan<ulong> aBlocks = a.BlocksReadOnlySpan;
        ReadOnlySpan<ulong> bBlocks = b.BlocksReadOnlySpan;

        SignatureBlocks blocks = default;
        Span<ulong> blocksSpan = GetBlocksSpan(ref blocks);

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            blocksSpan[blockIndex] = aBlocks[blockIndex] | bBlocks[blockIndex];
        }

        return new ComponentSignature(blocks);
    }

    public static ComponentSignature operator &(ComponentSignature a, ComponentSignature b)
    {
        ReadOnlySpan<ulong> aBlocks = a.BlocksReadOnlySpan;
        ReadOnlySpan<ulong> bBlocks = b.BlocksReadOnlySpan;

        SignatureBlocks blocks = default;
        Span<ulong> blocksSpan = GetBlocksSpan(ref blocks);

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            blocksSpan[blockIndex] = aBlocks[blockIndex] & bBlocks[blockIndex];
        }

        return new ComponentSignature(blocks);
    }

    public static ComponentSignature operator ~(ComponentSignature a)
    {
        ReadOnlySpan<ulong> aBlocks = a.BlocksReadOnlySpan;

        SignatureBlocks blocks = default;
        Span<ulong> blocksSpan = GetBlocksSpan(ref blocks);

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            blocksSpan[blockIndex] = ~aBlocks[blockIndex];
        }

        return new ComponentSignature(blocks);
    }

    public static bool operator ==(ComponentSignature a, ComponentSignature b)
    {
        ReadOnlySpan<ulong> aBlocks = a.BlocksReadOnlySpan;
        ReadOnlySpan<ulong> bBlocks = b.BlocksReadOnlySpan;

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            if (aBlocks[blockIndex] != bBlocks[blockIndex])
            {
                return false;
            }
        }

        return true;
    }

    public static bool operator !=(in ComponentSignature a, in ComponentSignature b)
    {
        return !(a == b);
    }

    public bool Equals(ComponentSignature other)
    {
        return this == other;
    }

    public override bool Equals(object obj)
    {
        return obj is ComponentSignature other && Equals(other);
    }

    public override int GetHashCode()
    {
        HashCode hashCode = new();

        ReadOnlySpan<ulong> blocks = BlocksReadOnlySpan;

        for (int blockIndex = 0; blockIndex < SignatureBlocks.BlockSize; blockIndex++)
        {
            hashCode.Add(blocks[blockIndex]);
        }

        return hashCode.ToHashCode();
    }
}
