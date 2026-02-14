using parc_informatique.Modèle;

namespace parc_informatique.Data
{
    public static class OrdinateurData
    {
        public static List<Ordinateur> Ordinateurs = new List<Ordinateur>
        {
            new Ordinateur { id = 1, marque = "HP", ramGo = 8, processeur = "Intel i5" },
            new Ordinateur { id = 2, marque = "Dell", ramGo = 16, processeur = "Intel i7" },
            new Ordinateur { id = 3, marque = "Lenovo", ramGo = 4, processeur = "Ryzen 3" }
        };
    }
}
