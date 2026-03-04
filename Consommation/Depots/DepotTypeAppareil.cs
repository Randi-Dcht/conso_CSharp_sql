using System;
using System.Collections.Generic;
using Consommation.Modeles;
using GEBD.MySql;

namespace Consommation.Depots
{

    public class DepotTypeAppareil
    {

        private readonly Db _baseDeDonnees;

        public DepotTypeAppareil(Db baseDeDonnees)
        {
            _baseDeDonnees = baseDeDonnees
                ?? throw new ArgumentNullException(nameof(baseDeDonnees));
        }

        public List<TypeAppareil> ObtenirTousLesTypes()
        {
            var listeTypes = new List<TypeAppareil>();

            var lignes = _baseDeDonnees.GetRows(
                "SELECT id, nom, commentaire, facteur_de_marche, puissance, consommation " +
                "FROM type_appareil ORDER BY nom ASC"
            );

            foreach (var ligne in lignes)
            {

                object valeurPuissance = ligne.GetValue("puissance");
                object valeurConsommation = ligne.GetValue("consommation");

                var type = new TypeAppareil
                {
                    Id = (int)(ligne.GetValue("id") ?? 0),
                    Nom = ligne.GetValue("nom")?.ToString() ?? string.Empty,
                    Commentaire = ligne.GetValue("commentaire")?.ToString() ?? string.Empty,
                    FacteurDeMarche = Convert.ToDouble(ligne.GetValue("facteur_de_marche") ?? 0.5),

                    Puissance = (valeurPuissance != null) ? (decimal?)Convert.ToDecimal(valeurPuissance) : null,
                    Consommation = (valeurConsommation != null) ? (decimal?)Convert.ToDecimal(valeurConsommation) : null
                };
                listeTypes.Add(type);
            }

            return listeTypes;
        }

        public bool NomExisteDeja(string nom, int idExclu = 0)
        {
            object valeur = _baseDeDonnees.GetValue(
                "SELECT COUNT(*) FROM type_appareil WHERE nom = @nom AND id <> @id_exclu",
                "@nom", nom,
                "@id_exclu", idExclu
            );
            return valeur != null && Convert.ToInt64(valeur) > 0;
        }

        public int AjouterTypeAppareil(TypeAppareil type)
        {

            object puissanceSql = type.Puissance.HasValue ? (object)type.Puissance.Value : DBNull.Value;
            object consommationSql = type.Consommation.HasValue ? (object)type.Consommation.Value : DBNull.Value;

            var resultat = _baseDeDonnees.Execute(
                "INSERT INTO type_appareil (nom, commentaire, facteur_de_marche, puissance, consommation) " +
                "VALUES (@nom, @commentaire, @facteur, @puissance, @consommation)",
                "@nom", type.Nom.Trim(),
                "@commentaire", type.Commentaire?.Trim() ?? string.Empty,
                "@facteur", type.FacteurDeMarche,
                "@puissance", puissanceSql,
                "@consommation", consommationSql
            );

            return resultat.IsSuccess ? (int)resultat.NewId : 0;
        }

        public bool ModifierTypeAppareil(TypeAppareil type)
        {
            object puissanceSql = type.Puissance.HasValue ? (object)type.Puissance.Value : DBNull.Value;
            object consommationSql = type.Consommation.HasValue ? (object)type.Consommation.Value : DBNull.Value;

            var resultat = _baseDeDonnees.Execute(
                "UPDATE type_appareil SET nom = @nom, commentaire = @commentaire, " +
                "facteur_de_marche = @facteur, puissance = @puissance, consommation = @consommation " +
                "WHERE id = @id",
                "@nom", type.Nom.Trim(),
                "@commentaire", type.Commentaire?.Trim() ?? string.Empty,
                "@facteur", type.FacteurDeMarche,
                "@puissance", puissanceSql,
                "@consommation", consommationSql,
                "@id", type.Id
            );
            return resultat.IsSuccess && resultat.AffectedRowCount > 0;
        }

        public bool SupprimerTypeAppareil(int idType)
        {

            object nombre = _baseDeDonnees.GetValue(
                "SELECT COUNT(*) FROM appareil WHERE ref_type = @id_type",
                "@id_type", idType
            );

            if (nombre != null && Convert.ToInt64(nombre) > 0)
                return false;

            var resultat = _baseDeDonnees.Execute(
                "DELETE FROM type_appareil WHERE id = @id",
                "@id", idType
            );
            return resultat.IsSuccess && resultat.AffectedRowCount > 0;
        }

        public TypeAppareil ObtenirTypeParId(int id)
        {
            var ligne = _baseDeDonnees.GetRow(
                "SELECT id, nom, commentaire, facteur_de_marche, puissance, consommation " +
                "FROM type_appareil WHERE id = @id",
                "@id", id
            );

            if (!ligne.IsSuccess) return null;

            object valeurPuissance = ligne.GetValue("puissance");
            object valeurConsommation = ligne.GetValue("consommation");

            return new TypeAppareil
            {
                Id = (int)(ligne.GetValue("id") ?? 0),
                Nom = ligne.GetValue("nom")?.ToString() ?? string.Empty,
                Commentaire = ligne.GetValue("commentaire")?.ToString() ?? string.Empty,
                FacteurDeMarche = Convert.ToDouble(ligne.GetValue("facteur_de_marche") ?? 0.5),
                Puissance = (valeurPuissance != null) ? (decimal?)Convert.ToDecimal(valeurPuissance) : null,
                Consommation = (valeurConsommation != null) ? (decimal?)Convert.ToDecimal(valeurConsommation) : null
            };
        }
    }
}
