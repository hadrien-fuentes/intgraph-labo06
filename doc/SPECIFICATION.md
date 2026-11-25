# Spécification — Éditeur de plan d’expérience de criblage

**Auteur :** Hadrien Fuentes  
**Version :** 1.0 — projet à faire valider par le client  
**Objet :** application de bureau Windows 11 pour préparer une plaque de 96 puits et produire un plan XML `.hts` destiné à l’application de pilotage. Les choix encore à confirmer sont en annexe A, les évolutions envisagées hors de la première version en annexe B et les réponses du client en annexe C.

Les exigences ci-dessous décrivent ce que l’application doit faire. Chacune possède un critère d’acceptation qui servira au test final. Les choix encore ouverts sont décrits en annexe A et seront ajoutés aux exigences après accord écrit du client.

## Fonctionnalités

### 10 — Données du plan

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 10.10.10 | L’application doit représenter une plaque fixe de 8 lignes A–H et 12 colonnes 1–12. | Les 96 identifiants de A1 à H12 existent une fois chacun ; A0 et I1 sont refusés. |
| 10.10.20 | L’application doit associer à chaque puits zéro à six dépôts de réactifs configurés dans le plan. | Un puits vide et un puits contenant six réactifs se relisent sans perte ; un septième réactif est refusé. |
| 10.10.30 | L’application doit calculer le total d’un puits comme somme de ses dépôts, en µL. | Pour 25,0 et 10,5 µL, le total affiché est 35,5 µL ; il n’existe pas de total saisi séparément. |
| 10.10.40 | L’application doit utiliser une capacité fixe de 200,0 µL par puits. | Le seuil affiché et utilisé pour le diagnostic est 200,0 µL ; aucun réglage ne le modifie. |
| 10.10.50 | L’application doit refuser un volume saisi négatif ou non numérique. | Une saisie de −0,1 µL ou de texte laisse le puits inchangé et affiche une erreur. |
| 10.10.60 | L’application doit distinguer les états vide, rempli et en dépassement selon le total. | 0,0 = vide ; 0,1 à 200,0 = rempli ; 200,1 = dépassement. |
| 10.10.70 | L’application doit refuser une édition manuelle qui porterait un puits au-delà de 200,0 µL. | À partir de 190,0 µL, l’ajout de 10,1 µL affiche une erreur et laisse le puits inchangé. |
| 10.10.80 | L’application doit conserver les puits déjà en dépassement lors de la lecture d’un plan. | Un fichier contenant un puits à 200,1 µL s’ouvre avec un signalement ; ses volumes restent visibles et enregistrables. |
| 10.10.90 | L’application doit limiter la saisie des volumes au dixième de µL. | 0,1 µL est accepté ; 0,05 µL saisi est refusé sans modifier le puits. |

### 20 — Configuration des réactifs

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 20.10.10 | L’application doit présenter six emplacements physiques : 1–3 de haut en bas à gauche et 4–6 de haut en bas à droite. | La fenêtre de configuration et la fiche imprimée respectent cet ordre. |
| 20.10.20 | L’application doit permettre de laisser un emplacement vide. | Un emplacement vide est inutilisable pour un dépôt et absent du `.hts`. |
| 20.10.30 | L’application doit enregistrer pour chaque réactif configuré un nom, une description et une couleur opaque `#AARRGGBB`. | Le nom et la description saisis sont retrouvés ; `#FF205EE4` est accepté et une couleur mal formée ou non opaque est refusée. |
| 20.10.40 | L’application doit refuser les noms de réactifs vides ou dupliqués sans tenir compte de la casse. | `TbCl3` et `TBCL3` dans deux positions provoquent une erreur et ne sont pas enregistrés. |
| 20.10.50 | L’application doit conserver la configuration locale dans `machine.config` entre les sessions. | Après redémarrage, les positions, noms, descriptions et couleurs enregistrés sont retrouvés. |
| 20.10.60 | L’application doit démarrer avec une configuration vide si `machine.config` manque. | En l’absence du fichier, l’application démarre avec six emplacements vides. |
| 20.10.70 | L’application doit utiliser la configuration locale comme modèle lors de la création d’un nouveau plan. | Le nouveau plan reçoit une copie des six positions ; toute modification ultérieure de `machine.config` laisse ce plan inchangé. |
| 20.10.80 | L’application doit propager le renommage explicite d’un réactif à tous les dépôts du plan. | Après renommage, les volumes restent identiques et le nouveau nom apparaît dans tous les puits concernés. |
| 20.10.90 | L’application doit conserver les volumes lorsqu’un même réactif change d’emplacement. | Déplacer un réactif de 1 à 4 ne modifie aucun volume ; le `.hts` indique la position 4. |
| 20.10.100 | L’application doit avertir avant de retirer un réactif utilisé et permettre de renoncer. | L’avertissement donne son nom et le nombre de puits concernés ; Renoncer ne modifie rien. |
| 20.10.110 | L’application doit signaler un `machine.config` illisible et démarrer avec une configuration vide. | Le démarrage aboutit, un avertissement est affiché et le fichier illisible n’est pas écrasé. |

### 30 — Interface et édition

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 30.10.10 | L’application doit afficher la grille 8 × 12 avec repères A–H et 1–12. | Les 96 puits sont visibles et A1, A12, H1 et H12 sont localisables directement. |
| 30.10.20 | L’application doit rendre visibles les trois états des puits sans dépendre seulement de la couleur. | Une légende et un symbole ou contour distinguent vide, rempli et dépassement en niveaux de gris. |
| 30.10.30 | L’application doit afficher pour la sélection les dépôts, leurs volumes et le total. | Cliquer sur A1 affiche les valeurs exactes de A1 et sa capacité de 200,0 µL. |
| 30.10.40 | L’application doit proposer une vue en secteurs colorés proportionnels aux volumes par rapport à 200,0 µL. | Un puits à 50,0 µL d’un réactif montre un quart coloré et trois quarts neutres. |
| 30.10.50 | L’application doit donner une vue colorée du mélange de chaque puits pour le contrôle visuel. | Un puits vide reste neutre et un puits contenant un seul réactif reprend sa teinte ; le panneau de détails fournit les volumes exacts. |
| 30.10.60 | L’application doit permettre de sélectionner un puits, un rectangle, une ligne, une colonne ou toute la plaque. | Chaque geste sélectionne exactement les coordonnées attendues. |
| 30.10.70 | L’application doit appliquer une composition commune à la sélection en une seule opération. | Trois puits sélectionnés reçoivent la même composition ; si l’un échoue, aucun n’est modifié. |
| 30.10.80 | L’application doit copier et coller un puits ou un rectangle de puits en remplaçant entièrement la composition des cibles. | Après collage dans une zone valide, les volumes des cibles correspondent aux sources ; un réactif présent seulement dans la cible disparaît. |
| 30.10.90 | L’application doit avertir avant qu’un collage n’écrase des puits non vides. | Le nombre de puits écrasés est montré ; Annuler conserve sources et cibles. |
| 30.10.100 | L’application doit permettre de couper une zone. | Après Couper puis un collage validé, la composition se trouve à la destination et les puits sources sont vidés ; un collage refusé ne les vide pas. |
| 30.10.110 | L’application doit offrir Annuler et Rétablir sur plusieurs niveaux. | Deux opérations successives s’annulent puis se rétablissent dans l’ordre ; une nouvelle opération après Annuler supprime la suite de Rétablir. |
| 30.10.120 | L’application doit calculer un dégradé sur toute la plaque à partir des compositions de A1, A12 et H1, arrondi au dixième de µL, en ramenant les valeurs négatives à zéro. | Les trois références sont respectées et les volumes des autres puits varient régulièrement entre elles ; une valeur calculée de 1,26 µL devient 1,3 µL et une valeur de −1,0 µL devient 0,0 µL. |
| 30.10.130 | L’application doit annoncer les dépassements calculés avant d’appliquer un dégradé. | L’aperçu donne leur nombre ; Annuler laisse la plaque inchangée. |
| 30.10.140 | L’application doit permettre de déplacer une zone. | Après Déplacer, la composition se trouve à la destination validée et les puits sources sont vidés. Une destination invalide ne change rien. |
| 30.10.150 | L’application doit permettre d’effacer une zone. | Après Effacer, tous les puits de la zone sont vides et les autres sont inchangés. |

### 40 — Documents et fichiers

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 40.10.10 | L’application doit garder un seul plan ouvert à la fois, remplacé entièrement, avec sa configuration, par le plan ouvert ou créé. | Ouvrir ou créer un plan remplace le document courant après les confirmations nécessaires ; après ouverture, les puits et réactifs affichés proviennent du fichier `.hts` et `machine.config` conserve sa configuration locale, même si elle diffère. |
| 40.10.20 | L’application doit afficher le nom du fichier et l’état modifié du plan. | Une édition marque le plan ; un enregistrement réussi retire la marque. |
| 40.10.30 | L’application doit demander Enregistrer, Ignorer ou Annuler avant de remplacer ou fermer un plan modifié. | Annuler préserve le plan ; une erreur d’enregistrement empêche sa fermeture. |
| 40.10.40 | L’application doit lire et écrire des fichiers XML d’extension `.hts` avec racine `PlateExperiment`, sans espace de noms. | Un fichier produit respecte les noms et la casse du contrat XML présenté plus bas. |
| 40.10.50 | L’application doit placer `MachineConfig` avant les éléments `Well` et écrire chaque `Reagent` avec `position`, `Name`, `Description`, `Color` dans cet ordre. | L’ordre XML, les positions 1–6 et les données de configuration sont vérifiables par inspection du fichier. |
| 40.10.60 | L’application doit écrire seulement les puits non vides, chacun avec `Id` puis ses `Volume reagent="…" value="…"`. | Un puits vide est absent ; un puits rempli se relit avec le même nom et volume. |
| 40.10.70 | L’application doit écrire les nombres XML avec le point décimal et une décimale. | 30 µL devient `30.0`, y compris sur un système en français. |
| 40.10.80 | L’application doit contrôler la cohérence d’un `.hts` à l’ouverture sans remplacer le plan courant en cas d’erreur. | Un identifiant de puits dupliqué, une position de réactif dupliquée ou un volume négatif provoque une erreur explicite et conserve le plan courant. |
| 40.10.90 | L’application doit préserver le fichier cible et le plan en mémoire en cas d’échec de lecture ou d’écriture. | Une erreur de disque ou un XML invalide n’écrase ni l’ancien fichier valide ni le document en cours. |
| 40.10.100 | L’application doit permettre l’enregistrement d’un plan contenant des puits en dépassement. | Enregistrer et Enregistrer sous réussissent malgré un total supérieur à 200,0 µL ; après réouverture, les volumes et le signalement du dépassement sont conservés. |
| 40.10.110 | L’application doit proposer Nouveau dans le menu Fichier. | La commande crée un plan vide avec la configuration locale par défaut, après confirmation si le plan courant est modifié. |
| 40.10.120 | L’application doit proposer Ouvrir dans le menu Fichier. | La commande charge le `.hts` choisi après confirmation si le plan courant est modifié. |
| 40.10.130 | L’application doit proposer Enregistrer dans le menu Fichier. | La commande écrit le plan courant dans son `.hts` ; si le plan n’a pas encore de chemin, elle demande où l’enregistrer. |
| 40.10.140 | L’application doit proposer Enregistrer sous dans le menu Fichier. | La commande demande un autre chemin, y écrit le plan et met à jour le nom du fichier courant. |
| 40.10.150 | L’application doit proposer Quitter dans le menu Fichier. | La commande ferme l’application après confirmation si le plan courant est modifié. |

### 50 — Consultation et sorties

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 50.10.10 | L’application doit fournir une liste des puits non vides avec réactifs, volumes, total et statut conforme ou en dépassement. | A1 et H12 remplis apparaissent avec toutes leurs valeurs ; un puits vide est absent. |
| 50.10.20 | L’application doit produire une fiche imprimable contenant la plaque en couleurs, la légende, la liste des puits remplis et la configuration machine. | L’aperçu avant impression et la fiche imprimée contiennent ces quatre parties. |
| 50.10.30 | L’application doit exporter un CSV importable dans Excel avec une ligne par couple puits–réactif de volume non nul. | Un puits à deux réactifs produit deux lignes contenant son identifiant, les noms des réactifs et leurs volumes. |

## Contraintes techniques

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.10 | L’application doit fonctionner sur Windows 11 avec un écran de 1920 × 1080 pixels au minimum. | Menus, plaque, panneau de détails et dialogues sont utilisables sans élément coupé à cette résolution. |

## Performances et ergonomie

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.20 | L’application doit permettre à un opérateur habitué aux applications Office de créer et contrôler un dégradé en 3 minutes au maximum. | Pour un cas d’usage standard, le temps de saisie des références, de lancement du dégradé et de contrôle du résultat ne dépasse pas 3 minutes. |
| 60.10.30 | L’application doit permettre de saisir et contrôler un puits en 1 minute au maximum. | Pour un cas d’usage standard, un essai chronométré reste dans ce délai. |

Les modalités provisoires pour la démo V1 figurent dans l’annexe A.

## Modèle de données UML

```mermaid
classDiagram
    class ConfigurationLocale {
      +emplacements : Emplacement[6]
    }
    class PlanExperience {
      +configuration : ConfigurationMachine
      +puits : Puits[96]
      +contextualData : XML?
      +fichier : chemin?
      +modifie : bool
    }
    class ConfigurationMachine {
      +emplacements : Emplacement[6]
    }
    class Emplacement {
      +position : entier [1..6]
      +reactif : Reactif?
    }
    class Reactif {
      +nom : texte
      +description : texte
      +couleur : ARGB opaque
    }
    class Puits {
      +id : A1..H12
      +depots : Depot[0..6]
      +total() : decimal
      +etat() : EtatPuits
    }
    class Depot {
      +reactifNom : texte
      +volumeUL : decimal
    }
    ConfigurationLocale *-- "6" Emplacement
    PlanExperience *-- "1" ConfigurationMachine
    PlanExperience *-- "96" Puits
    ConfigurationMachine *-- "6" Emplacement
    Emplacement o-- "0..1" Reactif
    Puits *-- "0..6" Depot
    Depot ..> Reactif : nom unique du plan
```

**Règles du modèle :** un plan contient toujours 96 puits. Les positions des réactifs et leurs noms sont uniques ; pour les noms, la casse ne compte pas. Chaque dépôt correspond à un réactif du plan et le total d’un puits est calculé à partir de ses dépôts. Un dépassement lu dans un fichier reste visible et peut être enregistré. La saisie manuelle ne peut pas en créer. La configuration locale et celle du plan sont indépendantes.

**Cycle de la configuration :** `machine.config` est la configuration locale persistante utilisée par défaut pour les nouveaux plans. Chaque `.hts` conserve une copie de la configuration de son plan. Les modalités d’édition et de transfert entre ces deux configurations restent à faire valider ; la proposition de démo figure dans l’annexe A.

**Ouverture d’un plan :** l’application lit et valide d’abord le fichier choisi, sans toucher au plan courant ni à `machine.config`. Si le plan courant est modifié, elle demande **Enregistrer**, **Ignorer** ou **Annuler**. Une annulation ou un échec d’enregistrement arrête l’ouverture. Après validation, le plan ouvert remplace entièrement le plan courant et utilise exclusivement la configuration contenue dans son `.hts` ; `machine.config` reste disponible pour les futurs nouveaux plans.

## Prototypes des écrans

### Fenêtre principale

![Fenêtre principale, plan vide](screenshot/mainwindow.png)

### Saisie des volumes d’un puits

![Saisie des volumes du puits A12, vue en secteurs](screenshot/volume.png)

### Sélection rectangulaire et vue en couleur mélangée

![Sélection d’un rectangle de puits, vue en couleur mélangée](screenshot/rgbt_selection.png)

### Configuration des réactifs

![Configuration des six emplacements de réactifs](screenshot/confreactif.png)

### Aperçu avant impression

![Aperçu de la fiche imprimable](screenshot/impression.png)

## Contrat `.hts` illustratif

```xml
<?xml version="1.0" encoding="utf-8"?>
<PlateExperiment>
  <MachineConfig>
    <Reagent position="1">
      <Name>TbCl3</Name>
      <Description>Chlorure de Terbium</Description>
      <Color>#FF205EE4</Color>
    </Reagent>
  </MachineConfig>
  <Well>
    <Id>A1</Id>
    <Volume reagent="TbCl3" value="30.0" />
  </Well>
</PlateExperiment>
```

Le fichier ne contient que les puits remplis. La machine accepte tout ordre pour les éléments `Well`. Le client autorise une section facultative `ContextualData` pour sa traçabilité interne ; sa forme d’édition reste à décider. Aucun transfert direct vers la machine n’est prévu. Les modalités proposées pour le XML contextuel, la configuration locale et le CSV figurent dans l’annexe A.

## Validation et test d’acceptation

La spécification est remise en semaine 2 et validée par écrit par le client avant le développement. Le rapport de test final reprend chaque identifiant, indique **conforme**, **partiel** ou **non conforme** et ajoute un commentaire. Les essais de performance sont réalisés sur Windows 11 à 1920 × 1080 pixels, sur des cas d’usage standards, avec un opérateur habitué aux applications Office. Les livrables sont la spécification validée, l’application avec son code source et le rapport de test d’acceptation.

## Annexe A — Choix provisoires pour la démo V1

Les choix ci-dessous servent à préparer une première démonstration. Le client ne les a pas encore validés par écrit. Ils ne comptent donc pas parmi les exigences et ne seront pas évalués dans le test d’acceptation. Les points acceptés seront ajoutés aux exigences après validation. Les réponses du client sont reproduites en annexe C.

### 1. Précision et minimum des volumes

**Question au client :** le plus petit dépôt positif peut-il être fixé à 0,1 µL ? Comment traiter un `.hts` contenant plus d’une décimale ? **Référence :** Q3 ; exigences 10.10.50 et 40.10.80.

**Choix pour la démo V1 :** saisir les volumes au dixième de µL, avec 0,1 µL comme plus petit dépôt positif. À l’ouverture, arrondir chaque volume plus précis au dixième le plus proche, avec les égalités vers le haut (`1.25` → `1.3`). Un dépôt positif peut devenir zéro ; un arrondi peut créer un dépassement. Afficher les valeurs modifiées, marquer le plan comme modifié et ne toucher au fichier source qu’à la demande d’enregistrement. Un dépassement reste visible **et enregistrable**, conformément à la réponse confirmée Q4.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 2. Réactif inconnu dans un fichier

**Question au client :** que faire si un élément `Volume` référence un nom absent de la `MachineConfig` de son plan ? **Référence :** Q6 ; exigence 40.10.80.

**Choix pour la démo V1 :** refuser l’ouverture, indiquer le réactif et les puits concernés, conserver le plan courant. Aucun volume n’est effacé ou réattribué. Ce choix répond à la consigne du client de ne jamais perdre un volume à son insu.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 3. Couleur non opaque dans un fichier

**Question au client :** l’exemple `.hts` du sujet contient des couleurs avec transparence (`#D8205EE4`), alors que la couleur d’un réactif configuré doit être opaque (Q7). Comment traiter un fichier `.hts` ou de configuration qui contient une couleur non opaque ? **Référence :** Q7 ; exigence 20.10.30.

**Choix pour la démo V1 :** ouvrir le fichier en ignorant la transparence : seules les composantes rouge, vert et bleu sont conservées et la couleur devient pleine (`#D8205EE4` → `#FF205EE4`). Signaler les couleurs modifiées à l’ouverture et marquer le plan comme modifié ; le fichier source n’est touché qu’à la demande d’enregistrement. Tout nouveau fichier est enregistré avec des couleurs pleines.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 4. Fichiers de configuration et suppression d’un réactif

**Question au client :** le sujet impose `machine.config` comme configuration locale par défaut des nouveaux plans et une copie dans chaque `.hts`. Faut-il écrire les deux fichiers ensemble ? La possibilité d’appliquer la configuration locale au plan ouvert évoquée en Q9 est-elle indispensable ? **Références :** Q8–Q9 ; exigences 20.10.50, 20.10.70 et 20.10.100.

**Choix pour la démo V1 :** `machine.config` sert de modèle initial. Créer un plan en copie la configuration ; ensuite, éditer les réactifs modifie la configuration de ce plan. Enregistrer le plan écrit son `.hts` uniquement. La fenêtre de configuration des réactifs propose « Importer » et « Exporter » pour lire ou écrire un fichier de configuration à l’emplacement choisi par l’opérateur, qui peut ainsi en conserver plusieurs, et un bouton « Par défaut » qui charge `machine.config` dans les emplacements ou y enregistre les réactifs affichés après confirmation. Une configuration importée ou chargée ne s’applique au plan qu’après Valider, et les réactifs de même nom gardent leurs volumes. Ouvrir un autre plan utilise la configuration de son `.hts` et ne remplace pas `machine.config`. Les fichiers de configuration et le `.hts` ne sont pas enregistrés ensemble automatiquement. **Le chargement d’une configuration dans le plan par une fonction séparée, seconde possibilité évoquée par le client en Q9, et l’import-export de fichiers de configuration demandent son accord.**

**Format proposé :** des fichiers XML d’extension `.config`, avec `MachineConfig` comme racine et les mêmes éléments `Reagent` que dans le `.hts`. `machine.config` est conservé dans `%APPDATA%\PlateEditor\` ; les fichiers exportés sont placés où l’opérateur le souhaite. Si un enregistrement remplace un fichier existant, demander confirmation et préserver l’ancien fichier en cas d’échec.

```xml
<?xml version="1.0" encoding="utf-8"?>
<MachineConfig>
  <Reagent position="1">
    <Name>TbCl3</Name>
    <Description>Chlorure de Terbium</Description>
    <Color>#FF205EE4</Color>
  </Reagent>
</MachineConfig>
```

**Suppression proposée :** si le réactif est utilisé, montrer son nom et le nombre de puits concernés. **Renoncer** ne change rien. **Retirer le réactif et ses volumes** demande une confirmation, supprime ses dépôts dans tous ces puits, marque le plan modifié et s’annule en une seule étape. L’avertissement et la possibilité de renoncer sont confirmés en Q9 ; la seconde action reste à valider.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 5. Traçabilité `ContextualData`

**Question au client :** faut-il éditer les informations de traçabilité dans l’application, ou seulement tolérer cette section facultative du `.hts` ? **Référence :** Q1. Le client autorise `ContextualData`, que la machine ignore.

**Choix pour la démo V1 :** proposer un petit éditeur de lignes **clé / valeur** avec Ajouter, Supprimer et Valider. Dans le XML, placer `ContextualData` après `MachineConfig` et avant le premier `Well` ; chaque ligne devient un `Entry` avec l’attribut `key`. Les clés sont non vides et uniques sans tenir compte de la casse. Ne pas écrire la section lorsqu’elle est vide. Conserver les attributs et éléments contextuels inconnus d’un fichier ouvert sans les afficher comme lignes modifiables ; si cette conservation est impossible, bloquer l’enregistrement avec explication.

```xml
<ContextualData>
  <Entry key="Opérateur">Alice</Entry>
  <Entry key="Lot">B42</Entry>
</ContextualData>
```

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 6. Édition et rendu

**Question au client :** les modalités suivantes sont-elles adaptées aux gestes des opérateurs et au contrôle visuel ? **Références :** Q7, Q10–Q13, Q15 ; exigences 30.10.50, 30.10.80, 30.10.110 et 30.10.120 à 30.10.130.

**Choix pour la démo V1 :**

- Dans la vue de couleur mélangée, calculer chaque composante RGB par moyenne pondérée des couleurs des réactifs par leurs volumes ; opacité `min(total/200, 1)` sur un fond neutre. Ce rendu est une aide visuelle, sans prédire une réaction chimique.
- Permettre une sélection disjointe avec Ctrl. Une édition de zone, un collage, un dégradé ou un changement de configuration confirmé forme une seule étape d’Annuler.
- Si une copie sort de la plaque ou si deux copies se chevauchent, ne coller aucun puits. Un puits source unique peut être collé sur tous les puits sélectionnés ; pour un bloc rectangulaire, chaque destination sélectionnée sert de coin supérieur gauche.
- Pour chaque réactif du dégradé sur la plaque, utiliser `v(x,y)=v(A1)+x[v(A12)-v(A1)]+y[v(H1)-v(A1)]`, avec `x=(colonne−1)/11` et `y=(ligne−A)/7`. Une absence de réactif dans une référence vaut zéro. Après arrondi au dixième, si des puits dépasseraient 200 µL, montrer leur nombre et proposer **Ajuster proportionnellement** ou **Annuler**. Ajuster chaque puits concerné avec le facteur `200/total`, puis répartir les dixièmes restants selon les plus grandes fractions, départagées par position machine.

Le dégradé sur une zone choisie est proposé comme évolution hors de la V1 (annexe B) ; le client l’a qualifié de « plus » en Q12.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 7. Ordre et format des sorties

**Question au client :** quel tri et quel format CSV faut-il retenir pour l’import dans Excel ? **Référence :** Q14 ; exigences 50.10.10 et 50.10.30.

**Choix pour la démo V1 :** classer les puits de A1 à H12 et les réactifs d’un puits par position machine 1 à 6. Écrire un CSV UTF-8 avec marqueur initial, une ligne par couple puits–réactif de volume non nul, les colonnes `Puits,Position,Réactif,Volume (µL)`, la virgule comme séparateur et le point décimal. Entourer de guillemets les champs contenant une virgule, un guillemet ou un saut de ligne, et doubler les guillemets internes. Sous Excel en français, l’opérateur peut devoir utiliser la fonction d’import CSV pour choisir le séparateur et le point décimal.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

### 8. Style visuel

**Question au client :** y a-t-il une charte graphique, une palette de couleurs ou des préférences de présentation à respecter ?

**État actuel :** les captures d’écran fixent les informations à afficher et les principaux gestes. Le style visuel précis — typographie, couleurs de l’interface, icônes et espacement — reste à définir avant la réalisation des écrans. Les couleurs choisies pour les réactifs et les indicateurs d’état prévus dans les exigences seront conservés.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

## Annexe B — Évolutions envisagées hors de la première version

Ces fonctions ont été évoquées pendant les échanges, mais elles ne font pas partie des exigences ni du test d’acceptation de la première version.

| Possibilité | Origine | Décision pour la V1 |
| --- | --- | --- |
| Appliquer le dégradé à une zone rectangulaire choisie, au lieu de la plaque entière. | Le client l’a présenté comme un « plus » ; voir l’annexe C. | Report proposé, à confirmer. Le dégradé prévu couvre la plaque entière à partir de A1, A12 et H1. |
| Importer les fichiers binaires `.PLN` de l’ancien PIPETPLAN. | Import facultatif selon le client ; voir l’annexe C. | Hors de la première version. Fichiers de test déjà disponibles. |
| Proposer un brouillon de plaque à partir d’une consigne en français avec une fonction d’intelligence artificielle. | Le client est ouvert à des idées utilisant l’IA ; voir l’annexe C. | Piste à étudier plus tard. Aucune fonction de ce type n’est prévue dans cette version. |

L’export CSV, l’impression, le récapitulatif des puits et le dégradé sur toute la plaque figurent dans les exigences de la spécification.

**Question au client :** Quelles sont les fonctionnalités que vous souhaitez voir implémentées prioritairement dans les versions futures.?

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

## Annexe C — Questionnaire et réponses du client

Cette annexe reprend les questions posées, les réponses initiales du client et ses compléments aux questions 1, 2, 8 et 15. Les commentaires ajoutés ensuite sont indiqués séparément. La question 16 conserve sa formulation initiale ; la clarification sur les fichiers de test figure après la réponse.

### Format et machine

#### Q1

**Question posée :** **Contrat `.hts` exact :** l’exemple du sujet est-il exhaustif ? Existe-t-il un schéma, des fichiers valides et invalides, ou un lecteur de référence ? L’ordre des éléments, les espaces de noms XML et la casse des noms ont-ils une importance ?

**Réponse initiale du client :**

> 1 – Le format est imposé par le logiciel de pilotage de la machine et doit rester celui de l’exemple. Vous pouvez toutefois prévoir une section ContextualData au contenu libre. La machine de pipetage ne l’exploite pas : elle sert à notre traçabilité interne. Pour le reste de votre question, je dois vérifier, je vous redis.

**Complément du client :**

> Q1 – Je n’ai pas d’autre document que l’exemple et les fichiers que je vous ai remis. Respectez l’ordre des éléments, les noms et les majuscules de l’exemple, sans espace de noms.

#### Q2

**Question posée :** **Puits vides :** faut-il écrire les 96 éléments `<Well>`, seulement les puits remplis, ou un autre sous-ensemble ? Dans quel ordre ?

**Réponse initiale du client :**

> 2 – Uniquement les puits remplis. Pour l’ordre, je dois vérifier, je vous redis.

**Complément du client :**

> Q2 – L’ordre des puits dans le fichier est indifférent pour la machine.

#### Q3

**Question posée :** **Volumes :** quelle unité, quelle précision décimale, quelles valeurs minimales et maximales sont acceptées par la machine ? Les exemples `27.27` et `1.09` impliquent des décimales, contrairement à l’ancien manuel. Le séparateur décimal doit-il toujours être le point ?

**Réponse initiale du client :**

> 3 – En microlitres, avec une décimale. Le volume total d’un puits ne doit pas dépasser 200 µL. Pour un éventuel volume minimal, faites-moi une proposition argumentée. Dans le fichier, le séparateur décimal est toujours le point.

#### Q4

**Question posée :** **Capacité et dépassement :** quelle est la capacité maximale réelle d’un puits ? Est-elle fixe pour la machine ou configurable ? Un dépassement peut-il rester visible dans un plan en cours, être enregistré dans un `.hts`, ou doit-il être refusé immédiatement ?

**Réponse initiale du client :**

> 4 – 200 µL, c’est le nouveau standard : ce n’est pas réglable. Un puits en dépassement peut rester visible dans le plan en cours, mais on ne doit pas pouvoir le valider en saisissant ses volumes. Il faut pouvoir enregistrer un plan qui contient des puits en dépassement : nous ne voulons pas perdre de données.

#### Q5

**Question posée :** **Identité d’un réactif :** le nom suffit-il comme identifiant dans `Volume reagent="..."` ? Les noms sont-ils uniques, sensibles à la casse, renommables ? Que faire si deux positions contiennent le même réactif ?

**Réponse initiale du client :**

> 5 – Oui, le nom suffit. Les noms doivent être uniques, sans tenir compte des majuscules et minuscules : TbCl3 et TBCL3, c’est le même réactif. Deux emplacements ne peuvent donc pas porter le même nom. Un réactif peut être renommé : les puits doivent alors suivre le nouveau nom.

#### Q6

**Question posée :** **Positions vides :** peut-on avoir des emplacements machine non utilisés ? Sont-ils absents de `<MachineConfig>` ou représentés par un `<Reagent>` vide ? Quel comportement si un puits référence un emplacement non configuré ?

**Réponse initiale du client :**

> 6 – Oui, un emplacement peut rester vide. Il n’est pas écrit dans le fichier, et on ne peut pas l’utiliser pour remplir un puits. Si un plan fait référence à un réactif qui n’est pas dans sa configuration, c’est à vous de me faire une proposition. Je ne veux simplement jamais perdre de volume sans le savoir.

#### Q7

**Question posée :** **Couleurs :** la forme à huit chiffres de l’exemple (`#D8205EE4`) est-elle obligatoire ? Quel est l’ordre des composantes, notamment l’alpha, et la transparence est-elle utile à la machine ou seulement à l’interface ?

**Réponse initiale du client :**

> 7 – Gardez la forme à huit chiffres de l’exemple : la transparence d’abord, puis le rouge, le vert et le bleu. Dans la configuration, la couleur d’un réactif est définie de façon opaque. La transparence ne sert pas à la machine, uniquement à l’affichage de la plaque. Le but est que la plaque à l’écran ressemble à ce qui sortira de la machine, pour un contrôle visuel.

#### Q8

**Question posée :** **`machine.config` :** quel format, quel emplacement et quelle politique en cas de fichier absent, illisible ou corrompu ? Faut-il fournir une configuration initiale ?

**Réponse initiale du client :**

> 8 – L’emplacement et le format me sont indifférents, du moment que l’utilisateur retrouve ses données à chaque utilisation du logiciel. Pour le cas d’un fichier absent ou illisible, et pour une configuration initiale, je dois vérifier, je vous redis.

**Complément du client :**

> Q8 – Si le fichier est absent, l’application démarre avec une configuration vide. S’il est illisible, elle me prévient et démarre aussi avec une configuration vide, sans planter. Aucune configuration initiale n’est imposée.

#### Q9

**Question posée :** **Application de la configuration locale au plan :** doit-elle remplacer toutes les positions, seulement celles choisies, ou demander une correspondance ? Que deviennent les volumes si un réactif utilisé est renommé, supprimé ou déplacé ?

**Réponse initiale du client :**

> 9 – Appliquer la configuration de la machine au plan remplace la configuration du plan. L’application peut demander à l’utilisateur s’il veut le faire, ou proposer une fonction séparée. Si un réactif est renommé, les puits doivent suivre le nouveau nom. S’il change d’emplacement, c’est toujours le même réactif, et les puits gardent leurs volumes. S’il est retiré alors qu’il est utilisé, l’application doit me prévenir avant, m’indiquer combien de puits sont concernés et me permettre de renoncer.

**Commentaire du projet :** la démo V1 utilise `machine.config` comme modèle à la création du plan, permet d’importer et d’exporter des fichiers de configuration et propose dans la fenêtre des réactifs un bouton « Par défaut » pour charger `machine.config` dans le plan en cours ou l’enregistrer. Cette interaction reste à faire accepter par le client.

### Gestes de l’opérateur

#### Q10

**Question posée :** **Édition de zones :** la sélection rectangulaire de l’ancien logiciel est-elle souhaitée ? Faut-il aussi accepter une sélection disjointe, une ligne ou une colonne entière ?

**Réponse initiale du client :**

> 10 – Oui. Mes opérateurs sont habitués à Excel : il faut pouvoir sélectionner un rectangle, une ligne ou une colonne entière, ou toute la plaque. Pour une sélection de puits non voisins, c’est à vous de me dire si c’est faisable.

#### Q11

**Question posée :** **Copier-coller :** une copie remplace-t-elle entièrement les puits cibles ou ajoute-t-elle des volumes ? Comment coller un bloc, gérer les bords de plaque et signaler un éventuel écrasement ? Faut-il déplacer et effacer des blocs ?

**Réponse initiale du client :**

> 11 – Un collage remplace le contenu des puits cibles. L’application doit me prévenir avant d’écraser des puits déjà remplis. Oui, il faut aussi pouvoir couper, déplacer et effacer une zone. Pour les bords de la plaque, c’est à vous de me faire une proposition.

#### Q12

**Question posée :** **Remplissage en dégradé :** cette fonction de PIPETPLAN est-elle encore utile ? Si oui, quelles références, quelle formule d’interpolation, quel arrondi et quel traitement des dépassements ?

**Réponse initiale du client :**

> 12 – Oui, le dégradé est toujours utile. Trois puits de référence aux coins, comme dans PIPETPLAN, me suffisent. Pouvoir le faire sur n’importe quelle zone serait un plus. Les volumes varient régulièrement entre les références, et le quatrième coin s’en déduit. Les valeurs sont arrondies au dixième de µL, et une valeur négative est ramenée à 0. S’il y a des dépassements, l’application doit me prévenir avant de remplir.

#### Q13

**Question posée :** **Annuler/rétablir :** faut-il plusieurs niveaux ? Une action sur une zone, un changement de configuration et un import comptent-ils chacun comme une seule opération ?

**Réponse initiale du client :**

> 13 – Oui, plusieurs niveaux, comme dans Word ou Excel. Pour ce qui compte comme une seule opération, c’est à vous de me faire une proposition.

#### Q14

**Question posée :** **Récapitulatif et sorties :** faut-il un tableau des puits non vides, l’impression du plan et de la configuration machine, ou un export tabulaire (CSV, Excel) ? Quels champs et quel ordre ?

**Réponse initiale du client :**

> 14 – Oui à tout :
> - une liste des puits remplis, avec leurs réactifs et volumes, le volume total et l’indication conforme ou non ;
> - une fiche imprimée avec le plan de la plaque en couleurs, la légende des réactifs, la liste des puits remplis et la configuration à installer sur la machine ;
> - un CSV lisible par Excel, avec un puits, un réactif et un volume par ligne.
> Pour l’ordre des lignes, faites-moi une proposition.

#### Q15

**Question posée :** **Ergonomie et validation :** sur quelle version de Windows et quelle taille d’écran l’application sera-t-elle évaluée ? Quels scénarios concrets et quels temps d’exécution serviront à apprécier l’efficacité et le caractère intuitif ?

**Réponse initiale du client :**

> 15 – Un écran Full HD (1920×1080) au minimum. Pour la version de Windows, je dois vérifier, je vous redis. Pour l’efficacité, nos repères sont les suivants : un dégradé en 3 minutes au maximum, contrôle compris, et un plan saisi puits par puits en 1 minute par puits, contrôle compris. Nous devons pouvoir vérifier à l’œil la couleur finale obtenue dans chaque puits.

**Complément du client :**

> Q15 – Windows 11.

### Compatibilité et périmètre

#### Q16

**Question posée :** **Anciens plans :** faut-il pouvoir ouvrir les `.hts` V1 du projet ? Les fichiers binaires `.PLN` de PIPETPLAN sont-ils disponibles et leur import est-il attendu ?

**Réponse initiale du client :**

> 16 – Oui, nos plans .hts existants, qui ne contiennent pas encore la configuration de la machine, doivent pouvoir être ouverts. Nous avons aussi encore quelques anciens plans PIPETPLAN : je vous joins trois fichiers d’exemple, notre ancienne configuration et la description de leur format. Pouvoir les importer serait un plus, mais ce n’est pas exigé.

**Commentaire du porteur du projet, postérieur à la réponse :** les `.hts` évoqués étaient des fichiers de test de développement. Leur prise en charge sans `MachineConfig` n’est pas prévue pour la démo V1.

#### Q17

**Question posée :** **Machine :** l’application doit-elle seulement produire un `.hts` pour l’application de pilotage, ou également transmettre le plan directement ? Le sujet décrit la remise du fichier à l’application de pilotage ; la transmission série de 1987 ne doit pas être supposée.

**Réponse initiale du client :**

> 17 – L’application produit seulement le fichier .hts. C’est l’application de pilotage qui le charge : il n’y a plus de liaison directe avec la machine.

#### Q18

**Question posée :** **Priorités de livraison :** quelles fonctions additionnelles ont le plus de valeur si le temps manque : dégradé, récapitulatif, export, impression, déplacement de blocs ?

**Réponse initiale du client :**

> 18 – Ces fonctions sont utiles, mais nous n’avons pas de budget supplémentaire pour elles. C’est à vous de me dire ce qui est faisable dans le budget prévu. Vous pouvez aussi proposer des fonctions qui font appel à l’intelligence artificielle, si elles nous rendent encore plus efficaces.
