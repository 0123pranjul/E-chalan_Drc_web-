using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models
{
    [Table("tbl_post_registration")]
    public class tbl_post_registration
    {
        [Key]
        public int post_id { get; set; }
        public string? post_name { get; set; }
        public decimal latitude { get; set; }
        public decimal longitude { get; set; }
        public string? address { get; set; }
        public string? mobile_no { get; set; }
        public string? email_id { get; set; }
        public int? police_station_id { get; set; }
        public bool? is_active { get; set; }
        public string? created_by { get; set; }
        public DateTime? created_date { get; set; }
        public string? updated_by { get; set; }
        public DateTime? updated_date { get; set; }

        [ForeignKey("police_station_id")]
        public TblPoliceStationRegistration? TblPoliceStationRegistration { get; set; }
    }
}
