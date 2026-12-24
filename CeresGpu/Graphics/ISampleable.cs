namespace CeresGpu.Graphics;

/// <summary>
/// Something which can be bound to a shader's texture descriptor: either a texture, or a render target that was drawn to
/// by an earlier pass. (The swapchain target can't be sampled)
/// </summary>
public interface ISampleable
{
    
}