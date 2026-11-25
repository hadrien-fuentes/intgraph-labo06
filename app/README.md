# Éditeur de plans PIPETOR — V4

Application WPF C# pour Windows 11. Le périmètre est décrit dans [la spécification V4](../doc/SPECIFICATIONv4.md).

## Lancer

Installer le SDK .NET 10 avec WPF sur Windows 11, puis exécuter :

```powershell
dotnet run --project app/PlateEditor.csproj
```

Depuis ce dossier, la commande devient `dotnet run --project PlateEditor.csproj`.

**Fichier → Nouveau** affiche un aperçu de chacun des six formats. Chaque format offre les machines PIPETOR 3, 6 et 9. Le dialogue affiche la capacité du support et le nombre de réactifs qui seront chargés par défaut. La plaque 96 et la PIPETOR 6 sont présélectionnées au premier lancement.

Le fichier `%APPDATA%\PlateEditor\machine.config` contient les réactifs par défaut de chaque modèle de machine. Chaque nouveau plan reçoit une copie de la configuration de sa machine. Un ancien `machine.config` est reconnu comme configuration du modèle historique. Dans la fenêtre **Réactifs**, **Par défaut ▾** permet de charger et d’enregistrer les réglages de la machine du plan après confirmation.

- **Charger la configuration par défaut dans ce plan** (20.10.75) — appliquée au plan avec **Valider**, les réactifs de même nom gardent leurs volumes ;
- **Enregistrer ces réactifs comme configuration par défaut** (20.10.76).

Les noms de réactifs font 1 à 40 caractères ; la description est facultative.

## Référentiel PIPETOR et fichiers HTS

Le [catalogue intégré](PipetorDefaults.xml) contient les six supports et les trois machines. La capacité officielle est fixée par le support. Les réglages locaux contiennent les réactifs par défaut de chaque machine et les noms des champs de traçabilité.

Le support est écrit dans l’attribut `format` de `PlateExperiment` avec l’un des codes `24`, `48`, `96`, `384`, `H100` ou `R72`. Le modèle est écrit dans l’attribut `model` de `MachineConfig` avec l’un des codes `3`, `6` ou `9`. Sur le nid d’abeilles et le rotor, les identifiants de position sont numériques.

Un plan historique muni d’une `MachineConfig` sans ces deux attributs s’ouvre avec la plaque 96 et la PIPETOR 6. L’enregistrement écrit alors `format="96"` et `model="6"`. Les fichiers de l’ancienne démonstration sont refusés avec un message explicite.

## Organisation de l’écran

- **Barre d'outils** : Nouveau, Ouvrir, Enregistrer · Annuler, Rétablir · Couper, Copier, Coller, Déplacer · Dégradé, Réactifs · Récapitulatif, Imprimer. La barre s’adapte à la largeur disponible. Le titre indique le nom du fichier et signale les modifications par un astérisque.
- **Support** — vues *Secteurs* et *Mélange*, légende des états et composition au survol. Les boutons − et + ou Ctrl+molette changent le zoom. **Ajuster** affiche tout le support.
- **Panneau Sélection**. Les champs de volume et les curseurs sont synchronisés. Le total, la barre de capacité et la couleur du mélange sont mis à jour pendant la saisie. Le total, la capacité et « Appliquer » restent visibles quand la liste des réactifs défile. « Appliquer » est grisé en cas de saisie invalide ou de dépassement. Un changement de sélection demande confirmation avant d’abandonner une saisie en attente.
- **Béchers à installer** — volet ouvert par défaut avec la disposition de la machine, la couleur et la quantité à préparer. La roue dentée ouvre la configuration des réactifs.
- **Contrôle du plan** — compteurs de positions remplies et en dépassement. Le récapitulatif et la traçabilité sont accessibles depuis le menu.

## Gestes principaux (aussi dans Aide → Gestes et raccourcis, F1)

- Cliquer ou utiliser Ctrl+clic sur tous les supports. Sur les plaques rectangulaires, glisser ou utiliser Maj+clic pour un rectangle, cliquer sur un repère pour sélectionner sa ligne ou sa colonne, ou utiliser ◢ ou Ctrl+A pour toute la plaque.
- Saisie continue au clavier : taper un chiffre sur la plaque ouvre la saisie du premier réactif (aussi Entrée, F2 ou double-clic) ; Tab ou ↑/↓ changent de réactif ; Entrée applique et passe au puits suivant (A1 → A2 … A12 → B1) ; Maj+Entrée applique sans avancer ; Échap abandonne. Virgule ou point acceptés.
- Panneau **Béchers à installer** : position de chaque réactif sur la machine et quantité à préparer.
- Fenêtre **Traçabilité** (menu Outils) : une ligne par champ, nom et valeur, avec des suggestions (Opérateur, Lot…) ; les valeurs sont facultatives. Comme pour les réactifs, chaque plan a ses propres champs : un nouveau plan reçoit les champs par défaut (section `ContextualDataConfig` de `machine.config`), et **Par défaut ▾** permet de charger les noms de champs par défaut dans le plan ou d'enregistrer les noms des champs du plan comme champs par défaut. Seuls les noms (clés) sont enregistrés par défaut, jamais les valeurs. Dans le `.hts`, chaque champ devient `<Entry key="…">valeur</Entry>` dans `ContextualData`, y compris un champ vide.
- Ctrl+C puis Ctrl+V colle une position sur toutes les destinations sélectionnées. Sur les plaques rectangulaires, copier ou couper un bloc puis le coller à partir de son nouveau coin supérieur gauche. Ctrl+M déplace un bloc. Suppr vide la sélection sur tous les supports.
- **Dégradé** (Ctrl+G) sur les plaques rectangulaires, à partir des coins supérieur gauche, supérieur droit et inférieur gauche de la plaque entière ou de la zone sélectionnée (une ligne ou une colonne : ses deux extrémités). La fenêtre rappelle les références et annonce les dépassements, qui peuvent être ajustés proportionnellement.
- Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+Maj+S pour le fichier. Enregistrer un plan qui contient des puits en dépassement demande confirmation avec leur nombre.
- Un `.hts` sans `MachineConfig` est refusé ; à l'ouverture, volumes trop précis et couleurs transparentes sont corrigés et listés.
- Le récapitulatif et la fiche imprimée donnent le volume total de chaque réactif à préparer.
- Configuration des réactifs : renommer garde les volumes ; le bouton ⇄ échange deux emplacements sans toucher aux volumes ; la corbeille libère un emplacement (avertissement avec le nombre de puits concernés et possibilité de renoncer).

## Mode Vim

Activer **Affichage → Mode Vim**. L’en-tête indique le mode et le repère du curseur. Les raccourcis agissent quand la plaque reçoit le clavier.

| Touches | Action |
| --- | --- |
| `h` `j` `k` `l` | Gauche, bas, haut, droite sur les plaques rectangulaires. Sur le nid d’abeilles et le rotor, `h` et `k` reculent dans l’ordre des positions, `j` et `l` avancent. |
| `gg` / `G` | Première ou dernière position. |
| `i` | Ouvrir la saisie des volumes. Entrée applique et avance sur une position individuelle. Échap abandonne la saisie et revient à la plaque. |
| `v` | Entrer en mode Sélection. Sur une grille, déplacer le curseur pour étendre le rectangle. Sur le nid d’abeilles et le rotor, déplacer le curseur puis appuyer sur Espace pour ajouter ou retirer une position. Échap revient à Normal. |
| `y` / `p` | Copier la sélection ou coller. En mode Normal, `p` colle à partir du curseur. En mode Sélection, il colle sur les cibles sélectionnées. |
| `u` / Ctrl+Y | Annuler ou rétablir. Ctrl+R ouvre le récapitulatif. |
| `:goto P24` / `:goto 57` | Rejoindre un repère du support actif. |
| `:w` / `:q` / `:wq` | Enregistrer, fermer, ou enregistrer puis fermer. |

Taper `:` pour ouvrir la commande. Entrée l’exécute et Échap la ferme. Les raccourcis habituels restent disponibles dans la saisie et dans les fenêtres de dialogue.

## Vérification

```powershell
dotnet build app/PlateEditor.csproj
dotnet run --project app/Verification/Verification.csproj
```

Voir [VERIFICATION.md](VERIFICATION.md) pour le suivi des exigences. La compilation et les contrôles du modèle/XML ont été exécutés sur Linux. Les gestes WPF, l’impression et les critères chronométrés restent à valider sur Windows 11 à 1920 × 1080 et 125 %.

Les anciens `.hts` sans `MachineConfig` sont refusés (40.10.86) et les `.PLN` sont une évolution reportée.
