using System;
using LawFirm.Domain.Entities;
using LawFirm.Application.Features.Intakes.Dtos;

namespace LawFirm.Application.Features.Intakes;

public static class IntakeMapping
{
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

    public static void ApplyCommonFields(
        this Intake i,
        string prospectiveClientName,
        int practiceAreaId,
        string Summary,
        string? urgency,
        int assignedReviewerId,
        DateTime consultationDate,
        string? notes)
    {
        i.ProspectiveClientName = prospectiveClientName;
        i.PracticeAreaId = practiceAreaId;
        i.Summary = Summary;
        i.Urgency = urgency;
        i.AssignedReviewerId = assignedReviewerId;
        i.ConsultationDate = consultationDate;
        i.Notes = notes;
    }
}
