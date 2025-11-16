using System.Collections.Generic;
using System.Text.Json;
using ShapeGeneratorApp.Shapes;

namespace ShapeGeneratorApp
{
    public class ShapeJsonExporter
    {
        public string Export(IEnumerable<ShapeInfo> shapes)
        {
            var list = new List<object>();
            foreach (var s in shapes)
            {
                list.Add(s.ToDto());
            }
            var obj = new { shapes = list };
            var options = new JsonSerializerOptions { WriteIndented = true };
            return JsonSerializer.Serialize(obj, options);
        }
    }
}
