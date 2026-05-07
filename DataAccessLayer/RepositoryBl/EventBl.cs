using DataAccessLayer.IRepository;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.RepositoryBl
{
    public class EventBl :IEvent
    {
        public readonly AppDb _db;

        public EventBl(AppDb db)
        {
            _db = db;
        }

        public async Task<List<Event>> ViewAllEvents()
        {
            return await _db.Events.ToListAsync();
        }

        public async Task<Event> ViewEventById(int id)
        {
            return await (from s in  _db.Events select s).FirstOrDefaultAsync(x=>x.EventId == id);
        }

        public async Task<bool> CreateEvent(Event data)
        {
            await _db.Events.AddAsync(data);
            var res = await _db.SaveChangesAsync();
            if(res > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateEvent(Event data)
        {
            _db.Events.Update(data);
            var res = await _db.SaveChangesAsync();
            if(res > 0 )
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
