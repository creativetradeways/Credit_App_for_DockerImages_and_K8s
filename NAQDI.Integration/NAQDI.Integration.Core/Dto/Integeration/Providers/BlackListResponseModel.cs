using System.Collections;
using System.Collections.Generic;

namespace CREDIT.Integration.Core.Dto.Integeration.Providers
{
    public class BlackListResponseModel
    {
        public int Count { get; set; }
        public List<Result> Results { get; set; }
    }
    public class Result
    {
        public decimal Confidence_score { get; set; }
        public string Name { get; set; }
        public string Entity_type { get; set; }
        public List<string> Date_of_birth { get; set; }
        public List<string> Year_of_birth { get; set; }
        public List<string> Place_of_birth { get; set; }
        public List<string> Citizenship { get; set; }
        public DataSource Data_source { get; set; }
        public string User_source { get; set; }
        public string Source_list_url { get; set; }
        public List<string> Program { get; set; }
        public bool Standard_order { get; set; }
        public AdditionalInformation Additional_information { set; get; }
        public string Si_identifier { set; get; }
        public string Entity_number { set; get; }

    }

    public class AdditionalInformation
    {
        public string gender { get; set; }
    }

    public class DataSource
    {
        public string name { get; set; }
        public string short_name { get; set; }

    }
}
