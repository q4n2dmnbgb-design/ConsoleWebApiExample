using System.Text.Json;
namespace ConsoleApp4
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            #region דוגמאות של סידור ופירוש של נתונים בפורמט JSON
            //Todo task = new Todo
            //{
            //    UserId = 1,
            //    Id = 1,
            //    TitleTodo = "Buy groceries",
            //    Completed = true,
            //   // Details = "Milk, eggs, bread"
            //};
            //JsonSerializerOptions options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
            //string json= JsonSerializer.Serialize(task,options);
            //Console.WriteLine(json);

            //Todo t2 = JsonSerializer.Deserialize<Todo>(json,options);
            //Console.WriteLine(t2.Id);
            //Console.WriteLine(t2.TitleTodo);
            //Console.WriteLine(t2.Completed);
            #endregion
           
            
            Service service = new Service();

            List<Todo> todos = await service.GetTodosAsync();

            if (todos==null)
            {
                Console.WriteLine("Failed to retrieve todos.");
                return;
            }
            foreach (Todo t in todos.Where(t=>t.Completed==false))
                Console.WriteLine($"Id: {t.Id}, Title: {t.TitleTodo}, Completed: {t.Completed}");

            Console.WriteLine("------------------------------------------");
            Post p = await service.GetPostsByIdAsync(3);
            Console.WriteLine($"Id: {p.Id}, Title: {p.Title}, Body: {p.Body}");
            
                // הצגת רשימת המשתתפים למסך 
            Console.WriteLine("------------------------------------------");
            List<User> users = await service.GetUsersAsync();

            if (users == null)
            {
                Console.WriteLine("Failed to retrieve users.");
                return;
            }

            foreach (User u in users)
            {
                Console.WriteLine($"Id: {u.Id}, Name: {u.Name}, Email: {u.Email}, City: {u.Address.City}");
            }
            
            Console.WriteLine("------------------------------------------");
// סעיף ד' - שליפת משתמש בודד לפי Id
            User singleUser = await service.GetUserByIdAsync(1);
            if (singleUser != null)
            {
                Console.WriteLine($"Single User -> Id: {singleUser.Id}, Name: {singleUser.Name}, City: {singleUser.Address.City}");
            }

            Console.WriteLine("------------------------------------------");
// סעיף ה' - מחיקת משתמש לפי Id
            await service.DeleteUserByIdAsync(1);
            Console.WriteLine("Delete request sent for user 1.");
    

        }
    }
}
