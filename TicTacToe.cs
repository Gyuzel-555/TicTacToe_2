using System;

namespace TicTacToe
{    
    class Program
    {
        static char[] b = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        // Правила: игроки ходят поочередно, Х и О, смена хода только после успешного хода
        static char p = 'X';
        static void Main()
        {
            // Рестарт: после завершения партия игра начинается заново без перезапуска
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"{b[0]}|{b[1]}|{b[2]}\n-+-+-\n{b[3]}|{b[4]}|{b[5]}\n-+-+-\n{b[6]}|{b[7]}|{b[8]}");
                // Предложили пользователю выбирать число от 1 до 9 
                Console.Write("Выберите число от 1 до 9");
                Console.Write($"Ход {p}: ");
                // Проверка корректности ввода: занятые клетки не перезаписываются
                int m = int.Parse(Console.ReadLine()) - 1;
                if (b[m] == 'X' || b[m] == 'O') continue;
                b[m] = p;
                if (Win())
                {
                    Console.Clear();
                    Console.WriteLine($"{b[0]}|{b[1]}|{b[2]}\n-+-+-\n{b[3]}|{b[4]}|{b[5]}\n-+-+-\n{b[6]}|{b[7]}|{b[8]}");
                    Console.WriteLine($"{p} победил!");
                    break;
                }
                // Ничья: все клетки заполнены, победителя нет
                if (Array.IndexOf(b, '1') < 0 && Array.IndexOf(b, '2') < 0 && Array.IndexOf(b, '3') < 0 && Array.IndexOf(b, '4') < 0 && Array.IndexOf(b, '5') < 0 && Array.IndexOf(b, '6') < 0 && Array.IndexOf(b, '7') < 0 && Array.IndexOf(b, '8') < 0 && Array.IndexOf(b, '9') < 0)
                {
                    Console.Clear();
                    Console.WriteLine($"{b[0]}|{b[1]}|{b[2]}\n-+-+-\n{b[3]}|{b[4]}|{b[5]}\n-+-+-\n{b[6]}|{b[7]}|{b[8]}");
                    Console.WriteLine("Ничья!");
                    break;
                }
                p = p == 'X' ? 'O' : 'X';
            }
            Console.ReadKey();
        }
        // Проверка победы по 8 линиям: горизонтали, вертикали и диагонали
        static bool Win()
        {
            int[,] w = { {0,1,2},{3,4,5},{6,7,8},{0,3,6},{1,4,7},{2,5,8},{0,4,8},{2,4,6} };
            for (int i = 0; i < 8; i++)
            if (b[w[i,0]] == b[w[i,1]] && b[w[i,1]] == b[w[i,2]]) return true;
            return false;
        }
    }
}
