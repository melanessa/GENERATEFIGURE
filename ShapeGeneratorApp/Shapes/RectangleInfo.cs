using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ShapeGeneratorApp.Shapes
{
    public class RectangleInfo : ShapeInfo
    {
        public Point TopLeft { get; }
        public double Width { get; }
        public double Height { get; }
        public List<Point> Points { get; }
        public override string Type => "Rectangle";

        public RectangleInfo(Point topLeft, double width, double height)
        {
            TopLeft = topLeft;
            Width = width;
            Height = height;
            Points = new List<Point>
            {
                TopLeft,
                new Point(TopLeft.X + Width, TopLeft.Y),
                new Point(TopLeft.X + Width, TopLeft.Y + Height),
                new Point(TopLeft.X, TopLeft.Y + Height)
            };
        }

        public override double GetArea() => Width * Height;

        public override Rect GetBoundingBox() => new Rect(TopLeft, new Size(Width, Height));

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
            var brush = Brushes.LightGreen;
            var pen = new Pen(Brushes.Black, 2);
            dc.DrawRectangle(brush, pen, GetBoundingBox());
        }
    }
}
