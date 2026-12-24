using CeresGpu.Graphics;

namespace CeresGpuTestApp;

public sealed class SwapchainPass : IRenderPass
{
    public static readonly SwapchainPass Instance = new();
    
    public RenderPassDefinition GetPassDefinition(IRenderer renderer)
    {
        return new RenderPassDefinition {
            ColorAttachments = [
                new ColorAttachment {
                    Format = renderer.GetSwapchainColorTarget().ColorFormat, //ColorFormat.R8G8B8A8_UNORM,
                    LoadAction = LoadAction.Clear
                }
            ],
            // DepthStencilAttachment = new DepthStencilAttachment {
            //     Format = DepthStencilFormat.D32_SFLOAT,
            //     LoadAction = LoadAction.Clear
            // }
        };
    }
}
