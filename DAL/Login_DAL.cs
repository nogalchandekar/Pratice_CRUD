using Pratice_CRUD.Models.DataModel;
using Pratice_CRUD.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Pratice_CRUD.DAL
{
	public class Login_DAL
	{
		db_EnableITSolnEntities db = new db_EnableITSolnEntities();

		public VMLogin checkLogin(VMLogin vMLogin)
		{
			VMLogin vmlogin1 = new VMLogin();
			try
			{
				var login = db.tbl_Login.Where(x => x.UserName == vMLogin.UserName
				                              && x.Password == vMLogin.Password 
											  && x.IsActive == true).FirstOrDefault();
				if (login != null)
				{
					vMLogin = new VMLogin
					{
						LoginId = login.LoginId,
						UserName = login.UserName,
						Password = login.Password,
						IsActive = login.IsActive,
					};
				}
				else
				{
					// ❗ Return null if no match found
					return null;
				}

			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			return vMLogin;
		}

	}
}