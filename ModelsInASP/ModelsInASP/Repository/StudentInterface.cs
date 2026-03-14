using ModelsInASP.Models;

namespace ModelsInASP.Repository
{
    public class StudentInterface : IStudent
    {
        public List<Students> getAllStudents()
        {
            return DataSource();
        }

        public Students getById(int id)
        {
            return DataSource().Where(x => x.Id == id).FirstOrDefault();
        }

        private List<Students> DataSource()
        {
            return  new List<Students>
            {
                new Students {Id = 1, Name = "Abc", BatchCode = "2307C1" },
                new Students {Id = 2, Name = "Xyz", BatchCode = "2406C2" },
                new Students {Id = 3, Name = "Mno", BatchCode = "2307C2" },
                new Students {Id = 4, Name = "Pqr", BatchCode = "2307B2" },
            };
        }
    }
}
