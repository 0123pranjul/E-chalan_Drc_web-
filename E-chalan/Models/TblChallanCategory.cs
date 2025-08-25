using System;
using System.Collections.Generic;

namespace E_chalan.Models;

public partial class TblChallanCategory
{
    public int ChallanCategoryId { get; set; }

    public string? ChallanCategoryName { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TblChallanSubCategory> TblChallanSubCategories { get; } = new List<TblChallanSubCategory>();

    public virtual ICollection<TblChallanTypeMaster> TblChallanTypeMasters { get; } = new List<TblChallanTypeMaster>();
}
