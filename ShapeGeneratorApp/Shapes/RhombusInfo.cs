using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ShapeGeneratorApp.Shapes
{
    public class RhombusInfo : ShapeInfo
    {
        public List<Point> Points { get; }
        public override string Type => "Rhombus";

        public RhombusInfo(List<Point> points)
        {
            Points = points;
        }

        public override double GetArea()
        {
            // Area = (d1 * d2) / 2, where d1 and d2 are diagonals
            double d1 = (Points[0] - Points[2]).Length;
            double d2 = (Points[1] - Points[3]).Length;
            return (d1 * d2) / 2.0;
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
            var brush = Brushes.LightYellow;
            var pen = new Pen(Brushes.Black, 2);
            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(Points[0], true, true);
                ctx.PolyLineTo(Points.GetRange(1, 3), true, true);
            }
            dc.DrawGeometry(brush, pen, geo);
        }
    }
}
