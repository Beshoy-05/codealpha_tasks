using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobBoard.Application.Features.Jobs.Queries.GetJobs
{
    public sealed record GetJobQuery(int JobId) : IRequest<JobDto>;
   
}
