namespace CeresGpu.Graphics.OpenGL;

/// <summary>
/// A render target which can be resized in place, without needing to be re-attached to its framebuffers.
/// </summary>
public interface IGLResizableRenderTarget : IGLRenderTarget, IRenderTarget
{
    void Resize(uint width, uint height);
}
