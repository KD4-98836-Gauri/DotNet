
using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Threading.Tasks;
namespace _06_Self_Assignment
{


 
    // 1. CUSTOM ATTRIBUTES FOR ORM

    [AttributeUsage(AttributeTargets.Class)]
    class TableAttribute : Attribute
    {
        public string TableName;

        public TableAttribute(string name)
        {
            TableName = name;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    class ColumnAttribute : Attribute
    {
        public string ColumnName;

        public ColumnAttribute(string name)
        {
            ColumnName = name;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    class KeyAttribute : Attribute
    {
    }


    // PRODUCT CLASS

    [Table("Products")]
    class Product
    {
        [Key]
        [Column("ProductId")]
        public int Id { get; set; }

        [Column("ProductName")]
        public string Name { get; set; }

        [Column("Price")]
        public double Price { get; set; }
    }


    // 2. FILE-BASED LOGGING SYSTEM

    class FileLogger : IDisposable
    {
        StreamWriter writer;

        public FileLogger(string fileName)
        {
            writer = new StreamWriter(fileName, true);
        }

        public void Log(string message)
        {
            writer.WriteLine(DateTime.Now + " : " + message);
            writer.Flush();
        }

        public void Dispose()
        {
            writer.Close();
            Console.WriteLine("Logger resources released.");
        }
    }


    // 3. REST API MODEL

    class ApiPost
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
    }


    // 5. IDisposable DEMONSTRATION

    class MyResource : IDisposable
    {
        public MyResource()
        {
            Console.WriteLine("Resource created.");
        }

        public void UseResource()
        {
            Console.WriteLine("Resource is being used.");
        }

        public void Dispose()
        {
            Console.WriteLine("Resource disposed.");
        }
    }


    // MAIN PROGRAM

    class Program
    {
        // 1. ORM SQL GENERATOR USING REFLECTION

        static void GenerateSQL()
        {
            Console.WriteLine("\n===== ORM SQL GENERATOR =====");

            Type type = typeof(Product);

            // Get Table Attribute
            TableAttribute table =
                type.GetCustomAttribute<TableAttribute>();

            string tableName = table.TableName;

            PropertyInfo[] properties = type.GetProperties();

            string columns = "";
            string values = "";

            foreach (PropertyInfo property in properties)
            {
                ColumnAttribute column =
                    property.GetCustomAttribute<ColumnAttribute>();

                string columnName = column != null
                    ? column.ColumnName
                    : property.Name;

                if (columns != "")
                {
                    columns += ", ";
                    values += ", ";
                }

                columns += columnName;
                values += "@" + property.Name;
            }

            string sql = $"INSERT INTO {tableName} ({columns}) " +
                         $"VALUES ({values})";

            Console.WriteLine(sql);
        }


        // 3. CONSUME REST API USING HTTPCLIENT

        static async Task ConsumeAPI()
        {
            Console.WriteLine("\n===== REST API =====");

            using HttpClient client = new HttpClient();

            try
            {
                ApiPost post = await client.GetFromJsonAsync<ApiPost>(
                    "https://jsonplaceholder.typicode.com/posts/1");

                Console.WriteLine("Post ID: " + post.Id);
                Console.WriteLine("Title: " + post.Title);
                Console.WriteLine("Body: " + post.Body);
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("API Error: " + ex.Message);
            }
            catch (System.Text.Json.JsonException ex)
            {
                Console.WriteLine("JSON Error: " + ex.Message);
            }
        }


        // 4. JSON SERIALIZATION AND DESERIALIZATION

        static void JsonDemo()
        {
            Console.WriteLine("\n===== JSON SERIALIZATION =====");

            Product p = new Product()
            {
                Id = 1,
                Name = "Laptop",
                Price = 50000
            };

            // Serialization: Object to JSON
            string json = JsonSerializer.Serialize(
                p,
                new JsonSerializerOptions { WriteIndented = true });

            Console.WriteLine("Serialized JSON:");
            Console.WriteLine(json);

            // Deserialization: JSON to Object
            Product obj = JsonSerializer.Deserialize<Product>(json);

            Console.WriteLine("\nDeserialized Object:");

            Console.WriteLine(obj.Id);
            Console.WriteLine(obj.Name);
            Console.WriteLine(obj.Price);
        }


        // MAIN METHOD

        static async Task Main(string[] args)
        {
            // 1. ORM SQL Generator
            GenerateSQL();


            // 2. File-Based Logging
            Console.WriteLine("\n===== FILE LOGGING =====");

            using (FileLogger logger = new FileLogger("app.log"))
            {
                logger.Log("Application started.");
                logger.Log("Product added successfully.");
                logger.Log("Application completed.");
            }

            Console.WriteLine("Logs saved in app.log");


            // 3. REST API
            await ConsumeAPI();


            // 4. JSON Serialization
            JsonDemo();


            // 5. IDisposable and using
            Console.WriteLine("\n===== IDisposable =====");

            using (MyResource resource = new MyResource())
            {
                resource.UseResource();
            }

            Console.WriteLine("Program completed.");
        }
    }

}
