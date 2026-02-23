public interface ITheaterService
{
     void Add(Theater theater);
     IEnumerable<Theater> GetAll();
   Theater? GetById(int id);
    void Update(Theater theater);
    void Delete(int id)
}