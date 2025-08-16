using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolBusRouteOptimizer
{
    class Student
    {
        public string Name { get; set; }
        public string Zone { get; set; }
        public override string ToString() => $"{Name} ({Zone})";
    }

    class Bus
    {
        public int Id { get; set; }
        public int Capacity { get; set; }
        public List<Student> Assigned { get; } = new List<Student>();

        public bool TryAdd(Student s)
        {
            if (Assigned.Count < Capacity)
            {
                Assigned.Add(s);
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"Bus {Id} (Cap {Capacity}) - {Assigned.Count} students";
        }
    }

    class RouteOptimizer
    {
        private List<Bus> buses;
        private List<Student> students;

        public RouteOptimizer(List<Bus> buses, List<Student> students)
        {
            this.buses = buses;
            this.students = students;
        }

        public void AssignByZones()
        {
            var unassigned = new List<Student>();

            // Group students by zone
            var zoneGroups = students.GroupBy(s => s.Zone);

            foreach (var group in zoneGroups)
            {
                var zoneStudents = new Queue<Student>(group);
                // Greedy fill buses with matching zone priority
                foreach (var bus in buses)
                {
                    while (zoneStudents.Count > 0 && bus.TryAdd(zoneStudents.Peek()))
                        zoneStudents.Dequeue();
                }
                // Spillover if still unassigned
                while (zoneStudents.Count > 0)
                    unassigned.Add(zoneStudents.Dequeue());
            }

            // Try spillover on remaining buses
            foreach (var s in unassigned.ToList())
            {
                foreach (var bus in buses)
                {
                    if (bus.TryAdd(s))
                    {
                        unassigned.Remove(s);
                        break;
                    }
                }
            }

            // Report unassigned if still not placed
            if (unassigned.Count > 0)
            {
                Console.WriteLine("\n⚠ Unassigned Students:");
                foreach (var s in unassigned)
                    Console.WriteLine($" - {s}");
            }
        }

        public void PrintManifest()
        {
            Console.WriteLine("\n=== Bus Manifests ===");
            foreach (var bus in buses)
            {
                Console.WriteLine(bus);
                foreach (var s in bus.Assigned)
                    Console.WriteLine($"   - {s}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var students = new List<Student>
            {
                new Student { Name="Alice", Zone="North"},
                new Student { Name="Bob", Zone="North"},
                new Student { Name="Charlie", Zone="South"},
                new Student { Name="Diana", Zone="East"},
                new Student { Name="Eve", Zone="South"},
                new Student { Name="Frank", Zone="East"},
                new Student { Name="Grace", Zone="North"},
            };

            var buses = new List<Bus>
            {
                new Bus { Id=1, Capacity=2 },
                new Bus { Id=2, Capacity=3 },
            };

            var optimizer = new RouteOptimizer(buses, students);
            optimizer.AssignByZones();
            optimizer.PrintManifest();
        }
    }
}

