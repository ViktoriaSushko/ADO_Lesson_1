using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using System.Diagnostics;

string connectionString= @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=BookLibrary;Integrated Security=True;";
string query1= "alter table Authors alter column LastName nvarchar(100) not null;";
string query2= "exec sp_rename 'Authors.BirthDate','DateOfBirth', 'COLUMN';";
//AlterAuthorModifyColumn(connectionString, query1);
//AlterAuthorModifyColumn(connectionString, query2);
//QueryDB(connectionString);
//AddAuthors(connectionString);
//DeleteAuthorById(connectionString, 2);
//UpdateAuthor(connectionString, 3, "Ліна", "Костенко", new DateTime(1960, 3, 9));
//UpdateAuthor(connectionString, 4, "Іван", "Франко", new DateTime(1850, 3, 9));
//ShowAuthors(connectionString);
//CountOfAuthors(connectionString);
//AddBooks(connectionString);
//DeleteBookById(connectionString, 2);
//ShowBooks(connectionString);
GetMostExpensiveBook(connectionString);
static void QueryDB(string connectionString)
{
    //SqlConnection connection = new SqlConnection(connectionString);
    //2
    SqlConnection connection = new SqlConnection();
    connection.ConnectionString = connectionString;
    try
	{
        connection.Open();
        Console.WriteLine($"Стан зєднання: {connection.State}");
        Console.WriteLine($"Назва БД: {connection.Database}");
        Console.WriteLine($"Версія БД: {connection.ServerVersion}");
        Console.WriteLine($"Екземпляр сервісу: {connection.DataSource}");
        Console.WriteLine($"Таймаут: {connection.ConnectionTimeout}");
    }
	catch (Exception ex)
	{

        Console.WriteLine(ex.Message);
	}
    finally
    {
        connection.Close();
        Console.WriteLine("Connection closed.");
    }
}
static void AlterAuthorModifyColumn(string connectionString, string query)
{
    using(SqlConnection connection = new SqlConnection(connectionString))
    {
        SqlCommand command = new SqlCommand(query, connection);
        try
        {
            connection.Open();
            int rowsAffected = command.ExecuteNonQuery();
            Console.WriteLine($"Rows affected: {rowsAffected}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void AddAuthors(string connectionString)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "insert into Authors(FirstName, LastName, DateOfBirth) values(@FirstName, @LastName, @DateOfBirth)";
            using(SqlCommand command=new SqlCommand(query, connection))
            {
                command.Parameters.Add("@FirstName", System.Data.SqlDbType.NVarChar).Value="Тарас";
                command.Parameters.AddWithValue("@LastName", "Шевченко");
                command.Parameters.AddWithValue("@DateOfBirth", new DateTime(1814, 2, 25));
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Rows inserted: {rowsAffected}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void ShowAuthors(string connectionString)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "select * from Authors";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"Id: {reader[0]}, FirstName: {reader["FirstName"]}, LastName: {reader["LastName"]}, DateOfBirth: {reader["DateOfBirth"]}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void DeleteAuthorById(string connectionString, int authorId)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "delete from Authors where Id=@AuthorId";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@AuthorId", authorId);
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Rows deleted: {rowsAffected}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void UpdateAuthor(string connectionString, int authorId, string firstName, string lastName, DateTime dateOfBirth)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "update Authors set FirstName=@FirstName, LastName=@LastName, DateOfBirth=@DateOfBirth where Id=@AuthorId";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@AuthorId", authorId);
                command.Parameters.AddWithValue("@FirstName", firstName);
                command.Parameters.AddWithValue("@LastName", lastName);
                command.Parameters.AddWithValue("@DateOfBirth", dateOfBirth);
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Rows updated: {rowsAffected}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void CountOfAuthors(string connectionString)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "select count(*) from Authors";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                int count = (int)command.ExecuteScalar();
                Console.WriteLine($"Total authors: {count}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void AddBooks(string connectionString)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "insert into Books(Title, AuthorId, PublishedDate,Price) values(@Title, @AuthorId, @PublishedDate, @Price)";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Title", "Кобзар");
                command.Parameters.AddWithValue("@AuthorId", 1);
                command.Parameters.AddWithValue("@PublishedDate", new DateTime(1840, 4, 26));
                command.Parameters.AddWithValue("@Price", 100.00);
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Rows inserted: {rowsAffected}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void ShowBooks(string connectionString)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "select B.Id, B.Title, B.PublishedDate, B.Price, A.FirstName, A.LastName from Books B join Authors A on B.AuthorId = A.Id";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Console.WriteLine($"Id: {reader["Id"]}, Title: {reader["Title"]}, Author: {reader[4]} {reader[5]}, PublishedDate: {reader["PublishedDate"]}, Price: {reader["Price"]}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void DeleteBookById(string connectionString,int bookId){
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            string query = "delete from Books where Id=@BookId";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@BookId", bookId);
                int rowsAffected = command.ExecuteNonQuery();
                Console.WriteLine($"Rows deleted: {rowsAffected}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
static void GetMostExpensiveBook(string connectionString)
{
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        try
        {
            connection.Open();
            //1
            //string query = "select top 1 * from Books order by Price desc";
            string query= "select max(Price) as MaxPrice from Books";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                //1
                //using (SqlDataReader reader = command.ExecuteReader())
                //{
                //    if (reader.Read())
                //    {
                //        Console.WriteLine($"Most expensive book: Id: {reader["Id"]}, Title: {reader["Title"]}, Price: {reader["Price"]}");
                //    }
                //}
                //2
                decimal maxPrice = (decimal)command.ExecuteScalar();
                Console.WriteLine($"Maximum price: {maxPrice}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}