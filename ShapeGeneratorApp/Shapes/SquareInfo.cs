using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ShapeGeneratorApp.Shapes
{
    public class SquareInfo : ShapeInfo
    {
        public Point TopLeft { get; }
        public double Side { get; }
        public List<Point> Points { get; }
        public override string Type => "Square";

        public SquareInfo(Point topLeft, double side)
        {
            TopLeft = topLeft;
            Side = side;
            Points = new List<Point>
            {
                TopLeft,
                new Point(TopLeft.X + Side, TopLeft.Y),
                new Point(TopLeft.X + Side, TopLeft.Y + Side),
                new Point(TopLeft.X, TopLeft.Y + Side)
            };
        }

        public override double GetArea() => Side * Side;

        public override Rect GetBoundingBox() => new Rect(TopLeft, new Size(Side, Side));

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
            var brush = Brushes.LightBlue;
            var pen = new Pen(Brushes.Black, 2);
            dc.DrawRectangle(brush, pen, GetBoundingBox());
        }
    }
}
