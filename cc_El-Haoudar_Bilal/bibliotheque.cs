using System;
using System.Collections.Generic;
using System.IO;

namespace cc_El_Haoudar_Bilal
{
    public class bibliotheque
    {
        private List<Document> documents = new List<Document>();

        public void ajouter_document(Document doc)
        {
            documents.Add(doc);
            Console.WriteLine("Document ajoute avec succes");
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("bibliotheque est vide");
                return;
            }

            Console.WriteLine("\n Liste des Documents");
            foreach (var doc in documents)
            {
                doc.afficher_details();
            }
        }

        public void Rechercher(string motCle)
        {
            Console.WriteLine($"Recherche de: {motCle}");
            bool trouve = false;
            foreach (var doc in documents)
            {
                if (doc.titre.Contains(motCle) || doc.auteur.Contains(motCle))
                {
                    doc.afficher_details();
                    trouve = true;
                }
            }
            if (!trouve) Console.WriteLine("Aucun document");
        }

        public void SupprimerDocument(Guid id)
        {
            Document docATrouver = null;
            foreach (var d in documents)
            {
                if (d.id == id)
                {
                    docATrouver = d;
                    break;
                }
            }

            if (docATrouver == null)
            {
                throw new documentNonTrouveException("Erreur : ID introuvable");
            }
            documents.Remove(docATrouver);
            Console.WriteLine("Document supprime");
        }

        public void Sauvegarder(string chemin)
        {
            using (StreamWriter sw = new StreamWriter(chemin))
            {
                foreach (var doc in documents)
                {
                    string ligne = "";
                    if (doc is Livre l)
                        ligne = $"livre;{l.id};{l.titre};{l.auteur};{l.annee};{l.nombre_page}";
                    else if (doc is Magazine m)
                        ligne = $"magazine;{m.id};{m.titre};{m.auteur};{m.annee};{m.numero}";
                    else if (doc is documentPDF p)
                        ligne = $"pdf;{p.id};{p.titre};{p.auteur};{p.annee};{p.taille_en_mo}";
                    sw.WriteLine(ligne);
                }
            }
            Console.WriteLine("Sauvegarde termine");
        }

        public void Charger(string chemin)
        {
            if (!File.Exists(chemin))
            {
                Console.WriteLine("Fichier introuvable");
                return;
            }

            documents.Clear();
            using (StreamReader sr = new StreamReader(chemin))
            {
                string ligne;
                while ((ligne = sr.ReadLine()) != null)
                {
                    try
                    {
                        string[] parts = ligne.Split(';');
                        string type = parts[0];
                        Guid id = Guid.Parse(parts[1]);
                        string titre = parts[2];
                        string auteur = parts[3];
                        int annee = int.Parse(parts[4]);

                        if (type == "livre")
                        {
                            int pages = int.Parse(parts[5]);
                            documents.Add(new Livre(id, titre, auteur, annee, pages));
                        }
                        else if (type == "magazine")
                        {
                            int num = int.Parse(parts[5]);
                            documents.Add(new Magazine(id, titre, auteur, annee, num));
                        }
                        else if (type == "pdf")
                        {
                            int taille_en_mo = int.Parse(parts[5]);
                            documents.Add(new documentPDF(id, titre, auteur, annee, taille_en_mo));
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Erreur de lecture");
                    }
                }
            }
        }
    }
}