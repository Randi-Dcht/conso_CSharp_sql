using System;
using System.Collections.Generic;
using Consommation.Modeles;
using GEBD.MySql;

namespace Consommation.Depots
{

    public class DepotUtilisation
    {

        private readonly Db _baseDeDonnees;

        public DepotUtilisation(Db baseDeDonnees)
        {
            _baseDeDonnees = baseDeDonnees
                ?? throw new ArgumentNullException(nameof(baseDeDonnees));
        }

        public List<Utilisation> ObtenirUtilisationsParAppareil(int idAppareil)
        {
            var liste = new List<Utilisation>();

            var lignes = _baseDeDonnees.GetRows(
                "SELECT u.id, u.ref_appareil, u.quantite, u.pourcentage, " +
                "       u.debut_periode, u.fin_periode, " +
                "       a.denomination AS denomination_appareil, z.nom AS nom_zone " +
                "FROM utilisation u " +
                "INNER JOIN appareil a ON u.ref_appareil = a.id " +
                "INNER JOIN zone z ON a.ref_zone = z.id " +
                "WHERE u.ref_appareil = @id_appareil " +
                "ORDER BY u.debut_periode DESC",
                "@id_appareil", idAppareil
            );

            foreach (var ligne in lignes)
            {
                var utilisation = new Utilisation
                {
                    Id = (int)(ligne.GetValue("id") ?? 0),
                    RefAppareil = (int)(ligne.GetValue("ref_appareil") ?? 0),
                    Quantite = Convert.ToInt16(ligne.GetValue("quantite") ?? 1),
                    Pourcentage = Convert.ToDouble(ligne.GetValue("pourcentage") ?? 0.0),
                    DebutPeriode = Convert.ToDateTime(ligne.GetValue("debut_periode") ?? DateTime.MinValue),
                    FinPeriode = Convert.ToDateTime(ligne.GetValue("fin_periode") ?? DateTime.MinValue),
                    DenominationAppareil = ligne.GetValue("denomination_appareil")?.ToString() ?? string.Empty,
                    NomZone = ligne.GetValue("nom_zone")?.ToString() ?? string.Empty
                };
                liste.Add(utilisation);
            }

            return liste;
        }

        public int AjouterUtilisation(Utilisation utilisation)
        {
            var resultat = _baseDeDonnees.Execute(
                "INSERT INTO utilisation (ref_appareil, quantite, pourcentage, debut_periode, fin_periode) " +
                "VALUES (@ref_appareil, @quantite, @pourcentage, @debut, @fin)",
                "@ref_appareil", utilisation.RefAppareil,
                "@quantite", utilisation.Quantite,
                "@pourcentage", utilisation.Pourcentage,
                "@debut", utilisation.DebutPeriode.ToString("yyyy-MM-dd HH:mm:ss"),
                "@fin", utilisation.FinPeriode.ToString("yyyy-MM-dd HH:mm:ss")
            );

            return resultat.IsSuccess ? (int)resultat.NewId : 0;
        }

        public List<ConsommationEffective> CalculerConsommationEffective(int idZone, DateTime dateDebut, DateTime dateFin)
        {
            var resultats = new List<ConsommationEffective>();

            var lignes = _baseDeDonnees.GetRows(
                "SELECT a.denomination, a.puissance, a.consommation, " +
                "       ta.facteur_de_marche, ta.puissance AS puissance_type, ta.consommation AS consommation_type, " +
                "       z.nom AS nom_zone, " +
                "       u.quantite AS quantite_utilisee, u.pourcentage, " +
                "       u.debut_periode, u.fin_periode " +
                "FROM utilisation u " +
                "INNER JOIN appareil a ON u.ref_appareil = a.id " +
                "INNER JOIN zone z ON a.ref_zone = z.id " +
                "INNER JOIN type_appareil ta ON a.ref_type = ta.id " +
                "WHERE a.ref_zone = @id_zone " +
                "  AND u.debut_periode >= @date_debut " +
                "  AND u.fin_periode <= @date_fin " +
                "ORDER BY a.denomination ASC",
                "@id_zone", idZone,
                "@date_debut", dateDebut.ToString("yyyy-MM-dd HH:mm:ss"),
                "@date_fin", dateFin.ToString("yyyy-MM-dd HH:mm:ss")
            );

            foreach (var ligne in lignes)
            {

                object valeurPuissance = ligne.GetValue("puissance");
                object valeurConsommation = ligne.GetValue("consommation");
                object valeurPuissanceType = ligne.GetValue("puissance_type");
                object valeurConsommationType = ligne.GetValue("consommation_type");

                decimal? puissanceAppareil = (valeurPuissance != null) ? (decimal?)Convert.ToDecimal(valeurPuissance) : null;
                decimal? consommationAppareil = (valeurConsommation != null) ? (decimal?)Convert.ToDecimal(valeurConsommation) : null;
                decimal? puissanceType = (valeurPuissanceType != null) ? (decimal?)Convert.ToDecimal(valeurPuissanceType) : null;
                decimal? consommationType = (valeurConsommationType != null) ? (decimal?)Convert.ToDecimal(valeurConsommationType) : null;
                double facteurDeMarche = Convert.ToDouble(ligne.GetValue("facteur_de_marche") ?? 0.5);

                decimal? consommationUnitaire = null;
                if (consommationAppareil.HasValue)
                    consommationUnitaire = consommationAppareil;
                else if (puissanceAppareil.HasValue)
                    consommationUnitaire = puissanceAppareil.Value * (decimal)facteurDeMarche * 0.001m;
                else if (consommationType.HasValue)
                    consommationUnitaire = consommationType;
                else if (puissanceType.HasValue)
                    consommationUnitaire = puissanceType.Value * (decimal)facteurDeMarche * 0.001m;

                if (!consommationUnitaire.HasValue) continue;

                DateTime debutPeriode = Convert.ToDateTime(ligne.GetValue("debut_periode"));
                DateTime finPeriode = Convert.ToDateTime(ligne.GetValue("fin_periode"));
                double dureeHeures = (finPeriode - debutPeriode).TotalHours;

                short quantiteUtilisee = Convert.ToInt16(ligne.GetValue("quantite_utilisee") ?? 1);
                double pourcentage = Convert.ToDouble(ligne.GetValue("pourcentage") ?? 1.0);

                decimal consommationKwh = consommationUnitaire.Value
                    * quantiteUtilisee
                    * (decimal)pourcentage
                    * (decimal)dureeHeures;

                string denomination = ligne.GetValue("denomination")?.ToString() ?? string.Empty;
                string nomZone = ligne.GetValue("nom_zone")?.ToString() ?? string.Empty;

                var existant = resultats.Find(r => r.DenominationAppareil == denomination);
                if (existant != null)
                    existant.ConsommationKwh += consommationKwh;
                else
                    resultats.Add(new ConsommationEffective(denomination, nomZone, consommationKwh));
            }

            return resultats;
        }
    }
}
