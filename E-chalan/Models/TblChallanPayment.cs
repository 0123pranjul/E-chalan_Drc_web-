using System;
using System.Collections.Generic;

namespace E_chalan.Models;

public partial class TblChallanPayment
{
    public int ChallanPaymentId { get; set; }

    public string? ChallanNo { get; set; }

    public int? PaymentModeId { get; set; }

    public decimal? PaymentAmount { get; set; }

    public string? PaymentStatus { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual TblVehicleChallanList? ChallanNoNavigation { get; set; }

    public virtual TblModesOfPayment? PaymentMode { get; set; }
}
