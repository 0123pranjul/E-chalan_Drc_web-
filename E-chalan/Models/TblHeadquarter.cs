using System;
using System.Collections.Generic;

namespace E_chalan.Models;

public partial class TblHeadquarter
{
    public int HeadquarterId { get; set; }

    public string? HeadquarterName { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TblUserMaster> TblUserMasters { get; } = new List<TblUserMaster>();

    public virtual ICollection<TblZoneMaster> TblZoneMasters { get; } = new List<TblZoneMaster>();
}
