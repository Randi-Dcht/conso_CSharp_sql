using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Consommation.Depots;
using Consommation.Modeles;
using Consommation.Validation;
using GEBD.MySql;

namespace Consommation.Vues
{

    public partial class Fenetreprincipale : Window
    {

        private readonly Db _baseDeDonnees;

        private readonly DepotZone _depotZone;
        private readonly DepotTypeAppareil _depotTypeAppareil;
        private readonly DepotAppareil _depotAppareil;
        private readonly DepotUtilisation _depotUtilisation;

        private static readonly Zone _zoneToutes = new Zone(0, "— Toutes les zones —", string.Empty);

        public Fenetreprincipale()
        {
            InitializeComponent();

            var parametresConnexion = DbSettings.Create(
                serverAddress: "localhost",
                userName: "u_conso",
                password: "mZTCucb92GrfbURt",
                dbName: "consommation"
            );

            _baseDeDonnees = new Db(parametresConnexion);

            _depotZone = new DepotZone(_baseDeDonnees);
            _depotTypeAppareil = new DepotTypeAppareil(_baseDeDonnees);
            _depotAppareil = new DepotAppareil(_baseDeDonnees);
            _depotUtilisation = new DepotUtilisation(_baseDeDonnees);

            ChargerZones();
            ChargerTypes();
            ChargerZonesFiltres();
        }

        private void OnOngletChange(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl onglets && onglets.SelectedItem is TabItem onglet)
            {

                string entete = onglet.Header?.ToString() ?? string.Empty;
                if (entete.Contains("Zone")) ChargerZones();
                else if (entete.Contains("Type")) ChargerTypes();
                else if (entete.Contains("Appareil")) ChargerAppareils();
                else if (entete.Contains("Rapport")) ChargerZonesRapport();
            }
        }

        private void ChargerZones()
        {
            try
            {
                var zones = _depotZone.ObtenirToutesLesZones();
                GrilleZones.ItemsSource = zones;
                AfficherStatut($"{zones.Count} zone(s) chargée(s).");
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors du chargement des zones : {ex.Message}");
            }
        }

        private void OnZoneSelectionnee(object sender, SelectionChangedEventArgs e)
        {
            bool aSelection = GrilleZones.SelectedItem is Zone;
            BtnModifierZone.IsEnabled = aSelection;
            BtnSupprimerZone.IsEnabled = aSelection;
        }

        private void OnAjouterZone(object sender, RoutedEventArgs e)
        {
            var dialogue = new DialogueZone(null, _depotZone);
            dialogue.Owner = this;

            if (dialogue.ShowDialog() == true)
            {
                ChargerZones();
                ChargerZonesFiltres();
                AfficherStatut($"Zone \"{dialogue.ZoneResultat.Nom}\" ajoutée avec succès.");
            }
        }

        private void OnModifierZone(object sender, RoutedEventArgs e)
        {

            if (!(GrilleZones.SelectedItem is Zone zoneSelectionnee))
            {
                MessageBox.Show("Veuillez sélectionner une zone à modifier.", "Aucune sélection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialogue = new DialogueZone(zoneSelectionnee, _depotZone);
            dialogue.Owner = this;

            if (dialogue.ShowDialog() == true)
            {
                ChargerZones();
                ChargerZonesFiltres();
                AfficherStatut($"Zone \"{dialogue.ZoneResultat.Nom}\" modifiée avec succès.");
            }
        }

        private void OnSupprimerZone(object sender, RoutedEventArgs e)
        {

            if (!(GrilleZones.SelectedItem is Zone zoneSelectionnee))
            {
                MessageBox.Show("Veuillez sélectionner une zone à supprimer.", "Aucune sélection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirmation = MessageBox.Show(
                $"Voulez-vous vraiment supprimer la zone \"{zoneSelectionnee.Nom}\" ?\n\n" +
                "Cette action est irréversible.",
                "Confirmer la suppression",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes) return;

            try
            {
                bool supprime = _depotZone.SupprimerZone(zoneSelectionnee.Id);
                if (supprime)
                {
                    ChargerZones();
                    ChargerZonesFiltres();
                    AfficherStatut($"Zone \"{zoneSelectionnee.Nom}\" supprimée.");
                }
                else
                {
                    MessageBox.Show(
                        $"Impossible de supprimer la zone \"{zoneSelectionnee.Nom}\".\n\n" +
                        "Des appareils sont encore associés à cette zone.\n" +
                        "Supprimez d'abord les appareils concernés.",
                        "Suppression impossible",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors de la suppression : {ex.Message}");
            }
        }

        private void ChargerTypes()
        {
            try
            {
                var types = _depotTypeAppareil.ObtenirTousLesTypes();

                var lignesAffichage = types.Select(t => new
                {
                    t.Id,
                    t.Nom,
                    t.Commentaire,
                    t.FacteurDeMarche,
                    ConsommationTheorique = t.ConsommationTheorique.HasValue
                        ? t.ConsommationTheorique.Value.ToString("0.000000", CultureInfo.InvariantCulture) + " kW/h"
                        : "N.A."
                }).ToList();

                GrilleTypes.ItemsSource = lignesAffichage;

                GrilleTypes.Tag = types;
                AfficherStatut($"{types.Count} type(s) chargé(s).");
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors du chargement des types : {ex.Message}");
            }
        }

        private void OnTypeSelectionne(object sender, SelectionChangedEventArgs e)
        {
            bool aSelection = GrilleTypes.SelectedItem != null;
            BtnModifierType.IsEnabled = aSelection;
            BtnSupprimerType.IsEnabled = aSelection;
        }

        private void OnAjouterType(object sender, RoutedEventArgs e)
        {
            var dialogue = new DialogueTypeAppareil(null, _depotTypeAppareil);
            dialogue.Owner = this;

            if (dialogue.ShowDialog() == true)
            {
                ChargerTypes();
                AfficherStatut($"Type \"{dialogue.TypeResultat.Nom}\" ajouté avec succès.");
            }
        }

        private void OnModifierType(object sender, RoutedEventArgs e)
        {

            if (GrilleTypes.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un type à modifier.", "Aucune sélection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int idSelectionne = (int)GrilleTypes.SelectedItem.GetType()
                .GetProperty("Id").GetValue(GrilleTypes.SelectedItem);

            var typeComplet = _depotTypeAppareil.ObtenirTypeParId(idSelectionne);
            if (typeComplet == null)
            {
                AfficherErreur("Impossible de charger le type sélectionné.");
                return;
            }

            var dialogue = new DialogueTypeAppareil(typeComplet, _depotTypeAppareil);
            dialogue.Owner = this;

            if (dialogue.ShowDialog() == true)
            {
                ChargerTypes();
                AfficherStatut($"Type \"{dialogue.TypeResultat.Nom}\" modifié avec succès.");
            }
        }

        private void OnSupprimerType(object sender, RoutedEventArgs e)
        {
            if (GrilleTypes.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un type à supprimer.", "Aucune sélection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int idSelectionne = (int)GrilleTypes.SelectedItem.GetType()
                .GetProperty("Id").GetValue(GrilleTypes.SelectedItem);
            string nomSelectionne = GrilleTypes.SelectedItem.GetType()
                .GetProperty("Nom").GetValue(GrilleTypes.SelectedItem)?.ToString() ?? string.Empty;

            var confirmation = MessageBox.Show(
                $"Voulez-vous vraiment supprimer le type \"{nomSelectionne}\" ?",
                "Confirmer la suppression",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes) return;

            bool supprime = _depotTypeAppareil.SupprimerTypeAppareil(idSelectionne);
            if (supprime)
            {
                ChargerTypes();
                AfficherStatut($"Type \"{nomSelectionne}\" supprimé.");
            }
            else
            {
                MessageBox.Show(
                    $"Impossible de supprimer le type \"{nomSelectionne}\".\n\nDes appareils référencent encore ce type.",
                    "Suppression impossible", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChargerAppareils()
        {
            try
            {
                int idZone = 0;
                if (FiltreZoneAppareils.SelectedItem is Zone zoneFiltree && zoneFiltree.Id > 0)
                    idZone = zoneFiltree.Id;

                var appareils = _depotAppareil.ObtenirAppareilsParZone(idZone);
                GrilleAppareils.ItemsSource = appareils;
                AfficherStatut($"{appareils.Count} appareil(s) affiché(s).");
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur chargement appareils : {ex.Message}");
            }
        }

        private void ChargerZonesFiltres()
        {
            var zones = _depotZone.ObtenirToutesLesZones();
            var zonesAvecToutes = new List<Zone> { _zoneToutes };
            zonesAvecToutes.AddRange(zones);
            FiltreZoneAppareils.ItemsSource = zonesAvecToutes;
            FiltreZoneAppareils.SelectedIndex = 0;
        }

        private void ChargerZonesRapport()
        {
            var zones = _depotZone.ObtenirToutesLesZones();
            SelectZoneRapport.ItemsSource = zones;
            if (zones.Count > 0)
                SelectZoneRapport.SelectedIndex = 0;

            if (!DateDebutRapport.SelectedDate.HasValue)
                DateDebutRapport.SelectedDate = DateTime.Today;
            if (!DateFinRapport.SelectedDate.HasValue)
                DateFinRapport.SelectedDate = DateTime.Today;
        }

        private void OnFiltreZoneAppareils(object sender, SelectionChangedEventArgs e)
        {
            ChargerAppareils();
        }

        private void OnAppareilSelectionne(object sender, SelectionChangedEventArgs e)
        {
            bool aSelection = GrilleAppareils.SelectedItem is Appareil;
            BtnSupprimerAppareil.IsEnabled = aSelection;
            BtnAjouterUtilisation.IsEnabled = aSelection;

            if (GrilleAppareils.SelectedItem is Appareil appareilSelectionne)
            {
                TitreUtilisations.Text = $"Utilisations de « {appareilSelectionne.Denomination} » ({appareilSelectionne.NomZone})";
                ChargerUtilisationsAppareil(appareilSelectionne.Id);
            }
            else
            {
                TitreUtilisations.Text = "Utilisations de l'appareil sélectionné";
                GrilleUtilisations.ItemsSource = null;
            }
        }

        private void ChargerUtilisationsAppareil(int idAppareil)
        {
            try
            {
                var utilisations = _depotUtilisation.ObtenirUtilisationsParAppareil(idAppareil);
                GrilleUtilisations.ItemsSource = utilisations;
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur chargement utilisations : {ex.Message}");
            }
        }

        private void OnAjouterAppareil(object sender, RoutedEventArgs e)
        {
            var zones = _depotZone.ObtenirToutesLesZones();
            var types = _depotTypeAppareil.ObtenirTousLesTypes();

            if (zones.Count == 0)
            {
                MessageBox.Show("Vous devez créer au moins une zone avant d'ajouter un appareil.",
                    "Zones manquantes", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (types.Count == 0)
            {
                MessageBox.Show("Vous devez créer au moins un type d'appareil avant d'ajouter un appareil.",
                    "Types manquants", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialogue = new DialogueAppareil(null, zones, types, _depotAppareil, _depotTypeAppareil);
            dialogue.Owner = this;

            if (dialogue.ShowDialog() == true)
            {
                ChargerAppareils();
                AfficherStatut($"Appareil \"{dialogue.AppareilResultat.Denomination}\" ajouté.");
            }
        }

        private void OnSupprimerAppareil(object sender, RoutedEventArgs e)
        {

            if (!(GrilleAppareils.SelectedItem is Appareil appareilSelectionne))
            {
                MessageBox.Show("Veuillez sélectionner un appareil à supprimer.", "Aucune sélection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirmation = MessageBox.Show(
                $"Voulez-vous vraiment supprimer l'appareil \"{appareilSelectionne.Denomination}\" ?\n\n" +
                "ATTENTION : Toutes les utilisations enregistrées pour cet appareil seront également supprimées (suppression en cascade).",
                "Confirmer la suppression en cascade",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes) return;

            bool supprime = _depotAppareil.SupprimerAppareilAvecCascade(appareilSelectionne.Id);
            if (supprime)
            {
                ChargerAppareils();
                AfficherStatut($"Appareil \"{appareilSelectionne.Denomination}\" et ses utilisations supprimés.");
            }
            else
            {
                AfficherErreur("Erreur lors de la suppression de l'appareil.");
            }
        }

        private void OnAjouterUtilisation(object sender, RoutedEventArgs e)
        {

            if (!(GrilleAppareils.SelectedItem is Appareil appareilSelectionne))
            {
                MessageBox.Show("Veuillez sélectionner un appareil.", "Aucune sélection",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialogue = new DialogueUtilisation(appareilSelectionne, _depotUtilisation);
            dialogue.Owner = this;

            if (dialogue.ShowDialog() == true)
            {

                ChargerUtilisationsAppareil(appareilSelectionne.Id);
                AfficherStatut($"Utilisation enregistrée pour \"{appareilSelectionne.Denomination}\".");
            }
        }

        private void OnCalculerRapport(object sender, RoutedEventArgs e)
        {

            if (!(SelectZoneRapport.SelectedItem is Zone zoneSelectionnee))
            {
                MessageBox.Show("Veuillez sélectionner une zone pour le rapport.", "Zone manquante",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!DateDebutRapport.SelectedDate.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner une date de début.", "Date manquante",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!DateFinRapport.SelectedDate.HasValue)
            {
                MessageBox.Show("Veuillez sélectionner une date de fin.", "Date manquante",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime dateDebut = DateDebutRapport.SelectedDate.Value.Date;
            DateTime dateFin = DateFinRapport.SelectedDate.Value.Date.AddDays(1).AddSeconds(-1);

            if (dateFin < dateDebut)
            {
                MessageBox.Show("La date de fin doit être supérieure ou égale à la date de début.",
                    "Dates invalides", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var resultats = _depotUtilisation.CalculerConsommationEffective(
                    zoneSelectionnee.Id, dateDebut, dateFin);

                GrilleRapport.ItemsSource = resultats;

                decimal total = resultats.Sum(r => r.ConsommationKwh);
                TxtTotalRapport.Text = $"Total pour la zone \"{zoneSelectionnee.Nom}\" " +
                    $"du {dateDebut:dd/MM/yyyy} au {DateFinRapport.SelectedDate.Value:dd/MM/yyyy} : " +
                    $"{total.ToString("0.000000", CultureInfo.InvariantCulture)} kW/h";

                AfficherStatut($"Rapport calculé : {resultats.Count} appareil(s), total {total:0.00} kW/h.");
            }
            catch (Exception ex)
            {
                AfficherErreur($"Erreur lors du calcul : {ex.Message}");
            }
        }

        private void AfficherStatut(string message)
        {
            BarreEtat.Text = $"[{DateTime.Now:HH:mm:ss}] {message}";
        }

        private void AfficherErreur(string message)
        {
            BarreEtat.Text = $"ERREUR : {message}";
            BarreEtat.Foreground = System.Windows.Media.Brushes.OrangeRed;
        }

        protected override void OnClosed(EventArgs e)
        {
            _baseDeDonnees?.Dispose();
            base.OnClosed(e);
        }
    }
}
