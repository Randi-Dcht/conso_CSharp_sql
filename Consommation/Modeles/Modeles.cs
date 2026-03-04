using System;

namespace Consommation.Modeles
{

    public class Zone
    {

        public int Id { get; set; }

        public string Nom { get; set; }

        public string Commentaire { get; set; }

        public Zone()
        {
            Id = 0;
            Nom = string.Empty;
            Commentaire = string.Empty;
        }

        public Zone(int id, string nom, string commentaire)
        {
            Id = id;
            Nom = nom ?? string.Empty;
            Commentaire = commentaire ?? string.Empty;
        }

        public override string ToString() => Nom;
    }

    public class TypeAppareil
    {

        public int Id { get; set; }

        public string Nom { get; set; }

        public string Commentaire { get; set; }

        public double FacteurDeMarche { get; set; }

        public double FacteurDeMarcheAffichage
        {
            get { return FacteurDeMarche * 100.0; }
            set { FacteurDeMarche = value / 100.0; }
        }

        public decimal? Puissance { get; set; }

        public decimal? Consommation { get; set; }

        public decimal? ConsommationTheorique
        {
            get
            {

                if (Consommation.HasValue)
                    return Consommation;

                if (Puissance.HasValue)
                    return Puissance.Value * (decimal)FacteurDeMarche * 0.001m;
                return null;
            }
        }

        public TypeAppareil()
        {
            Id = 0;
            Nom = string.Empty;
            Commentaire = string.Empty;
            FacteurDeMarche = 0.5;
            Puissance = null;
            Consommation = null;
        }

        public override string ToString() => Nom;
    }

    public class Appareil
    {

        public int Id { get; set; }

        public string Denomination { get; set; }

        public int RefType { get; set; }

        public int RefZone { get; set; }

        public short Quantite { get; set; }

        public decimal? Puissance { get; set; }

        public decimal? Consommation { get; set; }

        public string NomZone { get; set; }

        public string NomType { get; set; }

        public string CommentaireType { get; set; }

        public double FacteurDeMarcheType { get; set; }

        public decimal? PuissanceType { get; set; }

        public decimal? ConsommationType { get; set; }

        public decimal? ConsommationUnitaire
        {
            get
            {
                if (Consommation.HasValue)
                    return Consommation;
                if (Puissance.HasValue)
                    return Puissance.Value * (decimal)FacteurDeMarcheType * 0.001m;
                if (ConsommationType.HasValue)
                    return ConsommationType;
                if (PuissanceType.HasValue)
                    return PuissanceType.Value * (decimal)FacteurDeMarcheType * 0.001m;
                return null;
            }
        }

        public decimal? ConsommationMaximale
        {
            get
            {
                var unitaire = ConsommationUnitaire;
                if (!unitaire.HasValue) return null;
                return unitaire.Value * Quantite;
            }
        }

        public Appareil()
        {
            Id = 0;
            Denomination = string.Empty;
            RefType = 0;
            RefZone = 0;
            Quantite = 1;
            Puissance = null;
            Consommation = null;
            NomZone = string.Empty;
            NomType = string.Empty;
            CommentaireType = string.Empty;
            FacteurDeMarcheType = 0.5;
            PuissanceType = null;
            ConsommationType = null;
        }

        public override string ToString() => $"{Denomination} ({NomZone})";
    }

    public class Utilisation
    {

        public int Id { get; set; }

        public int RefAppareil { get; set; }

        public short Quantite { get; set; }

        public double Pourcentage { get; set; }

        public double PourcentageAffichage
        {
            get { return Pourcentage * 100.0; }
            set { Pourcentage = value / 100.0; }
        }

        public DateTime DebutPeriode { get; set; }

        public DateTime FinPeriode { get; set; }

        public string DenominationAppareil { get; set; }

        public string NomZone { get; set; }

        public double DureeEnHeures
        {
            get { return (FinPeriode - DebutPeriode).TotalHours; }
        }

        public Utilisation()
        {
            Id = 0;
            RefAppareil = 0;
            Quantite = 1;
            Pourcentage = 1.0;
            DebutPeriode = DateTime.Now.Date;
            FinPeriode = DateTime.Now.Date.AddHours(1);
            DenominationAppareil = string.Empty;
            NomZone = string.Empty;
        }
    }

    public class ConsommationEffective
    {

        public string DenominationAppareil { get; set; }

        public string NomZone { get; set; }

        public decimal ConsommationKwh { get; set; }

        public ConsommationEffective(string denominationAppareil, string nomZone, decimal consommationKwh)
        {
            DenominationAppareil = denominationAppareil;
            NomZone = nomZone;
            ConsommationKwh = consommationKwh;
        }
    }
}
