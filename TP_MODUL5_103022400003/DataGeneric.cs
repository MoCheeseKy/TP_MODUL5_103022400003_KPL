using System;
using System.Collections.Generic;
using System.Text;

namespace TP_MODUL5_103022400003
{
    internal class DataGeneric<T>
    {
        private T Data { get; set; }
        public DataGeneric(T data)
        {
            this.Data = data;
        }
        public void PrintData()
        {
            Console.WriteLine("Data yang tersimpan adalah: " + Data);
        }
    }
}
