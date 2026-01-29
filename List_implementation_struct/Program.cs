using System;

namespace List_Implementation_struct
{
    public struct MyList {
        public int[] array;
        public int count;
        public int capacity;
    }
    
    public class Program {
        static void Add(int elem, ref MyList lista) {
            if (lista.count == lista.capacity) {
                MeretNoveles(ref lista);
            }

            lista.array[lista.count] = elem;
            lista.count++;
        }
        
        static void Insert(int elem, int index, ref MyList lista) {
            if (lista.count == lista.capacity) {
                MeretNoveles(ref lista);
            }

            for (int i = lista.count-1; i > index; i--) {
                lista.array[i] = lista.array[i - 1];
            }

            lista.array[index] = elem;
            lista.count++;
        }

        static void AddRange(int[] belerakando, ref MyList lista) {
            for (int i = 0; i < belerakando.Length; i++)
            {
                Add(belerakando[i], ref lista);
            }
        }

        static void Clear(ref MyList lista) {
            for (int i = 0; i < lista.count; i++) {
                lista.array[i] = 0;
            }

            lista.count = 0;
        }

        static void InsertRange(int[] range, ref MyList lista, int index) {
            int osszhossz = lista.count + range.Length;
            
            if (osszhossz >= lista.capacity) {
                while (lista.capacity < osszhossz) {
                    MeretNoveles(ref lista);
                }
            }

            for (int i = osszhossz-1; i > index; i--) {
                lista.array[i] = lista.array[i-range.Length];
            }

            for (int i = index; i < range.Length + index; i++) {
                lista.array[i] = range[i-index];
            }
            
            lista.count = osszhossz;
        }
        
        static void MeretNoveles(ref MyList lista) {
            lista.capacity *= 2;
            int[] uj = new int[lista.capacity];

            for (int i = 0; i < lista.array.Length; i++) {
                uj[i] = lista.array[i];
            }

            lista.array = uj;
        }
        
        static void RemoveAt(int index, ref MyList lista) {
            for (int i = index; i < lista.count-1; i++) {
                lista.array[i] = lista.array[i+1];
            }
            
            lista.count--;
        }

        static void Remove(int elem, ref MyList lista) {
            int i = 0;
            while (i<lista.count && lista.array[i] != elem) {
                i++;
            }

            if (i<lista.count) {
                RemoveAt(i, ref lista);
            }
            else {
                Console.WriteLine("nem talalhato az elem!");
            }
        }
        
        static void Print(MyList lista) {
            for (int i = 0; i < lista.count; i++) {
                Console.Write(lista.array[i] + " ");
            }
        }
        
        static void Main(string[] args) {
            MyList lista = new MyList();
            lista.capacity = 4;
            lista.array = new int[lista.capacity];
            lista.count = 0;

            for (int i = 0; i < 6; i++)
            {
                Add((int)Math.Pow(i, 2), ref lista);
            }

            int[] t = new int[3];
            for (int i = 0; i < 3; i++)
            {
                t[i] = i;
            }
            
            Insert(420, 2, ref lista);
            Print(lista);
            Console.WriteLine("\n");
            // AddRange(t, ref lista);
            // Print(lista);
            // Clear(ref lista);
            // Print(lista);
            // Console.WriteLine("\n");
            // AddRange(t, ref lista);
            InsertRange(t, ref lista, 2);
            Print(lista);
            //clear, insertRange, remove, removeAt
        }
    }
}