using Microsoft.AspNetCore.Mvc;
using parc_informatique.Data;
using parc_informatique.Modèle;

namespace parc_informatique.Controllers
{
    public class OrdinateurControlleur : Controller
    {
        public List<Ordinateur> GetAll()
        {
            return OrdinateurData.Ordinateurs;
        }

        // Afficher un ordinateur par id
        [HttpGet("{id}")]
        public Ordinateur GetById(int id)
        {
            return OrdinateurData.Ordinateurs
                .Find(o => o.id == id);
        }

        // Ajouter un ordinateur
        [HttpPost]
        public void Add(Ordinateur ordinateur)
        {
            ordinateur.id = OrdinateurData.Ordinateurs.Count + 1;
            OrdinateurData.Ordinateurs.Add(ordinateur);
        }

        //Ordinateurs ayant plus de 8Go de RAM
        [HttpGet("ram8")]
        public List<Ordinateur> GetRamPlus8()
        {
            return OrdinateurData.Ordinateurs
                .FindAll(o => o.ramGo > 8);
        }
    }
}
