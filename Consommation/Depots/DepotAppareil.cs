using System;
using System.Collections.Generic;
using Consommation.Modeles;
using GEBD.MySql;

namespace Consommation.Depots
{

    public class DepotAppareil
    {

        private readonly Db _baseDeDonnees;

        public DepotAppareil(Db baseDeDonnees)
        {
            _baseDeDonnees = baseDeDonnees
                ?? throw new ArgumentNullException(nameof(baseDeDonnees));
        }

        public List<Appareil> ObtenirTousLesAppareils()
        {
            return ObtenirAppareilsParZone(0);
        }

        public List<Appareil> ObtenirAppareilsParZone(int idZone)
        {
            var listeAppareils = new List<Appareil>();

            string requeteSql =
                "SELECT a.id, a.denomination, a.ref_type, a.ref_zone, a.quantite, " +
                "       a.puissance, a.consommation, " +
                "       z.nom AS nom_zone, " +
                "       ta.nom AS nom_type, ta.commentaire AS commentaire_type, " +
                "       ta.facteur_de_marche, " +
                "       ta.puissance AS puissance_type, ta.consommation AS consommation_type " +
                "FROM appareil a " +
                "INNER JOIN zone z ON a.ref_zone = z.id " +
                "INNER JOIN type_appareil ta ON a.ref_type = ta.id";

            IEnumerable<Db.IRow> lignes;

            if (idZone > 0)
            {

                lignes = _baseDeDonnees.GetRows(
                    requeteSql + " WHERE a.ref_zone = @id_zone ORDER BY z.nom ASC, a.denomination ASC",
                    "@id_zone", idZone
                );
            }
            else
            {
                lignes = _baseDeDonnees.GetRows(
                    requeteSql + " ORDER BY z.nom ASC, a.denomination ASC"
                );
            }

            foreach (var ligne in lignes)
            {

                object valeurPuissance = ligne.GetValue("puissance");
                object valeurConsommation = ligne.GetValue("consommation");
                object valeurPuissanceType = ligne.GetValue("puissance_type");
                object valeurConsommationType = ligne.GetValue("consommation_type");

                var appareil = new Appareil
                {
                    Id = (int)(ligne.GetValue("id") ?? 0),
                    Denomination = ligne.GetValue("denomination")?.ToString() ?? string.Empty,
                    RefType = (int)(ligne.GetValue("ref_type") ?? 0),
                    RefZone = (int)(ligne.GetValue("ref_zone") ?? 0),
                    Quantite = Convert.ToInt16(ligne.GetValue("quantite") ?? 1),
                    Puissance = (valeurPuissance != null) ? (decimal?)Convert.ToDecimal(valeurPuissance) : null,
                    Consommation = (valeurConsommation != null) ? (decimal?)Convert.ToDecimal(valeurConsommation) : null,

                    NomZone = ligne.GetValue("nom_zone")?.ToString() ?? string.Empty,
                    NomType = ligne.GetValue("nom_type")?.ToString() ?? string.Empty,
                    CommentaireType = ligne.GetValue("commentaire_type")?.ToString() ?? string.Empty,
                    FacteurDeMarcheType = Convert.ToDouble(ligne.GetValue("facteur_de_marche") ?? 0.5),
                    PuissanceType = (valeurPuissanceType != null) ? (decimal?)Convert.ToDecimal(valeurPuissanceType) : null,
                    ConsommationType = (valeurConsommationType != null) ? (decimal?)Convert.ToDecimal(valeurConsommationType) : null
                };
                listeAppareils.Add(appareil);
            }

            return listeAppareils;
        }

        public bool DenominationExisteDansZone(string denomination, int idZone, int idExclu = 0)
        {
            object valeur = _baseDeDonnees.GetValue(
                "SELECT COUNT(*) FROM appareil WHERE denomination = @denomination AND ref_zone = @id_zone AND id <> @id_exclu",
                "@denomination", denomination,
                "@id_zone", idZone,
                "@id_exclu", idExclu
            );
            return valeur != null && Convert.ToInt64(valeur) > 0;
        }

        public int AjouterAppareil(Appareil appareil)
        {
            object puissanceSql = appareil.Puissance.HasValue ? (object)appareil.Puissance.Value : DBNull.Value;
            object consommationSql = appareil.Consommation.HasValue ? (object)appareil.Consommation.Value : DBNull.Value;

            var resultat = _baseDeDonnees.Execute(
                "INSERT INTO appareil (denomination, ref_type, ref_zone, quantite, puissance, consommation) " +
                "VALUES (@denomination, @ref_type, @ref_zone, @quantite, @puissance, @consommation)",
                "@denomination", appareil.Denomination.Trim(),
                "@ref_type", appareil.RefType,
                "@ref_zone", appareil.RefZone,
                "@quantite", appareil.Quantite,
                "@puissance", puissanceSql,
                "@consommation", consommationSql
            );

            return resultat.IsSuccess ? (int)resultat.NewId : 0;
        }

        public bool SupprimerAppareilAvecCascade(int idAppareil)
        {

            _baseDeDonnees.Execute(
                "DELETE FROM utilisation WHERE ref_appareil = @id_appareil",
                "@id_appareil", idAppareil
            );

            var resultat = _baseDeDonnees.Execute(
                "DELETE FROM appareil WHERE id = @id",
                "@id", idAppareil
            );

            return resultat.IsSuccess && resultat.AffectedRowCount > 0;
        }

        public Appareil ObtenirAppareilParId(int id)
        {
            var ligne = _baseDeDonnees.GetRow(
                "SELECT a.id, a.denomination, a.ref_type, a.ref_zone, a.quantite, " +
                "       a.puissance, a.consommation, " +
                "       z.nom AS nom_zone, " +
                "       ta.nom AS nom_type, ta.commentaire AS commentaire_type, " +
                "       ta.facteur_de_marche, " +
                "       ta.puissance AS puissance_type, ta.consommation AS consommation_type " +
                "FROM appareil a " +
                "INNER JOIN zone z ON a.ref_zone = z.id " +
                "INNER JOIN type_appareil ta ON a.ref_type = ta.id " +
                "WHERE a.id = @id",
                "@id", id
            );

            if (!ligne.IsSuccess) return null;

            object valeurPuissance = ligne.GetValue("puissance");
            object valeurConsommation = ligne.GetValue("consommation");
            object valeurPuissanceType = ligne.GetValue("puissance_type");
            object valeurConsommationType = ligne.GetValue("consommation_type");

            return new Appareil
            {
                Id = (int)(ligne.GetValue("id") ?? 0),
                Denomination = ligne.GetValue("denomination")?.ToString() ?? string.Empty,
                RefType = (int)(ligne.GetValue("ref_type") ?? 0),
                RefZone = (int)(ligne.GetValue("ref_zone") ?? 0),
                Quantite = Convert.ToInt16(ligne.GetValue("quantite") ?? 1),
                Puissance = (valeurPuissance != null) ? (decimal?)Convert.ToDecimal(valeurPuissance) : null,
                Consommation = (valeurConsommation != null) ? (decimal?)Convert.ToDecimal(valeurConsommation) : null,
                NomZone = ligne.GetValue("nom_zone")?.ToString() ?? string.Empty,
                NomType = ligne.GetValue("nom_type")?.ToString() ?? string.Empty,
                CommentaireType = ligne.GetValue("commentaire_type")?.ToString() ?? string.Empty,
                FacteurDeMarcheType = Convert.ToDouble(ligne.GetValue("facteur_de_marche") ?? 0.5),
                PuissanceType = (valeurPuissanceType != null) ? (decimal?)Convert.ToDecimal(valeurPuissanceType) : null,
                ConsommationType = (valeurConsommationType != null) ? (decimal?)Convert.ToDecimal(valeurConsommationType) : null
            };
        }
    }
}
