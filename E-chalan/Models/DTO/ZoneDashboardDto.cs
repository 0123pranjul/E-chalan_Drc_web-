namespace E_chalan.Models.DTO
{
    public class ZoneDashboardDto
    {
        public string TopOfficerName { get; set; }
        public decimal TopOfficerAmount { get; set; }
        public List<ZoneChallanStatusChartDto> TodayData { get; set; }
        public List<WeeklyDataDto> WeeklyData { get; set; }
        public List<MonthlyEarningDto> MonthlyEarnings { get; set; }
        public List<ZoneChallanStatusChartDto> YearWiseData { get; set; }
    }
   

    public class WeeklyDataDto
    {
        public string Day { get; set; }
        public decimal TotalAmount { get; set; }
    }

    public class MonthlyEarningDto
    {
        public string WeekLabel { get; set; }
        public decimal TotalAmount { get; set; }
        public int ChallanCount { get; set; }
    }
}
