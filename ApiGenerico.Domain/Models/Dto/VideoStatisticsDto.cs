using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiGenerico.Domain.Models.Dto
{
    public class VideoStatisticsDto
    {
        public int CorrespondenceCount { get; set; }
        public int SpeakerTalkToListenRatio { get; set; }
        public int SpeakerLongestMonolog { get; set; }
        public int SpeakerNumberOfFragments { get; set; }
        public int SpeakerWordCount { get; set; }
        public int SpeakerTalkDuration { get; set; }
    }
}
