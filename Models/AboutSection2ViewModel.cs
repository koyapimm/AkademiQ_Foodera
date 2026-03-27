using AkademiQMongoDb.Dtos.AboutSection2Dto;
using AkademiQMongoDb.Dtos.AboutListDto;
using System.Collections.Generic;

namespace AkademiQMongoDb.Models
{
    public class AboutSection2ViewModel
    {
        public ResultAboutSection2Dto AboutSection2 { get; set; } = new ResultAboutSection2Dto();
        public List<ResultAboutListDto> AboutList { get; set; } = new List<ResultAboutListDto>();
    }
}

