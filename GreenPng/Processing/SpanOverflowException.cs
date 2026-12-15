using System;

namespace GreenPng.Processing;

public sealed class SpanOverflowException : Exception {
    public int SpanLength { get; }

    public int? Offset { get; }

    public int Length { get; }

    public SpanOverflowException() { }

    public SpanOverflowException(string message) : base(message) { }

    public SpanOverflowException(string message, Exception exception) : base(message, exception) { }

    public SpanOverflowException(int spanLength, int length) : base($"Attempted to get slice ({length}) of span ({spanLength}).") {
        SpanLength = spanLength;
        Length = length;
    }

    public SpanOverflowException(int spanLength, int offset, int length) : base($"Attempted to get slice ({offset}, {length}) of span ({spanLength}).") {
        SpanLength = spanLength;
        Offset = offset;
        Length = length;
    }

    public static void ThrowIfOverflow(int spanLength, int length) {
        if(length < 0 || length > spanLength)
            throw new SpanOverflowException(spanLength, length);
    }

    public static void ThrowIfOverflow(int spanLength, int offset, int length) {
        if(offset < 0 || length < 0 || offset + length > spanLength)
            throw new SpanOverflowException(spanLength, offset, length);
    }
}
