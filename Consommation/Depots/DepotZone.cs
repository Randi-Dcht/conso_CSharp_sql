using System;
using System.Collections.Generic;
using Consommation.Modeles;
using GEBD.MySql;

namespace Consommation.Depots
{

    public class DepotZone
    {

        private readonly Db _baseDeDonnees;

        public DepotZone(Db baseDeDonnees)
        {
            _baseDeDonnees = baseDeDonnees
                ?? throw new ArgumentNullException(nameof(baseDeDonnees), "La connexion ne peut pas être nulle.");
        }

        public List<Zone> ObtenirToutesLesZones()
        {
            var listeZones = new List<Zone>();

            var lignes = _baseDeDonnees.GetRows(
                "SELECT id, nom, commentaire FROM zone ORDER BY nom ASC"
            );

            foreach (var ligne in lignes)
            {
                var zone = new Zone
                {
                    Id = (int)(ligne.GetValue("id") ?? 0),
                    Nom = ligne.GetValue("nom")?.ToString() ?? string.Empty,
                    Commentaire = ligne.GetValue("commentaire")?.ToString() ?? string.Empty
                };
                listeZones.Add(zone);
            }

            return listeZones;
        }

        public bool NomExisteDeja(string nom, int idExclu = 0)
        {

            object valeur = _baseDeDonnees.GetValue(
                "SELECT COUNT(*) FROM zone WHERE nom = @nom AND id <> @id_exclu",
                "@nom", nom,
                "@id_exclu", idExclu
            );
            return valeur != null && Convert.ToInt64(valeur) > 0;
        }

        public int AjouterZone(Zone zone)
        {
            var resultat = _baseDeDonnees.Execute(
                "INSERT INTO zone (nom, commentaire) VALUES (@nom, @commentaire)",
                "@nom", zone.Nom.Trim(),
                "@commentaire", zone.Commentaire?.Trim() ?? string.Empty
            );

            if (resultat.IsSuccess)
                return (int)resultat.NewId;
            return 0;
        }

        public bool ModifierZone(Zone zone)
        {
            var resultat = _baseDeDonnees.Execute(
                "UPDATE zone SET nom = @nom, commentaire = @commentaire WHERE id = @id",
                "@nom", zone.Nom.Trim(),
                "@commentaire", zone.Commentaire?.Trim() ?? string.Empty,
                "@id", zone.Id
            );
            return resultat.IsSuccess && resultat.AffectedRowCount > 0;
        }

        public bool SupprimerZone(int idZone)
        {

            object nombreAppareils = _baseDeDonnees.GetValue(
                "SELECT COUNT(*) FROM appareil WHERE ref_zone = @id_zone",
                "@id_zone", idZone
            );

            if (nombreAppareils != null && Convert.ToInt64(nombreAppareils) > 0)
                return false;

            var resultat = _baseDeDonnees.Execute(
                "DELETE FROM zone WHERE id = @id",
                "@id", idZone
            );
            return resultat.IsSuccess && resultat.AffectedRowCount > 0;
        }

        public Zone ObtenirZoneParId(int id)
        {
            var ligneResultat = _baseDeDonnees.GetRow(
                "SELECT id, nom, commentaire FROM zone WHERE id = @id",
                "@id", id
            );

            if (!ligneResultat.IsSuccess) return null;

            return new Zone
            {
                Id = (int)(ligneResultat.GetValue("id") ?? 0),
                Nom = ligneResultat.GetValue("nom")?.ToString() ?? string.Empty,
                Commentaire = ligneResultat.GetValue("commentaire")?.ToString() ?? string.Empty
            };
        }
    }
}
