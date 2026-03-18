using System.ComponentModel.DataAnnotations;

namespace QLSV.Models
{
    public class NganhHoc
    {
        [Key]
        public string MaNganh { get; set; }

        public string TenNganh { get; set; }

        public ICollection<SinhVien>? SinhViens { get; set; }
    }
}
