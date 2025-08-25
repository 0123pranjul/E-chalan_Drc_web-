using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models;

public partial class TblZoneMaster
{
    public int ZoneId { get; set; }

    public string? ZoneName { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public int? HeadquarterId { get; set; }

    public virtual TblHeadquarter? Headquarter { get; set; }
    [NotMapped]
    public string? HeadquarterName { get; set; }
    public virtual ICollection<TblPoliceStationRegistration> TblPoliceStationRegistrations { get; } = new List<TblPoliceStationRegistration>();

    public virtual ICollection<TblUserMaster> TblUserMasters { get; } = new List<TblUserMaster>();

    public virtual ICollection<TblVehicleChallanList> TblVehicleChallanLists { get; } = new List<TblVehicleChallanList>();
}
