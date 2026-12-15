using System;

namespace GreenPng.Processing;

public ref struct SpanReader {
    public ReadOnlySpan<byte> Span { get; set; }

    public int Length { get; set; }

    public readonly bool IsAvailable => Length > 0;

    public SpanReader(ReadOnlySpan<byte> span, int length) {
        Span = span;
        Length = length;
    }

    public SpanReader(ReadOnlySpan<byte> span) {
        Span = span;
        Length = span.Length;
    }

    public readonly bool Check(int length) {
        return Length >= length;
    }

    public bool TryAdvance(int length) {
        if(!Check(length))
            return false;

        Span = Span[length..];

        Length -= length;

        return true;
    }

    public void Advance(int length) {
        SpanOverflowException.ThrowIfOverflow(Span.Length, length);

        Span = Span[length..];

        Length -= length;
    }

    public readonly bool TryPeekSlice(int length, out SpanReader slice) {
        if(!Check(length)) {
            slice = default;

            return false;
        }

        slice = new(Span[..Length], length);

        return true;
    }

    public readonly SpanReader PeekSlice(int length) {
        SpanOverflowException.ThrowIfOverflow(Span.Length, Length);

        return new(Span[..Length], length);
    }

    public bool TryGetSlice(int length, out SpanReader slice) {
        if(!Check(length)) {
            slice = default;

            return false;
        }

        slice = new(Span[..Length], length);

        Advance(length);

        return true;
    }

    public SpanReader GetSlice(int length) {
        SpanReader slice = PeekSlice(length);

        Advance(length);

        return slice;
    }

    public readonly bool TryNextSlice(int length, out SpanReader slice) {
        if(length > Span.Length) {
            slice = default;

            return false;
        }

        slice = new(Span, length);

        return true;
    }

    public readonly bool TryPeek(int length, out ReadOnlySpan<byte> span) {
        if(!Check(length)) {
            span = default;

            return false;
        }

        span = Span[..length];

        return true;
    }

    public readonly ReadOnlySpan<byte> Peek(int length) {
        SpanOverflowException.ThrowIfOverflow(Span.Length, length);

        return Span[..length];
    }

    public bool TryGet(int length, out ReadOnlySpan<byte> span) {
        if(!TryPeek(length, out span))
            return false;

        Advance(length);

        return true;
    }

    public ReadOnlySpan<byte> Get(int length) {
        ReadOnlySpan<byte> span = Peek(length);

        Advance(length);

        return span;
    }

    public readonly bool TryPeek(scoped Span<byte> span) {
        if(!TryPeek(span.Length, out ReadOnlySpan<byte> src))
            return false;

        src.CopyTo(span);

        return true;
    }

    public readonly void Peek(scoped Span<byte> span) {
        Peek(span.Length).CopyTo(span);
    }

    public bool TryGet(scoped Span<byte> span) {
        if(!TryGet(span.Length, out ReadOnlySpan<byte> src))
            return false;

        src.CopyTo(span);

        return true;
    }

    public void Get(scoped Span<byte> span) {
        Get(span.Length).CopyTo(span);
    }

    public readonly bool TryPeekByte(out byte b) {
        if(Span.IsEmpty) {
            b = 0;

            return false;
        }

        b = Span[0];

        return true;
    }

    public readonly byte PeekByte() {
        return Peek(1)[0];
    }

    public bool TryGetByte(out byte b) {
        if(Span.IsEmpty) {
            b = 0;

            return false;
        }

        b = Span[0];

        Advance(1);

        return true;
    }

    public byte GetByte()
    {
        return Get(1)[0];
    }

    public bool TryGetChunk(out ChunkType type, out ReadOnlySpan<byte> chunk) {
        type = default;

        chunk = default;

        if(!reader.Check(12))
            return false;

        int length = reader.GetInt32();

        if(!reader.Check(length + 8))
            return false;

        type = (ChunkType)reader.GetInt32();

        chunk = reader.Get(length);

        reader.Advance(4);

        return true;
    }

    public int GetInt32() {
        ReadOnlySpan<byte> span = reader.Get(4);

        return BinaryPrimitives.ReadInt32BigEndian(span);
    }
}
