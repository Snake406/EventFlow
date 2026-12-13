using Common.Models;

namespace Common.Interfaces
{
    public interface IEventRepository
    {
        void CreateEvent(Event newEvent);

        IEnumerable<Event> GetEvents();

        Event? GetEvent(int id);

        void AddSession(int eventId, Session session);

        IEnumerable<Session> GetSessions(int eventId);
    }
}