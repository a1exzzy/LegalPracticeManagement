using System;
using LawFirm.Domain.Entities;
using LawFirm.Domain.Enums;
using LawFirm.Application.Features.Intakes.Dtos;

namespace LawFirm.Application.Features.Intakes;

public static class IntakeMapping
{
    //将 Intake 实体转换为列表使用的精简 DTO。
    public static IntakeListDto ToListItem(this Intake i ) => new(
        i.Id,
        i.IntakeNumber,
        i.ProspectiveClientName,
        i.PracticeAreaId,
        //i.PracticeAreaName,
        i.AssignedReviewerId,
        i.Status,
        i.Urgency,
        i.ConsultationDate
    );

//将 Intake 实体转换为详情 DTO，包含详情所需字段
    public static IntakeDetailDto ToDetail(this Intake i ) => new(
        i.Id,
        i.IntakeNumber,
        i.ProspectiveClientName,
        i.ClientTypeGuess,
        i.PrimaryEmail,
        i.PrimatyPhone,
        i.PracticeAreaId,
        i.Summary,
        i.AssignedReviewerId,
        i.SourceOfEnquiry,
        i.OpposingParty,
        i.Status,
        i.Urgency,
        i.ConsultationDate  
    );

//将请求中的可编辑字段应用到已有 Intake 实体；不负责创建或保存实体。
    public static void ApplyCommonFields(
        this Intake i,
        IntakeStatus intakeStatus,
        ClientType clientTypeGuess,
        string? primaryEmail,
        string? primatyPhone,
        string? urgency,
        int assignedReviewerId,
        string? sourceOfEnquiry,
        string? opposingParty,
        DateTime consultationDate,
        string? notes)
    {
        // 这几个对象已经有了IntakeNumber = intakeNumber,
        //     ProspectiveClientName = prospectiveClientName,
        //     PracticeAreaId = practiceAreaId,
        //     Summary = summary,
        //     Status = IntakeStatus.New 但是这个会改的啊

        i.Status = intakeStatus;
        i.ClientTypeGuess = clientTypeGuess;
        i.PrimaryEmail = primaryEmail;
        i.PrimatyPhone = primatyPhone;
        i.Urgency = urgency;
        i.AssignedReviewerId = assignedReviewerId;
        i.SourceOfEnquiry = sourceOfEnquiry;
        i.OpposingParty = opposingParty;
        i.ConsultationDate = consultationDate;
        i.Notes = notes;
    }
}
