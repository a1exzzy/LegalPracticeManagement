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
    //注意 业务中 create并不是要求 所有参数都写上
    
    public async Task<Result<IntakeDetailDto>> CreateAsync (CreateIntakeRequest request)
    {
        //1. 辅助方法ValidateCreate静态查找Prospective Client Name is required，Legal
        if (ValidateCreate(request) is { } error)
            return error;

        //2. if practicearea exist, 直接查 _db.PracticeAreas id存在 且 这个practicearea是active的 返回的是bool
        var practiceAreaExists = await _db.PracticeAreas
            .AsNoTracking()
            .AnyAsync(p => p.Id == request.PracticeAreaId && p.IsActive);

        if (!practiceAreaExists)
            return Error.Validation("Invalid or inactice Practice Area");
        
        //3. 辅助方法 Generate IntakeNumber/Code 参考Client
        var intakeNumber = await GenerateIntakeNumberAsync();
        //var now = DateTimeOffset.UtcNow;

        //4.新建intake 并且补充参数
        var intake = Intake.Create(intakeNumber, request.ProspectiveClientName,request.PracticeAreaId,request.Summary!);
        intake.ApplyCommonFields(request.Summary,
            request.Status,request.ClientTypeGuess,request.PrimaryEmail,request.PrimaryPhone,request.Urgency,request.AssignedReviewerId,request.SourceOfEnquiry,request.OpposingParty,request.ConsultationDate,notes: null);//这里notes其实createrequest 没有 所以null
        
        _db.Intakes.Add(intake);
        await _db.SaveChangesAsync();

        return intake.ToDetail();
    }
    public async Task<Result<IntakeDetailDto>> UpdateAsync (int id, UpdateIntakeRequest request){
        //validation 必须要有status
        if (!Enum.IsDefined(request.Status))
            return Error.Validation("Intake status is requied when updating");
        //我感觉还得验证reviewer但是暂时先这样
        
        var intake = await _db.Intakes.FirstOrDefaultAsync(i => i.Id==id);

        //intake不能不存在
        if (intake is null)
            return Error.NotFound("Intake", id);

        intake.ApplyUpdateFields(
            request.Status,request.AssignedReviewerId,request.Urgency,request.ConsultationDate,notes: null);
        await _db.SaveChangesAsync();

        return intake.ToDetail();
    }

    //Task<Result<ConvertIntakeResultDto>> ConvertAsync (ConvertIntakeRequest request);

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

    private async Task<string> GenerateIntakeNumberAsync() // 异步生成本年度唯一的 Intake 业务编号（如 INT-2026-000001）
    {
        var prefix = $"INT-{DateTimeOffset.UtcNow.Year}-"; // 拼出当年前缀，例如 "INT-2026-"

        var lastNumberThisYear = await _db.Intakes // 查询 Intakes 表（注意：这里变量名存的是上一个编号字符串）
            .AsNoTracking() // 只读查询，不让 EF Core 追踪结果
            .Where(i => i.IntakeNumber.StartsWith(prefix)) // 只筛选出今年开头的编号
            .OrderByDescending(i => i.IntakeNumber) // 按编号倒序排列，让最大的排在最前面
            .Select(i => i.IntakeNumber) // 只投影出 IntakeNumber 字符串列，减少传输数据
            .FirstOrDefaultAsync(); // 异步取最大的一条；若今年还没有记录则为 null

        var nextNumber = 1; // 默认从 1 开始编号
        if (lastNumberThisYear is not null && // 如果今年已经有编号
            int.TryParse(lastNumberThisYear[prefix.Length..], out var lastNumber)) // 用范围切片去掉前缀，尝试把后面的数字解析成 int
        {
            nextNumber = lastNumber + 1; // 解析成功则序号 +1
        }

        return $"{prefix}{nextNumber:D6}"; // 重新拼回前缀和 6 位补零序号（如 INT-2026-000001）
    }
}
