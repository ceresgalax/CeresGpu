using System;
using System.Numerics;

namespace CeresGpu.Graphics
{
    public interface ITexture : ISampleable, IDisposable
    {
        public uint Width { get; }
        public uint Height { get; }

        public Vector2 Size => new(Width, Height);

        public IntPtr WeakHandle { get; }
        
        public void Set(ReadOnlySpan<byte> data, uint width, uint height, ColorFormat format);
    }
}
