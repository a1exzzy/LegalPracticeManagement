using System;

namespace LawFirm.Domain.Entities;

public class ReferenceEntityBase
{
    public int Id { get; private set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; } //Allow nullable
    public int DisplayOrder { get; set; } = 0;
    public bool IsActive { get; set; } = true;
    
    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;

}
//public class PracticeArea : ReferenceEntityBase { }
//public class MatterType : ReferenceEntityBase { }
//public class TaskPriority : ReferenceEntityBase { }
//public class DocumentCategory : ReferenceEntityBase { }