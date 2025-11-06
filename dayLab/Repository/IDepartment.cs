using dayLab.Models;

namespace dayLab.Repository
{
    public interface IDepartment : IRepository<Department>
    {
        List<Department> Departments();
 
    }
}
