using Pratice_CRUD.Models.DataModel;
using Pratice_CRUD.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.UI;

namespace Pratice_CRUD.DAL
{
	public class Employee_DAL
	{
		db_EnableITSolnEntities db = new db_EnableITSolnEntities();

		public string AddEmployee(VMEmployee vMEmployee)
		{
			using (var transcations = db.Database.BeginTransaction())
			{
				try
				{
					tbl_Employee tbl_Employee = db.tbl_Employee.Where(x => x.EmployeeId == vMEmployee.EmployeeId).FirstOrDefault();
					if (tbl_Employee == null)
					{
						tbl_Employee = new tbl_Employee
						{
						  EmpAddress = vMEmployee.EmpAddress,
						  EmpAge = vMEmployee.EmpAge,
						  EmpDept = vMEmployee.EmpDept,
						  EmployeeId = vMEmployee.EmployeeId,
						  EmpMobileNo = vMEmployee.EmpMobileNo,
						  EmpName = vMEmployee.EmpName,
						  EmpSalary = vMEmployee.EmpSalary,
						  IsActive = true,
						  CreatedBy = "Admin",
						  CreatedDate = DateTime.Now,
						};
						db.tbl_Employee.Add(tbl_Employee);
						db.SaveChanges();
						transcations.Commit();
						return "Added Successfully";
					}
					else
					{
						tbl_Employee.EmployeeId = vMEmployee.EmployeeId;
						tbl_Employee.EmpAddress = vMEmployee.EmpAddress;
						tbl_Employee.EmpAge = vMEmployee.EmpAge;
						tbl_Employee.EmpDept = vMEmployee.EmpDept;
						tbl_Employee.EmpMobileNo = vMEmployee.EmpMobileNo;
						tbl_Employee.EmpName = vMEmployee.EmpName;
						tbl_Employee.EmpSalary = vMEmployee.EmpSalary;
						tbl_Employee.ModifiedBy = "Admin";
						tbl_Employee.ModifiedDate = DateTime.Now;
						tbl_Employee.IsActive = true;
						db.Entry(tbl_Employee).State = System.Data.Entity.EntityState.Modified;
						db.SaveChanges();
						return "Updated Successfully";	
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message);
					return "Error Occured";
				}
			
			}
		
		}
		public List<VMEmployee> getList()
		{
			List<VMEmployee> vMEmployee = new List<VMEmployee>();
			try
			{
				vMEmployee = (from s in db.tbl_Employee
							  where s.IsActive == true
							  select new VMEmployee
							  {
								  EmployeeId = s.EmployeeId,
								  EmpName = s.EmpName,
								  EmpAddress = s.EmpAddress,
								  EmpSalary = s.EmpSalary,
								  EmpAge = s.EmpAge,
								  EmpDept = s.EmpDept,
								  EmpMobileNo = s.EmpMobileNo,
							  }).ToList();
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error"+ex.Message);
			}
			return vMEmployee;
		}

		public VMEmployee getdatabyid(int Id)
		{
			VMEmployee vMEmployee = new VMEmployee();
			try
			{
				   vMEmployee = (from s in db.tbl_Employee
								 where s.IsActive == true && s.EmployeeId== Id
								 select new VMEmployee {
									  EmployeeId = s.EmployeeId,
									  EmpName = s.EmpName,
									  EmpAddress = s.EmpAddress,
									  EmpSalary = s.EmpSalary,
									  EmpAge = s.EmpAge,
									  EmpDept = s.EmpDept,
									  EmpMobileNo = s.EmpMobileNo,
								  }).FirstOrDefault();
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error"+ex.Message);
			}
			return vMEmployee;
		}

		public string DeleteByID(int id)
		{
			using (var transcations = db.Database.BeginTransaction())
			{
				try
				{
					 var employee = db.tbl_Employee.FirstOrDefault(x => x.EmployeeId == id);
					 if (employee != null)
					  {
						  employee.IsActive = false;
						  db.Entry(employee).State = System.Data.Entity.EntityState.Modified;
						  db.SaveChanges();
						  transcations.Commit();
						  return "Deleted Successfully";
					  }
					  else
					  {
						  return "Employee Not Found";
					}
				}
				catch (Exception ex)
				{
					transcations.Rollback();
					Console.WriteLine(ex.Message);
					return "Error Occured";
				}

			
			}
		}


	}
}