using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cc_El_Haoudar_Bilal
{
    public abstract class Document
    {
        public Guid id { get; set; }
        public string titre { get; set; }
        public string auteur { get; set; }
        public int annee { get; set; }
        
        public Document(Guid id , string titre, string auteur , int annee)
        {
            this.id = id;
            this.titre = titre;
            this.auteur = auteur;
            this.annee = annee;
        }
        public abstract void afficher_details();
    }
}
