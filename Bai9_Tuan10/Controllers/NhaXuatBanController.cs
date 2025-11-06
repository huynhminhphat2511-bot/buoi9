using Bai9_Tuan10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Bai9_Tuan10.Controllers
{
    public class NhaXuatBanController : Controller
    {
        // GET: NhaXuatBan
        QL_SACH data = new QL_SACH();

        public ActionResult Index()
        {
            var ds = data.NHAXUATBANs.ToList();
            return View(ds);
        }

        public ActionResult ThemMoi() => View();

        [HttpPost]
        public ActionResult Create(NHAXUATBAN nxb)
        {
            data.InsertOnSubmit(nxb);
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var nxb = data.NHAXUATBANs.FirstOrDefault(x => x.IDNhaXuatBan == id);
            if (nxb == null) return HttpNotFound();
            return View(nxb);
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            var nxb = data.NHAXUATBANs.FirstOrDefault(x => x.IDNhaXuatBan == id);
            if (nxb != null)
            {
                nxb.TenNhaXuatBan = collection["TenNhaXuatBan"];
                nxb.DiaChi = collection["DiaChi"];
                nxb.DienThoai = collection["DienThoai"];
                data.UpdateOnSubmit(nxb);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var nxb = data.NHAXUATBANs.FirstOrDefault(x => x.IDNhaXuatBan == id);
            if (nxb == null) return HttpNotFound();
            return View(nxb);
        }

        public ActionResult Delete(int id)
        {
            var nxb = data.NHAXUATBANs.FirstOrDefault(x => x.IDNhaXuatBan == id);
            if (nxb != null)
            {
                data.DeleteOnSubmit(nxb);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
    }
}