using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabA5
{

     class Program
    {
        
            static void TestInput()
            {
                MyList list = new MyList();
                Console.WriteLine("nhap danh sach (nhap 0 de ket thuc).");
                list.Input();
                Console.WriteLine("DSLK so nguyen:");
                list.ShowList();
            Console.WriteLine("so phan tu: " + list.Count);

            Console.WriteLine("nhap gia tri muon tim: ");
            if (int.TryParse(Console.ReadLine(), out int x))
            {
                IntNode found = list.SearchX(x);
                Console.WriteLine(found != null ? $"Tim thay: {found.Data}" : "Khong tim thay gia tri.");
            }

            IntNode maxN = list.GetMax();
            IntNode minN = list.GetMin();
            Console.WriteLine("Max: " + (maxN != null ? maxN.Data.ToString() : "Danh sach rong"));
            Console.WriteLine("Min: " + (minN != null ? minN.Data.ToString() : "Danh sach rong"));

            MyList evens = list.GetEvenList();
            MyList odds = list.GetOddList();
            Console.WriteLine("Danh sach chua so chan:");
            evens.ShowList();
            Console.WriteLine("Danh sach chua so le:");
            odds.ShowList();
            
            Console.WriteLine("Nhap gia tri muon chen sau node nho nhat:");
            if(int.TryParse(Console.ReadLine(),out int valAfterMin))
            {
                list.InsertXAfterMin(valAfterMin);
                Console.WriteLine("danh sach sau khi chen:");
                list.ShowList();
            }

            Console.WriteLine("Nhap gia tri muon chen truoc node lon nhat:");
            if (int.TryParse(Console.ReadLine(), out int valBeforeMax))
            {
                list.InsertXAfterMin(valBeforeMax);
                Console.WriteLine("danh sach sau khi chen:");
                list.ShowList();
            }
            Console.WriteLine("Xóa phần tử đầu:");
            list.RemoveFirst();
            list.ShowList();

            Console.WriteLine("Xóa phần tử cuối:");
            list.RemoveLast();
            list.ShowList();

            Console.WriteLine("Sắp xếp tăng dần:");
            list.Sort();
            list.ShowList();
        }
            static void Main(string[] args)
            {
                TestInput();
            }
        
    }
}
