using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using MonitoringLabApp.Models;

namespace MonitoringLabApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private readonly IConfiguration _config;

    public List<Customer> Customers { get; set; } = new();

    public IndexModel(
        ILogger<IndexModel> logger,
        IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    public string ErrorMessage { get; set; } = "";

    public void OnGet()
    {
        try
        {
            string connectionString =
                _config.GetConnectionString("DefaultConnection");

            using SqlConnection conn =
                new SqlConnection(connectionString);

            conn.Open();

            string query = "SELECT Id, Name FROM Customers";

            using SqlCommand cmd =
                new SqlCommand(query, conn);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                Customers.Add(new Customer
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            _logger.LogError(ex, "Database failure");
        }
    }
}
    