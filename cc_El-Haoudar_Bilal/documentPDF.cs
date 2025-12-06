using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cc_El_Haoudar_Bilal
{
    public class documentPDF : Document
    {
        public int taille_en_mo { get; set; }
        public documentPDF(Guid id, string titre, string auteur, int annee, int taille_en_mo) : base(id, titre, auteur, annee)
        {
            this.taille_en_mo = taille_en_mo;
        }

        public override void afficher_details()
        {
            Console.WriteLine($"{titre} - {auteur} - {annee} - {taille_en_mo}");
        }
    }

}
