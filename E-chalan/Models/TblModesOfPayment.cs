using System;
using System.Collections.Generic;

namespace E_chalan.Models;

public partial class TblModesOfPayment
{
    public int PaymentModeId { get; set; }

    public string? PaymentModeName { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UpdatedBy { get; set; }

    public DateTime? UpdatedDate { get; set; }

    public virtual ICollection<TblChallanPayment> TblChallanPayments { get; } = new List<TblChallanPayment>();
}
