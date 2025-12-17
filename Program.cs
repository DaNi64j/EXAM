using System;
using System.Collections.Generic;

namespace Exam {
    abstract class Evt {
        public string Msg { get; protected set; }
        public Evt(string m) => Msg = m;
    }


    class DocEvt : Evt { public DocEvt(string name) : base($"Документ '{name}' обновлен") {} }
    class TaskEvt : Evt { 
        public TaskEvt(int id, string st) : base($"Задача #{id} -> {st}") {} 
        public bool IsTask => true;
    }
    class SysEvt : Evt { public SysEvt(string i) : base($"Система: {i}") {} }


    interface ISub {
        void Update(Evt e);
    }


    interface ISubject {
        void Attach(ISub s);
        void Detach(ISub s);
        void Notify(Evt e);
    }

    class User : ISub {
        string name, role, canal;

        public User(string name, string role, string canal) { 
            this.name = name; 
            this.role = role; 
            this.canal = canal; 
        }

        public void Update(Evt e) {
            if (role == "Client" && !(e is SysEvt)) return; // Фильтр: Клиент видит только Системные

            string txt = e.Msg;
            if (role == "Manager" && e is TaskEvt) txt += " [Дедлайн: Сегодня]"; // Детали для менеджера

            Console.WriteLine($"[{canal}] {name}: {txt}");
        }
    }

    class SystemNotifier : ISubject {
        List<ISub> subs = new List<ISub>();

        public void Attach(ISub s) => subs.Add(s);
        public void Detach(ISub s) => subs.Remove(s);
        public void Notify(Evt e) => subs.ForEach(s => s.Update(e));
        public void EditDoc(string n) => Notify(new DocEvt(n));
        public void SetStatus(int id, string s) => Notify(new TaskEvt(id, s));
        public void Alert(string m) => Notify(new SysEvt(m));
    }

    class Program {
        static void Main() {
            var app = new SystemNotifier();
            // Создаем пользователей и подписываем
            app.Attach(new User("Даниил (менеджер)", "Manager", "Email"));
            app.Attach(new User("Дмитрий: везунчик билет 0", "Employee", "App"));
            app.Attach(new User("Никита бургерный", "Client", "Push"));
            // что выводить
            app.EditDoc("План.docx");   // Клиент игнорит
            app.SetStatus(101, "Готово"); // Менеджер видит все
            app.Alert("обновление в 17:30");   // Видят все
        }
    }
}