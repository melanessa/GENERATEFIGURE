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
            int maxTriesPerShape = 2000;
            int attempts = 0;
            while (shapes.Count < count && attempts < count * maxTriesPerShape)
            {
                ShapeInfo? shape = null;
                for (int attempt = 0; attempt < maxTriesPerShape; attempt++)
                {
                    shape = GenerateRandomShapeFullCanvas();
                    if (shape == null) continue;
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
                        break;
                    shape = null;
                }
                if (shape != null)
                    shapes.Add(shape);
                attempts++;
            }
            return shapes;
        }

        private bool ShapesTooClose(ShapeInfo a, ShapeInfo b, double minPadding)
        {
            var boxA = a.GetBoundingBox();
            var boxB = b.GetBoundingBox();
            boxA.Inflate(minPadding / 2, minPadding / 2);
            boxB.Inflate(minPadding / 2, minPadding / 2);
            if (boxA.IntersectsWith(boxB))
                return true;
            return false;
        }




        private ShapeInfo? GenerateRandomShapeFullCanvas()
        {
            int type = _rand.Next(1, 6);
            double area = _minArea + _rand.NextDouble() * (_maxArea - _minArea);
            for (int attempt = 0; attempt < 30; attempt++)
            {
                switch (type)
                {
                    case 1: // Square
                    {
                        double side = Math.Sqrt(area);
                        if (side > _canvasSize.Width || side > _canvasSize.Height) break;
                        double x = _rand.NextDouble() * (_canvasSize.Width - side);
                        double y = _rand.NextDouble() * (_canvasSize.Height - side);
                        return new SquareInfo(new System.Windows.Point(x, y), side);
                    }
                    case 2: // Rectangle
                    {
                        double aspect = 1.2 + _rand.NextDouble() * 1.3;
                        double width = Math.Sqrt(area * aspect);
                        double height = area / width;
                        if (width > _canvasSize.Width || height > _canvasSize.Height) break;
                        double x = _rand.NextDouble() * (_canvasSize.Width - width);
                        double y = _rand.NextDouble() * (_canvasSize.Height - height);
                        return new RectangleInfo(new System.Windows.Point(x, y), width, height);
                    }
                    case 3: // Rhombus
                    {
                        double d1 = Math.Sqrt(2 * area / (1 + _rand.NextDouble() * 2));
                        double d2 = 2 * area / d1;
                        if (d1 > _canvasSize.Width || d2 > _canvasSize.Height) break;
                        double cx = d1 / 2 + _rand.NextDouble() * (_canvasSize.Width - d1);
                        double cy = d2 / 2 + _rand.NextDouble() * (_canvasSize.Height - d2);
                        var points = new List<System.Windows.Point>
                        {
                            new System.Windows.Point(cx, cy - d2 / 2),
                            new System.Windows.Point(cx + d1 / 2, cy),
                            new System.Windows.Point(cx, cy + d2 / 2),
                            new System.Windows.Point(cx - d1 / 2, cy)
                        };
                        return new RhombusInfo(points);
                    }
                    case 4: // Circle
                    {
                        double radius = Math.Sqrt(area / Math.PI);
                        if (radius * 2 > _canvasSize.Width || radius * 2 > _canvasSize.Height) break;
                        double x = radius + _rand.NextDouble() * (_canvasSize.Width - 2 * radius);
                        double y = radius + _rand.NextDouble() * (_canvasSize.Height - 2 * radius);
                        return new CircleInfo(new System.Windows.Point(x, y), radius);
                    }
                    case 5: // Triangle (equilateral)
                    {
                        double side = Math.Sqrt(4 * area / Math.Sqrt(3));
                        if (side > _canvasSize.Width || side > _canvasSize.Height) break;
                        double x = side / 2 + _rand.NextDouble() * (_canvasSize.Width - side);
                        double y = side / (2 * Math.Sqrt(3)) + _rand.NextDouble() * (_canvasSize.Height - side / Math.Sqrt(3));
                        var p1 = new System.Windows.Point(x, y);
                        var p2 = new System.Windows.Point(x + side / 2, y + side * Math.Sqrt(3) / 2);
                        var p3 = new System.Windows.Point(x - side / 2, y + side * Math.Sqrt(3) / 2);
                        return new TriangleInfo(new List<System.Windows.Point> { p1, p2, p3 });
                    }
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
            double d1 = Math.Sqrt(2 * area / (1 + _rand.NextDouble() * 2));
            double d2 = 2 * area / d1;
            if (d1 > _canvasSize.Width || d2 > _canvasSize.Height) return null;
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
