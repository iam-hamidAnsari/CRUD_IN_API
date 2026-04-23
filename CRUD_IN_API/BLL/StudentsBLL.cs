using CRUD_IN_API.DAL;
using CRUD_IN_API.Models;

namespace CRUD_IN_API.BLL
{
    public class StudentsBLL
    {
        private readonly StudentDAL _dal;
        public StudentsBLL(StudentDAL dal)
        {
            _dal = dal;
        }

        public List<Student> GetAllStudents()
        {
            List<Student>  stds = _dal.GetAllStudents();
            return stds;
        }

        public bool AddStd(Student std)
        {
            return _dal.AddStd(std);    
        }

        public bool EditStd(Student std)
        {
            string a = "HAmid";
            return _dal.EditStd(std);    
        }

        public bool DeleteStd(int id)
        {
            return _dal.DeleteStd(id);    
        }

    }
}
