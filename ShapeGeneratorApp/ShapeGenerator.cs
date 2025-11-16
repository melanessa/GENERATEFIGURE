using System;
using System.Collections.Generic;
using System.Windows;
using ShapeGeneratorApp.Shapes;

namespace ShapeGeneratorApp
{
    public class ShapeGenerator
    {
        private readonly Random _rand = new();
        private readonly double _minArea;
        private readonly double _maxArea;
        private readonly Size _canvasSize;
        private const int MaxTries = 200;

        public ShapeGenerator(Size canvasSize, double minArea, double maxArea)
        {
            _canvasSize = canvasSize;
            _minArea = minArea;
            _maxArea = maxArea;
        }

        public IList<ShapeInfo> GenerateShapes(int count, double minPadding = 0)
        {
            var shapes = new List<ShapeInfo>();
            int tries = 0;
            while (shapes.Count < count && tries < count * MaxTries)
            {
                var shape = GenerateRandomShape();
                if (shape == null)
                {
                    tries++;
                    continue;
                }
                bool overlaps = false;
                foreach (var s in shapes)
                {
                    if (ShapesTooClose(shape, s, minPadding))
                    {
                        overlaps = true;
                        break;
                    }
                }
                if (!overlaps)
                {
                    shapes.Add(shape);
                }
                tries++;
            }
            return shapes;
        }

        private bool ShapesTooClose(ShapeInfo a, ShapeInfo b, double minPadding)
        {
            // Expand bounding box of b by minPadding in all directions
            var boxA = a.GetBoundingBox();
            var boxB = b.GetBoundingBox();
            boxB.Inflate(minPadding, minPadding);
            if (!boxA.IntersectsWith(boxB))
                return false;
            // If bounding boxes overlap, check real intersection or distance
            if (a.Intersects(b))
                return true;
            // If not intersecting, check if distance between closest points < minPadding
            // (optional, for now just use bounding box + Intersects)
            return false;
        }

        private ShapeInfo? GenerateRandomShape()
        {
            int type = _rand.Next(1, 6); // 1-5
            double area = _minArea + _rand.NextDouble() * (_maxArea - _minArea);
            for (int attempt = 0; attempt < 30; attempt++)
            {
                switch (type)
                {
                    case 1: return TrySquare(area);
                    case 2: return TryRectangle(area);
                    case 3: return TryRhombus(area);
                    case 4: return TryCircle(area);
                    case 5: return TryTriangle(area);
                }
            }
            return null;
        }

        private SquareInfo? TrySquare(double area)
        {
            double side = Math.Sqrt(area);
            if (side > _canvasSize.Width || side > _canvasSize.Height) return null;
            double x = _rand.NextDouble() * (_canvasSize.Width - side);
            double y = _rand.NextDouble() * (_canvasSize.Height - side);
            return new SquareInfo(new Point(x, y), side);
        }

        private RectangleInfo? TryRectangle(double area)
        {
            // Random aspect ratio between 1.2 and 2.5
            double aspect = 1.2 + _rand.NextDouble() * 1.3;
            double width = Math.Sqrt(area * aspect);
            double height = area / width;
            if (width > _canvasSize.Width || height > _canvasSize.Height) return null;
            double x = _rand.NextDouble() * (_canvasSize.Width - width);
            double y = _rand.NextDouble() * (_canvasSize.Height - height);
            return new RectangleInfo(new Point(x, y), width, height);
        }

        private RhombusInfo? TryRhombus(double area)
        {
            // d1 * d2 / 2 = area, pick d1 in [sqrt(2*area/3), sqrt(2*area*3)]
            double d1 = Math.Sqrt(2 * area / (1 + _rand.NextDouble() * 2));
            double d2 = 2 * area / d1;
            double cx = d1 / 2 + _rand.NextDouble() * (_canvasSize.Width - d1);
            double cy = d2 / 2 + _rand.NextDouble() * (_canvasSize.Height - d2);
            var points = new List<Point>
            {
                new Point(cx, cy - d2 / 2),
                new Point(cx + d1 / 2, cy),
                new Point(cx, cy + d2 / 2),
                new Point(cx - d1 / 2, cy)
            };
            return new RhombusInfo(points);
        }

        private CircleInfo? TryCircle(double area)
        {
            double radius = Math.Sqrt(area / Math.PI);
            if (radius * 2 > _canvasSize.Width || radius * 2 > _canvasSize.Height) return null;
            double x = radius + _rand.NextDouble() * (_canvasSize.Width - 2 * radius);
            double y = radius + _rand.NextDouble() * (_canvasSize.Height - 2 * radius);
            return new CircleInfo(new Point(x, y), radius);
        }

        private TriangleInfo? TryTriangle(double area)
        {
            // Equilateral triangle for simplicity
            double side = Math.Sqrt(4 * area / Math.Sqrt(3));
            if (side > _canvasSize.Width || side > _canvasSize.Height) return null;
            double x = side / 2 + _rand.NextDouble() * (_canvasSize.Width - side);
            double y = side / (2 * Math.Sqrt(3)) + _rand.NextDouble() * (_canvasSize.Height - side / Math.Sqrt(3));
            var p1 = new Point(x, y);
            var p2 = new Point(x + side / 2, y + side * Math.Sqrt(3) / 2);
            var p3 = new Point(x - side / 2, y + side * Math.Sqrt(3) / 2);
            return new TriangleInfo(new List<Point> { p1, p2, p3 });
        }
    }
}
