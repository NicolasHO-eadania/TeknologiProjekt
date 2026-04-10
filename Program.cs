namespace TeknologiProjekt
{
    class Program
    {
        static void Main()
        {
            Warehouse warehouse = new Warehouse();

            Thread supplier = new Thread(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    warehouse.AddItem("Supplier");
                    Thread.Sleep(500);
                }
            });

            Thread customer = new Thread(() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    warehouse.RemoveItem("Customer");
                    Thread.Sleep(700);
                }
            });

            supplier.Start();
            customer.Start();

            supplier.Join();
            customer.Join();

            Console.WriteLine("All threads finished.");
        }
    }

    class Warehouse
    {
        private int _stock = 10;
        private readonly object _lock = new object();
        
        public void AddItem(string workerName)
        {
            lock (_lock)
            {
                _stock++;
                Console.WriteLine($"{workerName} added an item. Stock: {_stock}");
            }
        } 

        public void RemoveItem(string workerName)
        {
            lock (_lock)
            {
                if (_stock > 0)
                {
                    _stock--;
                    Console.WriteLine($"{workerName} removed an item. Stock: {_stock}");
                }
                else
                {
                    Console.WriteLine($"{workerName} tried to remove an item, but stock is empty!");
                }
            }
        }
    }
}
