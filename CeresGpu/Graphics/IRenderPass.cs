using System;
using System.Numerics;

namespace CeresGpu.Graphics;

public struct ColorAttachment
{
    public ColorFormat Format;
    public LoadAction LoadAction;
}

public struct DepthStencilAttachment
{
    public DepthStencilFormat Format;
    public LoadAction LoadAction;
}

public struct RenderPassDefinition
{
    public ColorAttachment[] ColorAttachments;
    public DepthStencilAttachment? DepthStencilAttachment;
}

public interface IRenderPass
{
    RenderPassDefinition GetPassDefinition(IRenderer renderer);
}
