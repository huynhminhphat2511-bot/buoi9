using Bai9_Tuan10.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Bai9_Tuan10.Controllers
{
    public class ChuDeController : Controller
    {
        // GET: ChuDe
        QL_SACH data = new QL_SACH();

        public ActionResult Index()
        {
            var ds = data.CHUDEs.ToList();
            return View(ds);
        }

        public ActionResult ThemMoi() => View();

        [HttpPost]
        public ActionResult Create(CHUDE chude)
        {
            data.InsertOnSubmit(chude);
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            var cd = data.CHUDEs.FirstOrDefault(x => x.IDChuDe == id);
            if (cd == null) return HttpNotFound();
            return View(cd);
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            var cd = data.CHUDEs.FirstOrDefault(x => x.IDChuDe == id);
            if (cd != null)
            {
                cd.TenChuDe = collection["TenChuDe"];
                data.UpdateOnSubmit(cd);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult Details(int id)
        {
            var cd = data.CHUDEs.FirstOrDefault(x => x.IDChuDe == id);
            if (cd == null) return HttpNotFound();
            return View(cd);
        }

        public ActionResult Delete(int id)
        {
            var cd = data.CHUDEs.FirstOrDefault(x => x.IDChuDe == id);
            if (cd != null)
            {
                data.DeleteOnSubmit(cd);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
    }
}