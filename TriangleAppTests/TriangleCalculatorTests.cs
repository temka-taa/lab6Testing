using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace TriangleAppTests
{
    public class TriangleCalculatorTests
    {
        // Инициализируем логгер один раз перед всеми тестами
        public TriangleCalculatorTests()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .CreateLogger();
        }

        // =================== Группа 1: Нечисловые входные данные (2 теста) ===================
        public class NonNumericInput
        {
            [Fact]
            public void AllNonNumeric_ReturnsEmptyTypeAndMinusTwoCoords()
            {
                var result = TriangleCalculator.ProcessTriangle("abc", "1x", " ");
                Assert.Equal("", result.type);
                Assert.All(new[] { result.x1, result.y1, result.x2, result.y2, result.x3, result.y3 },
                    coord => Assert.Equal(-2, coord));
            }

            [Fact]
            public void OneNonNumeric_ReturnsError()
            {
                var result = TriangleCalculator.ProcessTriangle("3", "4", "не число");
                Assert.Equal("", result.type);
                Assert.Equal(-2, result.x1);
            }
        }

        // =================== Группа 2: Отрицательные и нулевые стороны (3 теста) ===================
        public class NonPositiveSides
        {
            [Fact]
            public void AllNegative_ReturnsNotTriangle()
            {
                var result = TriangleCalculator.ProcessTriangle("-1", "-2", "-3");
                Assert.Equal("не треугольник", result.type);
                Assert.All(new[] { result.x1, result.y1, result.x2, result.y2, result.x3, result.y3 },
                    coord => Assert.Equal(-1, coord));
            }

            [Fact]
            public void ZeroSide_ReturnsNotTriangle()
            {
                var result = TriangleCalculator.ProcessTriangle("0", "4", "5");
                Assert.Equal("не треугольник", result.type);
            }

            [Fact]
            public void MixedNegativeAndPositive_ReturnsNotTriangle()
            {
                var result = TriangleCalculator.ProcessTriangle("-3", "4", "5");
                Assert.Equal("не треугольник", result.type);
            }
        }

        // =================== Группа 3: Нарушение неравенства треугольника (3 теста) ===================
        public class TriangleInequalityViolation
        {
            [Fact]
            public void SumOfTwoEqualsThird_ReturnsNotTriangle()
            {
                var result = TriangleCalculator.ProcessTriangle("1", "2", "3"); // 1+2 == 3
                Assert.Equal("не треугольник", result.type);
            }

            [Fact]
            public void SumOfTwoLessThanThird_ReturnsNotTriangle()
            {
                var result = TriangleCalculator.ProcessTriangle("1", "2", "4"); // 1+2 < 4
                Assert.Equal("не треугольник", result.type);
            }

            [Fact]
            public void AlmostValidButViolatesInequality_ReturnsNotTriangle()
            {
                var result = TriangleCalculator.ProcessTriangle("100", "1", "200"); // 100+1 < 200
                Assert.Equal("не треугольник", result.type);
            }
        }

        // =================== Группа 4: Корректные треугольники – определение типа (4 теста) ===================
        public class CorrectTrianglesType
        {
            [Fact]
            public void Equilateral_IntegerSides()
            {
                var result = TriangleCalculator.ProcessTriangle("5", "5", "5");
                Assert.Equal("равносторонний", result.type);
            }

            [Fact]
            public void Equilateral_WithCommaDecimal()
            {
                var result = TriangleCalculator.ProcessTriangle("2,5", "2,5", "2,5");
                Assert.Equal("равносторонний", result.type);
            }

            [Fact]
            public void Isosceles_AB_Equal()
            {
                var result = TriangleCalculator.ProcessTriangle("5", "5", "3");
                Assert.Equal("равнобедренный", result.type);
            }

            [Fact]
            public void Isosceles_BC_Equal()
            {
                var result = TriangleCalculator.ProcessTriangle("3", "5", "5");
                Assert.Equal("равнобедренный", result.type);
            }

            [Fact]
            public void Isosceles_AC_Equal()
            {
                var result = TriangleCalculator.ProcessTriangle("5", "3", "5");
                Assert.Equal("равнобедренный", result.type);
            }

            [Fact]
            public void Scalene_ClearCase()
            {
                var result = TriangleCalculator.ProcessTriangle("3", "4", "5");
                Assert.Equal("разносторонний", result.type);
            }
        }

        // =================== Группа 5: Проверка координат (6 тестов) ===================
        public class CoordinateMapping
        {
            [Fact]
            public void Equilateral_CoordinatesWithinRange()
            {
                var r = TriangleCalculator.ProcessTriangle("3", "3", "3");
                Assert.InRange(r.x1, 0, 100);
                Assert.InRange(r.y1, 0, 100);
                Assert.InRange(r.x2, 0, 100);
                Assert.InRange(r.y2, 0, 100);
                Assert.InRange(r.x3, 0, 100);
                Assert.InRange(r.y3, 0, 100);
            }

            [Fact]
            public void RightTriangle_3_4_5_Coords()
            {
                var r = TriangleCalculator.ProcessTriangle("3", "4", "5");
                // Вершина A (0,0), B (c=5,0) -> x2=100,y2=0 или около
                // Вершина C: cx = (16+25-9)/10 = 32/10 = 3.2, cy = sqrt(16-10.24)=sqrt(5.76)=2.4
                // minX=0, maxX=5, minY=0, maxY=2.4 -> x2 = (5/5)*100=100, y1 = 0, etc.
                Assert.Equal(0, r.x1);
                Assert.Equal(0, r.y1);
                Assert.Equal(100, r.x2);
                Assert.Equal(0, r.y2);
                Assert.Equal((int)Math.Round(3.2 / 5 * 100), r.x3); // 64
                Assert.Equal((int)Math.Round(2.4 / 2.4 * 100), r.y3); // 100
            }

            [Fact]
            public void AlmostDegenerate_Horizontal_Stretch()
            {
                // очень тупой треугольник: стороны 2,3,4, где a=4,b=2,c=3
                var r = TriangleCalculator.ProcessTriangle("4", "2", "3");
                // cx = (4+9-16)/6 = -3/6 = -0.5; cy = sqrt(4 - 0.25)=sqrt(3.75)~1.936
                // minX = -0.5, maxX = 3, rangeX=3.5
                // x1 = (0-(-0.5))/3.5*100 = 14; x2 = (3+0.5)/3.5*100=100; x3 = 0? (-0.5+0.5)/3.5=0 ->0.
                Assert.Equal("разносторонний", r.type);
                Assert.True(r.x1 >= 0 && r.x1 <= 100);
                Assert.True(r.x2 == 100); // B всегда в крайней правой
            }

            [Fact]
            public void Degenerate_VerticalLine_CoordinatesAdjusted()
            {
                // почти вырожденный: стороны 1,1,1.999999 – после исправления cy=0
                var r = TriangleCalculator.ProcessTriangle("1", "1", "1.999999");
                // Проверяем, что не возникло NaN и координаты в диапазоне
                Assert.All(new[] { r.x1, r.y1, r.x2, r.y2, r.x3, r.y3 },
                    coord => Assert.InRange(coord, 0, 100));
                // Так как cy=0, maxY=0, minY=0, произошло растяжение maxY=1, поэтому y-координаты будут 0 и 100
                Assert.Contains(100, new[] { r.y1, r.y2, r.y3 });
            }

            [Fact]
            public void LargeTriangle_CoordinatesMapCorrectly()
            {
                // большой треугольник 100, 100, 100 – все координаты крайние (0 и 100)
                var r = TriangleCalculator.ProcessTriangle("100", "100", "100");
                // равносторонний, вершина C: cx = (10000+10000-10000)/(200)=50; cy = sqrt(10000-2500)=86.6025
                // minX=0,maxX=100 -> диапазон 100, всё сжимается
                Assert.Equal(0, r.x1);
                Assert.Equal(100, r.x2); // B=(100,0) -> (100,0) после нормализации
                Assert.InRange(r.x3, 49, 51); // cx=50 -> 50
                Assert.InRange(r.y3, 85, 88); // 86.6 -> 87 после округления
            }
        }

        // =================== Группа 6: Граничные случаи float-сравнения (2 теста) ===================
        public class FloatEquality
        {
            [Fact]
            public void AlmostEquilateral_FloatingPoint()
            {
                var r = TriangleCalculator.ProcessTriangle("1,0", "1.0", "1.0000001");
                // из-за eps = 1e-6 все стороны могут считаться равными
                Assert.Equal("равносторонний", r.type);
            }

            [Fact]
            public void BarelyIsosceles()
            {
                var r = TriangleCalculator.ProcessTriangle("2.0000001", "2.0", "3.0");
                Assert.Equal("равнобедренный", r.type);
            }
        }

        // =================== Группа 7: Разделители дробной части (2 теста) ===================
        public class CommaSeparator
        {
            [Fact]
            public void CommaInsteadOfDot_Works()
            {
                var r = TriangleCalculator.ProcessTriangle("3,5", "3,5", "3,5");
                Assert.Equal("равносторонний", r.type);
            }

            [Fact]
            public void MixedDotsAndCommas_Works()
            {
                var r = TriangleCalculator.ProcessTriangle("3.5", "3,5", "3,5");
                Assert.Equal("равносторонний", r.type);
            }
        }
    }
}
