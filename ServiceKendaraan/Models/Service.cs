using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ServiceKendaraan.Models
{
    [Table("services")]
    public class Service
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("vehicle_id")]
        public int VehicleId { get; set; }

        [Column("service_date")]
        public DateTime ServiceDate { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("cost")]
        public decimal Cost { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        [JsonIgnore]
        public Vehicle? Vehicle { get; set; }
    }
}