public interface ITicketService
{
     void Add(Ticket ticket);
     IEnumerable<Ticket> GetAll();
   Ticket? GetById(int id);
    void Update(Ticket ticket);
    void Delete(int id);
}