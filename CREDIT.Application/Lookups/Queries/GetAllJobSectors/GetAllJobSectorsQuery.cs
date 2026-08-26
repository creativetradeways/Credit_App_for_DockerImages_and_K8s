using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CREDIT.Application.DTO.Dto.Lookup.Output;
using MediatR;

namespace CREDIT.Application.Lookups.Queries.GetAllJobSectors
{
    public class GetAllJobSectorsQuery : IRequest<List<LookupOutputDto>>
    {
    }
}
