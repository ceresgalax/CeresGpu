using System;

namespace CeresGpu.Graphics.Metal;

public interface IMetalSampleable : ISampleable
{
    IntPtr GetTextureHandleForCurrentFrame();
}
