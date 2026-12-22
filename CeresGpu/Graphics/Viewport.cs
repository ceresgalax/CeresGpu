namespace CeresGpu.Graphics
{
    /// <param name="minDepth">Depth value that the near plane maps to, from 0 to 1.</param>
    /// <param name="maxDepth">Depth value that the far plane maps to, from 0 to 1.</param>
    public struct Viewport(float x, float y, float width, float height, float minDepth = 0f, float maxDepth = 1f)
    {
        public float X = x;
        public float Y = y;
        public float Width = width;
        public float Height = height;
        public float MinDepth = minDepth;
        public float MaxDepth = maxDepth;
    }
}