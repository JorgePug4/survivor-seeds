using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace SurvivorSeeds.Entities;

public class WeekTable
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }
    public DateTime DateStart { get; set; }
    public DateTime DateEnd { get; set; }
    public string DateString { get; set; } = string.Empty;

    [Required]
    [JsonIgnore]
    public DateTime CreatedTimestamp { get; set; }

    [JsonIgnore]
    public DateTime? UpdatedTimestamp { get; set; }

    [Required]
    public bool IsActive { get; set; }
}