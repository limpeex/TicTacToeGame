namespace TicTacToeGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            xoxOyunu();
        }
        static void renkAyari(ConsoleColor color, char[,,] tablo, int i, int j)
        {
            Console.ForegroundColor = color;
            Console.Write("|");
            Console.ResetColor();
            Console.Write(tablo[i, j, 0]);
            Console.ForegroundColor = color;
            Console.Write("| ");
            Console.ResetColor();
        }
        static bool secimler(char[,,] tablo, char oynayan, string tus)
        {
            return Identify(tablo, oynayan, tus);


        }

        static bool Identify(char[,,] ch, char oynayan, string tus)
        {
            bool bitti = false;
            bool islemYapildi = false;
            try
            {
                while (!islemYapildi)
                {
                    Console.WriteLine(oynayan + " oyuncusu, lütfen 1-9 arasında bir sayı giriniz...");
                    int sayisecimi = Convert.ToInt32(Console.ReadLine());
                    switch (sayisecimi)
                    {
                        case 1: if (ch[0, 0, 0] == ' ') { ch[0, 0, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 2: if (ch[0, 1, 0] == ' ') { ch[0, 1, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 3: if (ch[0, 2, 0] == ' ') { ch[0, 2, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 4: if (ch[1, 0, 0] == ' ') { ch[1, 0, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 5: if (ch[1, 1, 0] == ' ') { ch[1, 1, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 6: if (ch[1, 2, 0] == ' ') { ch[1, 2, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 7: if (ch[2, 0, 0] == ' ') { ch[2, 0, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 8: if (ch[2, 1, 0] == ' ') { ch[2, 1, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        case 9: if (ch[2, 2, 0] == ' ') { ch[2, 2, 0] = oynayan; Console.WriteLine("Hamle yapıldı..."); tabloGoruntule(ch, tus); islemYapildi = true; if (kazandiMi(oynayan, ch)) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine(oynayan + " Oyuncusu oyunu kazandı !!!"); Console.ResetColor(); bitti = true; } } else { Console.WriteLine("Bu index boş değil..."); break; } break;
                        default: Console.WriteLine("Lütfen 1-9 arasında bir sayı giriniz..."); break;
                    }
                }
            }
            catch (FormatException e)
            {
                Console.WriteLine("Rakam dışında bir format kullandınız...");
                bitti = true;
            }
            {

            }

            return bitti;
        }
        static void tabloGoruntule(char[,,] tablo, string tus)
        {
            if (tus == "y")
            {

                Console.WriteLine("Tablo oluşturuluyor...");
                Console.WriteLine("---------------------");
                for (int i = 0; i < tablo.GetLength(0); i++)
                {
                    int color = 0;
                    for (int j = 0; j < tablo.GetLength(1); j++)
                    {
                        switch (color)
                        {
                            case 0: renkAyari(ConsoleColor.Cyan, tablo, i, j); break;
                            case 1: renkAyari(ConsoleColor.Magenta, tablo, i, j); break;
                            case 2: renkAyari(ConsoleColor.Green, tablo, i, j); break;
                        }
                        color++;
                    }
                    Console.WriteLine("");
                }
                Console.WriteLine("---------------------");
            }


        }

        static string kazananiDondur(string kazanan)
        {
            return kazanan;
        }
        static void xoxOyunu()
        {
            int hamle = 1;

            char[,,] tablo = new char[,,] {   {{ ' '}  ,  {' '}  ,  { ' '}},
                                              {{ ' '}  ,  {' '}  ,  { ' '}},
                                              {{ ' '}  ,  {' '}  ,  { ' '}}};

            //tablo.getLength(0);

            // 0, 1, 2
            // 0, 1, 2
            try
            {
                Console.WriteLine("Oyuna hoşgeldiniz... Lütfen oyuna başlamak için 'y' tuşuna basınız...");
                string tus = Console.ReadLine()!;
                bool tableOneTimeShow = false;
                if (tus == "y")
                {
                    while (true)
                    {
                        if (tableOneTimeShow == false)
                        {
                            tabloGoruntule(tablo, tus);
                            tableOneTimeShow = true;
                        }


                        if (hamle <= 9 && !(secimler(tablo, 'X', tus)))
                        {
                            hamle++;

                            if (hamle <= 9 && !(secimler(tablo, 'Y', tus)))
                            {
                                hamle++;
                            }
                            else
                            {
                                if (!(hamle <= 9))
                                {
                                    Console.WriteLine("Yarışma tamamlandı... Kazanan yok!");
                                    Console.ReadLine();
                                    break;
                                }
                                else
                                {
                                    break;
                                }

                            }
                        }
                        else
                        {
                            if (!(hamle <= 9))
                            {
                                Console.WriteLine("Yarışma tamamlandı... Kazanan yok!");
                                Console.ReadLine();
                                break;
                            }
                            else
                            {
                                break;
                            }

                        }
                        {
                        }

                    }
                }

            }
            catch (FormatException e)
            {
                Console.WriteLine("Rakam dışında bir format kullandınız...");
            }

        }

        static bool kazandiMi(char oynayan, char[,,] tablo)
        {
            if (// Çaprazlar
        (tablo[0, 0, 0] == oynayan && tablo[1, 1, 0] == oynayan && tablo[2, 2, 0] == oynayan) ||
        (tablo[2, 0, 0] == oynayan && tablo[1, 1, 0] == oynayan && tablo[0, 2, 0] == oynayan) ||

        // Satırlar
        (tablo[0, 0, 0] == oynayan && tablo[0, 1, 0] == oynayan && tablo[0, 2, 0] == oynayan) ||
        (tablo[1, 0, 0] == oynayan && tablo[1, 1, 0] == oynayan && tablo[1, 2, 0] == oynayan) ||
        (tablo[2, 0, 0] == oynayan && tablo[2, 1, 0] == oynayan && tablo[2, 2, 0] == oynayan) ||

        // Sütunlar
        (tablo[0, 0, 0] == oynayan && tablo[1, 0, 0] == oynayan && tablo[2, 0, 0] == oynayan) ||
        (tablo[0, 1, 0] == oynayan && tablo[1, 1, 0] == oynayan && tablo[2, 1, 0] == oynayan) ||
        (tablo[0, 2, 0] == oynayan && tablo[1, 2, 0] == oynayan && tablo[2, 2, 0] == oynayan))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
