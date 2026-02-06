using System.ComponentModel.DataAnnotations;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoUploadDto
    {
        [Required]
        [Url]
        public string VideoUrl { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public string Privacy { get; set; } = "Private";
        public string Language { get; set; } = "es-ES";
    }
}