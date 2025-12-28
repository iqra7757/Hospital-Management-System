using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LifeCare_HMS.Models;
using System.Data.Entity;

namespace LifeCare_HMS.Controllers
{
    public class HospitalAdminController : Controller
    {
        private HMS_DBEntities db = new HMS_DBEntities();

        
        private bool IsHospitalAdmin()
        {
            return Session["UserID"] != null &&
                   Session["Role"] != null &&
                   Session["Role"].ToString() == "HospitalAdmin";
        }

        
        public ActionResult Index()
        {
            if (!IsHospitalAdmin()) return RedirectToAction("Login", "Account");

            int hospitalId = Convert.ToInt32(Session["HospitalID"]);
            var hospital = db.Hospitals.Find(hospitalId);

            if (hospital == null) return HttpNotFound();

            // Stats for Dashboard
            ViewBag.HospitalName = hospital.HospitalName;
            ViewBag.AdminName = Session["UserName"];

            
            ViewBag.TotalDepts = db.Departments.Count(d => d.HospitalID == hospitalId);

           
            ViewBag.TotalDoctors = 0;

            return View();
        }

        
        public ActionResult MyDepartments()
        {
            if (!IsHospitalAdmin()) return RedirectToAction("Login", "Account");

            int hId = Convert.ToInt32(Session["HospitalID"]);

            
            var departments = db.Departments
                                .Where(d => d.HospitalID == hId)
                                .OrderBy(d => d.DeptName)
                                .ToList();

            return View(departments);
        }

       
        public ActionResult HospitalProfile()
        {
            if (!IsHospitalAdmin()) return RedirectToAction("Login", "Account");

            int hId = Convert.ToInt32(Session["HospitalID"]);
            var hospital = db.Hospitals.Find(hId);

            return View(hospital);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateHospitalProfile(Hospital model)
        {
            if (!IsHospitalAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var hospitalInDb = db.Hospitals.Find(model.HospitalID);

                if (hospitalInDb != null)
                {
                    hospitalInDb.HospitalName = model.HospitalName;
                    hospitalInDb.RegistrationNumber = model.RegistrationNumber;
                    hospitalInDb.Address = model.Address;
                   
                    db.SaveChanges();
                    TempData["Success"] = "Hospital profile updated successfully!";
                }
                else
                {
                    TempData["Error"] = "Hospital record not found.";
                }
            }
            else
            {
                TempData["Error"] = "Invalid data entries.";
            }

            return RedirectToAction("HospitalProfile");
        }

        // 5. 🚪 Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }
    }
}