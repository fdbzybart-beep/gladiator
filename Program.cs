
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

internal class Program
{
    static void Main(string[] args)
    {
        Random random = new Random();
        string filNamn = "gladiator_stats.json";

        SpelStatistik statistik = LaddaStatistik(filNamn);

        bool körProgram = true;
        while (körProgram)
        {
            Console.Clear();
            Console.WriteLine("==== GLADIATORARENAN ====");
            Console.WriteLine("1) Spela");
            Console.WriteLine("2) Prestationer & Statistik");
            Console.WriteLine("3) Avsluta");
            Console.WriteLine("\nSkriv ditt val:");

            string menyVal = Console.ReadLine();

            if (menyVal == "1")
            {
                StartaSpel(statistik, random, filNamn);
            }
            else if (menyVal == "2")
            {
                VisaPrestationer(statistik);
            }
            else if (menyVal == "3")
            {
                körProgram = false;
            }
        }
    }

    static void StartaSpel(SpelStatistik statistik, Random random, string filNamn)
    {
        bool börjaomspelet = true;
        int matcherVunnaDennaOmgång = 0;

        while (börjaomspelet)
        {
            börjaomspelet = false;
            Console.Clear();
            bool nymotståndare = true;

            Dictionary<string, Gladiator> karaktärer = new Dictionary<string, Gladiator>(StringComparer.OrdinalIgnoreCase)
            {
                {
                    "Julius", new Gladiator("Julius", 12, new Dictionary<string, Attack>
                    {
                        { "Spark", new Attack(2, 100) },
                        { "Tungt slag", new Attack(5, 50) },
                        { "Blockera", new Attack(-2, 100) }
                    })
                },
                {
                    "Aurelia", new Gladiator("Aurelia", 10, new Dictionary<string, Attack>
                    {
                        { "Snabbt hugg", new Attack(3, 90) },
                        { "Spjutkast", new Attack(6, 45) },
                        { "Blockera", new Attack(-2, 100) }
                    })
                },
                {
                    "Spartacus", new Gladiator("Spartacus", 15, new Dictionary<string, Attack>
                    {
                        { "Sköldstöt", new Attack(2, 100) },
                        { "Stark sköldstöt", new Attack(5, 45) },
                        { "Blockera", new Attack(-3, 100) }
                    })
                }
            };

            Gladiator spelare = VäljKaraktär(karaktärer);

            while (nymotståndare)
            {
                nymotståndare = false;

                Dictionary<string, Gladiator> motståndare = new Dictionary<string, Gladiator>
                {
                    {
                        "Maximus", new Gladiator("Maximus", 11, new Dictionary<string, Attack>
                        {
                            { "Spark", new Attack(2, 95) },
                            { "Slag", new Attack(4, 55) }
                        })
                    },
                    {
                        "Crixus", new Gladiator("Crixus", 14, new Dictionary<string, Attack>
                        {
                            { "Yxhugg", new Attack(3, 75) },
                            { "Krossande slag", new Attack(5, 45) }
                        })
                    },
                    {
                        "Commodus", new Gladiator("Commodus", 10, new Dictionary<string, Attack>
                        {
                            { "Pil", new Attack(2, 95) },
                            { "Hugg", new Attack(5, 50) }
                        })
                    }
                };

                List<string> motståndarNamn = new List<string>(motståndare.Keys);
                string slumpadNyckel = motståndarNamn[random.Next(motståndarNamn.Count)];
                Gladiator fiende = motståndare[slumpadNyckel];

                int playerhealth = spelare.MaxHp;
                int enemyhealth = fiende.MaxHp;
                int aktivBlock = 0;
                bool playerturn = true;

                Console.Clear();
                Console.WriteLine($"Du spelar som {spelare.Namn} ({playerhealth} HP) och möter {fiende.Namn} ({enemyhealth} HP)!");
                Console.WriteLine("Tryck valfri knapp för att starta striden...");
                Console.ReadKey(true);
                Console.Clear();

                while (enemyhealth > 0 && playerhealth > 0)
                {
                    if (playerturn)
                    {
                        PlayerTurn(spelare, fiende, playerhealth, ref enemyhealth, ref aktivBlock, random);
                        playerturn = false;
                    }
                    else
                    {
                        playerhealth = EnemyTurn(fiende, playerhealth, ref aktivBlock, random);
                        playerturn = true;
                    }
                }

                if (playerhealth <= 0)
                {
                    Console.WriteLine($"{fiende.Namn} besegrade dig. Du förlorade...");
                    Console.WriteLine($"Du vann {matcherVunnaDennaOmgång} matcher denna runda.");
                    Console.WriteLine("\n1) Börja om  2) Tillbaka till huvudmenyn");
                    int svar = LäsSiffra();

                    if (svar == 1)
                    {
                        börjaomspelet = true;
                        matcherVunnaDennaOmgång = 0;
                    }
                }
                else
                {
                    matcherVunnaDennaOmgång++;
                    RegistreraVinst(statistik, spelare.Namn, fiende.Namn, filNamn);

                    Console.WriteLine($"Du besegrade {fiende.Namn}! YOU ARE THE WINNER!!!!");
                    Console.WriteLine($"Vinster i rad denna runda: {matcherVunnaDennaOmgång}");
                    Console.WriteLine("\n1) Nästa motståndare  2) Tillbaka till huvudmenyn");
                    int svar = LäsSiffra();

                    if (svar == 1)
                    {
                        nymotståndare = true;
                    }
                }
            }
        }
    }

    static Gladiator VäljKaraktär(Dictionary<string, Gladiator> karaktärer)
    {
        Console.WriteLine("=== VÄLJ DIN GLADIATOR ===\n");

        foreach (var post in karaktärer)
        {
            Gladiator g = post.Value;
            Console.WriteLine($"- {g.Namn} ({g.MaxHp} HP)");
            foreach (var attack in g.Attacker)
            {
                if (attack.Value.Skada < 0)
                {
                    int block = -attack.Value.Skada;
                    Console.WriteLine($" * {attack.Key}: blockerar {block} skada nästa tur ({attack.Value.Träffchans}% träffchans)");
                }
                else
                {
                    Console.WriteLine($" * {attack.Key}: {attack.Value.Skada} skada ({attack.Value.Träffchans}% träffchans)");
                }
            }
            Console.WriteLine();
        }

        while (true)
        {
            Console.WriteLine("Skriv namnet på gladiatorn du vill spela som:");
            string val = Console.ReadLine();

            if (karaktärer.ContainsKey(val))
            {
                return karaktärer[val];
            }

            Console.WriteLine("Ogiltigt namn, försök igen!\n");
        }
    }

    static void PlayerTurn(Gladiator spelare, Gladiator fiende, int playerhealth, ref int enemyhealth, ref int aktivBlock, Random random)
    {
        Console.WriteLine($"Din tur ({spelare.Namn} - {playerhealth}/{spelare.MaxHp} HP):");
        Console.WriteLine("Välj din attack:");

        List<string> attackLista = new List<string>(spelare.Attacker.Keys);
        for (int i = 0; i < attackLista.Count; i++)
        {
            string attackNamn = attackLista[i];
            Attack info = spelare.Attacker[attackNamn];

            if (info.Skada < 0)
            {
                int block = -info.Skada;
                Console.WriteLine($"{i + 1}. {attackNamn} (blockerar {block} skada, {info.Träffchans}% träff)");
            }
            else
            {
                Console.WriteLine($"{i + 1}. {attackNamn} ({info.Skada} damage, {info.Träffchans}% träff)");
            }
        }

        int val = LäsSiffra();
        Console.Clear();

        if (val >= 1 && val <= attackLista.Count)
        {
            string valdAttackNamn = attackLista[val - 1];
            Attack valdAttack = spelare.Attacker[valdAttackNamn];

            int chans = random.Next(1, 101);
            if (chans <= valdAttack.Träffchans)
            {
                if (valdAttack.Skada < 0)
                {
                    aktivBlock = -valdAttack.Skada;
                    Console.WriteLine($"Du höjer din sköld! Nästa attack från {fiende.Namn} minskas med {aktivBlock} skada.");
                }
                else
                {
                    enemyhealth -= valdAttack.Skada;
                    if (enemyhealth < 0)
                    {
                        enemyhealth = 0;
                    }
                    Console.WriteLine($"Du träffade {fiende.Namn} med {valdAttackNamn} för {valdAttack.Skada} skada!");
                }
            }
            else
            {
                Console.WriteLine($"Du försökte använda {valdAttackNamn}, men missade!");
            }
        }
        else
        {
            Console.WriteLine("Ogiltigt val, du missar din tur!");
        }

        Console.WriteLine($"{fiende.Namn} har {enemyhealth} hp kvar\nTryck för att fortsätta");
        Console.ReadKey(true);
        Console.Clear();
    }

    static int EnemyTurn(Gladiator fiende, int playerhealth, ref int aktivBlock, Random random)
    {
        List<string> attackLista = new List<string>(fiende.Attacker.Keys);
        string valdAttackNamn = attackLista[random.Next(attackLista.Count)];
        Attack valdAttack = fiende.Attacker[valdAttackNamn];

        int chans = random.Next(1, 101);
        if (chans <= valdAttack.Träffchans)
        {
            int slutligSkada = valdAttack.Skada - aktivBlock;
            if (slutligSkada < 0)
            {
                slutligSkada = 0;
            }

            if (aktivBlock > 0)
            {
                Console.WriteLine($"{fiende.Namn} attackerar med {valdAttackNamn} ({valdAttack.Skada} skada), men du blockerar {aktivBlock}!");
                Console.WriteLine($"Du tar {slutligSkada} skada!");
            }
            else
            {
                Console.WriteLine($"{fiende.Namn} träffade dig med {valdAttackNamn} för {slutligSkada} skada!");
            }

            playerhealth -= slutligSkada;
            if (playerhealth < 0)
            {
                playerhealth = 0;
            }
        }
        else
        {
            Console.WriteLine($"{fiende.Namn} försökte använda {valdAttackNamn}, men missade!");
        }

        aktivBlock = 0;

        Console.WriteLine($"Du har {playerhealth} hp kvar\nTryck för att fortsätta");
        Console.ReadKey(true);
        Console.Clear();
        return playerhealth;
    }

    static int LäsSiffra()
    {
        try
        {
            return int.Parse(Console.ReadLine());
        }
        catch
        {
            return 0;
        }
    }

    // Filhantering och prestationer

    static void RegistreraVinst(SpelStatistik stats, string gladiatorNamn, string fiendeNamn, string filNamn)
    {
        stats.TotalaVinster++;

        if (!stats.VinsterMedGladiator.ContainsKey(gladiatorNamn))
        {
            stats.VinsterMedGladiator[gladiatorNamn] = 0;
        }
        stats.VinsterMedGladiator[gladiatorNamn]++;

        if (!stats.BesegradeMotståndare.ContainsKey(fiendeNamn))
        {
            stats.BesegradeMotståndare[fiendeNamn] = 0;
        }
        stats.BesegradeMotståndare[fiendeNamn]++;

        SparaStatistik(stats, filNamn);
    }

    static void SparaStatistik(SpelStatistik stats, string filNamn)
    {
        var alternativ = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(stats, alternativ);
        File.WriteAllText(filNamn, json);
    }

    static SpelStatistik LaddaStatistik(string filNamn)
    {
        if (File.Exists(filNamn))
        {
            try
            {
                string json = File.ReadAllText(filNamn);
                return JsonSerializer.Deserialize<SpelStatistik>(json);
            }
            catch
            {
                return new SpelStatistik();
            }
        }
        return new SpelStatistik();
    }

    static void VisaPrestationer(SpelStatistik stats)
    {
        Console.Clear();
        Console.WriteLine("=== STATISTIK (SPARAD) ===");
        Console.WriteLine($"Totalt antal vunna matcher: {stats.TotalaVinster}\n");

        Console.WriteLine("Vinster per gladiator:");
        if (stats.VinsterMedGladiator.Count == 0) Console.WriteLine(" - Inga vinster än");
        foreach (var g in stats.VinsterMedGladiator)
        {
            Console.WriteLine($" - {g.Key}: {g.Value} st");
        }

        Console.WriteLine("\nBesegrade motståndare:");
        if (stats.BesegradeMotståndare.Count == 0) Console.WriteLine(" - Inga besegrade än");
        foreach (var m in stats.BesegradeMotståndare)
        {
            Console.WriteLine($" - {m.Key}: {m.Value} st");
        }

        Console.WriteLine("\n=== PRESTATIONER ===");
        SkrivUtPrestation("Första blodet", "Vinn din första match", stats.TotalaVinster >= 1);
        SkrivUtPrestation("Arenans mästare", "Vinn totalt 5 matcher", stats.TotalaVinster >= 5);
        SkrivUtPrestation("Legend", "Vinn totalt 10 matcher", stats.TotalaVinster >= 10);
        SkrivUtPrestation("Allround-kämpe", "Vinn minst en match med Julius, Aurelia och Spartacus", stats.VinsterMedGladiator.Count >= 3);
        SkrivUtPrestation("Gladiatorernas bane", "Besegra Maximus, Crixus och Commodus", stats.BesegradeMotståndare.Count >= 3);

        Console.WriteLine("\nTryck valfri knapp för att gå tillbaka...");
        Console.ReadKey(true);
    }

    static void SkrivUtPrestation(string titel, string beskrivning, bool upplåst)
    {
        string status = upplåst ? "[UPPLÅST]" : "[LÅST]  ";
        Console.WriteLine($"{status} {titel} - {beskrivning}");
    }
}

class SpelStatistik
{
    public int TotalaVinster { get; set; } = 0;
    public Dictionary<string, int> VinsterMedGladiator { get; set; } = new Dictionary<string, int>();
    public Dictionary<string, int> BesegradeMotståndare { get; set; } = new Dictionary<string, int>();
}
class Gladiator
{
    public string Namn;
    public int MaxHp;
    public Dictionary<string, Attack> Attacker;

    public Gladiator(string namn, int maxHp, Dictionary<string, Attack> attacker)
    {
        Namn = namn;
        MaxHp = maxHp;
        Attacker = attacker;
    }
}
class Attack
{
    public int Skada;
    public int Träffchans;

    public Attack(int skada, int träffchans)
    {
        Skada = skada;
        Träffchans = träffchans;
    }
}