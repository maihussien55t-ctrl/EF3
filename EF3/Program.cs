using EF2.Data;

namespace EF2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
                // 1️⃣ Load "EgyptAir" With all its aircrafts and their routes
                var egyptAir = context.Airlines
                                      .Include(a => a.Aircrafts)
                                          .ThenInclude(ac => ac.Routes)
                                      .FirstOrDefault(a => a.Name == "EgyptAir");

                if (egyptAir != null)
                {
                    Console.WriteLine($"Airline: {egyptAir.Name}");
                    foreach (var ac in egyptAir.Aircrafts)
                    {
                        Console.WriteLine($"  Aircraft: {ac.Model}");
                        foreach (var route in ac.Routes)
                        {
                            Console.WriteLine($"    Route: {route.Name}");
                        }
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 2️⃣ Retrieve all airlines with their employees and their qualifications
                var airlines = context.Airlines
                                      .Include(a => a.Employees)
                                          .ThenInclude(e => e.Qualifications)
                                      .ToList();

                foreach (var airline in airlines)
                {
                    Console.WriteLine($"Airline: {airline.Name}");
                    foreach (var emp in airline.Employees)
                    {
                        Console.WriteLine($"  Employee: {emp.Name}");
                        foreach (var qual in emp.Qualifications)
                        {
                            Console.WriteLine($"    Qualification: {qual.Name}");
                        }
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 3️⃣ Load all airlines with their transactions where Amount > 10000
                var airlinesWithBigTransactions = context.Airlines
                    .Include(a => a.Transactions
                                     .Where(t => t.Amount > 10000))
                    .ToList();

                foreach (var airline in airlinesWithBigTransactions)
                {
                    Console.WriteLine($"Airline: {airline.Name}");
                    foreach (var tran in airline.Transactions)
                    {
                        Console.WriteLine($"  Transaction: {tran.Description}, Amount: {tran.Amount}");
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 4️⃣ Select all routes along with the model of aircrafts assigned to them
                var routesWithAircrafts = context.Routes
                                                 .Include(r => r.Aircraft)
                                                 .ToList();

                foreach (var route in routesWithAircrafts)
                {
                    Console.WriteLine($"Route: {route.Name}, Aircraft Model: {route.Aircraft.Model}");
                }

                Console.WriteLine(new string('-', 50));

                // 5️⃣ Retrieve all aircrafts with their airline and the airline’s phones
                var aircrafts = context.Aircrafts
                                       .Include(ac => ac.Airline)
                                           .ThenInclude(a => a.Phones)
                                       .ToList();

                foreach (var ac in aircrafts)
                {
                    Console.WriteLine($"Aircraft: {ac.Model}");
                    Console.WriteLine($"  Airline: {ac.Airline.Name}");
                    foreach (var phone in ac.Airline.Phones)
                    {
                        Console.WriteLine($"    Phone: {phone.Number}");
                    }
                }

                Console.WriteLine(new string('-', 50));
            }

            Console.WriteLine("All data loaded successfully!");
            Console.ReadKey();
            ///////////////////////////////////////////////////////////////////////////
            ///
            using (var context = new AppDbContext())
            {
                // ==========================
                // Section A: Loading Related Data
                // ==========================

                // 1️⃣ Load "EgyptAir" With all its aircrafts and their routes
                var egyptAir = context.Airlines
                                      .Include(a => a.Aircrafts)
                                          .ThenInclude(ac => ac.Routes)
                                      .FirstOrDefault(a => a.Name == "EgyptAir");

                if (egyptAir != null)
                {
                    Console.WriteLine($"Airline: {egyptAir.Name}");
                    foreach (var ac in egyptAir.Aircrafts)
                    {
                        Console.WriteLine($"  Aircraft: {ac.Model}");
                        foreach (var route in ac.Routes)
                        {
                            Console.WriteLine($"    Route: {route.Name}");
                        }
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 2️⃣ Retrieve all airlines with their employees and qualifications
                var airlines = context.Airlines
                                      .Include(a => a.Employees)
                                          .ThenInclude(e => e.Qualifications)
                                      .ToList();

                foreach (var airline in airlines)
                {
                    Console.WriteLine($"Airline: {airline.Name}");
                    foreach (var emp in airline.Employees)
                    {
                        Console.WriteLine($"  Employee: {emp.Name}");
                        foreach (var qual in emp.Qualifications)
                        {
                            Console.WriteLine($"    Qualification: {qual.Name}");
                        }
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 3️⃣ Load all airlines with transactions where Amount > 10000
                var airlinesWithBigTransactions = context.Airlines
                    .Include(a => a.Transactions
                                     .Where(t => t.Amount > 10000))
                    .ToList();

                foreach (var airline in airlinesWithBigTransactions)
                {
                    Console.WriteLine($"Airline: {airline.Name}");
                    foreach (var tran in airline.Transactions)
                    {
                        Console.WriteLine($"  Transaction: {tran.Description}, Amount: {tran.Amount}");
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 4️⃣ Select all routes along with the model of aircrafts assigned to them
                var routesWithAircrafts = context.Routes
                                                 .Include(r => r.Aircraft)
                                                 .ToList();

                foreach (var route in routesWithAircrafts)
                {
                    Console.WriteLine($"Route: {route.Name}, Aircraft Model: {route.Aircraft.Model}");
                }

                Console.WriteLine(new string('-', 50));

                // 5️⃣ Retrieve all aircrafts with their airline and the airline’s phones
                var aircrafts = context.Aircrafts
                                       .Include(ac => ac.Airline)
                                           .ThenInclude(a => a.Phones)
                                       .ToList();

                foreach (var ac in aircrafts)
                {
                    Console.WriteLine($"Aircraft: {ac.Model}");
                    Console.WriteLine($"  Airline: {ac.Airline.Name}");
                    foreach (var phone in ac.Airline.Phones)
                    {
                        Console.WriteLine($"    Phone: {phone.Number}");
                    }
                }

                Console.WriteLine(new string('-', 50));

                // ==========================
                // Section B: Join Operators
                // ==========================

                // 1️⃣ List all employees with their airline name
                var employeesWithAirline = context.Employees
                                                  .Include(e => e.Airline)
                                                  .Select(e => new
                                                  {
                                                      EmployeeName = e.Name,
                                                      AirlineName = e.Airline.Name
                                                  })
                                                  .ToList();

                foreach (var item in employeesWithAirline)
                {
                    Console.WriteLine($"Employee: {item.EmployeeName}, Airline: {item.AirlineName}");
                }

                Console.WriteLine(new string('-', 50));

                // 2️⃣ Show all routes with aircraft model and airline name
                var routesInfo = context.Routes
                                        .Include(r => r.Aircraft)
                                            .ThenInclude(ac => ac.Airline)
                                        .Select(r => new
                                        {
                                            RouteName = r.Name,
                                            AircraftModel = r.Aircraft.Model,
                                            AirlineName = r.Aircraft.Airline.Name
                                        })
                                        .ToList();

                foreach (var item in routesInfo)
                {
                    Console.WriteLine($"Route: {item.RouteName}, Aircraft: {item.AircraftModel}, Airline: {item.AirlineName}");
                }

                Console.WriteLine(new string('-', 50));

                // 3️⃣ For each airline, list its aircraft models
                var airlineAircrafts = context.Airlines
                                              .Include(a => a.Aircrafts)
                                              .ToList();

                foreach (var airline in airlineAircrafts)
                {
                    Console.WriteLine($"Airline: {airline.Name}");
                    foreach (var ac in airline.Aircrafts)
                    {
                        Console.WriteLine($"  Aircraft Model: {ac.Model}");
                    }
                }

                Console.WriteLine(new string('-', 50));

                // 4️⃣ Show all transactions with airline name where Amount > 20000
                var transactions = context.Transactions
                                          .Include(t => t.Airline)
                                          .Where(t => t.Amount > 20000)
                                          .Select(t => new
                                          {
                                              t.Id,
                                              t.Amount,
                                              t.Description,
                                              AirlineName = t.Airline.Name
                                          })
                                          .ToList();

                foreach (var tran in transactions)
                {
                    Console.WriteLine($"Transaction ID: {tran.Id}, Amount: {tran.Amount}, Description: {tran.Description}, Airline: {tran.AirlineName}");
                }

                Console.WriteLine(new string('-', 50));
            }

            Console.WriteLine("All data loaded successfully!");
            Console.ReadKey();
            //////////////////////////////////////////////////////////////////////
            ///
            using (var context = new VehicleContext())
            {
                context.Database.EnsureCreated();

                // Add data
                var car1 = new Car { Model = "Toyota", Speed = 180, NumberOfDoors = 4 };
                var bus1 = new Bus { Model = "Mercedes", Speed = 120, Capacity = 50 };

                context.Vehicles.AddRange(car1, bus1);
                context.SaveChanges();

                // Read data
                var vehicles = context.Vehicles.ToListAsync().Result;
                foreach (var v in vehicles)
                {
                    Console.WriteLine($"{v.Id} - {v.Model} - {v.Speed}");
                }
            }
        }
    }
}
