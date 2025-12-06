using System;

namespace cc_El_Haoudar_Bilal
{
    class Program
    {
        static void Main(string[] args)
        {
            bibliotheque biblio = new bibliotheque();
            biblio.Charger("bibliothèque_sauvegarde.txt");
            bool continuer = true;

            while (continuer)
            {
                Console.WriteLine("1.ajouter un livre");
                Console.WriteLine("2.ajouter un magazine");
                Console.WriteLine("3.afficher tout");
                Console.WriteLine("4.rechercher");
                Console.WriteLine("5.supprimer");
                Console.WriteLine("6.sauvegarder");
                Console.WriteLine("7.charger");
                Console.WriteLine("8.quitter");
                Console.Write("votre choix : ");

                string choix = Console.ReadLine();

                try
                {
                    switch (choix)
                    {
                        case "1":
                            Console.Write("titre : "); string t1 = Console.ReadLine();
                            Console.Write("auteur : "); string a1 = Console.ReadLine();
                            Console.Write("annee : "); int an1 = int.Parse(Console.ReadLine());
                            Console.Write("pages : "); int pg = int.Parse(Console.ReadLine());
                            biblio.ajouter_document(new Livre(Guid.NewGuid(), t1, a1, an1, pg));
                            break;

                        case "2":
                            Console.Write("titre : "); string t2 = Console.ReadLine();
                            Console.Write("auteur : "); string a2 = Console.ReadLine();
                            Console.Write("annee : "); int an2 = int.Parse(Console.ReadLine());
                            Console.Write("numero : "); int num = int.Parse(Console.ReadLine());
                            biblio.ajouter_document(new Magazine(Guid.NewGuid(), t2, a2, an2, num));
                            break;

                        case "3":
                            biblio.AfficherTous();
                            break;

                        case "4":
                            Console.Write("mot cle : ");
                            biblio.Rechercher(Console.ReadLine());
                            break;

                        case "5":
                            Console.Write("entrez ID : ");
                            string idStr = Console.ReadLine();
                            biblio.SupprimerDocument(Guid.Parse(idStr));
                            break;

                        case "6":
                            biblio.Sauvegarder("bibliotheque_sauvegarde.txt");
                            break;

                        case "7":
                            biblio.Charger("bibliotheque_sauvegarde.txt");
                            break;

                        case "8":
                            continuer = false;
                            break;

                        default:
                            Console.WriteLine("Choix invalide.");
                            break;
                    }
                }
                catch (documentNonTrouveException ex)
                {
                    Console.WriteLine("erreur metier : " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("erreur generale : " + ex.Message);
                }
            }
        }
    }
}