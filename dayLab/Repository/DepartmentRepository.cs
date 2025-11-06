using dayLab.Models;

namespace dayLab.Repository
{
    public class DepartmentRepository : IDepartment
    {
        ITIDbContext context;

       public  DepartmentRepository(ITIDbContext _context)
        {
            context = _context;
        }

        public void Add(Department entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Department> Departments()
        {
            throw new NotImplementedException();
        }

        public List<Department> Getall()
        {
            List<Department> list = context.Departments.ToList();
            return list;
        }


        public Department getbyID(int id)
        {
            throw new NotImplementedException();
        }


        public void savechange()
        {
            throw new NotImplementedException();
        }

        public void Update(Department entity)
        {
            throw new NotImplementedException();
        }
    }
}
