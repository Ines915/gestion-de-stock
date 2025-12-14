using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using MySql.Data.MySqlClient;

#region Modèles

public class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public decimal Prix { get; set; }
    public string Categorie { get; set; }
    public int Quantite { get; set; }

    public Produit() { }

    public override string ToString()
    {
        return $"ID {Id} - Nom: {Nom}, Prix: {Prix} FCFA - Catégorie: {Categorie} - Quantité: {Quantite}";
    }
}

#endregion

#region Gestion MySQL

public class MySQLManager
{
    private const string ConnectionString =
        "server=localhost;user=root;password='';database=inventaire_db;";

    public void AjouterProduit(Produit produit)
    {
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            connection.Open();
            string sql = "INSERT INTO Produits (Nom, Prix, Categorie, Quantite) VALUES (@Nom, @Prix, @Categorie, @Quantite);";
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Nom", produit.Nom);
                cmd.Parameters.AddWithValue("@Prix", produit.Prix);
                cmd.Parameters.AddWithValue("@Categorie", produit.Categorie);
                cmd.Parameters.AddWithValue("@Quantite", produit.Quantite);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"\n[DB] Produit '{produit.Nom}' ajouté avec succès.");
            }
        }
    }
     
    public List<Produit> ListerProduits()
    {
        List<Produit> produits = new List<Produit>();
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            connection.Open();
            string sql = "SELECT Id, Nom, Prix, Categorie, Quantite FROM Produits ORDER BY Id";
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    produits.Add(new Produit
                    {
                        Id = reader.GetInt32("Id"),
                        Nom = reader.GetString("Nom"),
                        Prix = reader.GetDecimal("Prix"),
                        Categorie = reader.GetString("Categorie"),
                        Quantite = reader.GetInt32("Quantite")
                    });
                }
            }
        }
        return produits;
    }

    public void ModifierProduit(int id, string nouveauNom, decimal nouveauPrix, string nouvelleCategorie, int nouvelleQuantite)
    {
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            connection.Open();
            string sql = "UPDATE Produits SET Nom = @Nom, Prix = @Prix, Categorie = @Categorie, Quantite = @Quantite WHERE Id = @Id";
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Nom", nouveauNom);
                cmd.Parameters.AddWithValue("@Prix", nouveauPrix);
                cmd.Parameters.AddWithValue("@Categorie", nouvelleCategorie);
                cmd.Parameters.AddWithValue("@Quantite", nouvelleQuantite);
                cmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                    Console.WriteLine($"\n[DB] Produit ID {id} modifié avec succès.");
                else
                    Console.WriteLine($"\n[ERREUR] Produit ID {id} non trouvé pour la modification.");
            }
        }
    }

    public void SupprimerProduit(int id)
    {
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            connection.Open();
            string sql = "DELETE FROM Produits WHERE Id = @Id";
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Id", id);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                    Console.WriteLine($"\nProduit ID {id} supprimé avec succès.");
                else
                    Console.WriteLine($"\nERREUR Produit ID {id} non trouvé pour la suppression.");
            }
        }
    }

    public void DecrementerQuantite(int id, int quantite)
    {
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            connection.Open();
            string sql = "UPDATE Produits SET Quantite = Quantite - @Quantite WHERE Id = @Id AND Quantite >= @Quantite";
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@Quantite", quantite);
                cmd.Parameters.AddWithValue("@Id", id);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    string checkSql = "SELECT Quantite FROM Produits WHERE Id = @Id";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkSql, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@Id", id);
                        object result = checkCmd.ExecuteScalar();
                        if (result != null && Convert.ToInt32(result) <= 0)
                        {
                            SupprimerProduit(id);
                        }
                    }
                }
            }
        }
    }

    public List<string> ListerCategories()
    {
        List<string> categories = new List<string>();
        using (MySqlConnection connection = new MySqlConnection(ConnectionString))
        {
            connection.Open();
            string sql = "SELECT DISTINCT Categorie FROM Produits ORDER BY Categorie";
            using (MySqlCommand cmd = new MySqlCommand(sql, connection))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    categories.Add(reader.GetString("Categorie"));
                }
            }
        }
        return categories;
    }
}

#endregion

#region Interfaces

public interface IUtilisateur
{
    void Lancer();
}

#endregion

#region Administrateur

public class Administrateur : IUtilisateur
{
    private readonly MySQLManager dbManager = new MySQLManager();

    public void Lancer()
    {
        while (true)
        {
            Console.Clear();
            AfficherBanniere("ADMINISTRATEUR");
            Console.WriteLine("1. Afficher l'inventaire");
            Console.WriteLine("2. Ajouter un produit");
            Console.WriteLine("3. Modifier un produit");
            Console.WriteLine("4. Supprimer un produit");
            Console.WriteLine("5. Rechercher par catégorie");
            Console.WriteLine("6. Rechercher par nom");
            Console.WriteLine("7. Trier par intervalle de prix");
            Console.WriteLine("8. Retour à l'accueil");
            Console.WriteLine("9. Quitter l'application");
            Console.Write("Votre choix : ");
            var choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    AfficherInventaire();
                    Pause();
                    break;
                case "2":
                    AjouterProduit();
                    Pause();
                    break;
                case "3":
                    ModifierProduit();
                    Pause();
                    break;
                case "4":
                    SupprimerProduit();
                    Pause();
                    break;
                case "5":
                    RechercherParCategorie();
                    Pause();
                    break;
                case "6":
                    RechercherParNom();
                    Pause();
                    break;
                case "7":
                    TrierParIntervallePrix();
                    Pause();
                    break;
                case "8":
                    return;
                case "9":
                    Environment.Exit(0);
                    break;
                default:
                    MessageErreur();
                    Pause();
                    break;
            }
        }
    }

    private void AfficherInventaire()
    {
        Console.WriteLine("\n--- Inventaire ---");
        var produits = dbManager.ListerProduits();
        if (produits.Any())
            produits.ForEach(p => Console.WriteLine(p));
        else
            Console.WriteLine("Aucun produit en stock.");
    }

    private void AjouterProduit()
    {
        Console.Write("Nom du produit : ");
        var nom = Console.ReadLine();

        decimal prix;
        while (true)
        {
            Console.Write("Prix (ex: 12500) : ");
            if (decimal.TryParse(Console.ReadLine(), out prix)) break;
            MessageErreur();
        }

        int quantite;
        while (true)
        {
            Console.Write("Quantité : ");
            if (int.TryParse(Console.ReadLine(), out quantite) && quantite > 0) break;
            MessageErreur();
        }

        string categorie = "";
        var categories = dbManager.ListerCategories();
        if (categories.Any())
        {
            Console.WriteLine("Choisissez une catégorie existante (1) ou ajoutez une nouvelle catégorie (2) :");
            Console.WriteLine("1. Catégorie existante");
            Console.WriteLine("2. Nouvelle catégorie");
            string choixCat = Console.ReadLine();
            if (choixCat == "1")
            {
                for (int i = 0; i < categories.Count; i++)
                    Console.WriteLine($"{i + 1}. {categories[i]}");
                int idx;
                while (true)
                {
                    Console.Write("Numéro de la catégorie : ");
                    if (int.TryParse(Console.ReadLine(), out idx) && idx >= 1 && idx <= categories.Count)
                    {
                        categorie = categories[idx - 1];
                        break;
                    }
                    MessageErreur();
                }
            }
            else if (choixCat == "2")
            {
                Console.Write("Nom de la nouvelle catégorie : ");
                categorie = Console.ReadLine();
            }
            else
            {
                MessageErreur();
                return;
            }
        }
        else
        {
            Console.Write("Aucune catégorie existante. Entrez le nom de la nouvelle catégorie : ");
            categorie = Console.ReadLine();
        }

        dbManager.AjouterProduit(new Produit { Nom = nom, Prix = prix, Categorie = categorie, Quantite = quantite });
    }

    private void ModifierProduit()
    {
        int id;
        while (true)
        {
            Console.Write("ID du produit à modifier : ");
            if (int.TryParse(Console.ReadLine(), out id)) break;
            MessageErreur();
        }
        Console.Write("Nouveau nom : ");
        var nom = Console.ReadLine();

        decimal prix;
        while (true)
        {
            Console.Write("Nouveau prix : ");
            if (decimal.TryParse(Console.ReadLine(), out prix)) break;
            MessageErreur();
        }

        Console.Write("Nouvelle catégorie : ");
        var cat = Console.ReadLine();

        int quantite;
        while (true)
        {
            Console.Write("Nouvelle quantité : ");
            if (int.TryParse(Console.ReadLine(), out quantite) && quantite >= 0) break;
            MessageErreur();
        }

        dbManager.ModifierProduit(id, nom, prix, cat, quantite);
    }

    private void SupprimerProduit()
    {
        int id;
        while (true)
        {
            Console.Write("ID du produit à supprimer : ");
            if (int.TryParse(Console.ReadLine(), out id)) break;
            MessageErreur();
        }
        dbManager.SupprimerProduit(id);
    }

    private void RechercherParCategorie()
    {
        Console.Write("Catégorie à rechercher : ");
        var cat = Console.ReadLine();
        var produits = dbManager.ListerProduits().Where(p => p.Categorie.Equals(cat, StringComparison.OrdinalIgnoreCase)).ToList();
        if (produits.Any())
            produits.ForEach(p => Console.WriteLine(p));
        else
            Console.WriteLine("Aucun produit trouvé pour cette catégorie.");
    }

    private void RechercherParNom()
    {
        Console.Write("Nom à rechercher : ");
        var nom = Console.ReadLine();
        var produits = dbManager.ListerProduits().Where(p => p.Nom.Contains(nom, StringComparison.OrdinalIgnoreCase)).ToList();
        if (produits.Any())
            produits.ForEach(p => Console.WriteLine(p));
        else
            Console.WriteLine("Aucun produit trouvé pour ce nom.");
    }

    private void TrierParIntervallePrix()
    {
        decimal min, max;
        while (true)
        {
            Console.Write("Prix minimum : ");
            if (decimal.TryParse(Console.ReadLine(), out min)) break;
            MessageErreur();
        }
        while (true)
        {
            Console.Write("Prix maximum : ");
            if (decimal.TryParse(Console.ReadLine(), out max)) break;
            MessageErreur();
        }
        var produits = dbManager.ListerProduits().Where(p => p.Prix >= min && p.Prix <= max).ToList();
        if (produits.Any())
            produits.ForEach(p => Console.WriteLine(p));
        else
            Console.WriteLine("Aucun produit dans cet intervalle de prix.");
    }

    private void AfficherBanniere(string titre)
    {
        Console.WriteLine("===============================================");
        Console.WriteLine($"      ***   {titre.ToUpper()}   ***");
        Console.WriteLine("===============================================");
    }

    private void Pause()
    {
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private void MessageErreur()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("ekieeeeee Veuillez entrer la valeur correcte");
        Console.ResetColor();
    }
}

#endregion

#region Client

public class Client : IUtilisateur
{
    private readonly MySQLManager dbManager = new MySQLManager();
    private readonly List<Produit> panier = new List<Produit>();

    public void Lancer()
    {
        while (true)
        {
            Console.Clear();
            AfficherBanniere("ESPACE CLIENT");
            Console.WriteLine("1. Parcourir l'inventaire");
            Console.WriteLine("2. Rechercher un produit");
            Console.WriteLine("3. Acheter un produit");
            Console.WriteLine("4. Voir le panier");
            Console.WriteLine("5. Retour à l'accueil");
            Console.WriteLine("6. Quitter l'application");
            Console.Write("Votre choix : ");
            var choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    AfficherInventaire();
                    Pause();
                    break;
                case "2":
                    RechercherProduit();
                    Pause();
                    break;
                case "3":
                    AcheterProduit();
                    break;
                case "4":
                    AfficherPanier();
                    Pause();
                    break;
                case "5":
                    return;
                case "6":
                    Environment.Exit(0);
                    break;
                default:
                    MessageErreur();
                    Pause();
                    break;
            }
        }
    }

    private void AfficherInventaire()
    {
        Console.WriteLine("\n--- Inventaire ---");
        var produits = dbManager.ListerProduits();
        if (produits.Any())
            produits.ForEach(p => Console.WriteLine(p));
        else
            Console.WriteLine("Aucun produit en stock.");
    }

    private void RechercherProduit()
    {
        Console.Write("Nom ou catégorie à rechercher : ");
        var recherche = Console.ReadLine();
        var produits = dbManager.ListerProduits()
            .Where(p => p.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase)
                     || p.Categorie.Contains(recherche, StringComparison.OrdinalIgnoreCase)).ToList();
        if (produits.Any())
            produits.ForEach(p => Console.WriteLine(p));
        else
            Console.WriteLine("Aucun produit trouvé.");
    }

    private void AcheterProduit()
    {
        while (true)
        {
            AfficherInventaire();
            int id;
            while (true)
            {
                Console.Write("\nEntrez l'ID du produit à acheter (ou 0 pour annuler) : ");
                if (int.TryParse(Console.ReadLine(), out id) && id >= 0) break;
                MessageErreur();
            }
            if (id == 0) return;

            var produit = dbManager.ListerProduits().FirstOrDefault(p => p.Id == id);
            if (produit == null)
            {
                Console.WriteLine("Produit non trouvé.");
                continue;
            }
            if (produit.Quantite <= 0)
            {
                Console.WriteLine("Ce produit n'est plus en stock.");
                continue;
            }

            int quantiteAchetee = 1;
            if (produit.Quantite > 1)
            {
                Console.Write($"Quantité à acheter (max {produit.Quantite}) : ");
                if (!int.TryParse(Console.ReadLine(), out quantiteAchetee) || quantiteAchetee < 1 || quantiteAchetee > produit.Quantite)
                {
                    MessageErreur();
                    continue;
                }
            }

            for (int i = 0; i < quantiteAchetee; i++)
                panier.Add(produit);

            dbManager.DecrementerQuantite(produit.Id, quantiteAchetee);
            Console.WriteLine($"Produit '{produit.Nom}' (x{quantiteAchetee}) ajouté au panier et stock mis à jour.");

            Console.Write("Voulez-vous acheter un autre produit ? (o/n) : ");
            var rep = Console.ReadLine();
            if (rep?.ToLower() != "o")
            {
                // Afficher le message et la facture
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n╔═══════════════════════════════════════════════╗");
                Console.WriteLine("║  Voici votre facture, revenez bientôt !       ║");
                Console.WriteLine("╚═══════════════════════════════════════════════╝\n");
                Console.ResetColor();

                // Générer et afficher la facture
                string facture = DecorerFacture();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(facture);
                Console.ResetColor();

                // Enregistrer la facture dans un fichier txt
                EnregistrerFacture(facture);

                // Options après la facture
                while (true)
                {
                    Console.WriteLine("\n--- Options ---");
                    Console.WriteLine("1. Retour");
                    Console.WriteLine("2. Retour à l'accueil");
                    Console.Write("Votre choix : ");
                    var choixFacture = Console.ReadLine();

                    if (choixFacture == "1")
                    {
                        Environment.Exit(0);
                    }
                    else if (choixFacture == "2")
                    {
                        return;
                    }
                    else
                    {
                        MessageErreur();
                    }
                }
            }
        }
    }

    private void AfficherPanier()
    {
        Console.WriteLine("\n--- Votre Panier ---");
        if (!panier.Any())
        {
            Console.WriteLine("Votre panier est vide.");
            return;
        }
        int i = 1;
        decimal total = 0;
        foreach (var p in panier)
        {
            Console.WriteLine($"{i++}. {p.Nom} | {p.Prix} FCFA | {p.Categorie}");
            total += p.Prix;
        }
        Console.WriteLine($"Total : {total} FCFA");
    }

    private void EnregistrerFacture(string facture)
    {
        string dossierProjet = AppDomain.CurrentDomain.BaseDirectory;
        string dossierFactures = Path.Combine(dossierProjet, "Factures");
        Directory.CreateDirectory(dossierFactures);
        string nomFichier = Path.Combine(dossierFactures, $"Facture_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        File.WriteAllText(nomFichier, facture, Encoding.UTF8);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n✅ Facture enregistrée sous '{nomFichier}' !");
        Console.ResetColor();
        panier.Clear();
    }

    private string DecorerFacture()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("╔═══════════════════════════════════════════════╗");
        sb.AppendLine("║           FACTURE D'ACHAT                     ║");
        sb.AppendLine("╚═══════════════════════════════════════════════╝");
        sb.AppendLine($"📅 Date : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine("───────────────────────────────────────────────");
        int i = 1;
        decimal total = 0;
        foreach (var p in panier)
        {
            sb.AppendLine($"  {i++}. {p.Nom,-30} {p.Prix,10} FCFA");
            sb.AppendLine($"     Catégorie: {p.Categorie}");
            total += p.Prix;
        }
        sb.AppendLine("───────────────────────────────────────────────");
        sb.AppendLine($"💰 TOTAL À PAYER : {total,10} FCFA");
        sb.AppendLine("═══════════════════════════════════════════════");
        sb.AppendLine("    Merci pour votre achat et à bientôt ! 🙏    ");
        sb.AppendLine("═══════════════════════════════════════════════");
        return sb.ToString();
    }

    private void AfficherBanniere(string titre)
    {
        Console.WriteLine("===============================================");
        Console.WriteLine($"      ***   {titre.ToUpper()}   ***");
        Console.WriteLine("===============================================");
    }

    private void Pause()
    {
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }

    private void MessageErreur()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("ekieeeeee Veuillez entrer la valeur correcte");
        Console.ResetColor();
    }
}

#endregion

#region Authentification

public static class Authentification
{
    public static bool VerifierMotDePasse()
    {
        Console.Write("Mot de passe administrateur : ");
        string mdp = LireMotDePasse();

        using (var connection = new MySqlConnection("server=localhost;user=root;password='';database=inventaire_db;"))
        {
            connection.Open();
            string sql = "SELECT COUNT(*) FROM Administrateur WHERE MotDePasse = @mdp";
            using (var cmd = new MySqlCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@mdp", mdp);
                long count = (long)cmd.ExecuteScalar();
                if (count > 0)
                    return true;
            }
        }

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("\ntu ne connais plus? C'est bien");
        Console.ResetColor();
        return false;
    }

    private static string LireMotDePasse()
    {
        StringBuilder sb = new StringBuilder();
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
            {
                sb.Append(key.KeyChar);
                Console.Write("*");
            }
            else if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
            {
                sb.Remove(sb.Length - 1, 1);
                Console.Write("\b \b");
            }
        } while (key.Key != ConsoleKey.Enter);
        Console.WriteLine();
        return sb.ToString();
    }
}

#endregion

#region Programme principal

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===============================================");
            Console.WriteLine("   BIENVENUE DANS L'APPLICATION DE STOCK");
            Console.WriteLine("===============================================");
            Console.WriteLine("1. Connexion Administrateur");
            Console.WriteLine("2. Connexion Client");
            Console.WriteLine("3. Quitter");
            Console.Write("Votre choix : ");
            var choix = Console.ReadLine();

            switch (choix)
            {
                case "1":
                    if (Authentification.VerifierMotDePasse())
                    {
                        var admin = new Administrateur();
                        admin.Lancer();
                    }
                    else
                    {
                        Pause();
                    }
                    break;
                case "2":
                    var client = new Client();
                    client.Lancer();
                    break;
                case "3":
                    Console.WriteLine("\nMerci d'avoir utilisé l'application. À bientôt !");
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("ekieeeeee Veuillez entrer la valeur correcte");
                    Console.ResetColor();
                    Pause();
                    break;
            }
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\nAppuyez sur une touche pour continuer...");
        Console.ReadKey();
    }
}

#endregion