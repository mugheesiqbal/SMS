using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SMS.Models;
using System.Data.SqlClient;
namespace SMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IConfiguration _config;

        public StudentController(IConfiguration config)
        {
            _config = config;
        }
        [HttpPost("add")]
        public IActionResult AddStudent(Student s)
        {
            string query = "insert into students(name,class,marks)values(@name,@class,@marks)";
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("student").ToString()))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@name", s.Name);
                cmd.Parameters.AddWithValue("@class", s.Class);
                cmd.Parameters.AddWithValue("@marks", s.Marks);

                con.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Student Added Sucessfuly");
        }

        [HttpGet("list")]
        public IActionResult GetStudentList()
        {
            List<Student> students = new List<Student>();
            string query = "select * from students";
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("student").ToString()))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    students.Add(new Student
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Name = dr["name"].ToString(),
                        Class = dr["class"].ToString(),
                        Marks = Convert.ToInt32(dr["marks"])
                    });

                }

            }
            return Ok(students);
        }

        [HttpGet("search/{name}")]
        public IActionResult SearchStudent(string name)
        {
            List<Student> students = new List<Student>();

            string query = "select * from students where name like '%' +@Name +'%'";
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("student").ToString()))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    students.Add(new Student
                    {
                        Id = Convert.ToInt32(dr["id"]),
                        Name = dr["name"].ToString(),
                        Class = dr["class"].ToString(),
                        Marks = Convert.ToInt32(dr["marks"])
                    });

                }

            }
            return Ok(students);
        }
        [HttpPut("update-marks/{id}")]

        public IActionResult UpdateMarks(int id, [FromBody] int marks)
        {
            string query = "update students set marks=@Marks where Id=@Id ";
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("student").ToString()))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Marks", marks);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Update Marks Sucessfully");
        }

        [HttpDelete("delete/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            string query = "delete from students where Id=@Id";
            using (SqlConnection con = new SqlConnection(_config.GetConnectionString("student").ToString()))
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("Id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return Ok("Delete from Student Sucssfully");

        }
    }

}
    
