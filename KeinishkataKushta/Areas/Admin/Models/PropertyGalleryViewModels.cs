using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace KeinishkataKushta.Web.Areas.Admin.Models
{
    public class PropertyGalleryIndexViewModel
    {
        public PropertyGalleryUploadViewModel Upload { get; set; } = new();
        public List<GalleryImageListItemViewModel> Images { get; set; } = new();
    }

    public class PropertyGalleryUploadViewModel
    {
        [Required(ErrorMessage = "UploadSelect")]
        [MinLength(1, ErrorMessage = "UploadSelect")]
        [MaxLength(20, ErrorMessage = "UploadLimit")]
        public List<IFormFile> Files { get; set; } = new();

        [StringLength(500, ErrorMessage = "CaptionLength")]
        public string? Caption { get; set; }

        [StringLength(500, ErrorMessage = "CaptionLength")]
        public string? CaptionEn { get; set; }
    }
}
