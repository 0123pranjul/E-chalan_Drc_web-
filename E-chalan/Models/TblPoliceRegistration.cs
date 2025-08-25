using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models;

public partial class TblPoliceRegistration
{
    public int PoliceId { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? Name { get; set; }

    public string? MobileNo { get; set; }

    public string? EmailId { get; set; }

    public string? Address { get; set; }

    public int? PoliceStationId { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public string? Token { get; set; }

    public string? DeviceId { get; set; }
    [NotMapped]
    public string? PolicStation { get; set; }
    [NotMapped]
    public string? DecriptPass { get; set; }
    public virtual TblPoliceStationRegistration? PoliceStation { get; set; }
}
