using KURSA02.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace KURSA02.Services
{
    public class RepositoryConf
    {
        public async Task<List<ConferenceParticipation>> GetAllConfAsync()
        {
            using var db = new DatabaseContext();
            return await db.ConferenceParticipations.ToListAsync();
        }

        public async Task AddConfCommandAsync(ConferenceParticipation conf)
        {
            using var db = new DatabaseContext();
            await db.ConferenceParticipations.AddAsync(conf);
            await db.SaveChangesAsync();
        }

        public async Task EditConfCommandAsync(ConferenceParticipation conf)
        {
            using var db = new DatabaseContext();

            var entry = await db.ConferenceParticipations.FindAsync(conf.Id);
            if (entry != null)
            {
                entry.Type = conf.Type;
                entry.DataPay = conf.DataPay;
                entry.Hotel = conf.Hotel;
                await db.SaveChangesAsync();
            }
        }

        public async Task DeleteConfCommandAsync(ConferenceParticipation conf)
        {
            using var db = new DatabaseContext();
            db.ConferenceParticipations.Remove(conf);
            await db.SaveChangesAsync();
        }

        public async Task<List<ConferenceParticipation>> FilterByDate(DateTime dateStart,DateTime finishDate)
        {
            using var db = new DatabaseContext();
            return await db.ConferenceParticipations.Include(cp => cp.DataPay>=dateStart&&cp.DataPay<=finishDate).ToListAsync();
        }
        public async Task<List<ConferenceParticipation>> FilterByCity(string city)
        {
            using var db = new DatabaseContext();
            var result = from people in db.People
                         join conf in db.ConferenceParticipations on people.Id equals conf.PersonId
                         where people.City == city
                         select new ConferenceParticipation {PersonId=conf.PersonId, Type=conf.Type, DataPay=conf.DataPay, Id = conf.Id, Hotel=conf.Hotel};
            List<ConferenceParticipation> list = new List<ConferenceParticipation>();
            foreach(var i in result)
            {
                list.Add(i);
            }
            return list;
        }
        public async Task<List<ConferenceParticipation>> FilterByHotel()
        {
            using var db = new DatabaseContext();
            var result = from conf in db.ConferenceParticipations
                         where conf.Hotel == "Нужна"
                         select new ConferenceParticipation {PersonId = conf.PersonId, Type = conf.Type, DataPay = conf.DataPay, Id = conf.Id, Hotel = conf.Hotel};
            return await result.ToListAsync();
        }
    }
}