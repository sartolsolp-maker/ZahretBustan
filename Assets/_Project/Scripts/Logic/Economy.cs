using System;
using System.Collections.Generic;

namespace Zahret.Logic
{
    public class Product
    {
        public readonly string Name; public readonly int Pieces, Buy, Sell; public readonly float Kg;
        public Product(string name, int pieces, int buy, int sell, float kg) { Name = name; Pieces = pieces; Buy = buy; Sell = sell; Kg = kg; }
    }

    public class Vehicle
    {
        public readonly string Name; public readonly int Price, Parcels; public readonly float MaxKg, Width, CargoLength, CargoHeight, MaxSpeed, Tank;
        public Vehicle(string name, int price, int parcels, float kg, float w, float len, float h, float speed, float tank)
        { Name = name; Price = price; Parcels = parcels; MaxKg = kg; Width = w; CargoLength = len; CargoHeight = h; MaxSpeed = speed; Tank = tank; }
    }

    /// <summary>بيانات اللعب؛ عدّل الأسعار والسعات هنا.</summary>
    public static class Catalog
    {
        public static readonly Product[] Products =
        {
            new Product("دبس بندورة 1 كغ", 12, 18, 24, 13), new Product("أرز مصري", 10, 14, 19, 11),
            new Product("أرز كبسة", 10, 17, 23, 11), new Product("كاتشب", 12, 13, 18, 13),
            new Product("مخللات", 12, 15, 21, 15), new Product("شطة", 12, 12, 17, 13),
            new Product("حلاوة", 12, 22, 30, 13), new Product("مربى", 12, 19, 26, 14)
        };
        public static readonly Vehicle[] Vehicles =
        {
            new Vehicle("الفان المجانية", 0, 40, 1200, 2.1f, 3.3f, 2.0f, 19, 60),
            new Vehicle("Kia 4000K", 18000, 60, 2500, 2.3f, 4.2f, 2.2f, 17, 100),
            new Vehicle("Hyundai H100", 12000, 55, 1600, 2.15f, 3.8f, 2.1f, 20, 75)
        };
        public static readonly string[] Shops =
        {
            "بقالة الخير", "سوبر ماركت النور", "محل الأمانة", "بقالة الياسمين", "ماركت البركة", "تموينات السلام",
            "بقالة الفرح", "محل أبو أحمد", "ماركت الشام", "بقالة الزيتون", "تموينات الوفاء", "سوبر الربيع"
        };
        public const int Districts = 14, CreditLimit = 500, FuelPrice = 2;
    }

    [Serializable] public class Debt { public int shop, amount; }
    [Serializable] public class Entry { public int day, shop = -1, sales, cash, credit, collected, cost, fuel, maintenance; public string text; }
    [Serializable] public class OwnedVehicle { public int type, due, installment, speedLevel, capacityLevel, paint; public float fuel, condition = 100; public bool owned; }

    [Serializable]
    public class GameState
    {
        public int money = 25000, day = 1, totalSales, current, district;
        public int[] stock = Filled(30), cargo = new int[8];
        public List<int> visited = new List<int>();
        public List<Debt> debts = new List<Debt>();
        public List<Entry> ledger = new List<Entry>();
        public OwnedVehicle[] garage = NewGarage();

        static int[] Filled(int v) { var a = new int[8]; for (int i = 0; i < 8; i++) a[i] = v; return a; }
        static OwnedVehicle[] NewGarage()
        {
            var g = new OwnedVehicle[3];
            for (int i = 0; i < 3; i++) g[i] = new OwnedVehicle { type = i, fuel = Catalog.Vehicles[i].Tank, owned = i == 0 };
            return g;
        }

        public OwnedVehicle Car { get { return garage[current]; } }
        public int MaxParcels { get { return Catalog.Vehicles[current].Parcels + 5 * Car.capacityLevel; } }
        public int Parcels { get { int n = 0; foreach (int c in cargo) n += c; return n; } }
        public float Kg { get { float k = 0; for (int i = 0; i < 8; i++) k += cargo[i] * Catalog.Products[i].Kg; return k; } }
        public int Unlocked { get { return Math.Min(Catalog.Districts, 3 + totalSales / 2000); } }
        public int Weekday { get { return (day - 1) % 7; } }
        public int ScheduledDistrict(int d) { return (d - 1) % Unlocked; }
        public int District { get { return district > 0 && district <= Unlocked ? district - 1 : ScheduledDistrict(day); } }
        public int ShopId(int index) { return District * 100 + index; }

        public bool Load(int p, int n)
        {
            if (n <= 0 || stock[p] < n || Parcels + n > MaxParcels || Kg + n * Catalog.Products[p].Kg > Catalog.Vehicles[current].MaxKg) return false;
            stock[p] -= n; cargo[p] += n; return true;
        }
        public bool Unload(int p, int n) { if (n <= 0 || cargo[p] < n) return false; cargo[p] -= n; stock[p] += n; return true; }
        public bool Restock(int p, int n)
        {
            int price = n * Catalog.Products[p].Buy;
            if (n <= 0 || money < price) return false;
            money -= price; stock[p] += n;
            ledger.Add(new Entry { day = day, text = "شراء " + Catalog.Products[p].Name + " " + price + "$" });
            return true;
        }

        /// <summary>طلب اليوم ثابت لكل (محل، يوم) فلا يحتاج حفظاً.</summary>
        public int[] Order(int index)
        {
            var r = new Random(day * 7919 + ShopId(index));
            var o = new int[8];
            for (int k = 0; k < 3; k++) o[r.Next(8)] = 1 + r.Next(3);
            return o;
        }

        public int Price(int[] qty, int discount)
        {
            int sum = 0;
            for (int i = 0; i < 8; i++) sum += qty[i] * Catalog.Products[i].Sell;
            return sum - sum * discount / 100;
        }

        public int DebtOf(int shop) { var d = debts.Find(x => x.shop == shop); return d == null ? 0 : d.amount; }

        public bool Sell(int index, int[] qty, int discount, bool credit)
        {
            int shop = ShopId(index), n = 0, cost = 0;
            var order = Order(index);
            if (visited.Contains(shop) || discount < 0 || discount > 10) return false;
            for (int i = 0; i < 8; i++)
            {
                if (qty[i] < 0 || qty[i] > cargo[i] || qty[i] > order[i]) return false;
                n += qty[i]; cost += qty[i] * Catalog.Products[i].Buy;
            }
            int total = Price(qty, discount);
            if (n == 0 || (credit && DebtOf(shop) + total > Catalog.CreditLimit)) return false;
            for (int i = 0; i < 8; i++) cargo[i] -= qty[i];
            if (credit) AddDebt(shop, total); else money += total;
            totalSales += total;
            visited.Add(shop);
            ledger.Add(new Entry { day = day, shop = shop, sales = total, cash = credit ? 0 : total, credit = credit ? total : 0, cost = cost,
                text = "فاتورة " + Catalog.Shops[index] + " " + total + "$ " + (credit ? "آجل" : "نقدي") });
            return true;
        }

        void AddDebt(int shop, int amount)
        {
            var d = debts.Find(x => x.shop == shop);
            if (d == null) debts.Add(d = new Debt { shop = shop });
            d.amount += amount;
            if (d.amount == 0) debts.Remove(d);
        }

        public bool Collect(int shop)
        {
            int a = DebtOf(shop);
            if (a <= 0) return false;
            money += a; AddDebt(shop, -a);
            ledger.Add(new Entry { day = day, shop = shop, collected = a, text = "تحصيل " + Catalog.Shops[shop % 100] + " " + a + "$" });
            return true;
        }

        bool Pay(int amount, string what, bool maintenance)
        {
            if (amount <= 0 || money < amount) return false;
            money -= amount;
            ledger.Add(new Entry { day = day, fuel = maintenance ? 0 : amount, maintenance = maintenance ? amount : 0, text = what + " " + amount + "$" });
            return true;
        }
        public bool Refuel()
        {
            float tank = Catalog.Vehicles[current].Tank;
            if (!Pay((int)Math.Ceiling(tank - Car.fuel) * Catalog.FuelPrice, "وقود", false)) return false;
            Car.fuel = tank; return true;
        }
        public bool Repair() { if (!Pay((int)Math.Ceiling(100 - Car.condition) * 5, "صيانة", true)) return false; Car.condition = 100; return true; }
        public bool Repaint() { if (!Pay(200, "طلاء", true)) return false; Car.paint = (Car.paint + 1) % 4; return true; }
        public bool Upgrade(bool engine)
        {
            int level = engine ? Car.speedLevel : Car.capacityLevel;
            if (level >= 3 || !Pay(1500 * (level + 1), engine ? "ترقية المحرك" : "زيادة السعة", true)) return false;
            if (engine) Car.speedLevel++; else Car.capacityLevel++;
            return true;
        }

        public bool Buy(int type, bool installments)
        {
            var v = garage[type];
            int price = Catalog.Vehicles[type].Price, down = installments ? price * 3 / 10 : price;
            if (v.owned || money < down) return false;
            money -= down;
            v = garage[type] = new OwnedVehicle { type = type, owned = true, fuel = Catalog.Vehicles[type].Tank };
            if (installments) { v.due = (price - down) * 11 / 10; v.installment = v.due / 10; } // زيادة 10% للتقسيط
            ledger.Add(new Entry { day = day, text = "شراء " + Catalog.Vehicles[type].Name + " " + down + "$" });
            return true;
        }
        public bool SellVehicle(int type)
        {
            var v = garage[type];
            int value = Catalog.Vehicles[type].Price * 6 / 10 - v.due;
            if (type == 0 || type == current || !v.owned || money + value < 0) return false;
            money += value; v.owned = false; v.due = v.installment = 0;
            return true;
        }
        public bool Select(int type)
        {
            if (!garage[type].owned || Parcels > 0) return false;
            current = type; return true;
        }

        /// <summary>صافي ربح يوم: المبيعات - تكلفة البضاعة - الوقود - الصيانة.</summary>
        public Entry Report(int d)
        {
            var r = new Entry { day = d };
            foreach (var e in ledger)
                if (e.day == d) { r.sales += e.sales; r.cash += e.cash; r.credit += e.credit; r.collected += e.collected; r.cost += e.cost; r.fuel += e.fuel; r.maintenance += e.maintenance; }
            return r;
        }

        public void EndDay()
        {
            foreach (var v in garage)
                if (v.due > 0 && money > 0)
                {
                    int pay = Math.Min(money, Math.Min(v.due, v.installment + v.due % 10));
                    money -= pay; v.due -= pay;
                    ledger.Add(new Entry { day = day, text = "قسط " + Catalog.Vehicles[v.type].Name + " " + pay + "$" });
                }
            day++; district = 0; visited.Clear();
            ledger.RemoveAll(e => e.day < day - 30);
        }
    }
}
