using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleAppAirlineManagementSystem.Model;
namespace ConsoleAppAirlineManagementSystem.service
{
    public interface IAdminService
    {
        AdminModel Login(string username, string password);
    }
}
