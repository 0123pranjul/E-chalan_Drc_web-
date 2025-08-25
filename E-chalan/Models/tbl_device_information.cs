using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace E_chalan.Models
{
    [Table("tbl_device_information")]
    public class tbl_device_information
    {
        [Key]
        public int srno { get; set; }
        public string? device_name { get; set; }
        public string? device_id { get; set; }
        public string? device_imei_1 { get; set; }
        public string? device_imei_2 { get; set; }
        public string? model_no { get; set; }
        public string? company_name { get; set; }
        public string? version_no { get; set; }
        public bool? is_active { get; set; }
        public DateTime? created_date { get; set; }
        public string? created_by { get; set; }
        public DateTime? updated_date { get; set; }
        public string? updated_by { get; set; }

    }
}
