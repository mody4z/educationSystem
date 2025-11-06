namespace dayLab.Repository
{
     public interface IRepository<t>
    {
        void Add(t entity);
       List< t> Getall();

        t getbyID(int id);
        void Delete(int id);
        void Update(t entity);

        void savechange();

    }
}
