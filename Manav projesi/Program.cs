namespace Manav_projesi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hoşgeldiniz.Ne arzu ederdiniz ?");
            Console.WriteLine();
            Console.WriteLine("Meyvemi , sebzemi?");
            Console.WriteLine();
            Console.WriteLine("*** Meyvelerimiz: ****");
            List<string> Meyveler = new List<string>();

            Meyveler.Add("Muz");
            Meyveler.Add("Ayva");
            Meyveler.Add("Çilek");
            Meyveler.Add("Elma");
            Meyveler.Add("Kayısı");

            for (int i = 0; i < Meyveler.Count; i++)
                Console.WriteLine(Meyveler[i]);
            Console.WriteLine("Hangi meyve olsun ?");
            Console.ReadLine();
            Console.WriteLine("Kaç kilo olsun efendim");
            Console.ReadLine();

            

            
          
        
            
            


            

            
           
            Console.WriteLine("başka bir isteğiğniz varmı ");
            string cevap = Console.ReadLine().ToLower();
            if (cevap == "evet")
            {
                Console.WriteLine("Meyvemi , sebzemi");


            }
            else if (cevap == "hayır")
            {
                Console.WriteLine("İyi günler efendim.");
            }
            else
            {
                Console.WriteLine("geçersiz cevap");
            }
            Console.ReadLine();
        }
    }
}
