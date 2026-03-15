using Microsoft.Extensions.Options;
using MongoDB.Driver;
using todo.Models;

namespace todo.Services;

public class TodoService
{
    private readonly IMongoCollection<Todo> _todos;

    public TodoService(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);
        _todos = database.GetCollection<Todo>(settings.Value.TodosCollectionName);
    }

    public async Task<List<Todo>> GetAllAsync() =>
        await _todos.Find(_ => true).ToListAsync();

    public async Task<Todo?> GetByIdAsync(string id) =>
        await _todos.Find(t => t.Id == id).FirstOrDefaultAsync();

    public async Task<Todo> CreateAsync(Todo todo)
    {
        await _todos.InsertOneAsync(todo);
        return todo;
    }

    public async Task UpdateAsync(string id, Todo updated) =>
        await _todos.ReplaceOneAsync(t => t.Id == id, updated);

    public async Task DeleteAsync(string id) =>
        await _todos.DeleteOneAsync(t => t.Id == id);
}