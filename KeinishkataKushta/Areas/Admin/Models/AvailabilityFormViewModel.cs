using System.ComponentModel.DataAnnotations;
using KeinishkataKushta.Data.Entities;

namespace KeinishkataKushta.Web.Areas.Admin.Models;

public class AvailabilityFormViewModel
{
    public int Id { get; set; }
    [StringLength(500, ErrorMessage = "ValidationLength")]
    [Display(Name = "AvailabilityRoomsUsed")]
    public string? RoomsUsed { get; set; }
    [Required(ErrorMessage = "ValidationRequired"), DataType(DataType.Date)]
    [Display(Name = "AvailabilityArrival")]
    public DateOnly? Arrival { get; set; }
    [Required(ErrorMessage = "ValidationRequired"), DataType(DataType.Date)]
    [Display(Name = "AvailabilityDeparture")]
    public DateOnly? Departure { get; set; }
    [Required(ErrorMessage = "ValidationRequired")]
    [EnumDataType(typeof(AvailabilityBlockKind), ErrorMessage = "AvailabilityInvalidKind")]
    [Display(Name = "AvailabilityKind")]
    public AvailabilityBlockKind Kind { get; set; }
    [StringLength(1000, ErrorMessage = "ValidationLength")]
    [Display(Name = "AvailabilityNotes")]
    public string? Notes { get; set; }
    public string? Version { get; set; }
}
