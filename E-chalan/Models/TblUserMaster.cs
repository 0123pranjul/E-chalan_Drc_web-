using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models;

public partial class TblUserMaster
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string? Password { get; set; }

    public string? Name { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? Address { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? Token { get; set; }
    public string? lastname { get; set; }
    public string? empid { get; set; }
    public string? nationalid { get; set; }

    public int? HeadquarterId { get; set; }

    public int? ZoneId { get; set; }

    public int? PoliceStationId { get; set; }
    public int? deviceid { get; set; }
    public int? postid { get; set; }
    [NotMapped]
    public int? SelectedRoleId { get; set; }
    public virtual TblHeadquarter? Headquarter { get; set; }

    public virtual TblPoliceStationRegistration? PoliceStation { get; set; }

    public virtual ICollection<TblUserRole> TblUserRoleParents { get; } = new List<TblUserRole>();

    public virtual ICollection<TblUserRole> TblUserRoleUsers { get; } = new List<TblUserRole>();

    public virtual TblZoneMaster? Zone { get; set; }
}
