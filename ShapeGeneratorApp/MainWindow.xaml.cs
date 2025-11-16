
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using ShapeGeneratorApp.Shapes;

namespace ShapeGeneratorApp
{
    public partial class MainWindow : Window
    {
        private const int ShapeCount = 12;
        private static readonly Size CanvasSize = new Size(590, 300);
        private static readonly double MinArea = CanvasSize.Width * CanvasSize.Height * 0.015;
        private static readonly double MaxArea = CanvasSize.Width * CanvasSize.Height * 0.025;
        private const double MinShapePadding = 20.0;
        private List<ShapeInfo> _shapes = new();
        private void SaveJsonButton_Click(object sender, RoutedEventArgs e)
        {
            var exporter = new ShapeJsonExporter();
            string json = exporter.Export(_shapes);
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                FileName = "shapes.json",
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog() == true)
            {
                System.IO.File.WriteAllText(dialog.FileName, json);
                MessageBox.Show($"JSON saved to: {dialog.FileName}", "Export successful", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void GenerateButton_Click(object sender, RoutedEventArgs e)
        {
            var generator = new ShapeGenerator(CanvasSize, MinArea, MaxArea);
            _shapes = new List<ShapeInfo>(generator.GenerateShapes(ShapeCount, MinShapePadding));
            RedrawShapes();
            JsonTextBox.Text = string.Empty;
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var exporter = new ShapeJsonExporter();
            string json = exporter.Export(_shapes);
            JsonTextBox.Text = json;
        }

        private void RedrawShapes()
        {
            DrawingCanvas.Children.Clear();
            foreach (var shape in _shapes)
            {
                UIElement element = CreateShapeElement(shape)!;
                if (element != null)
                    DrawingCanvas.Children.Add(element);
            }
        }

        private UIElement? CreateShapeElement(ShapeInfo shape)
        {
            switch (shape)
            {
                case SquareInfo s:
                    return new System.Windows.Shapes.Polygon
                    {
                        Points = new PointCollection(s.Points),
                        Fill = Brushes.LightBlue,
                        Stroke = Brushes.Black,
                        StrokeThickness = 2
                    };
                case RectangleInfo r:
                    return new System.Windows.Shapes.Polygon
                    {
                        Points = new PointCollection(r.Points),
                        Fill = Brushes.LightGreen,
                        Stroke = Brushes.Black,
                        StrokeThickness = 2
                    };
                case RhombusInfo rh:
                    return new System.Windows.Shapes.Polygon
                    {
                        Points = new PointCollection(rh.Points),
                        Fill = Brushes.LightYellow,
                        Stroke = Brushes.Black,
                        StrokeThickness = 2
                    };
                case TriangleInfo t:
                    return new System.Windows.Shapes.Polygon
                    {
                        Points = new PointCollection(t.Points),
                        Fill = Brushes.LightSalmon,
                        Stroke = Brushes.Black,
                        StrokeThickness = 2
                    };
                case CircleInfo c:
                    return new System.Windows.Shapes.Ellipse
                    {
                        Width = c.Radius * 2,
                        Height = c.Radius * 2,
                        Fill = Brushes.LightPink,
                        Stroke = Brushes.Black,
                        StrokeThickness = 2,
                        Margin = new Thickness(c.Center.X - c.Radius, c.Center.Y - c.Radius, 0, 0)
                    };
                default:
                    return null;
            }
        }
    }
}
