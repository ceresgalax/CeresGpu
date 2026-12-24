using System;
using CeresGL;
using PixelFormat = CeresGL.PixelFormat;

namespace CeresGpu.Graphics.OpenGL;

/// <summary>
/// A render target backed by a texture, so that it can be sampled by later passes.
/// Supports color and depth formats. Formats with stencil use <see cref="GLRenderBuffer"/> instead.
/// </summary>
public sealed class GLTextureRenderTarget : IGLResizableRenderTarget, IGLSampleable
{
    private readonly GLRenderer _renderer;

    public uint Handle { get; }

    public bool MatchesSwapchainSize { get; }
    public uint Width { get; private set; }
    public uint Height { get; private set; }
    public bool IsColor { get; }
    public ColorFormat ColorFormat { get; }
    public DepthStencilFormat DepthStencilFormat { get; }

    public GLTextureRenderTarget(GLRenderer renderer, bool isColor, ColorFormat colorFormat, DepthStencilFormat depthStencilFormat, bool matchesSwapchainSize, uint width, uint height)
    {
        if (!isColor && !IsSupported(depthStencilFormat)) {
            throw new ArgumentOutOfRangeException(nameof(depthStencilFormat));
        }

        _renderer = renderer;

        uint[] textures = new uint[1];
        renderer.GLProvider.Gl.GenTextures(1, textures);
        Handle = textures[0];

        MatchesSwapchainSize = matchesSwapchainSize;
        IsColor = isColor;
        ColorFormat = colorFormat;
        DepthStencilFormat = depthStencilFormat;

        Resize(width, height);
    }

    public static bool IsSupported(DepthStencilFormat format)
    {
        return format is DepthStencilFormat.D16_UNORM or DepthStencilFormat.D32_SFLOAT;
    }

    public void BindToFramebuffer(GL gl, uint framebufferHandle, FramebufferAttachment attachmentPoint)
    {
        gl.FramebufferTexture2D(FramebufferTarget.FRAMEBUFFER, attachmentPoint, TextureTarget.TEXTURE_2D, Handle, 0);
    }

    public void Resize(uint width, uint height)
    {
        Width = width;
        Height = height;

        (InternalFormat internalFormat, PixelFormat pixelFormat, PixelType pixelType) = IsColor
            ? ColorFormat.GetGLFormats()
            : (DepthStencilFormat.ToGLInternalFormat(), PixelFormat.DEPTH_COMPONENT, PixelType.FLOAT);

        GL gl = _renderer.GLProvider.Gl;
        gl.BindTexture(TextureTarget.TEXTURE_2D, Handle);
        // With no unpack buffer bound, an offset of zero means that the contents are left uninitialized.
        gl.BindBuffer(BufferTargetARB.PIXEL_UNPACK_BUFFER, 0);
        gl.TexImage2DPixelBuffer(TextureTarget.TEXTURE_2D, 0, internalFormat, (int)width, (int)height, 0, pixelFormat, pixelType, 0);
    }

    private void ReleaseUnmanagedResources()
    {
        _renderer.GLProvider.AddFinalizerAction(gl => {
            uint[] textures = [Handle];
            gl.DeleteTextures(1, textures);
        });
    }

    private bool _isDisposed;

    public void Dispose()
    {
        if (_isDisposed) {
            return;
        }
        _isDisposed = true;

        ReleaseUnmanagedResources();
        GC.SuppressFinalize(this);
    }

    ~GLTextureRenderTarget()
    {
        ReleaseUnmanagedResources();
    }
}
