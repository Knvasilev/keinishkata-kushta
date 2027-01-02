using System.ComponentModel.DataAnnotations;

namespace KeinishkataKushta.Web.Areas.Admin.Models
{
    public class RoomFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [StringLength(200, ErrorMessage = "ValidationLength")]
        [Display(Name = "RoomNameBg")]
        public string Name { get; set; } = string.Empty;

        [StringLength(200, ErrorMessage = "ValidationLength")]
        [Display(Name = "RoomNameEn")]
        public string? NameEn { get; set; }

        [StringLength(200, ErrorMessage = "ValidationLength")]
        [Display(Name = "RoomSlug")]
        public string? Slug { get; set; }

        [StringLength(4000, ErrorMessage = "ValidationLength")]
        [Display(Name = "RoomDescriptionBg")]
        public string? Description { get; set; }

        [StringLength(4000, ErrorMessage = "ValidationLength")]
        [Display(Name = "RoomDescriptionEn")]
        public string? DescriptionEn { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [Range(1, 100, ErrorMessage = "ValidationCapacity")]
        [Display(Name = "RoomCapacity")]
        public int Capacity { get; set; }

        [Required(ErrorMessage = "ValidationRequired")]
        [Range(typeof(decimal), "0.01", "999999", ParseLimitsInInvariantCulture = true,
            ErrorMessage = "ValidationPrice")]
        [Display(Name = "RoomPrice")]
        public decimal PricePerNight { get; set; }

        [Display(Name = "RoomPublished")]
        public bool IsPublished { get; set; }
    }
}
