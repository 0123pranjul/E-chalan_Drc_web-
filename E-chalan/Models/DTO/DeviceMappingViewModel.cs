namespace E_chalan.Models.DTO
{
    public class DeviceMappingViewModel
    {
        public int Srno { get; set; }
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string? device_imei_1 { get; set; }
        public string? device_imei_2 { get; set; }
        public string? model_no { get; set; }
        public string? company_name { get; set; }
        public string? version_no { get; set; }
        public List<UserMappingVM> MappedUsers { get; set; } = new();
        public List<UserMappingVM> UnmappedUsers { get; set; } = new();
    }
    public class UserMappingVM
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string? Name { get; set; }
        public string? empid { get; set; }
        public string? EmailId { get; set; }
        public string? nationalid { get; set; }
        public string? Headquarter { get; set; }
        public string? Zone { get; set; }
        public string? postname { get; set; }
        public string? PoliceStation { get; set; }
        public bool IsMapped { get; set; }
    }
}
