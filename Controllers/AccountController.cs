using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LifeCare_HMS.Models;

namespace LifeCare_HMS.Controllers
{
    public class AccountController : Controller
    {
        private HMS_DBEntities db = new HMS_DBEntities();

        // GET: Account/Login
        public ActionResult Login()
        {
            if (Session["UserID"] != null)
            {
                return RedirectByUserRole(Session["Role"].ToString());
            }
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Email, string Password)
        {
            var user = (from u in db.Users
                        join r in db.Roles on u.RoleID equals r.RoleID
                        join h in db.Hospitals on u.HospitalID equals h.HospitalID into uh
                        from hospital in uh.DefaultIfEmpty()
                        where u.Email == Email
                        && u.Password == Password
                        && u.IsActive == true
                        && (hospital == null || hospital.IsActive == true)
                        select new
                        {
                            u.UserID,
                            u.Username,
                            RoleName = r.RoleName,
                            u.HospitalID,
                            HospitalName = hospital != null ? hospital.HospitalName : "System"
                        }).FirstOrDefault();

            if (user != null)
            {
                Session["UserID"] = user.UserID;
                Session["UserName"] = user.Username;
                Session["Role"] = user.RoleName;
                Session["HospitalID"] = user.HospitalID;
                Session["HospitalName"] = user.HospitalName;

                return RedirectByUserRole(user.RoleName);
            }

            ViewBag.Error = "Invalid email/password or your Hospital/Account is restricted.";
            return View();
        }

        // --- یہ والا حصہ اپڈیٹ کیا گیا ہے ---
        private ActionResult RedirectByUserRole(string role)
        {
            switch (role)
            {
                case "SuperAdmin":
                    return RedirectToAction("Dashboard", "SuperAdmin");

                case "HospitalAdmin":
                    // اب یہ ہسپتال ایڈمن کے اپنے کنٹرولر پر جائے گا
                    return RedirectToAction("Index", "HospitalAdmin");

                case "Doctor":
                    return RedirectToAction("Dashboard", "Doctor");

                default:
                    return RedirectToAction("Login");
            }
        }

        // Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}