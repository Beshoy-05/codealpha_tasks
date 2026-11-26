using MediatR;

namespace JobBoard.Application.Features.Jobs.Queries.GetAllCandidadtesForSpecificJob;

public sealed record GetAllCandidadtesForSpecificJobQuery(int JobId) : IRequest<List<CandidateDto>>;
