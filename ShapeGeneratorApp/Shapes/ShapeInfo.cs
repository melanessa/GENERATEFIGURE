using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace ShapeGeneratorApp.Shapes
{
    public abstract class ShapeInfo
    {
        public abstract string Type { get; }
        public abstract double GetArea();
        public abstract Rect GetBoundingBox();
        public abstract bool Intersects(ShapeInfo other);
        public abstract object ToDto();
        public abstract void Draw(DrawingContext dc);
    }
}
