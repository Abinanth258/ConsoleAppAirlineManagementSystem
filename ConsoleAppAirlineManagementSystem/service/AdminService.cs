using ConsoleAppAirlineManagementSystem.Model;
using ConsoleAppAirlineManagementSystem.Repository;
using ConsoleAppAirlineManagementSystem.service;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public class AdminService : IAdminService
    {
        private readonly AdminRepository _repo = new AdminRepository();

        public AdminModel Login(string username, string password)
        {
            return _repo.Login(username, password);
        }
    }
}
