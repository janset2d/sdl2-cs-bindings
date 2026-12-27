using System.Runtime.InteropServices;
using static Janset.SDL2.SDL_bool;
using System.Runtime.CompilerServices;

namespace Janset.SDL2
{
    /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_Point"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Point
    {
        public int x;

        public int y;
    }

    /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FPoint"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_FPoint
    {
        public float x;

        public float y;
    }

    /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_Rect"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_Rect
    {
        public int x;

        public int y;

        public int w;

        public int h;
    }

    /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRect"]/*'/>
    [StructLayout(LayoutKind.Sequential)]
    public partial struct SDL_FRect
    {
        public float x;

        public float y;

        public float w;

        public float h;
    }

    #nullable enable
    public static unsafe partial class SDL
    {
        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_PointInRect"]/*'/>
        public static SDL_bool SDL_PointInRect([NativeTypeName("const SDL_Point *")] SDL_Point* p, [NativeTypeName("const SDL_Rect *")] SDL_Rect* r)
        {
            return ((p->x >= r->x) && (p->x < (r->x + r->w)) && (p->y >= r->y) && (p->y < (r->y + r->h))) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_PointInRect(in SDL_Point, in SDL_Rect)"]/*'/>
        public static SDL_bool SDL_PointInRect(in SDL_Point p, in SDL_Rect r)
        {
            fixed (SDL_Point* pPointer = &p)
            fixed (SDL_Rect* rPointer = &r)
            {
                return SDL_PointInRect(pPointer, rPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_RectEmpty"]/*'/>
        public static SDL_bool SDL_RectEmpty([NativeTypeName("const SDL_Rect *")] SDL_Rect* r)
        {
            return ((r == null) || (r->w <= 0) || (r->h <= 0)) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_RectEmpty(in SDL_Rect)"]/*'/>
        public static SDL_bool SDL_RectEmpty(in SDL_Rect r)
        {
            fixed (SDL_Rect* rPointer = &r)
            {
                return SDL_RectEmpty(rPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_RectEquals"]/*'/>
        public static SDL_bool SDL_RectEquals([NativeTypeName("const SDL_Rect *")] SDL_Rect* a, [NativeTypeName("const SDL_Rect *")] SDL_Rect* b)
        {
            return ((a) != null && (b) != null && (a->x == b->x) && (a->y == b->y) && (a->w == b->w) && (a->h == b->h)) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_RectEquals(in SDL_Rect, in SDL_Rect)"]/*'/>
        public static SDL_bool SDL_RectEquals(in SDL_Rect a, in SDL_Rect b)
        {
            fixed (SDL_Rect* aPointer = &a)
            fixed (SDL_Rect* bPointer = &b)
            {
                return SDL_RectEquals(aPointer, bPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_HasIntersection"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasIntersection([NativeTypeName("const SDL_Rect *")] SDL_Rect* A, [NativeTypeName("const SDL_Rect *")] SDL_Rect* B);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_HasIntersection(in SDL_Rect, in SDL_Rect)"]/*'/>
        public static SDL_bool SDL_HasIntersection(in SDL_Rect A, in SDL_Rect B)
        {
            fixed (SDL_Rect* APointer = &A)
            fixed (SDL_Rect* BPointer = &B)
            {
                return SDL_HasIntersection(APointer, BPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectRect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_IntersectRect([NativeTypeName("const SDL_Rect *")] SDL_Rect* A, [NativeTypeName("const SDL_Rect *")] SDL_Rect* B, SDL_Rect* result);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectRect(in SDL_Rect, in SDL_Rect, out SDL_Rect)"]/*'/>
        public static SDL_bool SDL_IntersectRect(in SDL_Rect A, in SDL_Rect B, out SDL_Rect result)
        {
            SDL_Rect resultValue = default;
            fixed (SDL_Rect* APointer = &A)
            fixed (SDL_Rect* BPointer = &B)
            {
                var returned = SDL_IntersectRect(APointer, BPointer, &resultValue);
                result = resultValue;
                return returned;
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_UnionRect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnionRect([NativeTypeName("const SDL_Rect *")] SDL_Rect* A, [NativeTypeName("const SDL_Rect *")] SDL_Rect* B, SDL_Rect* result);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_UnionRect(in SDL_Rect, in SDL_Rect, out SDL_Rect)"]/*'/>
        public static void SDL_UnionRect(in SDL_Rect A, in SDL_Rect B, out SDL_Rect result)
        {
            SDL_Rect resultValue = default;
            fixed (SDL_Rect* APointer = &A)
            fixed (SDL_Rect* BPointer = &B)
            {
                SDL_UnionRect(APointer, BPointer, &resultValue);
                result = resultValue;
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_EnclosePoints"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_EnclosePoints([NativeTypeName("const SDL_Point *")] SDL_Point* points, int count, [NativeTypeName("const SDL_Rect *")] SDL_Rect* clip, SDL_Rect* result);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_EnclosePoints(ReadOnlySpan{SDL_Point}, SDL_Rect?, out SDL_Rect)"]/*'/>
        public static SDL_bool SDL_EnclosePoints(ReadOnlySpan<SDL_Point> points, SDL_Rect? clip, out SDL_Rect result)
        {
            SDL_Point pointsEmpty = default;
            var clipValue = clip.GetValueOrDefault();
            SDL_Rect resultValue = default;
            fixed (SDL_Point* pointsPointer = points)
            {
                var returned = SDL_EnclosePoints(pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length, clip.HasValue ? &clipValue : null, &resultValue);
                result = resultValue;
                return returned;
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectRectAndLine"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_IntersectRectAndLine([NativeTypeName("const SDL_Rect *")] SDL_Rect* rect, int* X1, int* Y1, int* X2, int* Y2);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectRectAndLine(in SDL_Rect, ref int, ref int, ref int, ref int)"]/*'/>
        public static SDL_bool SDL_IntersectRectAndLine(in SDL_Rect rect, ref int X1, ref int Y1, ref int X2, ref int Y2)
        {
            fixed (SDL_Rect* rectPointer = &rect)
            fixed (int* X1Pointer = &X1)
            fixed (int* Y1Pointer = &Y1)
            fixed (int* X2Pointer = &X2)
            fixed (int* Y2Pointer = &Y2)
            {
                return SDL_IntersectRectAndLine(rectPointer, X1Pointer, Y1Pointer, X2Pointer, Y2Pointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_PointInFRect"]/*'/>
        public static SDL_bool SDL_PointInFRect([NativeTypeName("const SDL_FPoint *")] SDL_FPoint* p, [NativeTypeName("const SDL_FRect *")] SDL_FRect* r)
        {
            return ((p->x >= r->x) && (p->x < (r->x + r->w)) && (p->y >= r->y) && (p->y < (r->y + r->h))) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_PointInFRect(in SDL_FPoint, in SDL_FRect)"]/*'/>
        public static SDL_bool SDL_PointInFRect(in SDL_FPoint p, in SDL_FRect r)
        {
            fixed (SDL_FPoint* pPointer = &p)
            fixed (SDL_FRect* rPointer = &r)
            {
                return SDL_PointInFRect(pPointer, rPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRectEmpty"]/*'/>
        public static SDL_bool SDL_FRectEmpty([NativeTypeName("const SDL_FRect *")] SDL_FRect* r)
        {
            return ((r == null) || (r->w <= 0.0f) || (r->h <= 0.0f)) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRectEmpty(in SDL_FRect)"]/*'/>
        public static SDL_bool SDL_FRectEmpty(in SDL_FRect r)
        {
            fixed (SDL_FRect* rPointer = &r)
            {
                return SDL_FRectEmpty(rPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRectEqualsEpsilon"]/*'/>
        public static SDL_bool SDL_FRectEqualsEpsilon([NativeTypeName("const SDL_FRect *")] SDL_FRect* a, [NativeTypeName("const SDL_FRect *")] SDL_FRect* b, [NativeTypeName("const float")] float epsilon)
        {
            return ((a) != null && (b) != null && ((a == b) || ((SDL_fabsf(a->x - b->x) <= epsilon) && (SDL_fabsf(a->y - b->y) <= epsilon) && (SDL_fabsf(a->w - b->w) <= epsilon) && (SDL_fabsf(a->h - b->h) <= epsilon)))) ? SDL_TRUE : SDL_FALSE;
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRectEqualsEpsilon(in SDL_FRect, in SDL_FRect, float)"]/*'/>
        public static SDL_bool SDL_FRectEqualsEpsilon(in SDL_FRect a, in SDL_FRect b, float epsilon)
        {
            fixed (SDL_FRect* aPointer = &a)
            fixed (SDL_FRect* bPointer = &b)
            {
                return SDL_FRectEqualsEpsilon(aPointer, bPointer, epsilon);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRectEquals"]/*'/>
        public static SDL_bool SDL_FRectEquals([NativeTypeName("const SDL_FRect *")] SDL_FRect* a, [NativeTypeName("const SDL_FRect *")] SDL_FRect* b)
        {
            return SDL_FRectEqualsEpsilon(a, b, 1.1920928955078125e-07F);
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_FRectEquals(in SDL_FRect, in SDL_FRect)"]/*'/>
        public static SDL_bool SDL_FRectEquals(in SDL_FRect a, in SDL_FRect b)
        {
            fixed (SDL_FRect* aPointer = &a)
            fixed (SDL_FRect* bPointer = &b)
            {
                return SDL_FRectEquals(aPointer, bPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_HasIntersectionF"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_HasIntersectionF([NativeTypeName("const SDL_FRect *")] SDL_FRect* A, [NativeTypeName("const SDL_FRect *")] SDL_FRect* B);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_HasIntersectionF(in SDL_FRect, in SDL_FRect)"]/*'/>
        public static SDL_bool SDL_HasIntersectionF(in SDL_FRect A, in SDL_FRect B)
        {
            fixed (SDL_FRect* APointer = &A)
            fixed (SDL_FRect* BPointer = &B)
            {
                return SDL_HasIntersectionF(APointer, BPointer);
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectFRect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_IntersectFRect([NativeTypeName("const SDL_FRect *")] SDL_FRect* A, [NativeTypeName("const SDL_FRect *")] SDL_FRect* B, SDL_FRect* result);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectFRect(in SDL_FRect, in SDL_FRect, out SDL_FRect)"]/*'/>
        public static SDL_bool SDL_IntersectFRect(in SDL_FRect A, in SDL_FRect B, out SDL_FRect result)
        {
            SDL_FRect resultValue = default;
            fixed (SDL_FRect* APointer = &A)
            fixed (SDL_FRect* BPointer = &B)
            {
                var returned = SDL_IntersectFRect(APointer, BPointer, &resultValue);
                result = resultValue;
                return returned;
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_UnionFRect"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial void SDL_UnionFRect([NativeTypeName("const SDL_FRect *")] SDL_FRect* A, [NativeTypeName("const SDL_FRect *")] SDL_FRect* B, SDL_FRect* result);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_UnionFRect(in SDL_FRect, in SDL_FRect, out SDL_FRect)"]/*'/>
        public static void SDL_UnionFRect(in SDL_FRect A, in SDL_FRect B, out SDL_FRect result)
        {
            SDL_FRect resultValue = default;
            fixed (SDL_FRect* APointer = &A)
            fixed (SDL_FRect* BPointer = &B)
            {
                SDL_UnionFRect(APointer, BPointer, &resultValue);
                result = resultValue;
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_EncloseFPoints"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_EncloseFPoints([NativeTypeName("const SDL_FPoint *")] SDL_FPoint* points, int count, [NativeTypeName("const SDL_FRect *")] SDL_FRect* clip, SDL_FRect* result);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_EncloseFPoints(ReadOnlySpan{SDL_FPoint}, SDL_FRect?, out SDL_FRect)"]/*'/>
        public static SDL_bool SDL_EncloseFPoints(ReadOnlySpan<SDL_FPoint> points, SDL_FRect? clip, out SDL_FRect result)
        {
            SDL_FPoint pointsEmpty = default;
            var clipValue = clip.GetValueOrDefault();
            SDL_FRect resultValue = default;
            fixed (SDL_FPoint* pointsPointer = points)
            {
                var returned = SDL_EncloseFPoints(pointsPointer != null ? pointsPointer : &pointsEmpty, points.Length, clip.HasValue ? &clipValue : null, &resultValue);
                result = resultValue;
                return returned;
            }
        }

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectFRectAndLine"]/*'/>
        [LibraryImport("SDL2")]
        [UnmanagedCallConv(CallConvs = new[] { typeof(CallConvCdecl) })]
        public static partial SDL_bool SDL_IntersectFRectAndLine([NativeTypeName("const SDL_FRect *")] SDL_FRect* rect, float* X1, float* Y1, float* X2, float* Y2);

        /// <include file='../Documentation/SDL_rect.xml' path='doc/member[@name="SDL_IntersectFRectAndLine(in SDL_FRect, ref float, ref float, ref float, ref float)"]/*'/>
        public static SDL_bool SDL_IntersectFRectAndLine(in SDL_FRect rect, ref float X1, ref float Y1, ref float X2, ref float Y2)
        {
            fixed (SDL_FRect* rectPointer = &rect)
            fixed (float* X1Pointer = &X1)
            fixed (float* Y1Pointer = &Y1)
            fixed (float* X2Pointer = &X2)
            fixed (float* Y2Pointer = &Y2)
            {
                return SDL_IntersectFRectAndLine(rectPointer, X1Pointer, Y1Pointer, X2Pointer, Y2Pointer);
            }
        }
    }
    #nullable restore
}
