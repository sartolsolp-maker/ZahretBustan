using System;
using System.Collections.Generic;
using UnityEngine;
using Zahret.Logic;

namespace Zahret
{
    public class Row
    {
        public string Text; public Texture Icon; public List<KeyValuePair<string, Action>> Buttons = new List<KeyValuePair<string, Action>>();
        public Row(string text, Texture icon = null) { Text = text; Icon = icon; }
        public Row Add(string label, Action action) { Buttons.Add(new KeyValuePair<string, Action>(label, action)); return this; }
    }

    /// <summary>شاشة قوائم عامة بصفحات؛ كل شاشات الإدارة مبنية عليها.</summary>
    public class ListScreen : MonoBehaviour
    {
        static readonly Vector2 TL = new Vector2(0, 1), TR = new Vector2(1, 1), BL = Vector2.zero, BR = new Vector2(1, 0);
        Func<string> title; Func<List<Row>> rows; Func<Row> footer; Action closed;
        int page; string message = "";

        public static ListScreen Open(Transform parent, Func<string> title, Func<List<Row>> rows, Func<Row> footer = null, Action closed = null)
        {
            var bg = UIFactory.Stretch(parent, new Color(0.93f, 0.96f, 0.93f, 1));
            var s = bg.gameObject.AddComponent<ListScreen>();
            s.title = title; s.rows = rows; s.footer = footer; s.closed = closed;
            s.Draw();
            return s;
        }

        /// <summary>نفّذ عملية ثم احفظ وأعد الرسم.</summary>
        public void Do(bool ok, string fail = "تعذر تنفيذ العملية")
        {
            message = ok ? "تم" : fail;
            if (ok) SaveSystem.Write();
            Draw();
        }
        public void Close() { Destroy(gameObject); if (closed != null) closed(); }

        void Draw()
        {
            foreach (Transform child in transform) Destroy(child.gameObject);
            var list = rows();
            int pages = Mathf.Max(1, (list.Count + 5) / 6);
            page = Mathf.Clamp(page, 0, pages - 1);
            var header = UIFactory.Panel(transform, TL, Vector2.zero, new Vector2(2600, 110), Visuals.Green);
            header.raycastTarget = false;
            UIFactory.Label(transform, TR, new Vector2(-30, -15), new Vector2(900, 80), title(), 46, Color.white);
            UIFactory.Label(transform, TL, new Vector2(230, -15), new Vector2(700, 80), "الرصيد: $" + SaveSystem.Data.state.money, 36, Visuals.Gold);
            UIFactory.Button(transform, TL, new Vector2(20, -12), new Vector2(180, 86), "إغلاق", Close, 34);
            for (int i = 0; i < 6 && page * 6 + i < list.Count; i++) Line(list[page * 6 + i], TL, -125 - i * 122);
            if (footer != null) Line(footer(), BL, 120);
            UIFactory.Label(transform, BR, new Vector2(-520, 15), new Vector2(700, 80), message, 34, Visuals.Green);
            if (pages > 1)
            {
                UIFactory.Button(transform, BL, new Vector2(20, 15), new Vector2(220, 85), "السابق", () => { page--; Draw(); }, 32);
                UIFactory.Button(transform, BL, new Vector2(260, 15), new Vector2(220, 85), "التالي", () => { page++; Draw(); }, 32);
            }
        }

        void Line(Row row, Vector2 anchor, float y)
        {
            var p = UIFactory.Panel(transform, anchor, new Vector2(20, y), new Vector2(1760, 112), Color.white).transform;
            var mid = new Vector2(0, 0.5f);
            for (int i = 0; i < row.Buttons.Count; i++)
            {
                var action = row.Buttons[i].Value;
                UIFactory.Button(p, mid, new Vector2(10 + i * 205, 0), new Vector2(195, 92), row.Buttons[i].Key, () => action(), 28);
            }
            var right = new Vector2(1, 0.5f);
            if (row.Icon != null) UIFactory.Picture(p, right, new Vector2(-10, 0), new Vector2(100, 100), row.Icon);
            var label = UIFactory.Label(p, right, new Vector2(-125, 0), new Vector2(900, 100), row.Text, 29, Visuals.Dark);
            label.alignment = TextAnchor.MiddleRight;
        }
    }

    public static class Screens
    {
        static readonly string[] Days = { "السبت", "الأحد", "الاثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة" };
        static GameState G { get { return SaveSystem.Data.state; } }
        static Texture Icon(int p) { return Resources.Load<Texture2D>("product" + p); }

        public static void Warehouse(Transform parent, bool atHq, Action closed)
        {
            ListScreen s = null;
            s = ListScreen.Open(parent, () => "المستودع والتحميل  " + G.Parcels + "/" + G.MaxParcels + " طرد - " + (int)G.Kg + " كغ", () =>
            {
                var rows = new List<Row>();
                for (int i = 0; i < 8; i++)
                {
                    int p = i; var d = Catalog.Products[i];
                    var row = new Row(d.Name + "\nمستودع " + G.stock[i] + " | بالفان " + G.cargo[i] + " | " + d.Pieces + " قطعة | بيع $" + d.Sell, Icon(i));
                    if (atHq)
                        row.Add("حمّل 1", () => s.Do(G.Load(p, 1), "السعة أو الوزن أو المخزون لا يكفي"))
                           .Add("حمّل 5", () => s.Do(G.Load(p, 5), "السعة أو الوزن أو المخزون لا يكفي"))
                           .Add("أنزل 1", () => s.Do(G.Unload(p, 1)));
                    row.Add("اشتر 10 ($" + d.Buy * 10 + ")", () => s.Do(G.Restock(p, 10), "الرصيد لا يكفي"));
                    rows.Add(row);
                }
                return rows;
            }, atHq ? (Func<Row>)null : () => new Row("التحميل متاح فقط داخل مقر الشركة"), closed);
        }

        public static void Customer(Transform parent, int index, Action closed)
        {
            var order = G.Order(index);
            var qty = new int[8];
            for (int i = 0; i < 8; i++) qty[i] = Math.Min(order[i], G.cargo[i]);
            int discount = 0, shop = G.ShopId(index);
            bool done = G.visited.Contains(shop);
            ListScreen s = null;
            s = ListScreen.Open(parent, () => Catalog.Shops[index] + " - الدين $" + G.DebtOf(shop), () =>
            {
                var rows = new List<Row>();
                if (done) rows.Add(new Row("تمت زيارة هذا المحل اليوم"));
                else
                    for (int i = 0; i < 8; i++)
                    {
                        int p = i;
                        if (order[i] == 0) continue;
                        rows.Add(new Row(Catalog.Products[i].Name + "\nمطلوب " + order[i] + " | بالفان " + G.cargo[i] + " | البيع " + qty[i], Icon(i))
                            .Add("+", () => { qty[p] = Math.Min(qty[p] + 1, Math.Min(order[p], G.cargo[p])); s.Do(true); })
                            .Add("-", () => { qty[p] = Math.Max(qty[p] - 1, 0); s.Do(true); }));
                    }
                int bought = 0;
                foreach (var e in G.ledger) if (e.shop == shop) bought += e.sales;
                rows.Add(new Row("مشترياته خلال 30 يوماً: $" + bought));
                return rows;
            }, () =>
            {
                var row = new Row(done ? "" : "الإجمالي: $" + G.Price(qty, discount));
                Action<bool> sell = credit =>
                {
                    bool ok = G.Sell(index, qty, discount, credit);
                    if (ok) done = true;
                    s.Do(ok, "لا توجد كمية أو تجاوز حد الآجل $" + Catalog.CreditLimit);
                };
                if (!done)
                    row.Add("بيع نقدي", () => sell(false)).Add("بيع آجل", () => sell(true))
                       .Add("خصم " + discount + "%", () => { discount = (discount + 5) % 15; s.Do(true); });
                if (G.DebtOf(shop) > 0) row.Add("حصّل الدين", () => s.Do(G.Collect(shop)));
                row.Add("إلغاء", () => s.Close());
                return row;
            }, closed);
        }

        public static void Customers(Transform parent, Action<int> navigate, Action closed)
        {
            ListScreen s = null;
            s = ListScreen.Open(parent, () => "زبائن المنطقة " + (G.District + 1), () =>
            {
                var rows = new List<Row>();
                for (int i = 0; i < 12; i++)
                {
                    int n = i, id = G.ShopId(i);
                    var row = new Row((i + 1) + ". " + Catalog.Shops[i] + (G.visited.Contains(id) ? "  (تمت الزيارة)" : "  (موعده اليوم)") + "\nالدين $" + G.DebtOf(id));
                    if (navigate != null) row.Add("ملاحة", () => { navigate(n); s.Close(); });
                    rows.Add(row);
                }
                return rows;
            }, null, closed);
        }

        public static void Districts(Transform parent, Action closed)
        {
            ListScreen s = null;
            s = ListScreen.Open(parent, () => "المناطق والجدول - " + Days[G.Weekday] + " (اليوم " + G.day + ")", () =>
            {
                var rows = new List<Row>();
                for (int i = 0; i < Catalog.Districts; i++)
                {
                    int d = i;
                    var row = new Row("المنطقة " + (i + 1) + (i == G.District ? "  (الحالية)" : i >= G.Unlocked ? "  (تفتح عند مبيعات $" + (i - 2) * 2000 + ")" : ""));
                    if (i < G.Unlocked) row.Add("اعمل هنا", () => { G.district = d + 1; s.Do(true); });
                    rows.Add(row);
                }
                return rows;
            }, () =>
            {
                var week = "الجدول:";
                for (int i = 0; i < 7; i++) week += "  " + Days[(G.Weekday + i) % 7] + " " + (G.ScheduledDistrict(G.day + i) + 1);
                return new Row(week);
            }, closed);
        }

        public static void Accounts(Transform parent, Action endDay, Action closed)
        {
            ListScreen s = null;
            s = ListScreen.Open(parent, () => "حسابات الشركة - اليوم " + G.day, () =>
            {
                var r = G.Report(G.day);
                int debts = 0, due = 0;
                foreach (var d in G.debts) debts += d.amount;
                foreach (var v in G.garage) due += v.due;
                var rows = new List<Row>
                {
                    new Row("إجمالي المبيعات: $" + r.sales + " | النقدي: $" + r.cash + " | الآجل: $" + r.credit),
                    new Row("تكلفة البضاعة: $" + r.cost + " | التحصيل: $" + r.collected),
                    new Row("الوقود: $" + r.fuel + " | الصيانة والترقيات: $" + r.maintenance),
                    new Row("صافي ربح اليوم: $" + (r.sales - r.cost - r.fuel - r.maintenance)),
                    new Row("ديون الزبائن: $" + debts + " | أقساط متبقية: $" + due),
                    new Row("الفواتير والعمليات (الأحدث أولاً) في الصفحات التالية")
                };
                for (int i = G.ledger.Count - 1; i >= 0; i--) rows.Add(new Row("يوم " + G.ledger[i].day + ": " + G.ledger[i].text));
                return rows;
            }, endDay == null ? (Func<Row>)(() => new Row("إنهاء اليوم يتم من داخل المقر")) :
               () => new Row("إنهاء اليوم والعودة إلى 07:00").Add("إنهاء اليوم", () => { endDay(); s.Do(true); }), closed);
        }

        public static void Showroom(Transform parent, bool atHq, Action changed, Action closed)
        {
            ListScreen s = null;
            Action<bool, string> act = (ok, fail) => { s.Do(ok, fail); if (ok && changed != null) changed(); };
            s = ListScreen.Open(parent, () => "معرض السيارات والصيانة", () =>
            {
                var rows = new List<Row>();
                for (int i = 0; i < 3; i++)
                {
                    int t = i; var d = Catalog.Vehicles[i]; var v = G.garage[i];
                    var row = new Row(d.Name + " - سعة " + d.Parcels + " طرداً\n" + (!v.owned ? "السعر $" + d.Price : i == G.current ? "سيارتك الحالية" : "مملوكة"));
                    if (!v.owned) row.Add("شراء نقدي", () => act(G.Buy(t, false), "الرصيد لا يكفي")).Add("تقسيط 30%", () => act(G.Buy(t, true), "الرصيد لا يكفي"));
                    else if (i != G.current && atHq)
                    {
                        row.Add("استخدمها", () => act(G.Select(t), "أفرغ الحمولة أولاً"));
                        if (i > 0) row.Add("بعها", () => act(G.SellVehicle(t), "لا يمكن البيع"));
                    }
                    rows.Add(row);
                }
                var car = G.Car;
                if (atHq)
                {
                    rows.Add(new Row("الوقود: " + (int)car.fuel + " لتر | الحالة: " + (int)car.condition + "%")
                        .Add("تعبئة الوقود", () => act(G.Refuel(), "الخزان ممتلئ أو الرصيد لا يكفي"))
                        .Add("صيانة", () => act(G.Repair(), "لا حاجة أو الرصيد لا يكفي"))
                        .Add("تغيير اللون", () => act(G.Repaint(), "الرصيد لا يكفي")));
                    rows.Add(new Row("المحرك: " + car.speedLevel + "/3 | السعة الإضافية: " + car.capacityLevel + "/3")
                        .Add("ترقية المحرك", () => act(G.Upgrade(true), "بلغ الحد أو الرصيد لا يكفي"))
                        .Add("زيادة السعة", () => act(G.Upgrade(false), "بلغ الحد أو الرصيد لا يكفي")));
                }
                else rows.Add(new Row("الوقود والصيانة والتبديل داخل المقر فقط"));
                return rows;
            }, null, closed);
        }
    }
}
