using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cc_El_Haoudar_Bilal
{
    public class Livre : Document
    {
        public int nombre_page { get; set; }
        public Livre(Guid id , string titre , string auteur , int annee , int nombre_page):base(id, titre, auteur, annee)
        {
            this.nombre_page = nombre_page;
        }

        public override void afficher_details()
        {
            Console.WriteLine($"{titre} - {auteur} - {annee} - {nombre_page}");
        }
    }
}
