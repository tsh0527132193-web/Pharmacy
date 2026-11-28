using Microsoft.EntityFrameworkCore;
using Pharmacy.Entities;

namespace Pharmacy.DAL
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using PharmacyContext db = new PharmacyContext();

            db.Database.Migrate();

            if (db.Categories.Any())
                return;

            var painkillers = new Category { CategoryName = "Painkillers" };
            var vitamins = new Category { CategoryName = "Vitamins" };
            var antibiotics = new Category { CategoryName = "Antibiotics" };

            var supplier1 = new Supplier { SupplierName = "Pharma Ltd.", Phone = "03-1234567", Address = "10 Herzl St, Tel Aviv" };
            var supplier2 = new Supplier { SupplierName = "Medical Trade", Phone = "02-7654321", Address = "5 Jaffa St, Jerusalem" };

            var customer1 = new Customer { CustomerId = "123456789", FirstName = "Sarah", LastName = "Cohen", Phone = "050-1111111", HealthFund = "Clalit" };
            var customer2 = new Customer { CustomerId = "987654321", FirstName = "Rachel", LastName = "Levi", Phone = "052-2222222", HealthFund = "Maccabi" };

            var doctor1 = new Doctor { DoctorName = "Dr. Moshe Gold", LicenseNumber = "12345" };
            var doctor2 = new Doctor { DoctorName = "Dr. Yaakov Rosen", LicenseNumber = "67890" };

            var acamol = new Medicine { MedicineName = "Acamol", Category = painkillers, Supplier = supplier1, Price = 15.90m, StockQuantity = 100, ExpiryDate = new DateTime(2028, 5, 1), RequiresPrescription = false };
            var vitaminC = new Medicine { MedicineName = "Vitamin C", Category = vitamins, Supplier = supplier2, Price = 29.90m, StockQuantity = 50, ExpiryDate = new DateTime(2027, 12, 31), RequiresPrescription = false };
            var amoxicillin = new Medicine { MedicineName = "Amoxicillin", Category = antibiotics, Supplier = supplier1, Price = 22.50m, StockQuantity = 30, ExpiryDate = new DateTime(2027, 6, 30), RequiresPrescription = true };

            var prescription1 = new Prescription { Customer = customer1, Doctor = doctor1, PrescriptionDate = DateTime.Today };

            var sale1 = new Sale
            {
                Customer = customer1,
                SaleDate = DateTime.Now,
                SaleDetails = new List<SaleDetail>
                {
                    new SaleDetail { Medicine = acamol, Quantity = 2, UnitPrice = acamol.Price },
                    new SaleDetail { Medicine = amoxicillin, Quantity = 1, UnitPrice = amoxicillin.Price }
                }
            };
            sale1.TotalAmount = sale1.SaleDetails.Sum(d => d.Quantity * d.UnitPrice);

            db.Categories.AddRange(painkillers, vitamins, antibiotics);
            db.Suppliers.AddRange(supplier1, supplier2);
            db.Customers.AddRange(customer1, customer2);
            db.Doctors.AddRange(doctor1, doctor2);
            db.Medicines.AddRange(acamol, vitaminC, amoxicillin);
            db.Prescriptions.Add(prescription1);
            db.Sales.Add(sale1);

            db.SaveChanges();
        }
    }
}