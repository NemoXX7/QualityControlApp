using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QualityControlApp.Models
{
    public class Measurements
    {
        public int MeasurementsId { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        [Range(-1000, 3000, ErrorMessage = "Temperature should be between -1000°C and 3000°C")]
        [Required(ErrorMessage = "Please enter a temperature")]
        public decimal Temperature { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        [Range(0, 100, ErrorMessage = "Humidity should be between 0.0% and 100.0%")]
        [Required(ErrorMessage = "Please enter a humidity")]
        public decimal Humidity { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        [Range(0, 100000, ErrorMessage = "Weight cannot be negative")]
        [Required(ErrorMessage = "Please enter a weight")]
        public decimal Weight { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        [Range(0, 100000, ErrorMessage = "Width cannot be negative.")]
        [Required(ErrorMessage = "Please enter a width")]
        public decimal Width { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        [Range(0, 100000, ErrorMessage = "Length cannot be negative.")]
        [Required(ErrorMessage = "Please enter a length")]
        public decimal Length { get; set; }

        [Column(TypeName = "decimal(8, 2)")]
        [Range(0, 100000, ErrorMessage = "Depth cannot be negative.")]
        [Required(ErrorMessage = "Please enter a depth")]
        public decimal Depth { get; set; }

        [Required(ErrorMessage = "Please select a production line")]
        public ProductionLine ProductionLine { get; set; }

        public bool PassFail { get; set; }

        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow; //Should automatically be captured

        public string? CapturedBy { get; set; } //Should automatically be captured
    }
    public enum ProductionLine
    {
        ProductionLine1 = 1,
        ProductionLine2 = 2,
        ProductionLine3 = 3
    }

    public class MeasurementStats
    {
        public string Name { get; set; } = string.Empty;
        public decimal Max { get; set; }
        public decimal Min { get; set; }
        public decimal Mean { get; set; }
        public decimal Sum { get; set; }
        public decimal Variance { get; set; }
        public decimal StandardDeviation { get; set; }
    }
}
