using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models;

public partial class TblPoliceStationRegistration
{
    public int PoliceStationId { get; set; }

    public string? StationName { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Address { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public int? ZoneId { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }
    [NotMapped]
    public string? ZoneName { get; set; }
    public virtual ICollection<TblPoliceRegistration> TblPoliceRegistrations { get; } = new List<TblPoliceRegistration>();

    public virtual ICollection<TblUserMaster> TblUserMasters { get; } = new List<TblUserMaster>();

    public virtual TblZoneMaster? Zone { get; set; }
}
