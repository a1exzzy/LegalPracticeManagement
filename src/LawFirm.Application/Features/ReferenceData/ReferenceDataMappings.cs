using System;
using LawFirm.Application.Features.ReferenceData.Dtos;
using LawFirm.Domain.Entities;
using LawFirm.Domain.Enums;
namespace LawFirm.Application.Features.ReferenceData;


public static class ReferenceDataMappings
{
    // 将独立参考数据实体映射为展示 DTO
    public static ReferenceDataDto ToDto(this ReferenceEntityBase entity, ReferenceDataType type) => new()
    {
        Id = entity.Id,
        Type = type,
        Name = entity.Name,
        Code = entity.Code,
        DisplayOrder = entity.DisplayOrder,
        IsActive = entity.IsActive
    };
}