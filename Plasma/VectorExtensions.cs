using System.Numerics;

namespace Plasma;

public static class VectorExtensions
{
    extension(Vector2 v)
    {
        public Vector2 Yx() => new(v.Y, v.X);

        public Vector4 Xyyx() => new(v.X, v.Y, v.Y, v.X);
    }

    extension(Vector4)
    {
        public static Vector4 Tanh(Vector4 v) => new(MathF.Tanh(v.X), MathF.Tanh(v.Y), MathF.Tanh(v.Z), MathF.Tanh(v.W));
    }
}
