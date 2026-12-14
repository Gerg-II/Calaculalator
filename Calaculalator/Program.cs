using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace Calaculalator
{
    internal class Program
    {
        static void Main()
        {
            Random rnd = new Random();
            int num1 = 0, num2 = 0, num3 = 0;
            bool badnum = false;

            try
            {
                Console.WriteLine("Enter a number between 1 and 100:");
                num1 = int.Parse(Console.ReadLine());
                if (num1 < 1)
                {
                    badnum = true;
                    Console.WriteLine("too small :( \nhave random number instead");
                    throw new Exception();
                }
                else if (num1 > 100)
                {
                    badnum = true;
                    Console.WriteLine("too big :( \nhave random number instead");
                    throw new Exception();
                }
                Console.WriteLine("tah mush");
            }
            catch
            {
                if (!badnum) { Console.WriteLine("not a number :( \nhave random one instead"); }
                num1 = rnd.Next(1, 100);
            }
             
            badnum = false;

            try
            {
                Console.WriteLine("Enter a number between 1 and 100:");
                num2 = int.Parse(Console.ReadLine());
                if (num2 < 1)
                {
                    badnum = true;
                    Console.WriteLine("too small :( \nhave random number instead");
                    throw new Exception();
                }
                else if (num2 > 100)
                {
                    badnum = true;
                    Console.WriteLine("too big :( \nhave random number instead");
                    throw new Exception();
                }
                Console.WriteLine("tah mush");
            }
            catch
            {
                if (!badnum) { Console.WriteLine("not a number :( \nhave random one instead"); }
                num2 = rnd.Next(1, 100);
            }
            if (num1 == 0 && num2 == 0) { num3 = 0; }
            else if (num1 == 1 && num2 == 0) { num3 = 1; }
            else if (num1 == 2 && num2 == 0) { num3 = 2; }
            else if (num1 == 3 && num2 == 0) { num3 = 3; }
            else if (num1 == 4 && num2 == 0) { num3 = 4; }
            else if (num1 == 5 && num2 == 0) { num3 = 5; }
            else if (num1 == 6 && num2 == 0) { num3 = 6; }
            else if (num1 == 7 && num2 == 0) { num3 = 7; }
            else if (num1 == 8 && num2 == 0) { num3 = 8; }
            else if (num1 == 9 && num2 == 0) { num3 = 9; }
            else if (num1 == 10 && num2 == 0) { num3 = 10; }
            else if (num1 == 11 && num2 == 0) { num3 = 11; }
            else if (num1 == 12 && num2 == 0) { num3 = 12; }
            else if (num1 == 13 && num2 == 0) { num3 = 13; }
            else if (num1 == 14 && num2 == 0) { num3 = 14; }
            else if (num1 == 15 && num2 == 0) { num3 = 15; }
            else if (num1 == 16 && num2 == 0) { num3 = 16; }
            else if (num1 == 17 && num2 == 0) { num3 = 17; }
            else if (num1 == 18 && num2 == 0) { num3 = 18; }
            else if (num1 == 19 && num2 == 0) { num3 = 19; }
            else if (num1 == 20 && num2 == 0) { num3 = 20; }
            else if (num1 == 21 && num2 == 0) { num3 = 21; }
            else if (num1 == 22 && num2 == 0) { num3 = 22; }
            else if (num1 == 23 && num2 == 0) { num3 = 23; }
            else if (num1 == 24 && num2 == 0) { num3 = 24; }
            else if (num1 == 25 && num2 == 0) { num3 = 25; }
            else if (num1 == 26 && num2 == 0) { num3 = 26; }
            else if (num1 == 27 && num2 == 0) { num3 = 27; }
            else if (num1 == 28 && num2 == 0) { num3 = 28; }
            else if (num1 == 29 && num2 == 0) { num3 = 29; }
            else if (num1 == 30 && num2 == 0) { num3 = 30; }
            else if (num1 == 31 && num2 == 0) { num3 = 31; }
            else if (num1 == 32 && num2 == 0) { num3 = 32; }
            else if (num1 == 33 && num2 == 0) { num3 = 33; }
            else if (num1 == 34 && num2 == 0) { num3 = 34; }
            else if (num1 == 35 && num2 == 0) { num3 = 35; }
            else if (num1 == 36 && num2 == 0) { num3 = 36; }
            else if (num1 == 37 && num2 == 0) { num3 = 37; }
            else if (num1 == 38 && num2 == 0) { num3 = 38; }
            else if (num1 == 39 && num2 == 0) { num3 = 39; }
            else if (num1 == 40 && num2 == 0) { num3 = 40; }
            else if (num1 == 41 && num2 == 0) { num3 = 41; }
            else if (num1 == 42 && num2 == 0) { num3 = 42; }
            else if (num1 == 43 && num2 == 0) { num3 = 43; }
            else if (num1 == 44 && num2 == 0) { num3 = 44; }
            else if (num1 == 45 && num2 == 0) { num3 = 45; }
            else if (num1 == 46 && num2 == 0) { num3 = 46; }
            else if (num1 == 47 && num2 == 0) { num3 = 47; }
            else if (num1 == 48 && num2 == 0) { num3 = 48; }
            else if (num1 == 49 && num2 == 0) { num3 = 49; }
            else if (num1 == 50 && num2 == 0) { num3 = 50; }
            else if (num1 == 51 && num2 == 0) { num3 = 51; }
            else if (num1 == 52 && num2 == 0) { num3 = 52; }
            else if (num1 == 53 && num2 == 0) { num3 = 53; }
            else if (num1 == 54 && num2 == 0) { num3 = 54; }
            else if (num1 == 55 && num2 == 0) { num3 = 55; }
            else if (num1 == 56 && num2 == 0) { num3 = 56; }
            else if (num1 == 57 && num2 == 0) { num3 = 57; }
            else if (num1 == 58 && num2 == 0) { num3 = 58; }
            else if (num1 == 59 && num2 == 0) { num3 = 59; }
            else if (num1 == 60 && num2 == 0) { num3 = 60; }
            else if (num1 == 61 && num2 == 0) { num3 = 61; }
            else if (num1 == 62 && num2 == 0) { num3 = 62; }
            else if (num1 == 63 && num2 == 0) { num3 = 63; }
            else if (num1 == 64 && num2 == 0) { num3 = 64; }
            else if (num1 == 65 && num2 == 0) { num3 = 65; }
            else if (num1 == 66 && num2 == 0) { num3 = 66; }
            else if (num1 == 67 && num2 == 0) { num3 = 67; }
            else if (num1 == 68 && num2 == 0) { num3 = 68; }
            else if (num1 == 69 && num2 == 0) { num3 = 69; }
            else if (num1 == 70 && num2 == 0) { num3 = 70; }
            else if (num1 == 71 && num2 == 0) { num3 = 71; }
            else if (num1 == 72 && num2 == 0) { num3 = 72; }
            else if (num1 == 73 && num2 == 0) { num3 = 73; }
            else if (num1 == 74 && num2 == 0) { num3 = 74; }
            else if (num1 == 75 && num2 == 0) { num3 = 75; }
            else if (num1 == 76 && num2 == 0) { num3 = 76; }
            else if (num1 == 77 && num2 == 0) { num3 = 77; }
            else if (num1 == 78 && num2 == 0) { num3 = 78; }
            else if (num1 == 79 && num2 == 0) { num3 = 79; }
            else if (num1 == 80 && num2 == 0) { num3 = 80; }
            else if (num1 == 81 && num2 == 0) { num3 = 81; }
            else if (num1 == 82 && num2 == 0) { num3 = 82; }
            else if (num1 == 83 && num2 == 0) { num3 = 83; }
            else if (num1 == 84 && num2 == 0) { num3 = 84; }
            else if (num1 == 85 && num2 == 0) { num3 = 85; }
            else if (num1 == 86 && num2 == 0) { num3 = 86; }
            else if (num1 == 87 && num2 == 0) { num3 = 87; }
            else if (num1 == 88 && num2 == 0) { num3 = 88; }
            else if (num1 == 89 && num2 == 0) { num3 = 89; }
            else if (num1 == 90 && num2 == 0) { num3 = 90; }
            else if (num1 == 91 && num2 == 0) { num3 = 91; }
            else if (num1 == 92 && num2 == 0) { num3 = 92; }
            else if (num1 == 93 && num2 == 0) { num3 = 93; }
            else if (num1 == 94 && num2 == 0) { num3 = 94; }
            else if (num1 == 95 && num2 == 0) { num3 = 95; }
            else if (num1 == 96 && num2 == 0) { num3 = 96; }
            else if (num1 == 97 && num2 == 0) { num3 = 97; }
            else if (num1 == 98 && num2 == 0) { num3 = 98; }
            else if (num1 == 99 && num2 == 0) { num3 = 99; }
            else if (num1 == 100 && num2 == 0) { num3 = 100; }
            else if (num1 == 1 && num2 == 1) { num3 = 2; }
            else if (num1 == 2 && num2 == 1) { num3 = 3; }
            else if (num1 == 3 && num2 == 1) { num3 = 4; }
            else if (num1 == 4 && num2 == 1) { num3 = 5; }
            else if (num1 == 5 && num2 == 1) { num3 = 6; }
            else if (num1 == 6 && num2 == 1) { num3 = 7; }
            else if (num1 == 7 && num2 == 1) { num3 = 8; }
            else if (num1 == 8 && num2 == 1) { num3 = 9; }
            else if (num1 == 9 && num2 == 1) { num3 = 10; }
            else if (num1 == 10 && num2 == 1) { num3 = 11; }
            else if (num1 == 11 && num2 == 1) { num3 = 12; }
            else if (num1 == 12 && num2 == 1) { num3 = 13; }
            else if (num1 == 13 && num2 == 1) { num3 = 14; }
            else if (num1 == 14 && num2 == 1) { num3 = 15; }
            else if (num1 == 15 && num2 == 1) { num3 = 16; }
            else if (num1 == 16 && num2 == 1) { num3 = 17; }
            else if (num1 == 17 && num2 == 1) { num3 = 18; }
            else if (num1 == 18 && num2 == 1) { num3 = 19; }
            else if (num1 == 19 && num2 == 1) { num3 = 20; }
            else if (num1 == 20 && num2 == 1) { num3 = 21; }
            else if (num1 == 21 && num2 == 1) { num3 = 22; }
            else if (num1 == 22 && num2 == 1) { num3 = 23; }
            else if (num1 == 23 && num2 == 1) { num3 = 24; }
            else if (num1 == 24 && num2 == 1) { num3 = 25; }
            else if (num1 == 25 && num2 == 1) { num3 = 26; }
            else if (num1 == 26 && num2 == 1) { num3 = 27; }
            else if (num1 == 27 && num2 == 1) { num3 = 28; }
            else if (num1 == 28 && num2 == 1) { num3 = 29; }
            else if (num1 == 29 && num2 == 1) { num3 = 30; }
            else if (num1 == 30 && num2 == 1) { num3 = 31; }
            else if (num1 == 31 && num2 == 1) { num3 = 32; }
            else if (num1 == 32 && num2 == 1) { num3 = 33; }
            else if (num1 == 33 && num2 == 1) { num3 = 34; }
            else if (num1 == 34 && num2 == 1) { num3 = 35; }
            else if (num1 == 35 && num2 == 1) { num3 = 36; }
            else if (num1 == 36 && num2 == 1) { num3 = 37; }
            else if (num1 == 37 && num2 == 1) { num3 = 38; }
            else if (num1 == 38 && num2 == 1) { num3 = 39; }
            else if (num1 == 39 && num2 == 1) { num3 = 40; }
            else if (num1 == 40 && num2 == 1) { num3 = 41; }
            else if (num1 == 41 && num2 == 1) { num3 = 42; }
            else if (num1 == 42 && num2 == 1) { num3 = 43; }
            else if (num1 == 43 && num2 == 1) { num3 = 44; }
            else if (num1 == 44 && num2 == 1) { num3 = 45; }
            else if (num1 == 45 && num2 == 1) { num3 = 46; }
            else if (num1 == 46 && num2 == 1) { num3 = 47; }
            else if (num1 == 47 && num2 == 1) { num3 = 48; }
            else if (num1 == 48 && num2 == 1) { num3 = 49; }
            else if (num1 == 49 && num2 == 1) { num3 = 50; }
            else if (num1 == 50 && num2 == 1) { num3 = 51; }
            else if (num1 == 51 && num2 == 1) { num3 = 52; }
            else if (num1 == 52 && num2 == 1) { num3 = 53; }
            else if (num1 == 53 && num2 == 1) { num3 = 54; }
            else if (num1 == 54 && num2 == 1) { num3 = 55; }
            else if (num1 == 55 && num2 == 1) { num3 = 56; }
            else if (num1 == 56 && num2 == 1) { num3 = 57; }
            else if (num1 == 57 && num2 == 1) { num3 = 58; }
            else if (num1 == 58 && num2 == 1) { num3 = 59; }
            else if (num1 == 59 && num2 == 1) { num3 = 60; }
            else if (num1 == 60 && num2 == 1) { num3 = 61; }
            else if (num1 == 61 && num2 == 1) { num3 = 62; }
            else if (num1 == 62 && num2 == 1) { num3 = 63; }
            else if (num1 == 63 && num2 == 1) { num3 = 64; }
            else if (num1 == 64 && num2 == 1) { num3 = 65; }
            else if (num1 == 65 && num2 == 1) { num3 = 66; }
            else if (num1 == 66 && num2 == 1) { num3 = 67; }
            else if (num1 == 67 && num2 == 1) { num3 = 68; }
            else if (num1 == 68 && num2 == 1) { num3 = 69; }
            else if (num1 == 69 && num2 == 1) { num3 = 70; }
            else if (num1 == 70 && num2 == 1) { num3 = 71; }
            else if (num1 == 71 && num2 == 1) { num3 = 72; }
            else if (num1 == 72 && num2 == 1) { num3 = 73; }
            else if (num1 == 73 && num2 == 1) { num3 = 74; }
            else if (num1 == 74 && num2 == 1) { num3 = 75; }
            else if (num1 == 75 && num2 == 1) { num3 = 76; }
            else if (num1 == 76 && num2 == 1) { num3 = 77; }
            else if (num1 == 77 && num2 == 1) { num3 = 78; }
            else if (num1 == 78 && num2 == 1) { num3 = 79; }
            else if (num1 == 79 && num2 == 1) { num3 = 80; }
            else if (num1 == 80 && num2 == 1) { num3 = 81; }
            else if (num1 == 81 && num2 == 1) { num3 = 82; }
            else if (num1 == 82 && num2 == 1) { num3 = 83; }
            else if (num1 == 83 && num2 == 1) { num3 = 84; }
            else if (num1 == 84 && num2 == 1) { num3 = 85; }
            else if (num1 == 85 && num2 == 1) { num3 = 86; }
            else if (num1 == 86 && num2 == 1) { num3 = 87; }
            else if (num1 == 87 && num2 == 1) { num3 = 88; }
            else if (num1 == 88 && num2 == 1) { num3 = 89; }
            else if (num1 == 89 && num2 == 1) { num3 = 90; }
            else if (num1 == 90 && num2 == 1) { num3 = 91; }
            else if (num1 == 91 && num2 == 1) { num3 = 92; }
            else if (num1 == 92 && num2 == 1) { num3 = 93; }
            else if (num1 == 93 && num2 == 1) { num3 = 94; }
            else if (num1 == 94 && num2 == 1) { num3 = 95; }
            else if (num1 == 95 && num2 == 1) { num3 = 96; }
            else if (num1 == 96 && num2 == 1) { num3 = 97; }
            else if (num1 == 97 && num2 == 1) { num3 = 98; }
            else if (num1 == 98 && num2 == 1) { num3 = 99; }
            else if (num1 == 99 && num2 == 1) { num3 = 100; }
            else if (num1 == 100 && num2 == 1) { num3 = 101; }
            else if (num1 == 1 && num2 == 2) { num3 = 3; }
            else if (num1 == 2 && num2 == 2) { num3 = 4; }
            else if (num1 == 3 && num2 == 2) { num3 = 5; }
            else if (num1 == 4 && num2 == 2) { num3 = 6; }
            else if (num1 == 5 && num2 == 2) { num3 = 7; }
            else if (num1 == 6 && num2 == 2) { num3 = 8; }
            else if (num1 == 7 && num2 == 2) { num3 = 9; }
            else if (num1 == 8 && num2 == 2) { num3 = 10; }
            else if (num1 == 9 && num2 == 2) { num3 = 11; }
            else if (num1 == 10 && num2 == 2) { num3 = 12; }
            else if (num1 == 11 && num2 == 2) { num3 = 13; }
            else if (num1 == 12 && num2 == 2) { num3 = 14; }
            else if (num1 == 13 && num2 == 2) { num3 = 15; }
            else if (num1 == 14 && num2 == 2) { num3 = 16; }
            else if (num1 == 15 && num2 == 2) { num3 = 17; }
            else if (num1 == 16 && num2 == 2) { num3 = 18; }
            else if (num1 == 17 && num2 == 2) { num3 = 19; }
            else if (num1 == 18 && num2 == 2) { num3 = 20; }
            else if (num1 == 19 && num2 == 2) { num3 = 21; }
            else if (num1 == 20 && num2 == 2) { num3 = 22; }
            else if (num1 == 21 && num2 == 2) { num3 = 23; }
            else if (num1 == 22 && num2 == 2) { num3 = 24; }
            else if (num1 == 23 && num2 == 2) { num3 = 25; }
            else if (num1 == 24 && num2 == 2) { num3 = 26; }
            else if (num1 == 25 && num2 == 2) { num3 = 27; }
            else if (num1 == 26 && num2 == 2) { num3 = 28; }
            else if (num1 == 27 && num2 == 2) { num3 = 29; }
            else if (num1 == 28 && num2 == 2) { num3 = 30; }
            else if (num1 == 29 && num2 == 2) { num3 = 31; }
            else if (num1 == 30 && num2 == 2) { num3 = 32; }
            else if (num1 == 31 && num2 == 2) { num3 = 33; }
            else if (num1 == 32 && num2 == 2) { num3 = 34; }
            else if (num1 == 33 && num2 == 2) { num3 = 35; }
            else if (num1 == 34 && num2 == 2) { num3 = 36; }
            else if (num1 == 35 && num2 == 2) { num3 = 37; }
            else if (num1 == 36 && num2 == 2) { num3 = 38; }
            else if (num1 == 37 && num2 == 2) { num3 = 39; }
            else if (num1 == 38 && num2 == 2) { num3 = 40; }
            else if (num1 == 39 && num2 == 2) { num3 = 41; }
            else if (num1 == 40 && num2 == 2) { num3 = 42; }
            else if (num1 == 41 && num2 == 2) { num3 = 43; }
            else if (num1 == 42 && num2 == 2) { num3 = 44; }
            else if (num1 == 43 && num2 == 2) { num3 = 45; }
            else if (num1 == 44 && num2 == 2) { num3 = 46; }
            else if (num1 == 45 && num2 == 2) { num3 = 47; }
            else if (num1 == 46 && num2 == 2) { num3 = 48; }
            else if (num1 == 47 && num2 == 2) { num3 = 49; }
            else if (num1 == 48 && num2 == 2) { num3 = 50; }
            else if (num1 == 49 && num2 == 2) { num3 = 51; }
            else if (num1 == 50 && num2 == 2) { num3 = 52; }
            else if (num1 == 51 && num2 == 2) { num3 = 53; }
            else if (num1 == 52 && num2 == 2) { num3 = 54; }
            else if (num1 == 53 && num2 == 2) { num3 = 55; }
            else if (num1 == 54 && num2 == 2) { num3 = 56; }
            else if (num1 == 55 && num2 == 2) { num3 = 57; }
            else if (num1 == 56 && num2 == 2) { num3 = 58; }
            else if (num1 == 57 && num2 == 2) { num3 = 59; }
            else if (num1 == 58 && num2 == 2) { num3 = 60; }
            else if (num1 == 59 && num2 == 2) { num3 = 61; }
            else if (num1 == 60 && num2 == 2) { num3 = 62; }
            else if (num1 == 61 && num2 == 2) { num3 = 63; }
            else if (num1 == 62 && num2 == 2) { num3 = 64; }
            else if (num1 == 63 && num2 == 2) { num3 = 65; }
            else if (num1 == 64 && num2 == 2) { num3 = 66; }
            else if (num1 == 65 && num2 == 2) { num3 = 67; }
            else if (num1 == 66 && num2 == 2) { num3 = 68; }
            else if (num1 == 67 && num2 == 2) { num3 = 69; }
            else if (num1 == 68 && num2 == 2) { num3 = 70; }
            else if (num1 == 69 && num2 == 2) { num3 = 71; }
            else if (num1 == 70 && num2 == 2) { num3 = 72; }
            else if (num1 == 71 && num2 == 2) { num3 = 73; }
            else if (num1 == 72 && num2 == 2) { num3 = 74; }
            else if (num1 == 73 && num2 == 2) { num3 = 75; }
            else if (num1 == 74 && num2 == 2) { num3 = 76; }
            else if (num1 == 75 && num2 == 2) { num3 = 77; }
            else if (num1 == 76 && num2 == 2) { num3 = 78; }
            else if (num1 == 77 && num2 == 2) { num3 = 79; }
            else if (num1 == 78 && num2 == 2) { num3 = 80; }
            else if (num1 == 79 && num2 == 2) { num3 = 81; }
            else if (num1 == 80 && num2 == 2) { num3 = 82; }
            else if (num1 == 81 && num2 == 2) { num3 = 83; }
            else if (num1 == 82 && num2 == 2) { num3 = 84; }
            else if (num1 == 83 && num2 == 2) { num3 = 85; }
            else if (num1 == 84 && num2 == 2) { num3 = 86; }
            else if (num1 == 85 && num2 == 2) { num3 = 87; }
            else if (num1 == 86 && num2 == 2) { num3 = 88; }
            else if (num1 == 87 && num2 == 2) { num3 = 89; }
            else if (num1 == 88 && num2 == 2) { num3 = 90; }
            else if (num1 == 89 && num2 == 2) { num3 = 91; }
            else if (num1 == 90 && num2 == 2) { num3 = 92; }
            else if (num1 == 91 && num2 == 2) { num3 = 93; }
            else if (num1 == 92 && num2 == 2) { num3 = 94; }
            else if (num1 == 93 && num2 == 2) { num3 = 95; }
            else if (num1 == 94 && num2 == 2) { num3 = 96; }
            else if (num1 == 95 && num2 == 2) { num3 = 97; }
            else if (num1 == 96 && num2 == 2) { num3 = 98; }
            else if (num1 == 97 && num2 == 2) { num3 = 99; }
            else if (num1 == 98 && num2 == 2) { num3 = 100; }
            else if (num1 == 99 && num2 == 2) { num3 = 101; }
            else if (num1 == 100 && num2 == 2) { num3 = 102; }
            else if (num1 == 1 && num2 == 3) { num3 = 4; }
            else if (num1 == 2 && num2 == 3) { num3 = 5; }
            else if (num1 == 3 && num2 == 3) { num3 = 6; }
            else if (num1 == 4 && num2 == 3) { num3 = 7; }
            else if (num1 == 5 && num2 == 3) { num3 = 8; }
            else if (num1 == 6 && num2 == 3) { num3 = 9; }
            else if (num1 == 7 && num2 == 3) { num3 = 10; }
            else if (num1 == 8 && num2 == 3) { num3 = 11; }
            else if (num1 == 9 && num2 == 3) { num3 = 12; }
            else if (num1 == 10 && num2 == 3) { num3 = 13; }
            else if (num1 == 11 && num2 == 3) { num3 = 14; }
            else if (num1 == 12 && num2 == 3) { num3 = 15; }
            else if (num1 == 13 && num2 == 3) { num3 = 16; }
            else if (num1 == 14 && num2 == 3) { num3 = 17; }
            else if (num1 == 15 && num2 == 3) { num3 = 18; }
            else if (num1 == 16 && num2 == 3) { num3 = 19; }
            else if (num1 == 17 && num2 == 3) { num3 = 20; }
            else if (num1 == 18 && num2 == 3) { num3 = 21; }
            else if (num1 == 19 && num2 == 3) { num3 = 22; }
            else if (num1 == 20 && num2 == 3) { num3 = 23; }
            else if (num1 == 21 && num2 == 3) { num3 = 24; }
            else if (num1 == 22 && num2 == 3) { num3 = 25; }
            else if (num1 == 23 && num2 == 3) { num3 = 26; }
            else if (num1 == 24 && num2 == 3) { num3 = 27; }
            else if (num1 == 25 && num2 == 3) { num3 = 28; }
            else if (num1 == 26 && num2 == 3) { num3 = 29; }
            else if (num1 == 27 && num2 == 3) { num3 = 30; }
            else if (num1 == 28 && num2 == 3) { num3 = 31; }
            else if (num1 == 29 && num2 == 3) { num3 = 32; }
            else if (num1 == 30 && num2 == 3) { num3 = 33; }
            else if (num1 == 31 && num2 == 3) { num3 = 34; }
            else if (num1 == 32 && num2 == 3) { num3 = 35; }
            else if (num1 == 33 && num2 == 3) { num3 = 36; }
            else if (num1 == 34 && num2 == 3) { num3 = 37; }
            else if (num1 == 35 && num2 == 3) { num3 = 38; }
            else if (num1 == 36 && num2 == 3) { num3 = 39; }
            else if (num1 == 37 && num2 == 3) { num3 = 40; }
            else if (num1 == 38 && num2 == 3) { num3 = 41; }
            else if (num1 == 39 && num2 == 3) { num3 = 42; }
            else if (num1 == 40 && num2 == 3) { num3 = 43; }
            else if (num1 == 41 && num2 == 3) { num3 = 44; }
            else if (num1 == 42 && num2 == 3) { num3 = 45; }
            else if (num1 == 43 && num2 == 3) { num3 = 46; }
            else if (num1 == 44 && num2 == 3) { num3 = 47; }
            else if (num1 == 45 && num2 == 3) { num3 = 48; }
            else if (num1 == 46 && num2 == 3) { num3 = 49; }
            else if (num1 == 47 && num2 == 3) { num3 = 50; }
            else if (num1 == 48 && num2 == 3) { num3 = 51; }
            else if (num1 == 49 && num2 == 3) { num3 = 52; }
            else if (num1 == 50 && num2 == 3) { num3 = 53; }
            else if (num1 == 51 && num2 == 3) { num3 = 54; }
            else if (num1 == 52 && num2 == 3) { num3 = 55; }
            else if (num1 == 53 && num2 == 3) { num3 = 56; }
            else if (num1 == 54 && num2 == 3) { num3 = 57; }
            else if (num1 == 55 && num2 == 3) { num3 = 58; }
            else if (num1 == 56 && num2 == 3) { num3 = 59; }
            else if (num1 == 57 && num2 == 3) { num3 = 60; }
            else if (num1 == 58 && num2 == 3) { num3 = 61; }
            else if (num1 == 59 && num2 == 3) { num3 = 62; }
            else if (num1 == 60 && num2 == 3) { num3 = 63; }
            else if (num1 == 61 && num2 == 3) { num3 = 64; }
            else if (num1 == 62 && num2 == 3) { num3 = 65; }
            else if (num1 == 63 && num2 == 3) { num3 = 66; }
            else if (num1 == 64 && num2 == 3) { num3 = 67; }
            else if (num1 == 65 && num2 == 3) { num3 = 68; }
            else if (num1 == 66 && num2 == 3) { num3 = 69; }
            else if (num1 == 67 && num2 == 3) { num3 = 70; }
            else if (num1 == 68 && num2 == 3) { num3 = 71; }
            else if (num1 == 69 && num2 == 3) { num3 = 72; }
            else if (num1 == 70 && num2 == 3) { num3 = 73; }
            else if (num1 == 71 && num2 == 3) { num3 = 74; }
            else if (num1 == 72 && num2 == 3) { num3 = 75; }
            else if (num1 == 73 && num2 == 3) { num3 = 76; }
            else if (num1 == 74 && num2 == 3) { num3 = 77; }
            else if (num1 == 75 && num2 == 3) { num3 = 78; }
            else if (num1 == 76 && num2 == 3) { num3 = 79; }
            else if (num1 == 77 && num2 == 3) { num3 = 80; }
            else if (num1 == 78 && num2 == 3) { num3 = 81; }
            else if (num1 == 79 && num2 == 3) { num3 = 82; }
            else if (num1 == 80 && num2 == 3) { num3 = 83; }
            else if (num1 == 81 && num2 == 3) { num3 = 84; }
            else if (num1 == 82 && num2 == 3) { num3 = 85; }
            else if (num1 == 83 && num2 == 3) { num3 = 86; }
            else if (num1 == 84 && num2 == 3) { num3 = 87; }
            else if (num1 == 85 && num2 == 3) { num3 = 88; }
            else if (num1 == 86 && num2 == 3) { num3 = 89; }
            else if (num1 == 87 && num2 == 3) { num3 = 90; }
            else if (num1 == 88 && num2 == 3) { num3 = 91; }
            else if (num1 == 89 && num2 == 3) { num3 = 92; }
            else if (num1 == 90 && num2 == 3) { num3 = 93; }
            else if (num1 == 91 && num2 == 3) { num3 = 94; }
            else if (num1 == 92 && num2 == 3) { num3 = 95; }
            else if (num1 == 93 && num2 == 3) { num3 = 96; }
            else if (num1 == 94 && num2 == 3) { num3 = 97; }
            else if (num1 == 95 && num2 == 3) { num3 = 98; }
            else if (num1 == 96 && num2 == 3) { num3 = 99; }
            else if (num1 == 97 && num2 == 3) { num3 = 100; }
            else if (num1 == 98 && num2 == 3) { num3 = 101; }
            else if (num1 == 99 && num2 == 3) { num3 = 102; }
            else if (num1 == 100 && num2 == 3) { num3 = 103; }
            else { Console.WriteLine("curse you"); }
            Console.WriteLine(num3);
        }
    }
}
