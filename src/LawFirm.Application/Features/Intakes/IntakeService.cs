using System;
using System.ComponentModel.DataAnnotations;
using LawFirm.Infrastructure.Persistence;
using LawFirm.Domain.Entities;
using LawFirm.Domain.Enums;
using LawFirm.Shared.Results;
using LawFirm.Application.Features.Intakes.Dtos;
using Microsoft.EntityFrameworkCore;


namespace LawFirm.Application.Features.Intakes;

public class IntakeService : IIntakeService
{
    private readonly LawFirmDbContext _db;
    public IntakeService (LawFirmDbContext db)
    {
        _db = db;
    }
    public async Task<List<IntakeListDto>> ListAsync(IntakeListRequest request)
    {
        IQueryable<Intake> query = _db.Intakes.AsNoTracking();

        if (request.Status is { } status)
            query = query.Where(i => i.Status == status);

        if (request.PracticeAreaId is { } practiceAreaId)
            query = query.Where(i => i.PracticeAreaId == practiceAreaId);

        if (request.AssignedReviewerId is { } reviewerId)
            query = query.Where(i => i.AssignedReviewerId == reviewerId);

        if (!string.IsNullOrWhiteSpace(request.Keyword))
        {
            var keyword = request.Keyword.Trim();
            query = query.Where(i =>
                i.IntakeNumber.Contains(keyword) ||
                i.ProspectiveClientName.Contains(keyword) ||
                (i.PrimaryEmail != null && i.PrimaryEmail.Contains(keyword)) ||
                (i.PrimatyPhone != null && i.PrimatyPhone.Contains(keyword)));
        }

        return await query
            .OrderByDescending(i => i.Id) // 如果你的 Intake 有 CreatedAt，用 i.CreatedAt 也行
            .Select(i => i.ToListItem())
            .ToListAsync();
            
    }

    public async Task<Result<IntakeDetailDto>> GetByIdAsync (int id)
    {
        var result = await _db.Intakes
            .FindAsync(id);
            
        if(result == null)
        {
            return Error.NotFound("Intake",id);
        
        }

        return result.ToDetail();
        
    }
    
    
    // Prospective Client Name is required
    // Practice Area is required
    // Legal Issue Summary is required
    
    public async Task<Result<IntakeDetailDto>> CreateAsync (CreateIntakeRequest request)
    {
        if (ValidateCreate(request) is { } error)
            return error;
        //if practicearea exist


        
    }
    Task<Result<IntakeDetailDto>> UpdateAsync (UpdateIntakeRequest request);
    Task<Result<ConvertIntakeResultDto>> ConvertAsync (ConvertIntakeRequest request);

    private static Error? ValidateCreate(CreateIntakeRequest request)
    {
        if(string.IsNullOrWhiteSpace(request.ProspectiveClientName))
        {
            return Error.Validation("Prospective Client Name is required");
        }
        if(string.IsNullOrWhiteSpace(request.Summary)) 
        {
            return Error.Validation("Legal Issue Summary is required");
        }
        if (request.PracticeAreaId <= 0)
        {
            return Error.Validation("Practice Area is required");
        }
        return null;
    }
}
