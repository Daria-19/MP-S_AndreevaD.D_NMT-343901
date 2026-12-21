namespace HeatTransferCalculation.Models
{
    public class PointResult
    {
        public double YCoordinate { get; set; }          // y, м
        public double RelativeHeight { get; set; }       // Y
        public double NumeratorMaterial { get; set; }    // 1 - exp(...)
        public double NumeratorGas { get; set; }         // 1 - m*exp(...)
        public double RelativeTemperatureMaterial { get; set; } // ϑ
        public double RelativeTemperatureGas { get; set; }      // θ
        public double MaterialTemperature { get; set; }  // t, °C
        public double GasTemperature { get; set; }       // T, °C
        public double TemperatureDifference { get; set; } // t - T, °C
    }
}