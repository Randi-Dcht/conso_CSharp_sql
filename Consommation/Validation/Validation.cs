using System;
using System.Globalization;
using Consommation.Modeles;

namespace Consommation.Validation
{

    public interface IValidable
    {

        string Valider();
    }

    public class ResultatValidation
    {

        public bool EstValide { get; }

        public string MessageErreur { get; }

        private ResultatValidation(bool estValide, string messageErreur)
        {
            EstValide = estValide;
            MessageErreur = messageErreur ?? string.Empty;
        }

        public static ResultatValidation Valide() => new ResultatValidation(true, string.Empty);

        public static ResultatValidation Invalide(string message) => new ResultatValidation(false, message);
    }

    public class ValidateurZone : IValidable
    {
        private readonly Zone _zone;

        public ValidateurZone(Zone zone) { _zone = zone; }

        public string Valider()
        {
            if (_zone == null) return "La zone ne peut pas être nulle.";

            string nomTrimme = _zone.Nom?.Trim() ?? string.Empty;
            if (nomTrimme.Length < 1)
                return "Le nom de la zone doit contenir au moins 1 caractère significatif.";
            if (nomTrimme.Length > 40)
                return "Le nom de la zone ne peut pas dépasser 40 caractères.";

            string commentaireTrimme = _zone.Commentaire?.Trim() ?? string.Empty;
            if (commentaireTrimme.Length > 65535)
                return "Le commentaire ne peut pas dépasser 65535 caractères.";

            return null;
        }

        public ResultatValidation ValiderComplet()
        {
            string erreur = Valider();
            return erreur == null ? ResultatValidation.Valide() : ResultatValidation.Invalide(erreur);
        }
    }

    public class ValidateurTypeAppareil : IValidable
    {
        private readonly TypeAppareil _type;

        public ValidateurTypeAppareil(TypeAppareil type) { _type = type; }

        public string Valider()
        {
            if (_type == null) return "Le type d'appareil ne peut pas être nul.";

            string nomTrimme = _type.Nom?.Trim() ?? string.Empty;
            if (nomTrimme.Length < 2)
                return "Le nom du type doit contenir au moins 2 caractères significatifs.";
            if (nomTrimme.Length > 80)
                return "Le nom du type ne peut pas dépasser 80 caractères.";

            if (_type.FacteurDeMarche < 0.001 || _type.FacteurDeMarche > 1.0)
                return "Le facteur de marche doit être compris entre 0,1% et 100%.";

            if (_type.Puissance.HasValue)
            {
                if (_type.Puissance.Value <= 0)
                    return "La puissance doit être strictement supérieure à 0 W.";
                if (_type.Puissance.Value > 999999.999m)
                    return "La puissance ne peut pas dépasser 999 999,999 W.";
            }

            if (_type.Consommation.HasValue)
            {
                if (_type.Consommation.Value <= 0)
                    return "La consommation doit être strictement supérieure à 0 kW/h.";
                if (_type.Consommation.Value > 999.999999m)
                    return "La consommation ne peut pas dépasser 999,999999 kW/h.";
            }

            if (_type.Puissance.HasValue && _type.Consommation.HasValue)
                return "La puissance et la consommation ne peuvent pas être toutes deux définies simultanément.";

            return null;
        }

        public ResultatValidation ValiderComplet()
        {
            string erreur = Valider();
            return erreur == null ? ResultatValidation.Valide() : ResultatValidation.Invalide(erreur);
        }
    }

    public class ValidateurAppareil : IValidable
    {
        private readonly Appareil _appareil;

        private readonly decimal? _consommationTheorique;

        public ValidateurAppareil(Appareil appareil, decimal? consommationTheorique = null)
        {
            _appareil = appareil;
            _consommationTheorique = consommationTheorique;
        }

        public string Valider()
        {
            if (_appareil == null) return "L'appareil ne peut pas être nul.";

            string denomTrimme = _appareil.Denomination?.Trim() ?? string.Empty;
            if (denomTrimme.Length < 2)
                return "La dénomination doit contenir au moins 2 caractères significatifs.";
            if (denomTrimme.Length > 80)
                return "La dénomination ne peut pas dépasser 80 caractères.";

            if (_appareil.RefType <= 0)
                return "Veuillez sélectionner un type d'appareil.";
            if (_appareil.RefZone <= 0)
                return "Veuillez sélectionner une zone.";

            if (_appareil.Quantite < 1 || _appareil.Quantite > 200)
                return "La quantité doit être comprise entre 1 et 200.";

            if (_appareil.Puissance.HasValue)
            {
                if (_appareil.Puissance.Value <= 0)
                    return "La puissance doit être strictement supérieure à 0 W.";
                if (_appareil.Puissance.Value > 999999.999m)
                    return "La puissance ne peut pas dépasser 999 999,999 W.";
            }

            if (_appareil.Consommation.HasValue)
            {
                if (_appareil.Consommation.Value <= 0)
                    return "La consommation doit être strictement supérieure à 0 kW/h.";
                if (_appareil.Consommation.Value > 999.999999m)
                    return "La consommation ne peut pas dépasser 999,999999 kW/h.";
            }

            if (_appareil.Puissance.HasValue && _appareil.Consommation.HasValue)
                return "La puissance et la consommation de l'appareil ne peuvent pas être définies simultanément.";

            if (!_appareil.Puissance.HasValue && !_appareil.Consommation.HasValue)
            {
                if (!_consommationTheorique.HasValue)
                    return "Si l'appareil n'a pas de puissance ni de consommation, son type d'appareil doit en avoir une.";
            }

            return null;
        }

        public ResultatValidation ValiderComplet()
        {
            string erreur = Valider();
            return erreur == null ? ResultatValidation.Valide() : ResultatValidation.Invalide(erreur);
        }
    }

    public class ValidateurUtilisation : IValidable
    {
        private readonly Utilisation _utilisation;

        private readonly short _quantiteMaxAppareil;

        public ValidateurUtilisation(Utilisation utilisation, short quantiteMaxAppareil)
        {
            _utilisation = utilisation;
            _quantiteMaxAppareil = quantiteMaxAppareil;
        }

        public string Valider()
        {
            if (_utilisation == null) return "L'utilisation ne peut pas être nulle.";

            if (_utilisation.Quantite < 1)
                return "La quantité utilisée doit être au moins 1.";
            if (_utilisation.Quantite > _quantiteMaxAppareil)
                return $"La quantité utilisée ne peut pas dépasser la quantité disponible ({_quantiteMaxAppareil}).";

            if (_utilisation.Pourcentage < 0.001 || _utilisation.Pourcentage > 1.0)
                return "Le pourcentage d'utilisation doit être compris entre 0,1% et 100%.";

            if (_utilisation.FinPeriode <= _utilisation.DebutPeriode)
                return "La date de fin doit être strictement postérieure à la date de début.";

            return null;
        }

        public ResultatValidation ValiderComplet()
        {
            string erreur = Valider();
            return erreur == null ? ResultatValidation.Valide() : ResultatValidation.Invalide(erreur);
        }
    }

    public static class FormateurValeurs
    {

        public static bool TryParseDecimal(string texte, out decimal valeur)
        {
            string texteNormalise = (texte ?? string.Empty).Trim().Replace(',', '.');
            return decimal.TryParse(texteNormalise,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out valeur);
        }

        public static bool TryParseDouble(string texte, out double valeur)
        {
            string texteNormalise = (texte ?? string.Empty).Trim().Replace(',', '.');
            return double.TryParse(texteNormalise,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                CultureInfo.InvariantCulture,
                out valeur);
        }

        public static string FormatDecimalOuNA(decimal? valeur, string format = "0.000000")
        {
            return valeur.HasValue ? valeur.Value.ToString(format, CultureInfo.InvariantCulture) : "N.A.";
        }
    }
}
