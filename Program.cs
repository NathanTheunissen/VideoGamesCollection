namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] JVNames = { "Elden Ring", "Undertale", "Cuphead", "Terraria", "P5" };
        int[] TempsPassé = { 300, 50, 80, 780, 120 };
        for (int i = 0; i < JVNames.Length; i++)
        {
            Console.WriteLine(JVNames[i] + " - " + TempsPassé[i].ToString() + "h");
        }
    }
}