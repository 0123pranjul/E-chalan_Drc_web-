namespace E_chalan.Models.DTO
{
  
        public class UserOwnCollectionViewModel
        {
            public int UserId { get; set; }
            public string? Username { get; set; }
            public string? Name { get; set; }
            public string? MobileNo { get; set; }
            public string? EmailId { get; set; }
            public string? Address { get; set; }
         //   public string? IsActive { get; set; }
            public string? Headquarter { get; set; }
            public string? Zone { get; set; }
            public string? PoliceStation { get; set; }

            public int TodayTotalCount { get; set; }
            public decimal TodayTotalAmount { get; set; }
            public int UserTodayCount { get; set; }
            public decimal UserTodayAmount { get; set; }
            public int ChallanCount { get; set; }
            public decimal ChallanAmount { get; set; }
            public int ReceiptCount { get; set; }
            public decimal ReceiptAmount { get; set; }
            public int UserAllTimeCount { get; set; }
            public decimal UserAllTimeAmount { get; set; }
        }

    
}
