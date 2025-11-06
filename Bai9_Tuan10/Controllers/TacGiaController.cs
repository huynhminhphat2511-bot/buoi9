using Bai9_Tuan10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Bai9_Tuan10.Controllers
{
    public class TacGiaController : Controller
    {
        // GET: TacGia
        QL_SACH data = new QL_SACH();

        public ActionResult Index()
        {
            var ds = data.TACGIAs.ToList();
            return View(ds);
        }

        public ActionResult ThemMoi() => View();

        [HttpPost]
        public ActionResult Create(TACGIA tacgia)
        {
            data.InsertOnSubmit(tacgia);
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var tg = data.TACGIAs.FirstOrDefault(x => x.IDTacGia == id);
            if (tg == null) return HttpNotFound();
            return View(tg);
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            var tg = data.TACGIAs.FirstOrDefault(x => x.IDTacGia == id);
            if (tg != null)
            {
                tg.TenTacGia = collection["TenTacGia"];
                tg.TieuSu = collection["TieuSu"];
                data.UpdateOnSubmit(tg);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var tg = data.TACGIAs.FirstOrDefault(x => x.IDTacGia == id);
            if (tg == null) return HttpNotFound();
            return View(tg);
        }

        public ActionResult Delete(int id)
        {
            var tg = data.TACGIAs.FirstOrDefault(x => x.IDTacGia == id);
            if (tg != null)
            {
                data.DeleteOnSubmit(tg);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
    }
}