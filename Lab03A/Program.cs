using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab03A
{
        public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString =
                "Data Source=LAB1502-015\\SQLEXPRESS;" +
                "Initial Catalog=Tecsup2023DB;" +
                "User Id=pablito;" +
                "Pwd=123456;" +
                "TrustServerCertificate=true";

            Console.WriteLine("Estudiantes con DataTable:");
            DataTable dt = GetStudentsAsDataTable(connectionString);
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine($"{row["ProductId"]} - {row["Name"]} - {row["Price"]}");
            }

            Console.WriteLine();

            // --- Punto 5: Lista de objetos (ADO.NET conectado con SqlDataReader) ---
            Console.WriteLine("Estudiantes con List<Student>:");
            List<Student> students = GetStudentsAsList(connectionString);
            foreach (var s in students)
            {
                Console.WriteLine($"{s.ProductId} - {s.Name} - {s.Price}");
            }

            Console.ReadKey();

        }
        public static DataTable GetStudentsAsDataTable(string connectionString)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ProductId, Name, Price FROM Students";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);  // llena el DataTable (ADO.NET desconectado)
                return dt;
            }
        }
        public static List<Student> GetStudentsAsList(string connectionString)
        {
            var students = new List<Student>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ProductId, Name, Price FROM Students";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ProductId = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Price = reader.GetDecimal(2)
                    });
                }
            }

            return students;
        }

    }
}
