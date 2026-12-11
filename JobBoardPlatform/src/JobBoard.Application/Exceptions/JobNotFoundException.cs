using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobBoard.Application.Exceptions
{
    public sealed class JobNotFoundException : NotFoundException
    {
        public JobNotFoundException(int jobId) : base($"The job with Id {jobId} was not found.")
        {
        }
    }
}
