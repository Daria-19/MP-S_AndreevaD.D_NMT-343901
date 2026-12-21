using HeatTransferCalculation.Models;

namespace HeatTransferCalculation.Services
{
    public class HeatTransferCalculator
    {
        public CalculationResult Calculate(InputModel input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));

            double H0 = input.H0 ?? throw new ArgumentException("Не задана высота слоя H0");
            double D = input.Dapparatus ?? throw new ArgumentException("Не задан диаметр аппарата D");
            double tMat = input.tMaterial ?? throw new ArgumentException("Не задана начальная температура материала");
            double tGas0 = input.tGas ?? throw new ArgumentException("Не задана начальная температура газа");
            double wGas = input.wGas ?? throw new ArgumentException("Не задана скорость газа");
            double Cgas = input.Cgas ?? throw new ArgumentException("Не задана теплоёмкость газа");
            double Gmat = input.Gmaterial ?? throw new ArgumentException("Не задан расход материала");
            double Cmat = input.Cmaterial ?? throw new ArgumentException("Не задана теплоёмкость материала");
            double alphaV = input.alphaV ?? throw new ArgumentException("Не задан коэффициент теплоотдачи");
            double step = input.Step ?? throw new ArgumentException("Не задан шаг по высоте");

            if (H0 <= 0) throw new ArgumentException("Высота слоя должна быть больше 0");
            if (D <= 0) throw new ArgumentException("Диаметр аппарата должен быть больше 0");
            if (wGas <= 0) throw new ArgumentException("Скорость газа должна быть больше 0");
            if (Cgas <= 0) throw new ArgumentException("Теплоёмкость газа должна быть больше 0");
            if (Gmat <= 0) throw new ArgumentException("Расход материала должен быть больше 0");
            if (Cmat <= 0) throw new ArgumentException("Теплоёмкость материала должна быть больше 0");
            if (alphaV <= 0) throw new ArgumentException("Коэффициент теплоотдачи должен быть больше 0");
            if (step <= 0) throw new ArgumentException("Шаг по высоте должен быть больше 0");

            double S = Math.PI * Math.Pow(D / 2.0, 2);

            double m = (Gmat * Cmat) / (wGas * S * Cgas);
            if (Math.Abs(m) < 1e-12)
                throw new ArgumentException("Параметр m получился равным нулю. Проверьте исходные данные.");

            double Y0 = (alphaV * H0) / (wGas * Cgas * 1000.0);

            double denominator = 1.0 - m * Math.Exp(((m - 1.0) * Y0) / m);
            if (Math.Abs(denominator) < 1e-12)
                throw new ArgumentException("Знаменатель близок к нулю. Проверьте исходные данные.");

            var result = new CalculationResult
            {
                Area = S,
                m = m,
                Y0 = Y0,
                Denominator = denominator
            };

            int count = (int)Math.Floor(H0 / step);
            var ys = new List<double>();
            for (int i = 0; i <= count; i++)
                ys.Add(i * step);

            if (ys.Count == 0 || Math.Abs(ys[^1] - H0) > 1e-9)
                ys.Add(H0);

            foreach (double y in ys)
            {
                double Y = (alphaV * y) / (wGas * Cgas * 1000.0);
                double expValue = Math.Exp(((m - 1.0) * Y) / m);

                double numMat = 1.0 - expValue;
                double numGas = 1.0 - m * expValue;

                double vartheta = numMat / denominator;
                double theta = numGas / denominator;

                double materialTemp = tMat + (tGas0 - tMat) * vartheta;
                double gasTemp = tMat + (tGas0 - tMat) * theta;

                result.Points.Add(new PointResult
                {
                    YCoordinate = y,
                    RelativeHeight = Y,
                    NumeratorMaterial = numMat,
                    NumeratorGas = numGas,
                    RelativeTemperatureMaterial = vartheta,
                    RelativeTemperatureGas = theta,
                    MaterialTemperature = materialTemp,
                    GasTemperature = gasTemp,
                    TemperatureDifference = materialTemp - gasTemp
                });
            }

            return result;
        }
    }
}