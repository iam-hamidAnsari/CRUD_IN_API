using CRUD_IN_API.Data;
using CRUD_IN_API.Models;
using Dapper;
using System.Collections.Generic;

namespace CRUD_IN_API.DAL
{
    public class StudentDAL
    {
        DapperDbContext _db;
        public StudentDAL(DapperDbContext db)
        {
            _db = db;
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();
            try
            {
                // meine dbcontext wala return kiya hua connection string idhr store kr liya 
                var con = _db.GetConnection();
                students = con.Query<Student>("GetALlStudents").ToList();
            }
            catch (Exception ex)
            {
            }
            return students;
        }

        public bool AddStd(Student std)
        {
            bool result = false;
            try
            {
                var con = _db.GetConnection();
                int i = con.Execute("AddStd", new { std.Name, std.Std, std.Course });
                result = i > 0;
            }
            catch (Exception ex)
            {
            }
            return result;
        }

        public bool EditStd(Student std)
        {
            bool result = false;
            try
            {
                var con = _db.GetConnection();
                int i = con.Execute("EditStd", new
                {
                    std
                    .Id,
                    std.Name,
                    std.Std,
                    std.Course
                });
                result = i > 0;
            }
            catch (Exception ex)
            {
            }
            return result;
        }

        public bool DeleteStd(int id)
        {
            bool result = false;
            try
            {
                var con = _db.GetConnection();
                int i = con.Execute("DeleteStd", new
                {
                    id
                });
                result = i > 0;
            }
            catch (Exception ex)
            {
            }
            return result;
        }

    }
}
