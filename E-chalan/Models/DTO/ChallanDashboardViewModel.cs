using Microsoft.AspNetCore.Mvc.Rendering;

namespace E_chalan.Models.DTO
{
   
    public class ChallanDashboardViewModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public List<ChallanDashboardDto> Data { get; set; } = new();
    }

    public class ChallanDashboardDto
    {
        public int HeadquarterId { get; set; }
        public string HeadquarterName { get; set; }
        public List<ZoneDto> Zones { get; set; } = new();
    }

    public class ZoneDto
    {
        public int ZoneId { get; set; }
        public string ZoneName { get; set; }
        public List<PoliceStationDto> PoliceStations { get; set; } = new();
    }

    public class PoliceStationDto
    {
        public int PoliceStationId { get; set; }
        public string StationName { get; set; }
        public List<VehicleChallanDto> Challans { get; set; } = new();
    }

    public class VehicleChallanDto
    {
        public int Sno { get; set; }
        public string ChallanNo { get; set; }
        public string? ViolatorName { get; set; }
        public decimal? Amount { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? VehicleNo { get; set; }
    }
    public class ZoneChallanStatusChartDto
    {
        public string ZoneName { get; set; } = string.Empty;
        public int PaidCount { get; set; }
        public int UnpaidCount { get; set; }
        public int RejectedCount { get; set; }
    }
    public class ChallanPaymentViewModel
    {
        public TblVehicleChallanList? ChallanDetails { get; set; }

        public TblChallanPayment? PaymentDetails { get; set; }

        public List<SelectListItem>? PaymentModes { get; set; } // for dropdown
    }

}
