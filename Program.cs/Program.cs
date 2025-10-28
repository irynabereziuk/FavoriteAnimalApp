// 4 варіант:Улюблена тварина 
//Завдання: Створити програму, яка запитує улюблену тварину користувача і виводить комплімент
class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Яка Ваша улюблена тварина?");
        string favoriteAnimal = Console.ReadLine();

        if (favoriteAnimal == "кіт")
        {
            Console.WriteLine("Вау, коти справді чарівні створіння! Напевно, Ви ніжна та добра людина");
        }
        else if (favoriteAnimal == "собака")
        {
            Console.WriteLine("Вау, собаки дуже вірні та дружні! Ви, мабуть, щира й віддана людина");
        }
        else if (favoriteAnimal == "птах")
        {
            Console.WriteLine("Вау, птахи надихають своєю свободою та красою! Напевно, Ви креативна та мрійлива людина");
        }
        else if (favoriteAnimal == "кінь")
        {
            Console.WriteLine("Вау, коні вольнолюбні й сильні, певно, Ви любите свободу");
        }
        else if (favoriteAnimal == "риба")
        {
            Console.WriteLine("Вау, риби символізують спокій і гармонію — Ви, мабуть, дуже врівноважена людина");
        }
        else if (favoriteAnimal == "їжак")
        {
            Console.WriteLine("Вау, їжаки милі, але обережні — Ви, мабуть, добра людина, але цінуєте свій простір");
        }
        else if (favoriteAnimal == "черепаха")
        {
            Console.WriteLine("Вау, черепахи мудрі та спокійні — Ви, певно, людина з великим терпінням");
        }
        else if (favoriteAnimal == "кролик")
        {
            Console.WriteLine("Вау, кролики такі милі та спокійні! Напевно, Ви дуже ніжна людина");
        }
        else if (favoriteAnimal == "панда")
        {
            Console.WriteLine("Вау, панди милі та доброзичливі! Напевно, Ви лагідна та добра людина");
        }
        else if (favoriteAnimal == "вовк")
        {
            Console.WriteLine("Вау, вовки розумні й обачні — Ви, мабуть, уважна та стратегічна людина");
        }
        else if (favoriteAnimal == "сова")
        {
            Console.WriteLine("Вау, сови мудрі та спостережливі — Ви, певно, дуже розумна людина");
        }
        else if (favoriteAnimal == "дельфін")
        {
            Console.WriteLine("Вау, дельфіни розумні та грайливі! Напевно, Ви весела та доброзичлива людина");
        }
        else if (favoriteAnimal == "лисиця")
        {
            Console.WriteLine("Вау, лисиці хитрі й кмітливі! Напевно, Ви розумна та винахідлива людина");
        }
        else if (favoriteAnimal == "хамелеон")
        {
            Console.WriteLine("Вау, хамелеони адаптивні та унікальні! Напевно, Ви людина, яка легко знаходить спільну мову з будь-ким");
        }
        else if (favoriteAnimal == "кенгуру")
        {
            Console.WriteLine("Вау, кенгуру енергійні й турботливі — Ви, мабуть, активна та піклувальна людина");
        }
        else if (favoriteAnimal == "єнот")
        {
            Console.WriteLine("Вау, єноти кмітливі та спритні — Ви, певно, винахідлива та спостережлива людина");
        }
        else if (favoriteAnimal == "слон")
        {
            Console.WriteLine("Вау, слони мудрі та сімейні — Ви, мабуть, людина з великим серцем і цінуєте дружбу");
        }
        else if (favoriteAnimal == "тигр")
        {
            Console.WriteLine("Вау, тигри сильні та впевнені! Напевно, Ви смілива та рішуча людина");
        }
        else if (favoriteAnimal == "пінгвін")
        {
            Console.WriteLine("Вау, пінгвіни милі та віддані своїй родині — Ви, мабуть, дружелюбна та турботлива людина");
        }
        else if (favoriteAnimal == "коала")
        {
            Console.WriteLine("Вау, коали спокійні й ніжні — Ви, певно, добра та врівноважена людина");
        }
        else if (favoriteAnimal == "жираф")
        {
            Console.WriteLine("Вау, жирафи високі та граціозні! Напевно, Ви маєте гарну уяву та вмієте дивитися на світ широко");
        }
        else if (favoriteAnimal == "мавпа")
        {
            Console.WriteLine("Вау, мавпи кмітливі та веселі — Ви, певно, винахідлива та життєрадісна людина");
        }
        else if (favoriteAnimal == "крокодил")
        {
            Console.WriteLine("Вау, крокодили сильні та витривалі — Ви, мабуть, рішуча та стійка особистість");
        }
        else if (favoriteAnimal == "лемур")
        {
            Console.WriteLine("Вау, лемури грайливі та цікаві! Напевно, Ви допитлива та творча людина");
        }
        else if (favoriteAnimal == "змія")
        {
            Console.WriteLine("Вау, змії загадкові та спритні! Напевно, Ви розумна, спостережлива та трохи таємнича людина");
        }
        else if (favoriteAnimal == "носоріг")
        {
            Console.WriteLine("Вау, носороги сильні та витривалі — Ви, певно, рішуча та надійна людина");
        }
        else if (favoriteAnimal == "леопард")
        {
            Console.WriteLine("Вау, леопарди швидкі та граціозні! Напевно, Ви енергійна та впевнена людина");
        }
        else if (favoriteAnimal == "акула")
        {
            Console.WriteLine("Вау, акули сильні та впевнені — Ви, певно, рішуча, смілива та цілеспрямована людина");
        }
        else
        {
            Console.WriteLine($"Вау, {favoriteAnimal} — справді чудова тварина! Ви маєте гарний смак!");
        }
    }
}