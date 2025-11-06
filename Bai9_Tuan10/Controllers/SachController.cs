using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Bai9_Tuan10.Models;

namespace Bai9_Tuan10.Controllers
{
    public class SachController : Controller
    {
        QL_SACH data = new QL_SACH();

        public ActionResult Index()
        {
            List<SACH> ds = data.SACHes.ToList();
            return View(ds);
        }

        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(SACH sach, string TenChuDe, string TenTacGia, string TenNhaXuatBan)
        {
            var chude = data.CHUDEs.FirstOrDefault(cd => cd.TenChuDe == TenChuDe);
            if (chude == null)
            {
                chude = new CHUDE { TenChuDe = TenChuDe };
                data.InsertOnSubmit(chude);
                data.SubmitChanges();
            }

            var tacgia = data.TACGIAs.FirstOrDefault(tg => tg.TenTacGia == TenTacGia);
            if (tacgia == null)
            {
                tacgia = new TACGIA { TenTacGia = TenTacGia };
                data.InsertOnSubmit(tacgia);
                data.SubmitChanges();
            }

            var nxb = data.NHAXUATBANs.FirstOrDefault(nb => nb.TenNhaXuatBan == TenNhaXuatBan);
            if (nxb == null)
            {
                nxb = new NHAXUATBAN { TenNhaXuatBan = TenNhaXuatBan };
                data.InsertOnSubmit(nxb);
                data.SubmitChanges();
            }

            sach.IDChuDe = chude.IDChuDe;
            sach.IDTacGia = tacgia.IDTacGia;
            sach.IDNhaXuatBan = nxb.IDNhaXuatBan;

            data.InsertOnSubmit(sach);
            data.SubmitChanges();

            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var details_sach = data.SACHes.FirstOrDefault(m => m.IDSach == id);
            if (details_sach == null)
                return HttpNotFound();

            return View(details_sach);
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var e_sach = data.SACHes.FirstOrDefault(m => m.IDSach == id);
            if (e_sach == null)
                return HttpNotFound();

            return View(e_sach);
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            var sach = data.SACHes.First(m => m.IDSach == id);
            sach.TenSach = collection["TenSach"];
            sach.MoTa = collection["MoTa"];
            sach.GiaBan = Convert.ToDecimal(collection["GiaBan"]);

            UpdateModel(sach);
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var d_sach = data.SACHes.FirstOrDefault(m => m.IDSach == id);
            if (d_sach == null)
                return HttpNotFound();

            return View(d_sach);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(int id)
        {
            var d_sach = data.SACHes.FirstOrDefault(m => m.IDSach == id);
            if (d_sach != null)
            {
                data.DeleteOnSubmit(d_sach);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
