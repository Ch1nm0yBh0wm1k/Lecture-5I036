using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using WebApplication2.Models;

namespace WebApplication2.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IConfiguration _configuration;
        public CustomerController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public IActionResult Index()
        {
            List<Customer> cusRec = new List<Customer>();

            var con = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = "select * from [dbo].[mis_Customer]";

                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    cusRec.Add(new Customer
                    {
                        Id = (int)reader["Id"],
                        Name = (string)reader["Name"],
                        Email = (string)reader["Email"],
                        Address = (string)reader["Address"],
                        Age = (int)reader["Age"],


                    });
                }
            }

            //ViewBag.cusRec = cusRec;
            return View(cusRec);
        }

        [HttpPost]
        public IActionResult Create(Customer cus)
        {
            using (SqlConnection conn = new SqlConnection(_configuration.GetConnectionString("DefaultConnection")))
            {
                string query = "INSERT INTO mis_Customer (Id, Name, Age, Email, Address) VALUES (@p1, @p2, @p3, @p4, @p5)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@p1", cus.Id);
                cmd.Parameters.AddWithValue("@p2", cus.Name);
                cmd.Parameters.AddWithValue("@p3", cus.Age);
                cmd.Parameters.AddWithValue("@p4", cus.Email);
                cmd.Parameters.AddWithValue("@p5", cus.Address);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
