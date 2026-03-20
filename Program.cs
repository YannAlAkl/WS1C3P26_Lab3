
//En console :
//1.Ajoutez un Employee
//o	Doit faire un if pour vérifier qu’un Employee n’est pas déjà nommé ainsi ?
//2.	Ajouter un Customer.
//3.	Supprimer une commande
//o	Faire saisir un # de commande à supprimer
//o	S’il existe;
//	La récupérer
//	Supprimer ses détails
//	Supprimer la commande
//	Afficher le nombre de commande restantes
//4.	Supprimer des commandes
//o	L’usager peut maintenant saisir 10249, 10250, 10255(Inputs à titre d’exemple) pour supprimer plusieurs commandes à la fois.
//5.	L’inflation touche aussi Northwind. Augmentez tous les prix de 10%!


using Microsoft.EntityFrameworkCore;
using WS1C3P26_Lab3.Models;

namespace WS1C3P26_Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using NorthwindContext _context = new NorthwindContext();

            Console.WriteLine("Veuillez choissir une option:");
            Console.WriteLine("1- Ajouter un employé");
            Console.WriteLine("2- Ajouter un client");
            Console.WriteLine("3- Supprimer une commande");
            Console.WriteLine("4- Suprimer des commandes");
            Console.WriteLine("5- Augmenter tous les prix de 10%");

            string choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    AjoutEmployé(_context);
                    break;

                case "2":
                    AjoutClient(_context);
                    break;

                case "3":
                    SupressionCommande(_context);
                    break;

                case "4":
                    SupressionCommandes(_context);
                    break;
                case "5":
                    //Inflation(_context);
                    break;

                    //1.Ajoutez un Employee

                    //o	 faire un if pour vérifier qu’un Employee n’est pas déjà nommé ainsi ?
            }
        }

        private static void AjoutEmployé(NorthwindContext _context)
        {
            Console.WriteLine("Prénom de l'employée");
            var prenom = Console.ReadLine();
            Console.WriteLine("Nom de l'employée");
            var nom = Console.ReadLine();
            Console.WriteLine("Titre de l'employée");
            var titre = Console.ReadLine();
            if (prenom != null && nom != null)
            {

                Employee emp = new Employee();

                emp.FirstName = prenom;
                emp.LastName = nom;
                emp.Title = titre;

                if (!_context.Employees.Any(e => e.FirstName == prenom && e.LastName == nom))
                {
                    _context.Employees.Add(emp);
                    _context.SaveChanges();
                    Console.WriteLine($"Ajout de l'employé {emp} reussi !");
                }

                else
                {
                    Console.WriteLine("Le prénom et le nom existe déjà");
                }

            }

        }
        private static void AjoutClient(NorthwindContext _context)
        {
            Console.WriteLine("L'ID de client:");
            var idClient = Console.ReadLine();
            Console.WriteLine("Nom de la compagnie du client :");
            var nomComp = Console.ReadLine();
            Console.WriteLine("Nom du contact du client :");
            var nomContact = Console.ReadLine();
            if (idClient != null && nomComp != null && nomContact != null)
            {
                if (!_context.Customers.Any(c => c.CustomerId == idClient))
                {
                    Customer customer = new Customer
                    {
                        CustomerId = idClient,
                        CompanyName = nomComp,
                        ContactName = nomContact,
                    };
                    _context.Customers.Add(customer);
                    _context.SaveChanges();
                    Console.WriteLine($"Le client {customer} a bien été ajouté");
                }

            }
        }

        //3.Supprimer une commande
        //o	Faire saisir un # de commande à supprimer
        //o	S’il existe;
        //	La récupérer
        //	Supprimer ses détails
        //	Supprimer la commande
        //	Afficher le nombre de commande restantes

        private static void SupressionCommande(NorthwindContext _context)
        {
            Console.WriteLine("Saisire le numéro de la commande à supprimer: ");
            bool ok = int.TryParse(Console.ReadLine(), out int numCommande);
            if (ok)
            {
                var supCommande = _context.Orders.Include(o => o.OrderDetails).FirstOrDefault(o => o.OrderId == numCommande);
                if (supCommande == null)
                {
                    Console.WriteLine("Commande introuvable");
                    return;
                }
                _context.OrderDetails.RemoveRange(supCommande.OrderDetails);
                _context.Orders.Remove(supCommande);
                Console.WriteLine("La commande a bien été supprimé");
                _context.SaveChanges();

                var numCommandeRestant = _context.Orders.Count();
                Console.WriteLine($"Nombre de commandes restantes :{numCommandeRestant}");
            }
        }
        //Supprimer des commandes
        //o	L’usager peut maintenant saisir 10249, 10250, 10255(Inputs à titre d’exemple)
        //pour supprimer plusieurs commandes à la fois.

        private static void SupressionCommandes(NorthwindContext _context)
        {
            Console.WriteLine("ID des commandes à supprimer :");
            string numCommandes = Console.ReadLine();
            string[] fragments = numCommandes.Split(",");
            List<int> ids = new List<int>();
            foreach (string fragment in fragments)
            {
                string text = fragment.Trim();
                if (int.TryParse(text, out int identifiant))
                {
                    ids.Add(identifiant);
                }
                if (numCommandes != null)
                {
                    foreach (int id in ids)
                    {
                        var exists = _context.Orders.Any(o => o.OrderId == id);
                        if (!exists)
                        {
                            Console.WriteLine("La  commande avec " + id + "n'existe pas");
                            return;
                        }
                    }
                }


                var supCommandes = _context.Orders.Include(o => o.OrderDetails).Where(o => ids.Contains(o.OrderId)).ToList();

                foreach (var commande in supCommandes)
                {

                    _context.OrderDetails.RemoveRange(commande.OrderDetails);
                    _context.Orders.Remove(commande);
                    Console.WriteLine("Les commandes on bien été supprimées");
                }
                _context.SaveChanges();
                var nbCommandesRestantes = _context.Orders.Count();
                Console.WriteLine($"Nombre de commandes restantes {nbCommandesRestantes}");
            }
        }
    }
}
