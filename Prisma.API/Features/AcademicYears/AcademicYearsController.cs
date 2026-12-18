using Ardalis.Result;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Prisma.API.Common;
using Prisma.Application.Features.AcademicYears.Dtos;
using Prisma.Application.Features.AcademicYears.Queries.GetAllAcademicYears;

namespace Prisma.API.Features.AcademicYears;

public sealed class AcademicYearsController(ISender mediator) : ApiController
{
    [HttpGet("academic-year-options")]
    public async Task<Result<List<AcademicYearOptionDto>>> GetAcademicYearTeacher(
        CancellationToken cancellationToken
    )
    {
        return await mediator.Send(new GetAllAcademicYearsQuery(), cancellationToken);
    }
}
