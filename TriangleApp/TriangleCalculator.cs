using System;
using Serilog;
using System.Globalization;

namespace TriangleApp
{
    public static class TriangleCalculator
    {
        public static (string type, int x1, int y1, int x2, int y2, int x3, int y3)
            ProcessTriangle(string sA, string sB, string sC)
        {
            Log.Debug("пришли стороны: " + sA + ", " + sB + ", " + sC);

            float a, b, c;
            bool okA = float.TryParse(sA.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out a);
            bool okB = float.TryParse(sB.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out b);
            bool okC = float.TryParse(sC.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out c);

            if (!okA || !okB || !okC)
            {
                Log.Warning("ошибка: нечисловые входные данные");
                return ("", -2, -2, -2, -2, -2, -2);
            }

            if (a <= 0 || b <= 0 || c <= 0)
            {
                Log.Warning("ошибка: стороны должны быть положительными числами");
                return ("не треугольник", -1, -1, -1, -1, -1, -1);
            }

            if (a + b <= c || a + c <= b || b + c <= a)
            {
                Log.Warning("ошибка: треугольник не существует (нарушено неравенство)");
                return ("не треугольник", -1, -1, -1, -1, -1, -1);
            }

            float eps = 0.000001f;
            bool ab = Math.Abs(a - b) < eps;
            bool bc = Math.Abs(b - c) < eps;
            bool ac = Math.Abs(a - c) < eps;

            string triangleType;
            if (ab && bc) triangleType = "равносторонний";
            else if (ab || bc || ac) triangleType = "равнобедренный";
            else triangleType = "разносторонний";

            float ax = 0, ay = 0;
            float bx = c, by = 0;
            float cx = (b * b + c * c - a * a) / (2 * c);
            float cy = (float)Math.Sqrt(Math.Max(0, b * b - cx * cx)); // защита от NaN

            float minX = Math.Min(ax, Math.Min(bx, cx));
            float maxX = Math.Max(ax, Math.Max(bx, cx));
            float minY = Math.Min(ay, Math.Min(by, cy));
            float maxY = Math.Max(ay, Math.Max(by, cy));

            if (Math.Abs(maxX - minX) < 0.0001f) maxX = minX + 1;
            if (Math.Abs(maxY - minY) < 0.0001f) maxY = minY + 1;

            int ToInt(float value, float min, float max)
            {
                float t = (value - min) / (max - min);
                int pixel = (int)Math.Round(t * 100);
                if (pixel < 0) pixel = 0;
                if (pixel > 100) pixel = 100;
                return pixel;
            }

            int x1 = ToInt(ax, minX, maxX);
            int y1 = ToInt(ay, minY, maxY);
            int x2 = ToInt(bx, minX, maxX);
            int y2 = ToInt(by, minY, maxY);
            int x3 = ToInt(cx, minX, maxX);
            int y3 = ToInt(cy, minY, maxY);

            Log.Information("Успех: " + triangleType + " (" + a + ", " + b + ", " + c + ") -> (" +
                x1 + "," + y1 + ") (" + x2 + "," + y2 + ") (" + x3 + "," + y3 + ")");

            return (triangleType, x1, y1, x2, y2, x3, y3);
        }
    }
}