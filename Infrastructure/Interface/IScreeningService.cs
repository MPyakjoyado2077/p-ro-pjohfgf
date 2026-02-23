public interface   IScreeningService
{
     void Add(Screening screening);
     IEnumerable<Screening> GetAll();
   Screening? GetById(int id);
    void Update(Screening screening);
    void Delete(int id);
}