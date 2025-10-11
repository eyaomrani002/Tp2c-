// Dans Models/Repositories/IOrderRepository.cs
using System.Collections.Generic;

namespace WebApplicationTP2.Models.Repositories
{
    public interface IOrderRepository
    {
        Order GetById(int id);
        List<Order> GetAll();
        void Add(Order order);
        void Update(Order order);
        void Delete(int id);
        List<Order> GetUserOrders(string userId);
    }
}