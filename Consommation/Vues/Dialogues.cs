using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Consommation.Depots;
using Consommation.Modeles;
using Consommation.Validation;

namespace Consommation.Vues
{

    public abstract class DialogueSaisieBase : Window
    {

        protected TextBlock _txtErreur;

        protected DialogueSaisieBase()
        {
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            WindowStyle = WindowStyle.ToolWindow;
        }

        protected void AfficherErreur(string message)
        {
            if (_txtErreur != null)
            {
                _txtErreur.Text = message;
                _txtErreur.Visibility = Visibility.Visible;
            }
        }

        protected void EffacerErreur()
        {
            if (_txtErreur != null)
            {
                _txtErreur.Text = string.Empty;
                _txtErreur.Visibility = Visibility.Collapsed;
            }
        }

        protected abstract void ValiderEtConfirmer();
    }

    public class DialogueZone : DialogueSaisieBase
    {
        private readonly DepotZone _depotZone;
        private readonly Zone _zoneExistante;

        private TextBox _champNom;
        private TextBox _champCommentaire;

        public Zone ZoneResultat { get; private set; }

        public DialogueZone(Zone zoneExistante, DepotZone depotZone)
        {
            _zoneExistante = zoneExistante;
            _depotZone = depotZone;

            Title = zoneExistante == null ? "Ajouter une zone" : "Modifier la zone";
            Width = 450;
            Height = 300;

            ConstruireInterface();

            if (zoneExistante != null)
            {
                _champNom.Text = zoneExistante.Nom;
                _champCommentaire.Text = zoneExistante.Commentaire;
            }
        }

        private void ConstruireInterface()
        {
            var grille = new Grid { Margin = new Thickness(16) };
            grille.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grille.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grille.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grille.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grille.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grille.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            grille.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            AjouterLabel(grille, "Nom * :", 0, 0);
            _champNom = new TextBox { MaxLength = 40, Margin = new Thickness(0, 4, 0, 4) };
            Grid.SetRow(_champNom, 0); Grid.SetColumn(_champNom, 1);
            grille.Children.Add(_champNom);

            AjouterLabel(grille, "Commentaire :", 1, 0);
            _champCommentaire = new TextBox
            {
                AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                Height = 80,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Margin = new Thickness(0, 4, 0, 4)
            };
            Grid.SetRow(_champCommentaire, 1); Grid.SetRowSpan(_champCommentaire, 2);
            Grid.SetColumn(_champCommentaire, 1);
            grille.Children.Add(_champCommentaire);

            _txtErreur = new TextBlock
            {
                Foreground = Brushes.Red,
                TextWrapping = TextWrapping.Wrap,
                Visibility = Visibility.Collapsed,
                Margin = new Thickness(0, 4, 0, 4)
            };
            Grid.SetRow(_txtErreur, 3); Grid.SetColumnSpan(_txtErreur, 2);
            grille.Children.Add(_txtErreur);

            var panneauBoutons = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 8, 0, 0)
            };
            var btnOk = new Button { Content = "✔ Enregistrer", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnOk.Click += (s, e) => ValiderEtConfirmer();
            var btnAnnuler = new Button { Content = "✖ Annuler", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnAnnuler.Click += (s, e) => { DialogResult = false; Close(); };
            panneauBoutons.Children.Add(btnOk);
            panneauBoutons.Children.Add(btnAnnuler);
            Grid.SetRow(panneauBoutons, 4); Grid.SetColumnSpan(panneauBoutons, 2);
            grille.Children.Add(panneauBoutons);

            Content = grille;
        }

        protected override void ValiderEtConfirmer()
        {
            EffacerErreur();

            var zone = new Zone
            {
                Id = _zoneExistante?.Id ?? 0,
                Nom = _champNom.Text?.Trim() ?? string.Empty,
                Commentaire = _champCommentaire.Text?.Trim() ?? string.Empty
            };

            var validateur = new ValidateurZone(zone);
            string erreur = validateur.Valider();
            if (erreur != null) { AfficherErreur(erreur); return; }

            if (_depotZone.NomExisteDeja(zone.Nom, zone.Id))
            {
                AfficherErreur($"Une zone avec le nom \"{zone.Nom}\" existe déjà.");
                return;
            }

            if (_zoneExistante == null)
            {
                int nouvelId = _depotZone.AjouterZone(zone);
                if (nouvelId <= 0) { AfficherErreur("Erreur lors de l'insertion en base de données."); return; }
                zone.Id = nouvelId;
            }
            else
            {
                if (!_depotZone.ModifierZone(zone)) { AfficherErreur("Erreur lors de la mise à jour."); return; }
            }

            ZoneResultat = zone;
            DialogResult = true;
            Close();
        }

        private void AjouterLabel(Grid grille, string texte, int ligne, int colonne)
        {
            var label = new TextBlock
            {
                Text = texte,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 4, 8, 4)
            };
            Grid.SetRow(label, ligne); Grid.SetColumn(label, colonne);
            grille.Children.Add(label);
        }
    }

    public class DialogueTypeAppareil : DialogueSaisieBase
    {
        private readonly DepotTypeAppareil _depotType;
        private readonly TypeAppareil _typeExistant;

        private TextBox _champNom;
        private TextBox _champCommentaire;
        private TextBox _champFacteurDeMarche;
        private TextBox _champPuissance;
        private TextBox _champConsommation;
        private RadioButton _radioPuissance;
        private RadioButton _radioConsommation;
        private RadioButton _radioNiLunNiLautre;

        public TypeAppareil TypeResultat { get; private set; }

        public DialogueTypeAppareil(TypeAppareil typeExistant, DepotTypeAppareil depotType)
        {
            _typeExistant = typeExistant;
            _depotType = depotType;
            Title = typeExistant == null ? "Ajouter un type d'appareil" : "Modifier le type d'appareil";
            Width = 500;
            Height = 450;
            ConstruireInterface();

            if (typeExistant != null) PreremplirChamps();
        }

        private void ConstruireInterface()
        {
            var panneau = new StackPanel { Margin = new Thickness(16) };

            panneau.Children.Add(new TextBlock { Text = "Nom * (2 à 80 caractères) :", Margin = new Thickness(0, 4, 0, 2) });
            _champNom = new TextBox { MaxLength = 80, Margin = new Thickness(0, 0, 0, 8) };
            panneau.Children.Add(_champNom);

            panneau.Children.Add(new TextBlock { Text = "Commentaire :", Margin = new Thickness(0, 4, 0, 2) });
            _champCommentaire = new TextBox
            {
                MaxLength = 65535, Height = 60, AcceptsReturn = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Margin = new Thickness(0, 0, 0, 8)
            };
            panneau.Children.Add(_champCommentaire);

            panneau.Children.Add(new TextBlock { Text = "Facteur de marche * (0,1 à 100, ex: 50) :", Margin = new Thickness(0, 4, 0, 2) });
            _champFacteurDeMarche = new TextBox { MaxLength = 6, Margin = new Thickness(0, 0, 0, 8) };
            panneau.Children.Add(_champFacteurDeMarche);

            panneau.Children.Add(new TextBlock { Text = "Données énergétiques :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 4) });
            _radioNiLunNiLautre = new RadioButton { Content = "Ni puissance ni consommation", IsChecked = true, Margin = new Thickness(0, 2, 0, 2) };
            _radioNiLunNiLautre.Checked += (s, e) => { _champPuissance.IsEnabled = false; _champConsommation.IsEnabled = false; };
            panneau.Children.Add(_radioNiLunNiLautre);

            var panneauPuissance = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
            _radioPuissance = new RadioButton { Content = "Puissance (W) :", Width = 130, VerticalAlignment = VerticalAlignment.Center };
            _radioPuissance.Checked += (s, e) => { _champPuissance.IsEnabled = true; _champConsommation.IsEnabled = false; };
            _champPuissance = new TextBox { Width = 150, MaxLength = 13, IsEnabled = false };
            panneauPuissance.Children.Add(_radioPuissance);
            panneauPuissance.Children.Add(_champPuissance);
            panneau.Children.Add(panneauPuissance);

            var panneauConsommation = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 8) };
            _radioConsommation = new RadioButton { Content = "Consommation (kW/h) :", Width = 180, VerticalAlignment = VerticalAlignment.Center };
            _radioConsommation.Checked += (s, e) => { _champConsommation.IsEnabled = true; _champPuissance.IsEnabled = false; };
            _champConsommation = new TextBox { Width = 150, MaxLength = 13, IsEnabled = false };
            panneauConsommation.Children.Add(_radioConsommation);
            panneauConsommation.Children.Add(_champConsommation);
            panneau.Children.Add(panneauConsommation);

            _txtErreur = new TextBlock
            {
                Foreground = Brushes.Red, TextWrapping = TextWrapping.Wrap,
                Visibility = Visibility.Collapsed, Margin = new Thickness(0, 4, 0, 4)
            };
            panneau.Children.Add(_txtErreur);

            var panneauBoutons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var btnOk = new Button { Content = "✔ Enregistrer", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnOk.Click += (s, e) => ValiderEtConfirmer();
            var btnAnnuler = new Button { Content = "✖ Annuler", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnAnnuler.Click += (s, e) => { DialogResult = false; Close(); };
            panneauBoutons.Children.Add(btnOk);
            panneauBoutons.Children.Add(btnAnnuler);
            panneau.Children.Add(panneauBoutons);

            Content = new ScrollViewer { Content = panneau, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        }

        private void PreremplirChamps()
        {
            _champNom.Text = _typeExistant.Nom;
            _champCommentaire.Text = _typeExistant.Commentaire;
            _champFacteurDeMarche.Text = _typeExistant.FacteurDeMarcheAffichage.ToString("0.0", CultureInfo.InvariantCulture);

            if (_typeExistant.Puissance.HasValue)
            {
                _radioPuissance.IsChecked = true;
                _champPuissance.Text = _typeExistant.Puissance.Value.ToString("0.000", CultureInfo.InvariantCulture);
                _champPuissance.IsEnabled = true;
            }
            else if (_typeExistant.Consommation.HasValue)
            {
                _radioConsommation.IsChecked = true;
                _champConsommation.Text = _typeExistant.Consommation.Value.ToString("0.000000", CultureInfo.InvariantCulture);
                _champConsommation.IsEnabled = true;
            }
        }

        protected override void ValiderEtConfirmer()
        {
            EffacerErreur();

            if (!FormateurValeurs.TryParseDouble(_champFacteurDeMarche.Text, out double facteurAffichage))
            {
                AfficherErreur("Facteur de marche invalide. Exemple : 50 (pour 50%)");
                return;
            }
            if (facteurAffichage < 0.1 || facteurAffichage > 100.0)
            {
                AfficherErreur("Le facteur de marche doit être compris entre 0,1 et 100.");
                return;
            }
            double facteurDeMarche = facteurAffichage / 100.0;

            decimal? puissance = null;
            decimal? consommation = null;

            if (_radioPuissance.IsChecked == true)
            {
                if (!FormateurValeurs.TryParseDecimal(_champPuissance.Text, out decimal puissanceVal))
                {
                    AfficherErreur("Valeur de puissance invalide. Exemple : 1500.000");
                    return;
                }
                puissance = puissanceVal;
            }
            else if (_radioConsommation.IsChecked == true)
            {
                if (!FormateurValeurs.TryParseDecimal(_champConsommation.Text, out decimal consoVal))
                {
                    AfficherErreur("Valeur de consommation invalide. Exemple : 0.250000");
                    return;
                }
                consommation = consoVal;
            }

            var type = new TypeAppareil
            {
                Id = _typeExistant?.Id ?? 0,
                Nom = _champNom.Text?.Trim() ?? string.Empty,
                Commentaire = _champCommentaire.Text?.Trim() ?? string.Empty,
                FacteurDeMarche = facteurDeMarche,
                Puissance = puissance,
                Consommation = consommation
            };

            var validateur = new ValidateurTypeAppareil(type);
            string erreur = validateur.Valider();
            if (erreur != null) { AfficherErreur(erreur); return; }

            if (_depotType.NomExisteDeja(type.Nom, type.Id))
            {
                AfficherErreur($"Un type avec le nom \"{type.Nom}\" existe déjà.");
                return;
            }

            if (_typeExistant == null)
            {
                int nouvelId = _depotType.AjouterTypeAppareil(type);
                if (nouvelId <= 0) { AfficherErreur("Erreur lors de l'insertion."); return; }
                type.Id = nouvelId;
            }
            else
            {
                if (!_depotType.ModifierTypeAppareil(type)) { AfficherErreur("Erreur lors de la mise à jour."); return; }
            }

            TypeResultat = type;
            DialogResult = true;
            Close();
        }
    }

    public class DialogueAppareil : DialogueSaisieBase
    {
        private readonly DepotAppareil _depotAppareil;
        private readonly DepotTypeAppareil _depotTypeAppareil;
        private readonly List<Zone> _zones;
        private readonly List<TypeAppareil> _types;

        private TextBox _champDenomination;
        private ComboBox _comboBxZone;
        private ComboBox _comboBxType;
        private TextBox _champQuantite;
        private TextBox _champPuissance;
        private TextBox _champConsommation;
        private RadioButton _radioAucune;
        private RadioButton _radioPuissance;
        private RadioButton _radioConsommation;

        public Appareil AppareilResultat { get; private set; }

        public DialogueAppareil(Appareil appareilExistant, List<Zone> zones, List<TypeAppareil> types,
            DepotAppareil depotAppareil, DepotTypeAppareil depotTypeAppareil)
        {
            _zones = zones;
            _types = types;
            _depotAppareil = depotAppareil;
            _depotTypeAppareil = depotTypeAppareil;
            Title = "Ajouter un appareil";
            Width = 520;
            Height = 520;
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            var panneau = new StackPanel { Margin = new Thickness(16) };

            panneau.Children.Add(new TextBlock { Text = "Dénomination * (2 à 80 car.) :", Margin = new Thickness(0, 4, 0, 2) });
            _champDenomination = new TextBox { MaxLength = 80, Margin = new Thickness(0, 0, 0, 8) };
            panneau.Children.Add(_champDenomination);

            panneau.Children.Add(new TextBlock { Text = "Zone * :", Margin = new Thickness(0, 4, 0, 2) });
            _comboBxZone = new ComboBox { Margin = new Thickness(0, 0, 0, 8), DisplayMemberPath = "Nom", ItemsSource = _zones };
            panneau.Children.Add(_comboBxZone);

            panneau.Children.Add(new TextBlock { Text = "Type d'appareil * :", Margin = new Thickness(0, 4, 0, 2) });
            _comboBxType = new ComboBox { Margin = new Thickness(0, 0, 0, 8), DisplayMemberPath = "Nom", ItemsSource = _types };
            panneau.Children.Add(_comboBxType);

            panneau.Children.Add(new TextBlock { Text = "Quantité * (1 à 200) :", Margin = new Thickness(0, 4, 0, 2) });
            _champQuantite = new TextBox { MaxLength = 3, Text = "1", Margin = new Thickness(0, 0, 0, 8) };
            panneau.Children.Add(_champQuantite);

            panneau.Children.Add(new TextBlock { Text = "Données énergétiques spécifiques :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 4) });
            _radioAucune = new RadioButton { Content = "Utiliser celles du type", IsChecked = true, Margin = new Thickness(0, 2, 0, 2) };
            _radioAucune.Checked += (s, e) => { _champPuissance.IsEnabled = false; _champConsommation.IsEnabled = false; };
            panneau.Children.Add(_radioAucune);

            var pp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 2) };
            _radioPuissance = new RadioButton { Content = "Puissance (W) :", Width = 130, VerticalAlignment = VerticalAlignment.Center };
            _radioPuissance.Checked += (s, e) => { _champPuissance.IsEnabled = true; _champConsommation.IsEnabled = false; };
            _champPuissance = new TextBox { Width = 150, IsEnabled = false };
            pp.Children.Add(_radioPuissance); pp.Children.Add(_champPuissance);
            panneau.Children.Add(pp);

            var pc = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 2, 0, 8) };
            _radioConsommation = new RadioButton { Content = "Consommation (kW/h) :", Width = 180, VerticalAlignment = VerticalAlignment.Center };
            _radioConsommation.Checked += (s, e) => { _champConsommation.IsEnabled = true; _champPuissance.IsEnabled = false; };
            _champConsommation = new TextBox { Width = 150, IsEnabled = false };
            pc.Children.Add(_radioConsommation); pc.Children.Add(_champConsommation);
            panneau.Children.Add(pc);

            _txtErreur = new TextBlock
            {
                Foreground = Brushes.Red, TextWrapping = TextWrapping.Wrap,
                Visibility = Visibility.Collapsed, Margin = new Thickness(0, 4, 0, 4)
            };
            panneau.Children.Add(_txtErreur);

            var panneauBoutons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var btnOk = new Button { Content = "✔ Enregistrer", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnOk.Click += (s, e) => ValiderEtConfirmer();
            var btnAnnuler = new Button { Content = "✖ Annuler", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnAnnuler.Click += (s, e) => { DialogResult = false; Close(); };
            panneauBoutons.Children.Add(btnOk); panneauBoutons.Children.Add(btnAnnuler);
            panneau.Children.Add(panneauBoutons);

            Content = new ScrollViewer { Content = panneau };
        }

        protected override void ValiderEtConfirmer()
        {
            EffacerErreur();

            if (!(_comboBxZone.SelectedItem is Zone zoneSelectionnee))
            {
                AfficherErreur("Veuillez sélectionner une zone.");
                return;
            }
            if (!(_comboBxType.SelectedItem is TypeAppareil typeSelectionne))
            {
                AfficherErreur("Veuillez sélectionner un type d'appareil.");
                return;
            }

            if (!short.TryParse(_champQuantite.Text?.Trim(), out short quantite))
            {
                AfficherErreur("Quantité invalide. Entrez un nombre entier entre 1 et 200.");
                return;
            }

            decimal? puissance = null;
            decimal? consommation = null;
            if (_radioPuissance.IsChecked == true)
            {
                if (!FormateurValeurs.TryParseDecimal(_champPuissance.Text, out decimal p))
                {
                    AfficherErreur("Valeur de puissance invalide.");
                    return;
                }
                puissance = p;
            }
            else if (_radioConsommation.IsChecked == true)
            {
                if (!FormateurValeurs.TryParseDecimal(_champConsommation.Text, out decimal c))
                {
                    AfficherErreur("Valeur de consommation invalide.");
                    return;
                }
                consommation = c;
            }

            string denomination = _champDenomination.Text?.Trim() ?? string.Empty;

            if (_depotAppareil.DenominationExisteDansZone(denomination, zoneSelectionnee.Id))
            {
                AfficherErreur($"Un appareil \"{denomination}\" existe déjà dans la zone \"{zoneSelectionnee.Nom}\".");
                return;
            }

            var appareil = new Appareil
            {
                Denomination = denomination,
                RefZone = zoneSelectionnee.Id,
                RefType = typeSelectionne.Id,
                Quantite = quantite,
                Puissance = puissance,
                Consommation = consommation
            };

            var validateur = new ValidateurAppareil(appareil, typeSelectionne.ConsommationTheorique);
            string erreur = validateur.Valider();
            if (erreur != null) { AfficherErreur(erreur); return; }

            int nouvelId = _depotAppareil.AjouterAppareil(appareil);
            if (nouvelId <= 0) { AfficherErreur("Erreur lors de l'insertion en base de données."); return; }

            appareil.Id = nouvelId;
            AppareilResultat = appareil;
            DialogResult = true;
            Close();
        }
    }

    public class DialogueUtilisation : DialogueSaisieBase
    {
        private readonly DepotUtilisation _depotUtilisation;
        private readonly Appareil _appareil;

        private TextBox _champQuantite;
        private TextBox _champPourcentage;
        private DatePicker _champDateDebut;
        private TextBox _champHeureDebut;
        private DatePicker _champDateFin;
        private TextBox _champHeureFin;

        public DialogueUtilisation(Appareil appareil, DepotUtilisation depotUtilisation)
        {
            _appareil = appareil;
            _depotUtilisation = depotUtilisation;
            Title = $"Ajouter une utilisation — {appareil.Denomination}";
            Width = 480;
            Height = 420;
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            var panneau = new StackPanel { Margin = new Thickness(16) };

            panneau.Children.Add(new TextBlock
            {
                Text = $"Appareil : {_appareil.Denomination} ({_appareil.NomZone})\nQuantité disponible : {_appareil.Quantite}",
                Background = new SolidColorBrush(Color.FromRgb(235, 245, 251)),
                Padding = new Thickness(8),
                Margin = new Thickness(0, 0, 0, 12)
            });

            panneau.Children.Add(new TextBlock { Text = $"Quantité utilisée * (1 à {_appareil.Quantite}) :", Margin = new Thickness(0, 4, 0, 2) });
            _champQuantite = new TextBox { Text = "1", MaxLength = 3, Margin = new Thickness(0, 0, 0, 8) };
            panneau.Children.Add(_champQuantite);

            panneau.Children.Add(new TextBlock { Text = "Pourcentage d'utilisation * (0,1 à 100, ex: 75) :", Margin = new Thickness(0, 4, 0, 2) });
            _champPourcentage = new TextBox { Text = "100", MaxLength = 6, Margin = new Thickness(0, 0, 0, 8) };
            panneau.Children.Add(_champPourcentage);

            panneau.Children.Add(new TextBlock { Text = "Début de période * :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 4) });
            var panneauDebut = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            _champDateDebut = new DatePicker { SelectedDate = DateTime.Today, Width = 150, Margin = new Thickness(0, 0, 8, 0) };
            panneauDebut.Children.Add(_champDateDebut);
            panneauDebut.Children.Add(new TextBlock { Text = "Heure (HH:mm) :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
            _champHeureDebut = new TextBox { Text = "08:00", Width = 60 };
            panneauDebut.Children.Add(_champHeureDebut);
            panneau.Children.Add(panneauDebut);

            panneau.Children.Add(new TextBlock { Text = "Fin de période * :", FontWeight = FontWeights.Bold, Margin = new Thickness(0, 8, 0, 4) });
            var panneauFin = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            _champDateFin = new DatePicker { SelectedDate = DateTime.Today, Width = 150, Margin = new Thickness(0, 0, 8, 0) };
            panneauFin.Children.Add(_champDateFin);
            panneauFin.Children.Add(new TextBlock { Text = "Heure (HH:mm) :", VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 8, 0) });
            _champHeureFin = new TextBox { Text = "18:00", Width = 60 };
            panneauFin.Children.Add(_champHeureFin);
            panneau.Children.Add(panneauFin);

            _txtErreur = new TextBlock
            {
                Foreground = Brushes.Red, TextWrapping = TextWrapping.Wrap,
                Visibility = Visibility.Collapsed, Margin = new Thickness(0, 4, 0, 4)
            };
            panneau.Children.Add(_txtErreur);

            var panneauBoutons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var btnOk = new Button { Content = "✔ Enregistrer", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnOk.Click += (s, e) => ValiderEtConfirmer();
            var btnAnnuler = new Button { Content = "✖ Annuler", Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(4) };
            btnAnnuler.Click += (s, e) => { DialogResult = false; Close(); };
            panneauBoutons.Children.Add(btnOk); panneauBoutons.Children.Add(btnAnnuler);
            panneau.Children.Add(panneauBoutons);

            Content = new ScrollViewer { Content = panneau };
        }

        protected override void ValiderEtConfirmer()
        {
            EffacerErreur();

            if (!short.TryParse(_champQuantite.Text?.Trim(), out short quantite))
            {
                AfficherErreur("Quantité invalide. Entrez un nombre entier.");
                return;
            }

            if (!FormateurValeurs.TryParseDouble(_champPourcentage.Text, out double pourcentageAffichage))
            {
                AfficherErreur("Pourcentage invalide. Exemple : 75 (pour 75%)");
                return;
            }

            if (pourcentageAffichage < 0.1 || pourcentageAffichage > 100.0)
            {
                AfficherErreur("Le pourcentage doit être compris entre 0,1 et 100.");
                return;
            }

            double pourcentage = pourcentageAffichage / 100.0;

            if (!_champDateDebut.SelectedDate.HasValue || !_champDateFin.SelectedDate.HasValue)
            {
                AfficherErreur("Les deux dates sont obligatoires.");
                return;
            }

            if (!TimeSpan.TryParseExact(_champHeureDebut.Text?.Trim(), "hh\\:mm", CultureInfo.InvariantCulture, out TimeSpan heureDebut))
            {
                AfficherErreur("Heure de début invalide. Format attendu : HH:mm (ex: 08:30)");
                return;
            }
            if (!TimeSpan.TryParseExact(_champHeureFin.Text?.Trim(), "hh\\:mm", CultureInfo.InvariantCulture, out TimeSpan heureFin))
            {
                AfficherErreur("Heure de fin invalide. Format attendu : HH:mm (ex: 18:00)");
                return;
            }

            DateTime debutPeriode = _champDateDebut.SelectedDate.Value.Date + heureDebut;
            DateTime finPeriode = _champDateFin.SelectedDate.Value.Date + heureFin;

            var utilisation = new Utilisation
            {
                RefAppareil = _appareil.Id,
                Quantite = quantite,
                Pourcentage = pourcentage,
                DebutPeriode = debutPeriode,
                FinPeriode = finPeriode
            };

            var validateur = new ValidateurUtilisation(utilisation, _appareil.Quantite);
            string erreur = validateur.Valider();
            if (erreur != null) { AfficherErreur(erreur); return; }

            int nouvelId = _depotUtilisation.AjouterUtilisation(utilisation);
            if (nouvelId <= 0) { AfficherErreur("Erreur lors de l'enregistrement en base de données."); return; }

            DialogResult = true;
            Close();
        }
    }
}
