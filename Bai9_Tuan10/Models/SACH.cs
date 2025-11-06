namespace Bai9_Tuan10.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SACH")]
    public partial class SACH
    {
        [Key]
        public int IDSach { get; set; }

        [Required]
        [StringLength(500)]
        public string TenSach { get; set; }

        [Column(TypeName = "ntext")]
        public string MoTa { get; set; }

        public decimal GiaBan { get; set; }

        public int? IDChuDe { get; set; }

        public int? IDTacGia { get; set; }

        public int? IDNhaXuatBan { get; set; }

        public virtual CHUDE CHUDE { get; set; }

        public virtual NHAXUATBAN NHAXUATBAN { get; set; }

        public virtual TACGIA TACGIA { get; set; }
    }
}
