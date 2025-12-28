using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using LifeCare_HMS.Models;
using System.Data.Entity;

namespace LifeCare_HMS.Controllers
{
    public class SuperAdminController : Controller
    {
        private HMS_DBEntities db = new HMS_DBEntities();

        // 🔐 Check if user is SuperAdmin
        private bool IsSuperAdmin()
        {
            return Session["UserID"] != null &&
                   Session["Role"] != null &&
                   Session["Role"].ToString() == "SuperAdmin";
        }

        // 📊 Dashboard
        public ActionResult Dashboard()
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.TotalHospitals = db.Hospitals.Count();
            ViewBag.ActiveHospitals = db.Hospitals.Count(h => h.IsActive == true);
            ViewBag.InactiveHospitals = db.Hospitals.Count(h => h.IsActive == false);
            ViewBag.TotalDepartments = db.Departments.Count(); // New Stat

            return View();
        }

        // ==========================================
        // 🏥 HOSPITAL MANAGEMENT
        // ==========================================

        public ActionResult HospitalsList()
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var hospitals = db.Hospitals.ToList();
            return View(hospitals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddHospital(Hospital model)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                if (db.Hospitals.Any(h => h.RegistrationNumber == model.RegistrationNumber))
                {
                    TempData["Error"] = "Hospital with this Registration Number already exists!";
                    return RedirectToAction("HospitalsList");
                }
                model.CreatedAt = DateTime.Now;
                model.IsActive = true;
                db.Hospitals.Add(model);
                db.SaveChanges();
                TempData["Success"] = "Hospital registered successfully.";
                return RedirectToAction("HospitalsList");
            }
            TempData["Error"] = "Invalid data.";
            return RedirectToAction("HospitalsList");
        }

        public ActionResult DeleteHospital(int id)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var hospital = db.Hospitals.Find(id);
            if (hospital != null)
            {
                try
                {
                    var hospitalUsers = db.Users.Where(u => u.HospitalID == id).ToList();
                    foreach (var user in hospitalUsers) db.Users.Remove(user);

                    // Pehle is hospital ke departments delete karein
                    var depts = db.Departments.Where(d => d.HospitalID == id).ToList();
                    foreach (var d in depts) db.Departments.Remove(d);

                    db.Hospitals.Remove(hospital);
                    db.SaveChanges();
                    TempData["Success"] = "Hospital deleted successfully!";
                }
                catch (Exception ex) { TempData["Error"] = "Error: " + ex.Message; }
            }
            return RedirectToAction("HospitalsList");
        }

        public ActionResult ToggleHospitalStatus(int id)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var hospital = db.Hospitals.Find(id);
            if (hospital != null)
            {
                hospital.IsActive = !hospital.IsActive;
                db.SaveChanges();
                TempData["Success"] = "Hospital status updated!";
            }
            return RedirectToAction("HospitalsList");
        }

        // ==========================================
        // 👥 ADMINS MANAGEMENT
        // ==========================================

        public ActionResult AllAdminsList()
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var admins = db.Users.Include(u => u.Hospital)
                                 .Where(u => u.Role.RoleName == "HospitalAdmin").ToList();
            ViewBag.Hospitals = new SelectList(db.Hospitals.Where(h => h.IsActive == true), "HospitalID", "HospitalName");
            return View(admins);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateHospitalAdmin(User model)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");
            var role = db.Roles.FirstOrDefault(r => r.RoleName == "HospitalAdmin");
            if (role != null)
            {
                model.RoleID = role.RoleID;
                model.IsActive = true;
                db.Users.Add(model);
                db.SaveChanges();
                TempData["Success"] = "Hospital Admin account created.";
            }
            return RedirectToAction("AllAdminsList");
        }

        // ==========================================
        // 🏢 MODULE 2: DEPARTMENT MANAGEMENT (New)
        // ==========================================

        // View All Departments across all hospitals
        public ActionResult ManageDepartments()
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");

            var departments = db.Departments.Include(d => d.Hospital).ToList();

            // Dropdown for adding new department via Modal
            ViewBag.HospitalID = new SelectList(db.Hospitals.Where(h => h.IsActive == true), "HospitalID", "HospitalName");

            return View(departments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateDepartment(Department model)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                db.Departments.Add(model);
                db.SaveChanges();
                TempData["Success"] = "Department added successfully!";
            }
            else
            {
                TempData["Error"] = "Failed to add department. Check data.";
            }
            return RedirectToAction("ManageDepartments");
        }

        public ActionResult DeleteDepartment(int id)
        {
            if (!IsSuperAdmin()) return RedirectToAction("Login", "Account");

            var dept = db.Departments.Find(id);
            if (dept != null)
            {
                db.Departments.Remove(dept);
                db.SaveChanges();
                TempData["Success"] = "Department deleted successfully!";
            }
            return RedirectToAction("ManageDepartments");
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login", "Account");
        }
    }
}