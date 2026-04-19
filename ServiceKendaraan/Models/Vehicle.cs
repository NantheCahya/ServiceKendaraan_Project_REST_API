using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ServiceKendaraan.Models
{
    [Table("vehicles")]
    public class Vehicle
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("brand")]
        public string Brand { get; set; }

        [Column("type")]
        public string Type { get; set; }

        [Column("plate_number")]
        public string PlateNumber { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Hindari loop JSON
        [JsonIgnore]
        public Customer? Customer { get; set; }

        [JsonIgnore]
        public List<Service>? Services { get; set; }
    }
}