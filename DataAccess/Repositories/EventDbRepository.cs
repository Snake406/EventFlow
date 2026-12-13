using Common.Interfaces;
using Common.Models;
using DataAccess.Context;

namespace DataAccess.Repositories
{
    public class EventDbRepository(ApplicationDbContext context) : IEventRepository
    {
        private readonly ApplicationDbContext _context = context;

        public void CreateEvent(Event newEvent)
        {
            _context.Events.Add(newEvent);
            _context.SaveChanges();
        }

        public IEnumerable<Event> GetEvents()
        {
            return _context.Events.ToList();
        }

        public Event? GetEvent(int id)
        {
            return _context.Events.Find(id);
        }

        public void AddSession(int eventId, Session session)
        {
            session.EventId = eventId;

            _context.Sessions.Add(session);
            _context.SaveChanges();
        }

        public IEnumerable<Session> GetSessions(int eventId)
        {
            return _context.Sessions
                .Where(s => s.EventId == eventId)
                .OrderBy(s => s.StartTime)
                .ToList();
        }
    }
}