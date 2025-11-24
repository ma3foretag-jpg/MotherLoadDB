using MotherLoadDB.Data;
using MotherLoadDB.Models;

namespace MotherLoadDB
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            var contexdt = new AppDBContext();

            var dbService = new DBService(contexdt);


            //var company = new Company
            //{
            //    OrgNumber = "12345",
            //    Name = "Newyorke"
            //};

            //await dbService.CreatCompany(company);

            var allCompanies = await dbService.GetCompanies();

            foreach(var c in allCompanies)
            {
                Console.WriteLine($"ID: {c.Id}, Name: {c.Name}, OrgNumber: {c.OrgNumber}");
                await dbService.DeleteCompany(c.Id);
                Console.WriteLine($"Deleted Company with ID: {c.Id}");
            }
        }
    }
}
