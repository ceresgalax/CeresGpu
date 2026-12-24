using System;
using System.Numerics;
using CeresGL;

namespace CeresGpu.Graphics.OpenGL.VirtualCommands;

public class BeginPassCommand<TRenderPass>(GLPassBacking passBacking, GLFramebuffer<TRenderPass> framebuffer) : IVirtualCommand
    where TRenderPass : IRenderPass
{
    public void Execute(GL gl)
    {
        framebuffer.GetSize(out uint width, out uint height);
        gl.Viewport(0, 0, (int)width, (int)height);
        gl.DepthRange(0, 1);
        gl.Scissor(0, 0, (int)width, (int)height);
        
        gl.BindFramebuffer(FramebufferTarget.DRAW_FRAMEBUFFER, framebuffer.FramebufferHandle);

        for (int i = 0; i < framebuffer.ColorAttachments.Length; ++i) {
            if (passBacking.Definition.ColorAttachments[i].LoadAction == LoadAction.Clear) {
                gl.DrawBuffer(DrawBufferMode.COLOR_ATTACHMENT0 + (uint)i);
                Vector4 clearColor = framebuffer.ColorAttachments[i].ClearColor;
                gl.ClearColor(clearColor.X, clearColor.Y, clearColor.Z, clearColor.W);
                gl.Clear(ClearBufferMask.COLOR_BUFFER_BIT);
            }
        }

        gl.DrawBuffer(DrawBufferMode.BACK);
        
        if (framebuffer.DepthStencilAttachment != null) {
            if (passBacking.Definition.DepthStencilAttachment?.LoadAction == LoadAction.Clear) {
                // Need to enable these write masks, otherwise glClear will use what was previously set, and might not clear the depth or stencil.
                gl.DepthMask(true);
                gl.StencilMask(uint.MaxValue);
                
                gl.ClearDepth(framebuffer.DepthClearValue);
                gl.ClearStencil((int)framebuffer.StencilClearValue);
                
                gl.Clear(ClearBufferMask.DEPTH_BUFFER_BIT | ClearBufferMask.STENCIL_BUFFER_BIT);
            }
        }
    }
}