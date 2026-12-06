using System.Runtime.CompilerServices;
using Challenge.Maths.Vectors;
using CommunityToolkit.HighPerformance;
using JetBrains.Annotations;
using ZLinq;

namespace Challenge.Collections.Extensions;

/// <summary>
/// Span2D extension methods
/// </summary>
[PublicAPI]
public static class Span2DExtensions
{
    /// <param name="span">Span instance</param>
    extension<T>(Span2D<T> span)
    {
        /// <summary>
        /// Gets the element at the specified position
        /// </summary>
        /// <param name="position">Position to get the element at</param>
        /// <returns>A reference to the element at the specified position</returns>
        /// <exception cref="IndexOutOfRangeException">Thrown when either the X or Y components are invalid</exception>
        public ref T this[Vector2<int> position]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref span[position.Y, position.X];
        }

        /// <summary>
        /// Gets the position of the given value in the grid, if it exists
        /// </summary>
        /// <param name="value">Value to find</param>
        /// <returns>The first position in the grid that the value is found at, or <c>(-1, -1)</c> if it wasn't</returns>
        public Vector2<int> PositionOf(T value)
        {
            foreach (Vector2<int> pos in Vector2<int>.EnumerateOver(span.Width, span.Height))
            {
                if (EqualityComparer<T>.Default.Equals(value, span[pos]))
                {
                    return pos;
                }
            }

            return -Vector2<int>.One;
        }
    }

    /// <param name="span">Span instance</param>
    extension<T>(ReadOnlySpan2D<T> span)
    {
        /// <summary>
        /// Gets the element at the specified position
        /// </summary>
        /// <param name="position">Position to get the element at</param>
        /// <returns>A reference to the element at the specified position</returns>
        /// <exception cref="IndexOutOfRangeException">Thrown when either the X or Y components are invalid</exception>
        public ref readonly T this[Vector2<int> position]
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => ref span[position.Y, position.X];
        }

        /// <summary>
        /// Gets the position of the given value in the grid, if it exists
        /// </summary>
        /// <param name="value">Value to find</param>
        /// <returns>The first position in the grid that the value is found at, or <c>(-1, -1)</c> if it wasn't</returns>
        public Vector2<int> PositionOf(T value)
        {
            foreach (Vector2<int> pos in Vector2<int>.EnumerateOver(span.Width, span.Height))
            {
                if (EqualityComparer<T>.Default.Equals(value, span[pos]))
                {
                    return pos;
                }
            }

            return -Vector2<int>.One;
        }
    }
}
