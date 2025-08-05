using oop_assignment_05.Interface;

namespace oop_assignment_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ICartoonCharacter tom = new Tom();
            ICartoonCharacter jerry = new Jerry();
            ICartoonCharacter spike = new Spike();

            tom.ShowTalent();
            Console.WriteLine();

            jerry.ShowTalent();
            Console.WriteLine();

            spike.ShowTalent();
            Console.WriteLine();
        }
    }
}
