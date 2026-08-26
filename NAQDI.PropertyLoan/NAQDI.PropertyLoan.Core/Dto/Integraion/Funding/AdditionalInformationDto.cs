using NAQDI.Core.Entities.PropertyLoan.Lookups;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAQDI.Core.Dto.Integraion.Funding
{
    public class AdditionalInformationDto
    {
        public string PropertyType { get; set; }
        public bool Electricity { get; set; }
        public string Facade { get; set; }
        public bool Water { get; set; }
        public int PropertyLength { get; set; }
        public int PropertyWidth { get; set; }
        public int TotalFloors { get; set; }
        public bool Furniture { get; set; }
        public int NumberofParkings { get; set; }
        public int Apartments { get; set; }
        public string Age { get; set; }
    }
}
