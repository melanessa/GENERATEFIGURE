using System;
using System.Collections.Generic;
using System.Windows;
using ShapeGeneratorApp.Shapes;

namespace ShapeGeneratorApp
{
    public static class GeometryHelper
    {
    
        public static bool PolygonIntersects(List<Point> poly, ShapeInfo other)
        {
            if (other is CircleInfo circle)
                return PolygonCircleIntersects(poly, circle);
            if (other is TriangleInfo t)
                return PolygonsIntersect(poly, t.Points);
            if (other is RectangleInfo r)
                return PolygonsIntersect(poly, r.Points);
            if (other is SquareInfo s)
                return PolygonsIntersect(poly, s.Points);
            if (other is RhombusInfo rh)
                return PolygonsIntersect(poly, rh.Points);
            return false;
        }

        public static bool CircleIntersects(CircleInfo c, ShapeInfo other)
        {
            if (other is CircleInfo c2)
                return CirclesIntersect(c, c2);
            if (other is TriangleInfo t)
                return PolygonCircleIntersects(t.Points, c);
            if (other is RectangleInfo r)
                return PolygonCircleIntersects(r.Points, c);
            if (other is SquareInfo s)
                return PolygonCircleIntersects(s.Points, c);
            if (other is RhombusInfo rh)
                return PolygonCircleIntersects(rh.Points, c);
            return false;
        }

        public static bool PolygonsIntersect(List<Point> a, List<Point> b)
        {
            
            if (HasSeparatingAxis(a, b)) return false;
            if (HasSeparatingAxis(b, a)) return false;
            return true;
        }

        private static bool HasSeparatingAxis(List<Point> polyA, List<Point> polyB)
        {
            for (int i = 0; i < polyA.Count; i++)
            {
                var p1 = polyA[i];
                var p2 = polyA[(i + 1) % polyA.Count];
                var normal = new Vector(-(p2.Y - p1.Y), p2.X - p1.X);
                double minA = double.MaxValue, maxA = double.MinValue;
                double minB = double.MaxValue, maxB = double.MinValue;
                foreach (var p in polyA)
                {
                    double proj = (p.X * normal.X + p.Y * normal.Y);
                    minA = Math.Min(minA, proj);
                    maxA = Math.Max(maxA, proj);
                }
                foreach (var p in polyB)
                {
                    double proj = (p.X * normal.X + p.Y * normal.Y);
                    minB = Math.Min(minB, proj);
                    maxB = Math.Max(maxB, proj);
                }
                if (maxA < minB || maxB < minA)
                    return true;
            }
            return false;
        }

        public static bool CirclesIntersect(CircleInfo c1, CircleInfo c2)
        {
            double dx = c1.Center.X - c2.Center.X;
            double dy = c1.Center.Y - c2.Center.Y;
            double dist = Math.Sqrt(dx * dx + dy * dy);
            return dist < (c1.Radius + c2.Radius);
        }

        public static bool PolygonCircleIntersects(List<Point> poly, CircleInfo circle)
        {
            
            for (int i = 0; i < poly.Count; i++)
            {
                var a = poly[i];
                var b = poly[(i + 1) % poly.Count];
                if (LineCircleIntersects(a, b, circle.Center, circle.Radius))
                    return true;
            }
            
            if (PointInPolygon(circle.Center, poly))
                return true;
            
            foreach (var p in poly)
            {
                if ((p - circle.Center).Length < circle.Radius)
                    return true;
            }
            return false;
        }

        public static bool LineCircleIntersects(Point a, Point b, Point center, double radius)
        {
            
            var ab = b - a;
            var ac = center - a;
            double t = (ab.X * ac.X + ab.Y * ac.Y) / (ab.X * ab.X + ab.Y * ab.Y);
            t = Math.Max(0, Math.Min(1, t));
            var closest = new Point(a.X + ab.X * t, a.Y + ab.Y * t);
            double dist = (closest - center).Length;
            return dist < radius;
        }

        public static bool PointInPolygon(Point pt, List<Point> poly)
        {
           
            int n = poly.Count, j = n - 1;
            bool inside = false;
            for (int i = 0; i < n; j = i++)
            {
                if (((poly[i].Y > pt.Y) != (poly[j].Y > pt.Y)) &&
                    (pt.X < (poly[j].X - poly[i].X) * (pt.Y - poly[i].Y) / (poly[j].Y - poly[i].Y) + poly[i].X))
                    inside = !inside;
            }
            return inside;
        }
    }
}
