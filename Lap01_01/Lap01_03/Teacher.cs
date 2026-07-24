using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lap01_03
{
    internal class Teacher : Person
    {
        private string address;

        public Teacher() { }

        public Teacher(string id, string fullname, string address)
            : base(id, fullname) // (1) Gọi constructor của lớp cha
        {
            this.Address = address;
        }

        public string Address { get => address; set => address = value; }

        public override void Input() // (2) Ghi đè phương thức Input
        {
            base.Input(); // Gọi phương thức Input của lớp cha
            Console.WriteLine($"Nhap dia chi: {this.Address}");
            Address = Console.ReadLine();
        }

        public override void Output() // (3) Ghi đè phương thức Output
        {
            base.Output(); // Gọi phương thức Output của lớp cha
            Console.WriteLine("Dia chi: {0}", this.Address);
        }
    }
}
