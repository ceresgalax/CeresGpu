using System;
using System.Numerics;

namespace CeresGpu.Graphics;

public interface IFramebuffer<TRenderPass> : IDisposable where TRenderPass : IRenderPass 
{
    /// <summary>
    /// Set the properties for one of the color attachments.
    /// The values set here are read when begining a render pass with <see cref="IRenderer.CreatePassEncoder"/>.
    /// </summary>
    /// <param name="index">The index of the color attachment.</param>
    /// <param name="clearColor">The clear color property to set for the attachment at the given index.</param>
    void SetColorAttachmentProperties(int index, Vector4 clearColor);
    
    /// <summary>
    /// Set the properties for the depth-stencil attachment.
    /// The values set here are read when begining a render pass with <see cref="IRenderer.CreatePassEncoder"/>.
    /// </summary>
    /// <param name="clearDepth"></param>
    /// <param name="clearStencil"></param>
    void SetDepthStencilAttachmentProperties(double clearDepth, uint clearStencil);
}
