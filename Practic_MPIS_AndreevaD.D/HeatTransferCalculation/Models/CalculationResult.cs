namespace HeatTransferCalculation.Models
{
    public class CalculationResult
    {
        public double Area { get; set; }              // S, м²
        public double m { get; set; }                 // отношение теплоёмкостей потоков
        public double Y0 { get; set; }                // полная относительная высота слоя
        public double Denominator { get; set; }       // знаменатель
        public List<PointResult> Points { get; set; } = new();
    }
}