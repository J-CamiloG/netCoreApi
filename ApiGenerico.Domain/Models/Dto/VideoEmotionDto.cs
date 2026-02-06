using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoEmotionDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public double AverageScore { get; set; }
        public List<VideoInstanceDto> Instances { get; set; } = new();
    }
}
