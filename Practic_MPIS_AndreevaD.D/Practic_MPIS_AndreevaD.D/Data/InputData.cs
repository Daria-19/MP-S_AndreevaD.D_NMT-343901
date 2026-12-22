using System.ComponentModel.DataAnnotations;

namespace Practic_MPIS_AndreevaD.D_.Data
{
    public class InputData
    {
        [Key]
        public int Id { get; set; }

        public int? UserId { get; set; }

        public double? H0 { get; set; }

        public double? Dapparatus { get; set; }

        public double? tMaterial { get; set; }

        public double? tGas { get; set; }

        public double? wGas { get; set; }

        public double? Cgas { get; set; }

        public double? Gmaterial { get; set; }

        public double? Cmaterial { get; set; }

        public double? alphaV { get; set; }

        public double? Step { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
