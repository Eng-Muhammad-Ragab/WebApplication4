using Microsoft.AspNetCore.Mvc;
using WebApplication4.Models;

namespace WebApplication4.Services.Contract
{
    public interface ContractCrudOperation<T>
    {
        T Create(T obj);
        T Read(int id);
        T Update(int id,T obj);
        T Delete(int id);
        void Save();
        List<T> GetAll();
        void DeleteAll();
    }
}
