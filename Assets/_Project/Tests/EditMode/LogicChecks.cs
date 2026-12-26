using System;
using Zahret.Logic;

namespace Zahret.Tests
{
    /// <summary>فحوص مشتركة بين Unity Test Runner وسكربت tools/run_tests.sh.</summary>
    public static class LogicChecks
    {
        static void Check(bool ok, string name) { if (!ok) throw new Exception("FAILED: " + name); }

        public static void Driving()
        {
            float v = 0;
            for (int i = 0; i < 1000; i++) v = DrivingMath.Step(v, true, false, 1, 0.02f, 19, 5, 4, 11, 1.5f);
            Check(v == 19, "top speed");
            for (int i = 0; i < 200; i++) v = DrivingMath.Step(v, true, true, 1, 0.02f, 19, 5, 4, 11, 1.5f);
            Check(v == 0, "brake overrides gas");
            for (int i = 0; i < 200; i++) v = DrivingMath.Step(v, true, false, -1, 0.02f, 19, 5, 4, 11, 1.5f);
            Check(v == -5, "reverse limit");
            Check(DrivingMath.ClockText(420) == "07:00", "clock");
            Check(DrivingMath.ClockText(1441) == "00:01", "clock wraps");
        }

        public static void Traffic()
        {
            for (float t = 0; t < TrafficCycle.Period * 2; t += 0.25f)
                Check(TrafficCycle.State(t, true) == Signal.Red || TrafficCycle.State(t, false) == Signal.Red, "one axis red at " + t);
        }

        public static void Save()
        {
            string json, file = SaveCodec.Encode("{\"a\":\"x|y\"}");
            Check(SaveCodec.TryDecode(file, out json) && json == "{\"a\":\"x|y\"}", "round trip");
            Check(!SaveCodec.TryDecode(file.Replace('x', 'z'), out json), "tamper detected");
            Check(!SaveCodec.TryDecode("", out json), "empty");
            Check(SaveCodec.Crc32("123456789") == 0xCBF43926, "crc32 vector");
        }
    }
}
namespace Zahret.Tests
{
    public static class EconomyChecks
    {
        static void Check(bool ok, string name) { if (!ok) throw new System.Exception("FAILED: " + name); }
        public static void Run()
        {
            var g = new Zahret.Logic.GameState();
            Check(g.Load(0, 30) && g.Load(1, 10) && !g.Load(2, 1), "capacity 40");
            Check(!g.Select(1), "cannot switch with cargo");
            Check(g.Unload(0, 30) && g.Unload(1, 10) && g.stock[0] == 30, "unload");
            var order = g.Order(0);
            for (int i = 0; i < 8; i++) if (order[i] > 0) Check(g.Load(i, order[i]), "load order");
            int before = g.money, total = g.Price(order, 0);
            Check(g.Sell(0, order, 0, true) && g.money == before && g.DebtOf(g.ShopId(0)) == total, "credit sale");
            Check(!g.Sell(0, order, 0, false) && g.Parcels == 0, "one sale per visit");
            Check(g.Collect(g.ShopId(0)) && g.money == before + total && g.DebtOf(g.ShopId(0)) == 0, "collect");
            var r = g.Report(1);
            Check(r.sales == total && r.credit == total && r.collected == total && r.cost > 0 && r.cost < total, "report");
            Check(!g.Sell(1, new int[8], 0, false), "empty sale");
            Check(g.Buy(1, true) && g.garage[1].due > 0 && !g.Buy(1, false), "installments");
            for (int i = 0; i < 12; i++) g.EndDay();
            Check(g.garage[1].due == 0 && g.day == 13, "installments paid off");
            Check(g.Select(1) && g.MaxParcels == 60 && g.Upgrade(false) && g.MaxParcels == 65, "vehicle and upgrade");
            g.Car.fuel = 10; g.Car.condition = 50;
            Check(g.Refuel() && g.Repair() && g.Car.fuel == 100 && g.Car.condition == 100, "fuel and repair");
            Check(!g.SellVehicle(1) && !g.SellVehicle(0), "cannot sell current or free van");
            g.money = 0;
            Check(!g.Restock(0, 1), "no money");
        }
    }
}
