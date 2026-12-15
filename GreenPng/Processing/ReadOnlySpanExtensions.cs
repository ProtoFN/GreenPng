using System;
using System.Buffers.Binary;

namespace GreenPng.Processing;

public static class ReadOnlySpanExtensions {
    extension(ref ReadOnlySpan<byte> span) {
        public ReadOnlySpan<byte> Get(int length) {
            ReadOnlySpan<byte> slice = span[..length];

            span = span[length..];

            return slice;
        }

        public byte GetByte() {
            byte b = span[0];

            span = span[1..];

            return b;
        }

        public int GetInt32() {
            int value = BinaryPrimitives.ReadInt32BigEndian(span);

            span = span[4..];

            return value;
        }

        public bool TryGetChunk(out ChunkType type, out ReadOnlySpan<byte> chunk) {
            type = default;

            chunk = default;

            if(span.Length < 12)
                return false;

            int length = span.GetInt32();

            if(span.Length < length + 8)
                return false;

            type = (ChunkType)span.GetInt32();

            chunk = span.Get(length);

            span = span[4..];

            return true;
        }
    }
}
