using Microsoft.Data.SqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string connectionString = "Data Source=LAB1502-015\\SQLEXPRESS;" +
                                  "Initial Catalog=Tecsup2023DB;" +
                                  "User Id=pablito;" +
                                  "Pwd=123456;" +
                                  "TrustServerCertificate=true";
        public MainWindow()
        {
            InitializeComponent();
            LoadData();

        }
        private void LoadData(string nameFilter = "")
        {
            List<Student> students = new List<Student>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT ProductId, Name, Price FROM Students";

                if (!string.IsNullOrEmpty(nameFilter))
                    query += " WHERE Name LIKE @Name";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (!string.IsNullOrEmpty(nameFilter))
                    cmd.Parameters.AddWithValue("@Name", "%" + nameFilter + "%");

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

            dgStudents.ItemsSource = dt.DefaultView;

        }
        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            LoadData(txtBuscar.Text);
        }
    }
    public class Student
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}