using Pratice_CRUD.DAL;
using Pratice_CRUD.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Pratice_CRUD.Controllers
{
    public class EmployeeController : Controller
    {
        Employee_DAL dal = new Employee_DAL();

        // GET: Employee
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]                                                                                                                
        public ActionResult getList()
        {
            return Json(dal.getList(), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AddEmployees(VMEmployee vMEmployee)
        {
            return Json(dal.AddEmployee(vMEmployee), JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public ActionResult GetDataById(int Id)
        {
            return Json(dal.getdatabyid(Id), JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult DeleteById(int id)
        {
            return Json(dal.DeleteByID(id),JsonRequestBehavior.AllowGet);
        }

    }
}