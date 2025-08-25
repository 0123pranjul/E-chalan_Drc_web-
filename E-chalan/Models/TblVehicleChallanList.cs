using System;
using System.Collections.Generic;

namespace E_chalan.Models;

public partial class TblVehicleChallanList
{
    public int Sno { get; set; }

    public string ChallanNo { get; set; } = null!;

    public string? ViolatorName { get; set; }

    public int? ChallanTypeId { get; set; }

    public int ZoneId { get; set; }

    public string? DlNo { get; set; }

    public string? RcNo { get; set; }

    public string? VehicleNo { get; set; }

    public string? MobileNo { get; set; }

    public decimal? Amount { get; set; }
    public decimal? finalamount { get; set; }

    public string? InvoiceType { get; set; }
    public string? remark { get; set; }

    public string? Photo { get; set; }

    public string? Video { get; set; }

    public string? Audio { get; set; }

    public string? PaymentStatus { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblChallanTypeMaster? ChallanType { get; set; }

    public virtual ICollection<TblChallanPayment> TblChallanPayments { get; } = new List<TblChallanPayment>();

    public virtual TblZoneMaster? Zone { get; set; }
}
