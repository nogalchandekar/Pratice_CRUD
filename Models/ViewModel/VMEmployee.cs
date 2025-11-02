using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Pratice_CRUD.Models.ViewModel
{
	public class VMEmployee
	{
		public int EmployeeId { get; set; }
		public string EmpName { get; set; }
		public string EmpAddress { get; set; }
		public Nullable<decimal> EmpSalary { get; set; }
		public Nullable<int> EmpAge { get; set; }
		public string EmpDept { get; set; }
		public Nullable<decimal> EmpMobileNo { get; set; }
		public Nullable<bool> IsActive { get; set; }
		public string CreatedBy { get; set; }
		public Nullable<System.DateTime> CreatedDate { get; set; }
		public string ModifiedBy { get; set; }
		public Nullable<System.DateTime> ModifiedDate { get; set; }
	}
}