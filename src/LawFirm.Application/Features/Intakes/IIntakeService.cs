using System;
using LawFirm.Shared.Results;
using LawFirm.Application.Features.Intakes.Dtos;

namespace LawFirm.Application.Features.Intakes;
public interface IIntakeService
{
    Task<List<IntakeListDto>> ListAsync(IntakeListRequest request);
    Task<Result<IntakeDetailDto>> GetByIdAsync (int id); //Open Intake Detail
    Task<Result<IntakeDetailDto>> CreateAsync (CreateIntakeRequest request);
    Task<Result<IntakeDetailDto>> UpdateAsync (int id, UpdateIntakeRequest request);
    //Task<Result<ConvertIntakeResultDto>> ConvertAsync (int id, ConvertIntakeRequest request);

}
