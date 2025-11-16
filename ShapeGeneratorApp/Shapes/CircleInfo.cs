using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ShapeGeneratorApp.Shapes
{
    public class CircleInfo : ShapeInfo
    {
        public Point Center { get; }
        public double Radius { get; }
        public override string Type => "Circle";

        public CircleInfo(Point center, double radius)
        {
            Center = center;
            Radius = radius;
        }

        public override double GetArea() => Math.PI * Radius * Radius;

        public override Rect GetBoundingBox() => new Rect(Center.X - Radius, Center.Y - Radius, 2 * Radius, 2 * Radius);

        public override bool Intersects(ShapeInfo other)
        {
            return GeometryHelper.CircleIntersects(this, other);
        }

        public override object ToDto()
        {
            return new
            {
                type = Type,
                center = new { x = (int)Math.Round(Center.X), y = (int)Math.Round(Center.Y) },
                radius = (int)Math.Round(Radius)
            };
        }

        public override void Draw(DrawingContext dc)
        {
            var brush = Brushes.LightPink;
            var pen = new Pen(Brushes.Black, 2);
            dc.DrawEllipse(brush, pen, Center, Radius, Radius);
        }
    }
}
