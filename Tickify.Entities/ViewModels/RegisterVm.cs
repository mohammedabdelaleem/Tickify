using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tickify.Entities.ViewModels;
public class RegisterVm
{
	public RegisterRequest RegisterReq { get; set; } = new RegisterRequest();
	public List<ApplicationRole> Roles { get; set; } = [];
}
