using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models;

public partial class TblChallanSubCategory
{
    public int ChallanSubCategoryId { get; set; }

    public string? ChallanSubCategoryName { get; set; }

    public int? ChallanCategoryId { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
    [NotMapped]
    public string? ChalanCategoryName { get; set; }
    public virtual TblChallanCategory? ChallanCategory { get; set; }

    public virtual ICollection<TblChallanTypeMaster> TblChallanTypeMasters { get; } = new List<TblChallanTypeMaster>();
}
