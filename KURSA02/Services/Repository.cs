using KURSA02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KURSA02.Services
{
    public class Repository
    {
        public async Task<List<Person>> GetAllPeopleAsync()
        {
            using (DatabaseContext _db = new DatabaseContext()) {
                return await _db.People.ToListAsync();
            }
        }        
        public async Task AddParticipantAsync(Person person)
        {
            using (DatabaseContext _db = new DatabaseContext())
            {
                await _db.People.AddAsync(person);
                await _db.SaveChangesAsync();
            }
        }
        public async Task DeletePersonAsync(Person person) 
        {
            using (DatabaseContext _db = new DatabaseContext())
            {
                _db.People.Remove(person);
                await _db.SaveChangesAsync();
            }
        }
        public async Task EditPersonAsync(Person person) 
        {

            using (DatabaseContext _db = new DatabaseContext())
            {
                Person edit = _db.People.FirstOrDefault(p => p.Id == person.Id)!;
                edit.City = edit.City;
                edit.FirstName = edit.FirstName;
                edit.LastName = edit.LastName;
                edit.MiddleName = edit.MiddleName;
                edit.Email = edit.Email;
                await _db.SaveChangesAsync();
            }
        }
    }
}