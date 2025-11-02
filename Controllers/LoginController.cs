using Pratice_CRUD.DAL;
using Pratice_CRUD.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Web;
using System.Web.Mvc;

namespace Pratice_CRUD.Controllers
{
    public class LoginController : Controller
    {

		Login_DAL dal = new Login_DAL();

		// GET: Login
		public ActionResult Index()
        {
			if (Session["UserName"] != null)
			{ 
			return RedirectToAction("Index", "Login");
			}
				return View();
        }

	   [HttpPost]
       public ActionResult Index(VMLogin vMLogin)
        {
			VMLogin vMLogin1 = dal.checkLogin(vMLogin);
			if (vMLogin1!=null)
			{
				AddSession(vMLogin1);
				return RedirectToAction("Index", "Employee");
			}
			TempData["Message"] = "Incorrect UserName or Password";
			return View(vMLogin);
		}

		private void AddSession(VMLogin vMLogin)
		{
			Session["UserName"] = vMLogin.UserName;
			Session.Timeout = 500;
		}

	}
}