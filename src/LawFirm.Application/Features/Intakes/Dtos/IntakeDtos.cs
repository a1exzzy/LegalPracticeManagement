using System;
using LawFirm.Domain.Entities;
using LawFirm.Domain.Enums;

namespace LawFirm.Application.Features.Intakes.Dtos;

// ListRequest 是 “去查什么” “前端发给后端的筛选条件（Request / 输入）”
//ListDto 是 “查到了什么” 是“发给前端的数据（Response / 输出）
public record IntakeListDto(
    int Id,
    string IntakeNumber,
    string ProspectiveClientName,
    int PracticeAreaId,
    //string PracticeAreaName,
    int AssignedReviewerId,
    //string? AssignedReviewerName,
    IntakeStatus Status,
    string? Urgency,
    DateTime ConsultationDate
    //DateTime CreateAt 因为其实没有这啊 属性里也没
);

public class IntakeListRequest
{
    public string? Keyword { get; set; }
    public IntakeStatus? Status { get; set; }
    public int? PracticeAreaId { get; set; }
    public int? AssignedReviewerId { get; set; }
}
public record IntakeDetailDto(
    int Id,
    string IntakeNumber,
    string ProspectiveClientName,
    ClientType ClientTypeGuess,
    string? PrimaryEmail,
    string? PrimatyPhone,
    int PracticeAreaId,
    string? Summary,
    int AssignedReviewerId,
    string? SourceOfEnquiry,
    string? OpposingParty,
    IntakeStatus Status,
    string? Urgency,
    DateTime ConsultationDate
);

public record CreateIntakeRequest(
    string ProspectiveClientName,
    ClientType ClientTypeGuess,
    string? PrimaryEmail,
    string? PrimaryPhone,
    int PracticeAreaId,
    string? Summary,
    int AssignedReviewerId,
    string? SourceOfEnquiry,
    string? OpposingParty,
    IntakeStatus Status,
    string? Urgency,
    DateTime ConsultationDate
);

public record UpdateIntakeRequest(
    IntakeStatus Status,
    int AssignedReviewerId,
    string? AssignedReviewerName,
    int PracticeAreaId,
    string? Summary,
    string? Urgency,
    DateTime ConsultationDate,
    string Notes    
);

public record ConvertIntakeRequest(
    bool CreateNewClient,
    int ExistingClientId,
    string? MatterTitle,
    int MatterTypeId,
    int ResponsibleLawyerId,
    //MatterStatus MatterStatus,
    string? MatterSummary 
);

public record ConvertIntakeResultDto(
    int IntakeId,
    IntakeStatus Status,
    int ClientId,
    int MatterId,
    DateTimeOffset ConvertedAt
);
