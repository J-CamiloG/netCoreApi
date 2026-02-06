using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoInstanceDto
    {
        public string Start { get; set; } = string.Empty;
        public string End { get; set; } = string.Empty;
        public double Duration { get; set; }
        public string AdjustedStart { get; set; } = string.Empty;
        public string AdjustedEnd { get; set; } = string.Empty;
    }
}
