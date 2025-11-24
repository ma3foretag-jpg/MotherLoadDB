using Microsoft.EntityFrameworkCore;
using MotherLoadDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MotherLoadDB.Data
{
    public class DBService
    {
        private readonly AppDBContext _context;

        public DBService(AppDBContext context)
        {
            _context = context;
        }

        //Create a new company
        public async Task<Company> CreatCompany(Company company)
        { 
            _context.Companies.Add(company);
            await _context.SaveChangesAsync();
            return company;
        }

        //Read 1
        public async Task<Company> GetCompany(int id)
        {
            return await _context.Companies.FindAsync(id);
        }

        //READ 2
        public async Task<List<Company>> GetCompanies()
        {
            return await _context.Companies.ToListAsync();
        }

        //Update
        public async Task<Company> UpdateCompany(Company company)
        {
            _context.Companies.Update(company);
            await _context.SaveChangesAsync();
            return company;
        }

        //Delete
        public async Task<bool> DeleteCompany(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if(company == null)
            {
                return false;
            }

            _context.Companies.Remove(company);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
