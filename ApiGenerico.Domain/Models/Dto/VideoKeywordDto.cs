using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoKeywordDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Confidence { get; set; }
        public string Language { get; set; } = string.Empty;
        public List<VideoInstanceDto> Instances { get; set; } = new();
    }
}
