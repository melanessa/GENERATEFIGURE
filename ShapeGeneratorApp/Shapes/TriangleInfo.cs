using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ShapeGeneratorApp.Shapes
{
    public class TriangleInfo : ShapeInfo
    {
        public List<Point> Points { get; }
        public override string Type => "Triangle";

        public TriangleInfo(List<Point> points)
        {
            Points = points;
        }

        public override double GetArea()
        {
            // Shoelace formula for triangle area
            double x1 = Points[0].X, y1 = Points[0].Y;
            double x2 = Points[1].X, y2 = Points[1].Y;
            double x3 = Points[2].X, y3 = Points[2].Y;
            return Math.Abs((x1*(y2-y3) + x2*(y3-y1) + x3*(y1-y2)) / 2.0);
        }

        public override Rect GetBoundingBox()
        {
            double minX = double.MaxValue, minY = double.MaxValue, maxX = double.MinValue, maxY = double.MinValue;
            foreach (var p in Points)
            {
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
            }
            return new Rect(new Point(minX, minY), new Point(maxX, maxY));
        }

        public override bool Intersects(ShapeInfo other)
        {
            return GeometryHelper.PolygonIntersects(Points, other);
        }

        public override object ToDto()
        {
            return new
            {
                type = Type,
                points = Points.ConvertAll(p => new { x = (int)Math.Round(p.X), y = (int)Math.Round(p.Y) })
            };
        }

        public override void Draw(DrawingContext dc)
        {
            var brush = Brushes.LightSalmon;
            var pen = new Pen(Brushes.Black, 2);
            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(Points[0], true, true);
                ctx.PolyLineTo(Points.GetRange(1, 2), true, true);
            }
            dc.DrawGeometry(brush, pen, geo);
        }
    }
}
