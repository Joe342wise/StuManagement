using MySql.Data.MySqlClient;
using System.Data;

namespace StuManagement
{
    public class DatabaseManager
    {
        private readonly string connectionString;

        public DatabaseManager()
        {
            // Default connection string - you can modify these values for your MySQL setup
            connectionString = "Server=localhost;Database=student_management;Uid=root;Pwd=0987654321;";
        }

        public DatabaseManager(string server, string database, string username, string password)
        {
            connectionString = $"Server={server};Database={database};Uid={username};Pwd={password};";
        }

        public async Task InitializeDatabaseAsync()
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                // Create database if it doesn't exist
                var createDbCommand = new MySqlCommand(@"
                    CREATE DATABASE IF NOT EXISTS student_management 
                    CHARACTER SET utf8mb4 
                    COLLATE utf8mb4_unicode_ci;", connection);
                await createDbCommand.ExecuteNonQueryAsync();

                // Use the database
                var useDbCommand = new MySqlCommand("USE student_management;", connection);
                await useDbCommand.ExecuteNonQueryAsync();

                // Create students table if it doesn't exist
                var createTableCommand = new MySqlCommand(@"
                    CREATE TABLE IF NOT EXISTS students (
                        ID INT AUTO_INCREMENT PRIMARY KEY,
                        FirstName VARCHAR(100) NOT NULL,
                        OtherName VARCHAR(100) NOT NULL DEFAULT '',
                        LastName VARCHAR(100) NOT NULL,
                        Department VARCHAR(150) NOT NULL,
                        Gender ENUM('Male', 'Female', 'Other') NOT NULL,
                        DoB DATE NOT NULL,
                        IndexNumber VARCHAR(50) NOT NULL UNIQUE,
                        CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
                        UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP
                    ) ENGINE=InnoDB;", connection);
                await createTableCommand.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Database initialization failed: {ex.Message}", ex);
            }
        }

        public async Task<int> AddStudentAsync(Student student)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var command = new MySqlCommand(@"
                    INSERT INTO students (FirstName, OtherName, LastName, Department, Gender, DoB, IndexNumber) 
                    VALUES (@FirstName, @OtherName, @LastName, @Department, @Gender, @DoB, @IndexNumber);
                    SELECT LAST_INSERT_ID();", connection);

                command.Parameters.AddWithValue("@FirstName", student.FirstName);
                command.Parameters.AddWithValue("@OtherName", student.OtherName);
                command.Parameters.AddWithValue("@LastName", student.LastName);
                command.Parameters.AddWithValue("@Department", student.Department);
                command.Parameters.AddWithValue("@Gender", student.Gender);
                command.Parameters.AddWithValue("@DoB", student.DoB);
                command.Parameters.AddWithValue("@IndexNumber", student.IndexNumber);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to add student: {ex.Message}", ex);
            }
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            try
            {
                var students = new List<Student>();
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var command = new MySqlCommand("SELECT * FROM students ORDER BY ID", connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    students.Add(new Student
                    {
                        ID = reader.GetInt32("ID"),
                        FirstName = reader.GetString("FirstName"),
                        OtherName = reader.GetString("OtherName"),
                        LastName = reader.GetString("LastName"),
                        Department = reader.GetString("Department"),
                        Gender = reader.GetString("Gender"),
                        DoB = reader.GetDateTime("DoB"),
                        IndexNumber = reader.GetString("IndexNumber")
                    });
                }

                return students;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve students: {ex.Message}", ex);
            }
        }

        public async Task UpdateStudentAsync(Student student)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var command = new MySqlCommand(@"
                    UPDATE students 
                    SET FirstName = @FirstName, OtherName = @OtherName, LastName = @LastName, 
                        Department = @Department, Gender = @Gender, DoB = @DoB, IndexNumber = @IndexNumber 
                    WHERE ID = @ID", connection);

                command.Parameters.AddWithValue("@ID", student.ID);
                command.Parameters.AddWithValue("@FirstName", student.FirstName);
                command.Parameters.AddWithValue("@OtherName", student.OtherName);
                command.Parameters.AddWithValue("@LastName", student.LastName);
                command.Parameters.AddWithValue("@Department", student.Department);
                command.Parameters.AddWithValue("@Gender", student.Gender);
                command.Parameters.AddWithValue("@DoB", student.DoB);
                command.Parameters.AddWithValue("@IndexNumber", student.IndexNumber);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to update student: {ex.Message}", ex);
            }
        }

        public async Task DeleteStudentAsync(int studentId)
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var command = new MySqlCommand("DELETE FROM students WHERE ID = @ID", connection);
                command.Parameters.AddWithValue("@ID", studentId);

                await command.ExecuteNonQueryAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to delete student: {ex.Message}", ex);
            }
        }

        public async Task<List<Student>> SearchStudentsAsync(string searchText)
        {
            try
            {
                var students = new List<Student>();
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();

                var command = new MySqlCommand(@"
                    SELECT * FROM students 
                    WHERE FirstName LIKE @search 
                       OR OtherName LIKE @search 
                       OR LastName LIKE @search 
                       OR Department LIKE @search 
                       OR IndexNumber LIKE @search 
                    ORDER BY ID", connection);

                command.Parameters.AddWithValue("@search", $"%{searchText}%");
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    students.Add(new Student
                    {
                        ID = reader.GetInt32("ID"),
                        FirstName = reader.GetString("FirstName"),
                        OtherName = reader.GetString("OtherName"),
                        LastName = reader.GetString("LastName"),
                        Department = reader.GetString("Department"),
                        Gender = reader.GetString("Gender"),
                        DoB = reader.GetDateTime("DoB"),
                        IndexNumber = reader.GetString("IndexNumber")
                    });
                }

                return students;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to search students: {ex.Message}", ex);
            }
        }

        public async Task<bool> TestConnectionAsync()
        {
            try
            {
                using var connection = new MySqlConnection(connectionString);
                await connection.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}