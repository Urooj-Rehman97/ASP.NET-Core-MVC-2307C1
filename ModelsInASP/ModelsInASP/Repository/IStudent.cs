using ModelsInASP.Models;

namespace ModelsInASP.Repository
{
    public interface IStudent
    {
        List<Students> getAllStudents();

        Students getById(int id);
    }
}
