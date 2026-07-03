using GastosBackend.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GastosBackend.Services
{
    /// <summary>
    /// DataStore gerencia persistência simples usando arquivos JSON.
    /// Os dados são carregados na inicialização e gravados na operação de atualização.
    /// </summary>
    public class DataStore
    {
        private const string PeopleFileName = "people.json";
        private const string TransactionsFileName = "transactions.json";
        private readonly object _lock = new();
        private List<Person> _people = new();
        private List<Transaction> _transactions = new();

        public DataStore()
        {
            LoadData();
        }

        private void LoadData()
        {
            lock (_lock)
            {
                if (File.Exists(PeopleFileName))
                {
                    var peopleJson = File.ReadAllText(PeopleFileName);
                    _people = JsonSerializer.Deserialize<List<Person>>(peopleJson) ?? new List<Person>();
                }

                if (File.Exists(TransactionsFileName))
                {
                    var transactionsJson = File.ReadAllText(TransactionsFileName);
                    _transactions = JsonSerializer.Deserialize<List<Transaction>>(transactionsJson) ?? new List<Transaction>();
                }
            }
        }

        private void SaveData()
        {
            lock (_lock)
            {
                File.WriteAllText(PeopleFileName, JsonSerializer.Serialize(_people, new JsonSerializerOptions { WriteIndented = true }));
                File.WriteAllText(TransactionsFileName, JsonSerializer.Serialize(_transactions, new JsonSerializerOptions { WriteIndented = true }));
            }
        }

        public IEnumerable<Person> GetPeople()
        {
            lock (_lock)
            {
                return _people.Select(p => new Person { Id = p.Id, Name = p.Name, Age = p.Age }).ToList();
            }
        }

        public Person? GetPersonById(Guid id)
        {
            lock (_lock)
            {
                return _people.FirstOrDefault(p => p.Id == id);
            }
        }

        public IEnumerable<Transaction> GetTransactions()
        {
            lock (_lock)
            {
                return _transactions.Select(t => new Transaction
                {
                    Id = t.Id,
                    PersonId = t.PersonId,
                    Description = t.Description,
                    Value = t.Value,
                    Type = t.Type,
                    CreatedAt = t.CreatedAt
                }).ToList();
            }
        }

        public TotalsResponse GetTotals()
        {
            lock (_lock)
            {
                var totalIncome = _transactions.Where(t => t.Type == TransactionType.Income).Sum(t => t.Value);
                var totalExpense = _transactions.Where(t => t.Type == TransactionType.Expense).Sum(t => t.Value);
                return new TotalsResponse(totalIncome, totalExpense, totalIncome - totalExpense);
            }
        }

        public Task AddPersonAsync(Person person)
        {
            lock (_lock)
            {
                _people.Add(person);
                SaveData();
            }
            return Task.CompletedTask;
        }

        public Task<bool> DeletePersonAsync(Guid id)
        {
            lock (_lock)
            {
                var person = _people.FirstOrDefault(p => p.Id == id);
                if (person is null)
                {
                    return Task.FromResult(false);
                }

                _people.Remove(person);
                _transactions.RemoveAll(t => t.PersonId == id);
                SaveData();
                return Task.FromResult(true);
            }
        }

        public Task AddTransactionAsync(Transaction transaction)
        {
            lock (_lock)
            {
                _transactions.Add(transaction);
                SaveData();
            }
            return Task.CompletedTask;
        }
    }

    public record TotalsResponse(decimal TotalIncome, decimal TotalExpense, decimal Balance);
}
