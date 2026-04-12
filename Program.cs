namespace TeknologiProjekt
{
    class Program
    {
        static bool _storeOpen = true;
        static bool _running = true; // styrer om programmet kører
        static Warehouse _warehouse = new Warehouse();
        static Shelf _shelf = new Shelf();
        static int _customerCount = 0;

        static Worker _worker1 = new Worker("Frank (hurtig)", 500);
        static Worker _worker2 = new Worker("Jytte (medium)", 1500);
        static Worker _worker3 = new Worker("Peter (langsom)", 3000);

        static void CustomerWork()
        {
            _customerCount++;
            string name = "Kunde " + _customerCount;

            while (_running) // tråden lever så længe programmet kører
            {
                if (_storeOpen) // kan kun købe hvis butikken er åben
                {
                    _shelf.CustomerBuy(name);
                }

                Thread.Sleep(1200);
            }
        }

        static void PrintCommands()
        {
            Console.WriteLine();
            Console.WriteLine("Commands:");
            Console.WriteLine("  1    - Send Frank   (hurtig)");
            Console.WriteLine("  2    - Send Jytte   (medium)");
            Console.WriteLine("  3    - Send Peter   (langsom)");

            if (_storeOpen)
            {
                Console.WriteLine("  luk  - Luk butikken");
            }
            else
            {
                Console.WriteLine("  åben - Åben butikken");
            }

            Console.WriteLine("  exit - Afslut programmet");
            Console.WriteLine();
        }

        static void Main()
        {
            Console.WriteLine("=== Butikken er åben ===");
            PrintCommands();

            // starter 3 customer tråde
            Thread customer1 = new Thread(CustomerWork);
            Thread customer2 = new Thread(CustomerWork);
            Thread customer3 = new Thread(CustomerWork);

            customer1.Start();
            Thread.Sleep(300);
            customer2.Start();
            Thread.Sleep(300);
            customer3.Start();

            while (true)
            {
                string input = Console.ReadLine();

                Worker chosenWorker = null;

                if (input == "1") chosenWorker = _worker1;
                else if (input == "2") chosenWorker = _worker2;
                else if (input == "3") chosenWorker = _worker3;
                else if (input == "åben")
                {
                    if (_storeOpen)
                    {
                        Console.WriteLine("Butikken er allerede åben");
                    }
                    else
                    {
                        _storeOpen = true;
                        Console.WriteLine("=== Butikken er åben igen ===");
                        PrintCommands();
                    }
                }
                else if (input == "luk")
                {
                    if (!_storeOpen)
                    {
                        Console.WriteLine("Butikken er allerede lukket");
                    }
                    else
                    {
                        _storeOpen = false;
                        Console.WriteLine("=== Butikken er lukket ===");
                        PrintCommands();
                    }
                }
                else if (input == "exit")
                {
                    _running = false;
                    Console.WriteLine("Lukker programmet");

                    // venter på at customer trådene er færdige
                    customer1.Join();
                    customer2.Join();
                    customer3.Join();

                    break;
                }
                else
                {
                    Console.WriteLine("Ugyldig command");
                    PrintCommands();
                }

                if (chosenWorker != null)
                {
                    Console.WriteLine($"Sender {chosenWorker.Name} til at fylde på hylderne...");
                    Thread workerThread = new Thread(() => chosenWorker.Restock(_warehouse, _shelf));
                    workerThread.Start();
                }
            }
        }
    }



    class Warehouse
    {
        private int _backStock = 50;
        private readonly Mutex _mutex = new Mutex();

        public bool TakeItems(string workerName)
        {
            _mutex.WaitOne();

            Thread.Sleep(1500);

            if (_backStock >= 5)
            {
                _backStock = _backStock - 5;
                Console.WriteLine($"  [{workerName}] Tog 5 varer fra lageret. Varer på lager: {_backStock}");
                _mutex.ReleaseMutex();
                return true;
            }
            else
            {
                Console.WriteLine($"  [{workerName}] Ikke nok varer på lager");
                _mutex.ReleaseMutex();
                return false;
            }
        }
    }



    class Shelf
    {
        private int _stock = 5;
        private readonly object _lock = new object();
        private readonly Semaphore _semaphore = new Semaphore(2, 2);

        public void Restock(string workerName)
        {
            _semaphore.WaitOne();

            lock (_lock)
            {
                _stock = _stock + 5;
                Console.WriteLine($"  [{workerName}] Genopfyldte hylder. Varer på hylder: {_stock}");
            }

            _semaphore.Release();
        }

        public void CustomerBuy(string customerName)
        {
            _semaphore.WaitOne();

            lock (_lock)
            {
                if (_stock > 0)
                {
                    _stock--;
                    Console.WriteLine($"  [{customerName}] Købte en vare. Varer på hylder: {_stock}");
                }
                else
                {
                    Console.WriteLine($"  [{customerName}] Hylderne er tomme");
                }
            }

            _semaphore.Release();
        }
    }



    class Worker
    {
        public string Name { get; }
        private int _speed;

        public Worker(string name, int speed)
        {
            Name = name;
            _speed = speed;
        }

        public void Restock(Warehouse warehouse, Shelf shelf)
        {
            Console.WriteLine($"  [{Name}] Tjekker lageret...");
            Thread.Sleep(_speed);

            bool success = warehouse.TakeItems(Name);

            if (success)
            {
                shelf.Restock(Name);
                Console.WriteLine($"  [{Name}] Er færdig");
            }
        }
    }
}