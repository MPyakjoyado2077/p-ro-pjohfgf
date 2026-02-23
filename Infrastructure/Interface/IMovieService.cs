public interface IMovieService
{
     void Add(Movie movie);
     IEnumerable<Movie> GetAll();
   Movie? GetById(int id);
    void Update(Movie movie);
    void Delete(int id);
}