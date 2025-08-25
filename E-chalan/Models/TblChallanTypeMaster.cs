using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models;

public partial class TblChallanTypeMaster
{
    public int ChallanTypeId { get; set; }

    public string? ChallanTypeName { get; set; }

    public decimal? MinAmount { get; set; }

    public decimal? MaxAmount { get; set; }

    public int? ChallanCategoryId { get; set; }

    public int? ChallanSubCategoryId { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
    [NotMapped]
    public string? categoryName { get; set; }
    [NotMapped]
    public string? SubcategoryName { get; set; }

    public virtual TblChallanCategory? ChallanCategory { get; set; }

    public virtual TblChallanSubCategory? ChallanSubCategory { get; set; }

    public virtual ICollection<TblVehicleChallanList> TblVehicleChallanLists { get; } = new List<TblVehicleChallanList>();
}
