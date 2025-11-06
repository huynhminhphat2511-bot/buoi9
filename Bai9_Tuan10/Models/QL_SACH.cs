using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Data.Entity.Migrations;
using Bai9_Tuan10.Models;


namespace Bai9_Tuan10.Models
{
    public partial class QL_SACH : DbContext
    {
        public QL_SACH()
            : base("name=QL_SACH")
        {
        }

        public virtual DbSet<CHUDE> CHUDEs { get; set; }
        public virtual DbSet<KHACHHANG> KHACHHANGs { get; set; }
        public virtual DbSet<NHAXUATBAN> NHAXUATBANs { get; set; }
        public virtual DbSet<SACH> SACHes { get; set; }
        public virtual DbSet<TACGIA> TACGIAs { get; set; }

        public void InsertOnSubmit(CHUDE chude)
        {
            CHUDEs.Add(chude);
        }
        public void UpdateOnSubmit(CHUDE chude)
        {
            CHUDEs.AddOrUpdate(chude);
        }
        public void DeleteOnSubmit(CHUDE chude)
        {
            CHUDEs.Remove(chude);
        }

        // ---------------------- TÁC GIẢ ----------------------
        public void InsertOnSubmit(TACGIA tacgia)
        {
            TACGIAs.Add(tacgia);
        }
        public void UpdateOnSubmit(TACGIA tacgia)
        {
            TACGIAs.AddOrUpdate(tacgia);
        }
        public void DeleteOnSubmit(TACGIA tacgia)
        {
            TACGIAs.Remove(tacgia);
        }

        // ---------------------- NHÀ XUẤT BẢN ----------------------
        public void InsertOnSubmit(NHAXUATBAN nhaxuatban)
        {
            NHAXUATBANs.Add(nhaxuatban);
        }
        public void UpdateOnSubmit(NHAXUATBAN nhaxuatban)
        {
            NHAXUATBANs.AddOrUpdate(nhaxuatban);
        }
        public void DeleteOnSubmit(NHAXUATBAN nhaxuatban)
        {
            NHAXUATBANs.Remove(nhaxuatban);
        }

        // ---------------------- KHÁCH HÀNG ----------------------
        public void InsertOnSubmit(KHACHHANG khachhang)
        {
            KHACHHANGs.Add(khachhang);
        }
        public void UpdateOnSubmit(KHACHHANG khachhang)
        {
            KHACHHANGs.AddOrUpdate(khachhang);
        }
        public void DeleteOnSubmit(KHACHHANG khachhang)
        {
            KHACHHANGs.Remove(khachhang);
        }

        // ---------------------- SÁCH ----------------------
        public void InsertOnSubmit(SACH sach)
        {
            SACHes.Add(sach);
        }
        public void UpdateOnSubmit(SACH sach)
        {
            SACHes.AddOrUpdate(sach);
        }
        public void DeleteOnSubmit(SACH sach)
        {
            SACHes.Remove(sach);
        }

        // ---------------------- LƯU THAY ĐỔI ----------------------
        public void SubmitChanges()
        {
            SaveChanges();
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}

