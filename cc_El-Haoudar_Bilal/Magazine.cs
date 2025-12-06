using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cc_El_Haoudar_Bilal
{
    public class Magazine : Document
    {
        public int numero { get; set; }
        public Magazine(Guid id, string titre, string auteur, int annee, int numero) : base(id, titre, auteur, annee)
        {
            this.numero = numero;
        }

        public override void afficher_details()
        {
            Console.WriteLine($"{titre} - {numero} - {auteur} - {annee}");
        }
    }

}
