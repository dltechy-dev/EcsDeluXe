using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace EcsDeluXe.Components;

public readonly struct ComponentSignature : IEquatable<ComponentSignature>
{
    private const int _blockSize = 16;
    private const int _maxComponentSize = _blockSize * 64;

    [InlineArray(_blockSize)]
    private struct Blocks
    {
        private ulong _block;
    }

    public static ComponentSignature Empty { get; } = new();

    private readonly Blocks _blocks;

    private ComponentSignature(Blocks blocks)
    {
        _blocks = blocks;
    }

    internal ComponentSignature(int componentBitOffset)
    {
        int blockIndex = componentBitOffset / 64;
        ulong bitMask = 1UL << (componentBitOffset % 64);

        CheckCapacity(blockIndex);

        _blocks[blockIndex] = bitMask;
    }

    internal ComponentSignature(params ReadOnlySpan<Type> componentTypes)
    {
        Span<ulong> blocks = _blocks;

        for (int componentIndex = 0; componentIndex < componentTypes.Length; componentIndex++)
        {
            Type componentType = componentTypes[componentIndex];
            int componentBitOffset = ComponentRegistry.ComponentBitOffsets[componentType];

            int blockIndex = componentBitOffset / 64;
            ulong bitMask = 1UL << (componentBitOffset % 64);

            CheckCapacity(blockIndex);

            blocks[blockIndex] |= bitMask;
        }
    }

    private static void CheckCapacity(int blockIndex)
    {
        if (blockIndex >= _blockSize)
        {
            ThrowCapacityExceeded();
        }
    }

    [DoesNotReturn]
    private static void ThrowCapacityExceeded()
    {
        throw new InvalidOperationException($"""
            ComponentSignature capacity exceeded.

            Current capacity:
            - Blocks: {_blockSize}
            - Maximum component types: {_maxComponentSize}

            Increase "_blockSize" to increase capacity.
            """);
    }

    public bool Contains<T>()
        where T : struct, IEcsComponent
    {
        return Contains(ComponentBitOffset<T>.BitOffset);
    }

    public bool Contains(params ReadOnlySpan<Type> componentTypes)
    {
        ReadOnlySpan<ulong> blocks = _blocks;

        for (int componentIndex = 0; componentIndex < componentTypes.Length; componentIndex++)
        {
            int componentBitOffset = ComponentRegistry.ComponentBitOffsets[componentTypes[componentIndex]];

            int blockIndex = componentBitOffset / 64;
            ulong bitMask = 1UL << (componentBitOffset % 64);

            CheckCapacity(blockIndex);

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

        CheckCapacity(blockIndex);

        return (_blocks[blockIndex] & bitMask) > 0;
    }

    public bool Contains(ComponentSignature other)
    {
        ReadOnlySpan<ulong> blocks = _blocks;
        ReadOnlySpan<ulong> otherBlocks = other._blocks;

        for (int blockIndex = 0; blockIndex < _blockSize; blockIndex++)
        {
            if ((blocks[blockIndex] & otherBlocks[blockIndex]) != otherBlocks[blockIndex])
            {
                return false;
            }
        }

        return true;
    }

    public static ComponentSignature operator |(ComponentSignature a, ComponentSignature b)
    {
        ReadOnlySpan<ulong> aBlocks = a._blocks;
        ReadOnlySpan<ulong> bBlocks = b._blocks;

        Blocks blocks = default;
        for (int blockIndex = 0; blockIndex < _blockSize; blockIndex++)
        {
            blocks[blockIndex] = aBlocks[blockIndex] | bBlocks[blockIndex];
        }

        return new ComponentSignature(blocks);
    }

    public static ComponentSignature operator &(ComponentSignature a, ComponentSignature b)
    {
        ReadOnlySpan<ulong> aBlocks = a._blocks;
        ReadOnlySpan<ulong> bBlocks = b._blocks;

        Blocks blocks = default;
        for (int blockIndex = 0; blockIndex < _blockSize; blockIndex++)
        {
            blocks[blockIndex] = aBlocks[blockIndex] & bBlocks[blockIndex];
        }

        return new ComponentSignature(blocks);
    }

    public static ComponentSignature operator ~(ComponentSignature a)
    {
        ReadOnlySpan<ulong> aBlocks = a._blocks;

        Blocks blocks = default;
        for (int blockIndex = 0; blockIndex < _blockSize; blockIndex++)
        {
            blocks[blockIndex] = ~aBlocks[blockIndex];
        }

        return new ComponentSignature(blocks);
    }

    public static bool operator ==(ComponentSignature a, ComponentSignature b)
    {
        ReadOnlySpan<ulong> aBlocks = a._blocks;
        ReadOnlySpan<ulong> bBlocks = b._blocks;

        for (int blockIndex = 0; blockIndex < _blockSize; blockIndex++)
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

        ReadOnlySpan<ulong> blocks = _blocks;

        for (int blockIndex = 0; blockIndex < _blockSize; blockIndex++)
        {
            hashCode.Add(blocks[blockIndex]);
        }

        return hashCode.ToHashCode();
    }
}
