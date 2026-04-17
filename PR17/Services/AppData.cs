using System;
using System.Collections.ObjectModel;
using System.Linq;
using PR17.Models;

namespace PR17.Services
{
    public static class AppData
    {
        public static ObservableCollection<User> Users { get; } = new ObservableCollection<User>();
        public static ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();
        public static ObservableCollection<ServiceType> Services { get; } = new ObservableCollection<ServiceType>();
        public static ObservableCollection<ProductType> ProductTypes { get; } = new ObservableCollection<ProductType>();
        public static ObservableCollection<Manufacturer> Manufacturers { get; } = new ObservableCollection<Manufacturer>();
        public static ObservableCollection<Appointment> Appointments { get; } = new ObservableCollection<Appointment>();
        public static ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
        public static ObservableCollection<OrderItem> Cart { get; } = new ObservableCollection<OrderItem>();
        public static User CurrentUser { get; set; }

        static AppData()
        {
            Seed();
        }

        public static void Seed()
        {
            if (Users.Count > 0)
            {
                return;
            }

            var manicure = new ServiceType { Id = 1, Name = "Маникюр", Price = 1500, Description = "Классический уход за ногтями" };
            var makeup = new ServiceType { Id = 2, Name = "Макияж", Price = 2200, Description = "Дневной или вечерний макияж" };
            var haircut = new ServiceType { Id = 3, Name = "Стрижка", Price = 1800, Description = "Женская стрижка" };
            Services.Add(manicure);
            Services.Add(makeup);
            Services.Add(haircut);

            var careType = new ProductType { Id = 1, Name = "Уход" };
            var decorType = new ProductType { Id = 2, Name = "Декоративная косметика" };
            var hairType = new ProductType { Id = 3, Name = "Волосы" };
            ProductTypes.Add(careType);
            ProductTypes.Add(decorType);
            ProductTypes.Add(hairType);

            var luna = new Manufacturer { Id = 1, Name = "Luna Beauty" };
            var nova = new Manufacturer { Id = 2, Name = "Nova Skin" };
            var orbit = new Manufacturer { Id = 3, Name = "Orbit Hair" };
            Manufacturers.Add(luna);
            Manufacturers.Add(nova);
            Manufacturers.Add(orbit);

            var client = new User { Id = 1, FullName = "Иванова Алина Сергеевна", Phone = "+7 999 123-45-67", Role = RoleType.Client, PhotoPath = "Images/Masters/client.png" };
            var master1 = new User { Id = 2, FullName = "Смирнова Мария Олеговна", Phone = "+7 999 111-11-11", Role = RoleType.Master, PhotoPath = "Images/Masters/master1.jpg" };
            master1.MasterServices.Add(manicure);
            master1.MasterServices.Add(makeup);

            var master2 = new User { Id = 3, FullName = "Орлова Полина Андреевна", Phone = "+7 999 222-22-22", Role = RoleType.Master, PhotoPath = "Images/Masters/master2.jpg" };
            master2.MasterServices.Add(haircut);
            master2.MasterServices.Add(makeup);

            var manager = new User { Id = 4, FullName = "Петров Кирилл Дмитриевич", Phone = "+7 999 333-33-33", Role = RoleType.Manager };
            var admin = new User { Id = 5, FullName = "Соколова Виктория Игоревна", Phone = "+7 999 444-44-44", Role = RoleType.Administrator };

            Users.Add(client);
            Users.Add(master1);
            Users.Add(master2);
            Users.Add(manager);
            Users.Add(admin);

            Products.Add(new Product { Id = 1, Name = "Крем для лица Nova", Price = 1200, Description = "Увлажняющий крем на каждый день", DiscountPercent = 10, Manufacturer = nova, ProductType = careType, Rating = 4.6, ImagePath = "Images/Products/cream.jpg" });
            Products.Add(new Product { Id = 2, Name = "Палетка Luna", Price = 1900, Description = "Палетка теней из 12 оттенков", DiscountPercent = 20, Manufacturer = luna, ProductType = decorType, Rating = 4.9, ImagePath = "Images/Products/palette.jpg" });
            Products.Add(new Product { Id = 3, Name = "Шампунь Orbit", Price = 950, Description = "Шампунь для объема волос", DiscountPercent = 0, Manufacturer = orbit, ProductType = hairType, Rating = 4.4, ImagePath = "Images/Products/shampoo.jpg" });

            Appointments.Add(new Appointment { Id = 1, Master = master1, DateTime = DateTime.Today.AddDays(1).AddHours(11), ServiceType = manicure, Status = "Свободно" });
            Appointments.Add(new Appointment { Id = 2, Master = master1, DateTime = DateTime.Today.AddDays(1).AddHours(14), ServiceType = makeup, Status = "Свободно" });
            Appointments.Add(new Appointment { Id = 3, Master = master2, DateTime = DateTime.Today.AddDays(2).AddHours(12), ServiceType = haircut, Status = "Свободно" });
            Appointments.Add(new Appointment { Id = 4, Client = client, Master = master1, DateTime = DateTime.Today.AddHours(2), ServiceType = manicure, PaymentMethod = "Карта", Comment = "Аккуратная форма ногтей", Status = "Записан" });

            Orders.Add(new Order
            {
                Id = 1,
                Client = client,
                DeliveryDate = DateTime.Today.AddDays(2),
                PaymentMethod = "Наличными",
                Status = "Готов к выдаче",
                Items = { new OrderItem { Product = Products.First(), Quantity = 1 } }
            });
        }

        public static int GetNextId<T>(ObservableCollection<T> items)
        {
            return items.Count + 1;
        }
    }
}
