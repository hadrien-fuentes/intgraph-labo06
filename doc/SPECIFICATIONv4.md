# Spécification — Éditeur de plans PIPETOR

**Auteur** — Hadrien Fuentes  
**Version 4.0 — intégration de la validation écrite de Pipeting Solutions et du laboratoire**  
**Livraison** — 2 décembre 2026  
**Salon international HTS** — 10 décembre 2026

L’éditeur permet à un opérateur de préparer et de contrôler un plan sur l’un des six supports de la gamme PIPETOR, puis de l’enregistrer au format `.hts` pour l’application de pilotage. Il conserve la lecture des plans historiques du laboratoire. Cette version reprend la V3 et intègre les réponses écrites d’Alex MacSheen (Pipeting Solutions) et du laboratoire sur les profils, le format d’échange et les gestes d’édition.

| Version | Date | Évolution |
| --- | --- | --- |
| 1.0 | 04.11.2026 | Première spécification soumise à NexLab. |
| 2.0 | 09.11.2026 | Exigences révisées après la revue client et l’essai opérateur. |
| 3.0 | 25.11.2026 | Six supports, machines à 3, 6 ou 9 emplacements, édition adaptée au support et évolution du contrat `.hts`. |
| 4.0 | 25.11.2026 | Valeurs constructeur confirmées, 18 combinaisons, contrat `.hts` officiel et dates de livraison et du salon. |

## Périmètre de la livraison

| Support | Positions | Édition prévue |
| --- | ---: | --- |
| Plaque rectangulaire 24 | 24 | Saisie, sélection de zone, collage de blocs, coupe, déplacement et dégradé. |
| Plaque rectangulaire 48 | 48 | Mêmes gestes que sur la plaque 24. |
| Plaque rectangulaire 96 | 96 | Mêmes gestes que sur la plaque 24 et reprise des plans historiques. |
| Plaque rectangulaire 384 | 384 | Mêmes gestes que sur la plaque 24, avec recette des opérations en série sur une plaque dense. |
| Nid d’abeilles | 100 | Saisie sur les rangées décalées, sélection individuelle ou multiple, composition commune et copie d’une position vers une ou plusieurs cibles. |
| Rotor | 72 | Saisie sur des positions numérotées en cercle et mêmes gestes que sur le nid d’abeilles. |

« Doit » indique une exigence obligatoire et « devrait » une exigence souhaitée. Les exigences mises à jour avec les réponses de Pipeting Solutions et du laboratoire portent la mention **(V4)**. Les identifiants des exigences sont conservés. Dans les règles communes, « puits », « plaque » et « support » couvrent aussi les positions du rotor lorsque le geste est disponible.

## Référentiel PIPETOR

| Support | Code `format` | Géométrie et repères | Capacité par position |
| --- | --- | --- | ---: |
| Plaque 24 puits | `24` | 4 lignes × 6 colonnes, A1 à D6 | 2 000 µL |
| Plaque 48 puits | `48` | 6 lignes × 8 colonnes, A1 à F8 | 1 000 µL |
| Plaque 96 puits | `96` | 8 lignes × 12 colonnes, A1 à H12 | 200 µL |
| Plaque 384 puits | `384` | 16 lignes × 24 colonnes, A1 à P24 | 50 µL |
| Nid d’abeilles 100 puits | `H100` | 10 rangées de 10 puits, numérotés de 1 à 100 | 400 µL |
| Rotor 72 positions | `R72` | 72 tubes en cercle, numérotés de 1 à 72 | 100 µL |

Les grilles se lisent ligne par ligne, de gauche à droite et de haut en bas. A1 est suivi de A2. La dernière position de la ligne A est suivie de B1. Le nid d’abeilles suit le même ordre de lecture. La rangée du haut, 1 à 10, est alignée à gauche. La suivante, 11 à 20, est décalée d’un demi-pas vers la droite. Le décalage alterne jusqu’à la dixième rangée. Pour le rotor, le tube 1 se trouve au repère du haut, puis la numérotation progresse dans le sens horaire.

| Modèle | Code `model` | Colonnes de gauche à droite, chaque colonne lue de haut en bas |
| --- | --- | --- |
| PIPETOR 3 | `3` | 1–2–3 |
| PIPETOR 6 | `6` | 1–2–3 / 4–5–6 |
| PIPETOR 9 | `9` | 1–2–3 / 4–5–6 / 7–8–9 |

Chaque machine accepte chacun des six supports, soit **18 combinaisons**. Le profil historique est la plaque 96 puits sur **PIPETOR 6**.

## Fonctionnalités

### 10 — Données du plan

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 10.10.10 | **(V4)** L’application doit représenter les six supports du référentiel PIPETOR avec leur nombre de positions et leurs identifiants. | Les quatre plaques rectangulaires vont de A1 à D6, F8, H12 et P24 respectivement. Le nid d’abeilles contient les numéros 1 à 100. Le rotor contient les numéros 1 à 72. Chaque identifiant apparaît une seule fois dans son support. |
| 10.10.15 | **(V4)** L’opérateur doit choisir l’un des six supports et l’un des trois modèles PIPETOR à la création du plan. Les dix-huit combinaisons sont possibles et la paire choisie reste attachée au plan. | Pour chaque support, le sélecteur propose PIPETOR 3, PIPETOR 6 et PIPETOR 9. Annuler garde le plan courant. Créer, enregistrer puis rouvrir chaque combinaison restitue les deux choix. |
| 10.10.20 | **(V3)** Chaque position doit accepter de zéro à autant de dépôts qu’il y a d’emplacements de réactifs sur la machine, avec un dépôt au plus par réactif configuré. | Un puits vide et un puits utilisant tous les réactifs configurés se relisent sans perte sur des machines à 3, 6 et 9 emplacements. Un dépôt qui désigne un réactif absent de la configuration est refusé. |
| 10.10.30 | L’application doit calculer le total d’un puits comme somme de ses dépôts, en µL. | Pour 25,0 et 10,5 µL, le total affiché est 35,5 µL ; il n’existe pas de total saisi séparément. |
| 10.10.40 | **(V4)** La saisie, l’affichage et le contrôle des dépassements doivent utiliser la capacité officielle du support, fournie par le catalogue intégré. Elle est fixe pour chaque format. | Les seuils, dans l’ordre 24, 48, 96, 384, H100 et R72, sont 2 000,0, 1 000,0, 200,0, 50,0, 400,0 et 100,0 µL. Pour chaque support, le seuil est affiché et un dépassement de 0,1 µL est détecté. L’ouverture d’un plan et les réglages locaux ne changent pas ce seuil. |
| 10.10.50 | L’application doit refuser un volume saisi négatif ou non numérique. | Une saisie de −0,1 µL ou de texte laisse le puits inchangé et affiche une erreur. |
| 10.10.60 | **(V3)** L’application doit distinguer les positions vides, remplies et en dépassement en fonction de la capacité du support. | Un total de 0,0 µL donne l’état vide. Un total positif inférieur ou égal à la capacité donne l’état rempli. Un total supérieur à la capacité de 0,1 µL donne l’état en dépassement. |
| 10.10.70 | **(V3)** L’application doit empêcher la validation d’une saisie invalide ou dont le total dépasse la capacité du support. | Une composition au seuil est acceptée. Dès que le total le dépasse de 0,1 µL, « Appliquer » est grisé, le seuil est indiqué et les dépôts du plan restent intacts. |
| 10.10.80 | **(V3)** L’application doit conserver les positions déjà en dépassement lors de la lecture d’un plan. | Un fichier dont une position dépasse la capacité de son support de 0,1 µL s’ouvre avec un signalement. Ses volumes restent visibles et enregistrables après avertissement. |
| 10.10.90 | L’application doit limiter la saisie des volumes au dixième de µL. | 0,1 µL est accepté ; 0,05 µL saisi est refusé sans modifier le puits. |

### 20 — Configuration des réactifs

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 20.10.10 | **(V4)** Les modèles PIPETOR 3, PIPETOR 6 et PIPETOR 9 doivent être représentés par des colonnes de trois emplacements. La machine historique correspond à la PIPETOR 6. | La configuration, « Béchers à installer » et la fiche imprimée présentent les emplacements 1–2–3 de haut en bas dans la première colonne, 4–5–6 dans la deuxième pour la PIPETOR 6 et la PIPETOR 9, et 7–8–9 dans la troisième pour la PIPETOR 9. |
| 20.10.20 | L’application doit permettre de laisser un emplacement vide. | Un emplacement vide est inutilisable pour un dépôt et absent du `.hts`. |
| 20.10.30 | **(V2, modifiée)** L’application doit enregistrer pour chaque réactif configuré un nom, une description facultative et une couleur opaque au format `#FFRRGGBB`. | Le nom, la description éventuelle et la couleur saisis sont retrouvés ; une description vide est acceptée ; `#FF205EE4` est accepté ; une couleur mal formée ou transparente **saisie** est refusée ; une couleur transparente **lue dans un fichier** — plan `.hts` (40.10.84) ou `machine.config` au démarrage — est rendue opaque avec un avertissement qui nomme le réactif ; une description vide n’est pas affichée (pas de tiret orphelin sur la fiche ni dans les info-bulles). |
| 20.10.40 | L’application doit refuser les noms de réactifs vides ou dupliqués sans tenir compte de la casse. | `TbCl3` et `TBCL3` dans deux positions provoquent une erreur et ne sont pas enregistrés. |
| 20.10.45 | **(V2)** L’application doit accepter pour le nom d’un réactif de 1 à 40 caractères imprimables — lettres accentuées, chiffres, espaces et ponctuation compris — sans espace au début ni à la fin. | « Chlorure de terbium (III) 10 mM » (31 caractères) et un nom de 40 caractères sont acceptés ; un nom de 41 caractères ou contenant une tabulation est refusé avec un message ; un nom contenant `<`, `>`, `&` ou `"` est relu à l’identique depuis le `.hts` ; dans un fichier lu, les espaces et retours à la ligne autour d’un nom sont ignorés (`<Name> TbCl3 </Name>` donne `TbCl3`) et un nom de plus de 40 caractères fait refuser l’ouverture avec un message qui l’indique. Un nom tronqué à l’écran reste lisible en entier dans son info-bulle. |
| 20.10.50 | **(V4)** L’application doit conserver une configuration locale de réactifs par modèle de machine dans `machine.config`. | Après redémarrage, PIPETOR 3, PIPETOR 6 et PIPETOR 9 retrouvent leurs propres emplacements, noms, descriptions et couleurs. La configuration par défaut d’un même modèle est utilisée quel que soit le support. Les six emplacements d’un ancien `machine.config` sont rattachés à la PIPETOR 6. |
| 20.10.60 | **(V3)** L’application doit proposer une configuration vide pour une machine qui n’a aucune configuration locale enregistrée. | Un nouveau plan affiche le nombre d’emplacements de sa machine et chacun est vide. |
| 20.10.70 | **(V3)** L’application doit utiliser la configuration locale du modèle sélectionné comme point de départ pour un nouveau plan. | Le nouveau plan reçoit une copie de la configuration de sa machine. Une modification ultérieure de `machine.config` laisse ce plan intact. |
| 20.10.75 | **(V3)** L’application doit permettre de charger dans le plan les réactifs par défaut de sa machine, après confirmation et selon les règles 20.10.80 à 20.10.100. | Le menu Outils résume les ajouts, déplacements et retraits. Le chargement depuis la fenêtre des réactifs prend effet avec Valider. Un réactif de même nom, sans tenir compte de la casse, garde ses volumes. Le retrait d’un réactif utilisé annonce son nom et le nombre de puits concernés. Annuler le chargement conserve le plan et un seul Annuler rétablit un chargement validé. Si la configuration de cette machine est vide, un message l’indique et le plan est conservé. |
| 20.10.76 | **(V3)** L’application doit permettre d’enregistrer, après confirmation, les réactifs du plan comme configuration par défaut de sa machine. | Le menu Outils enregistre la configuration validée du plan. Depuis la fenêtre des réactifs, la commande enregistre les emplacements affichés. La confirmation résume les changements par position. Les autres machines, les plans existants et les clés de traçabilité gardent leurs données. Annuler ou rencontrer un échec d’écriture conserve le fichier existant. Le remplacement d’un fichier illisible est annoncé dans la confirmation. |
| 20.10.80 | L’application doit propager le renommage explicite d’un réactif à tous les dépôts du plan. | Après renommage, les volumes restent identiques et le nouveau nom apparaît dans tous les puits concernés. |
| 20.10.90 | L’application doit conserver les volumes lorsqu’un même réactif change d’emplacement. | Déplacer un réactif de 1 à 4 ne modifie aucun volume ; le `.hts` indique la position 4. |
| 20.10.100 | L’application doit avertir avant de retirer un réactif utilisé et permettre de renoncer. | L’avertissement donne son nom et le nombre de puits concernés ; Renoncer ne modifie rien. |
| 20.10.110 | L’application doit signaler un `machine.config` illisible et démarrer avec une configuration vide. | Le démarrage aboutit, un avertissement est affiché et le fichier illisible n’est pas écrasé, sauf si l’opérateur l’accepte explicitement en enregistrant une configuration par défaut (20.10.76). |

### 30 — Interface et édition

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 30.10.10 | **(V4)** L’écran doit respecter les géométries, les repères, le décalage des rangées et le sens de numérotation du référentiel PIPETOR. | Les plaques présentent les repères de lignes et de colonnes. Sur H100, la rangée 1–10 est alignée à gauche et la rangée 11–20 est décalée d’un demi-pas vers la droite, en alternance jusqu’à 100. Sur R72, la position 1 est au repère du haut et les suivantes se succèdent dans le sens horaire. La plaque 384 reste utilisable dans les conditions de 60.10.10. |
| 30.10.20 | L’application doit rendre visibles les trois états des puits sans dépendre seulement de la couleur. | Une légende et un symbole ou contour distinguent vide, rempli et dépassement en niveaux de gris. |
| 30.10.30 | **(V3)** L’application doit afficher pour la sélection les dépôts, leurs volumes, le total et la capacité par position. | Sur un rotor et sur une plaque, sélectionner une position affiche ses valeurs exactes et la capacité de son support. |
| 30.10.35 | **(V4)** L’application doit permettre la saisie continue au clavier dans l’ordre des positions du support. | Taper un volume avec le support actif ouvre le premier champ de réactif. Tab ou ↓ passe au réactif suivant et ↑ au précédent. Entrée applique et avance à la position suivante quand elle existe. A12 est suivi de B1 sur la 96, 10 de 11 sur H100 et 1 de 2 sur R72. Maj+Entrée applique sur place. Échap abandonne la saisie. Sur une sélection multiple, Entrée applique la composition et conserve la sélection. |
| 30.10.40 | **(V3)** L’application doit proposer une vue en secteurs colorés proportionnels aux volumes et à la capacité du support. Si une position est en dépassement, ses secteurs doivent représenter les proportions du volume réel. | Un dépôt au quart de la capacité occupe un quart du cercle. Pour une position en dépassement, les secteurs occupent au total un cercle complet, sans se recouvrir. La pastille d’alerte reste visible. |
| 30.10.50 | **(V3)** Dans la vue en couleur mélangée, l’application doit afficher la moyenne des composantes rouge, vert et bleu des réactifs, pondérée par leurs volumes, avec une opacité égale à min(total / capacité du support, 1). | Le fond est blanc et chaque composante est arrondie à l’unité, les demis vers le haut. Un puits vide reste blanc avec un contour. Sur la 96, deux dépôts de 100,0 µL en rouge et en bleu donnent `#FF800080`, et 100,0 µL de rouge seul donnent `#FFFF8080`. Un dépassement est affiché opaque. La couleur aide au contrôle visuel. |
| 30.10.60 | **(V3)** L’application doit permettre la sélection d’une position sur tous les supports. Sur les plaques rectangulaires, elle doit aussi permettre de sélectionner un rectangle, une ligne, une colonne ou toute la plaque. | Chaque geste sélectionne les positions attendues. Sur la 384, un clic sur un repère de ligne ou de colonne sélectionne exactement les positions de cette ligne ou colonne. |
| 30.10.65 | **(V3)** L’application doit permettre une sélection disjointe par Ctrl+clic sur chaque support. Sur les plaques rectangulaires, Ctrl+clic sur un repère de ligne ou de colonne ajoute la ligne ou la colonne à la sélection. | Sur le nid d’abeilles et le rotor, à partir d’une position sélectionnée, ajouter deux autres positions par Ctrl+clic, puis en retirer une par le même geste. Seules les deux positions restantes reçoivent la composition appliquée. |
| 30.10.70 | L’application doit appliquer une composition commune à la sélection en une seule opération. | Trois puits sélectionnés reçoivent la même composition ; si l’un échoue, aucun n’est modifié. |
| 30.10.80 | **(V3)** L’application doit copier une position sur tous les supports et copier un bloc sur les plaques rectangulaires. Le collage remplace entièrement la composition des cibles. | Sur une plaque rectangulaire, un bloc collé conserve son organisation. Sur le nid d’abeilles et le rotor, copier une position et la coller sur trois cibles remplace leur composition. Les champs absents de la source sont retirés des cibles. |
| 30.10.85 | **(V3)** L’application doit refuser tout collage qui sortirait du support ou dont les copies se chevaucheraient. Une position source unique se colle sur chaque cible sélectionnée. Sur une grille, chaque cible d’un bloc en détermine le coin supérieur gauche. | Un bloc de 2 × 2 collé à partir du dernier puits d’une plaque rectangulaire ou sur des cibles qui se chevauchent est refusé avec un message. Toutes les compositions restent intactes. |
| 30.10.90 | L’application doit avertir avant qu’un collage n’écrase des puits non vides. | Le nombre de puits écrasés est montré ; Annuler conserve sources et cibles. |
| 30.10.100 | **(V3)** Sur les plaques rectangulaires, l’application doit permettre de couper une position ou un bloc. | Un collage validé déplace la composition et libère les positions sources hors de la destination. Un collage refusé laisse les sources intactes. |
| 30.10.110 | L’application doit offrir Annuler et Rétablir sur plusieurs niveaux. | Deux opérations successives s’annulent puis se rétablissent dans l’ordre ; une nouvelle opération après Annuler supprime la suite de Rétablir. |
| 30.10.115 | **(V3)** L’application doit traiter chaque opération validée en une seule étape d’Annuler, y compris l’application d’une composition à une sélection, un collage, un déplacement, un effacement, un dégradé et la validation de la configuration des réactifs. | Après un dégradé sur la 384, un seul Annuler rétablit toutes les compositions précédentes. Sur le rotor, un seul Annuler rétablit toutes les cibles d’un collage multiple. |
| 30.10.120 | **(V3)** Sur chaque plaque rectangulaire, l’application doit calculer un dégradé sur toute la plaque à partir des positions supérieure gauche, supérieure droite et inférieure gauche, arrondir au dixième et ramener les volumes négatifs à zéro. | Les positions de référence sont calculées selon les dimensions. Sur la 96, les références sont A1, A12 et H1. Une valeur calculée de 1,26 µL devient 1,3 µL et une valeur de −1,0 µL devient 0,0 µL. |
| 30.10.125 | **(V3)** Sur les plaques rectangulaires, l’application doit appliquer le dégradé à la zone rectangulaire sélectionnée à partir de ses coins supérieur gauche, supérieur droit et inférieur gauche, selon 30.10.120, 30.10.130 et 30.10.135. | Les positions hors de la zone sont inchangées. Sur la 96, pour B2 → D6 avec 10,0 µL en B2, 30,0 en B6 et 50,0 en D2, B4 reçoit 20,0 µL, C2 30,0 µL et D6 70,0 µL. Pour une seule ligne ou colonne, ses extrémités servent de références. Une seule position sélectionnée propose le dégradé sur la plaque entière. |
| 30.10.130 | L’application doit annoncer les dépassements calculés avant d’appliquer un dégradé. | L’aperçu donne leur nombre ; Annuler laisse la plaque inchangée. |
| 30.10.135 | **(V3)** Quand un dégradé produit des dépassements, l’application doit proposer soit d’ajuster proportionnellement chaque position concernée à la capacité du support, soit d’annuler l’opération. | Sur la 96, 150,0 et 100,0 µL deviennent 120,0 et 80,0 µL. Chaque position ajustée atteint exactement la capacité du support. Les résultats calculés sous le seuil ou au seuil restent intacts. Annuler conserve le plan. |
| 30.10.140 | **(V3)** Sur les plaques rectangulaires, l’application doit permettre de déplacer une zone. | Après validation, les compositions se trouvent à destination et les positions sources hors de la destination sont vidées. Une destination invalide laisse toutes les compositions intactes. |
| 30.10.150 | **(V3)** Sur tous les supports, l’application doit permettre d’effacer les positions sélectionnées. | Après Effacer, seules les positions sélectionnées sont vides. Un seul Annuler rétablit leurs compositions. |
| 30.10.155 | **(V3)** Sur le nid d’abeilles et le rotor, l’application doit désactiver les commandes de sélection rectangulaire, de coupe et déplacement de zone, de collage de blocs et de dégradé. L’aide ou une indication à l’écran doit en expliquer la raison. | Sur ces deux supports, l’opérateur trouve une indication des gestes disponibles. Les raccourcis des commandes désactivées laissent le plan intact. |

Pour un rectangle de `n` colonnes et `m` lignes, le dégradé conserve la règle de la V2. Pour chaque réactif, `v(x, y) = v₀ + x·(v₁ − v₀) + y·(v₂ − v₀)`, où `v₀`, `v₁` et `v₂` désignent les volumes aux coins supérieur gauche, supérieur droit et inférieur gauche. `x` et `y` vont de 0 à 1 sur chaque axe et valent 0 sur un axe réduit à une seule position. L’absence d’un réactif dans une référence vaut zéro. Les résultats sont arrondis au dixième, les demis vers le haut, avec un minimum de zéro. L’ajustement d’un dépassement multiplie les volumes par `capacité / total`, conserve les dixièmes entiers et répartit les dixièmes restants par parts fractionnaires décroissantes, puis par ordre d’emplacement en cas d’égalité.

### 40 — Documents et fichiers

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 40.10.10 | **(V3)** L’application doit gérer un seul plan ouvert à la fois. Le plan créé ou ouvert détermine le support, la machine et la configuration active. | L’ouverture d’un plan affiche son support, sa machine, ses positions et ses réactifs. La configuration locale des machines est conservée. Les confirmations de remplacement suivent 40.10.30. |
| 40.10.20 | **(V3)** L’application doit indiquer le nom du fichier, l’état modifié du plan, le support et la machine actifs. | Une édition marque le plan et un enregistrement réussi retire la marque. Après l’ouverture d’un autre plan, le support et la machine affichés correspondent au fichier ouvert. |
| 40.10.30 | L’application doit demander Enregistrer, Ignorer ou Annuler avant de remplacer ou fermer un plan modifié. | Annuler préserve le plan ; une erreur d’enregistrement empêche sa fermeture. L’essai couvre Nouveau, Ouvrir, Quitter, la croix de la fenêtre et Alt+F4. |
| 40.10.40 | **(V4)** L’application doit lire et écrire des fichiers XML d’extension `.hts` avec racine `PlateExperiment`, sans espace de noms. Le plan ne porte aucun numéro de version applicatif. | Un fichier enregistré porte la racine `PlateExperiment` et les identifiants décrits en 40.10.55. Aucun attribut ou élément de version du plan n’est ajouté. |
| 40.10.50 | **(V4)** L’application doit placer `MachineConfig` avant les éléments `Well`. Chaque `Reagent` porte un attribut `position` et contient `Name`, `Description` et `Color` dans cet ordre. | Les positions écrites correspondent au modèle indiqué par `MachineConfig@model`. Un réactif placé en position 9 se relit à cette position dans un plan PIPETOR 9. |
| 40.10.55 | **(V4)** Tout `.hts` enregistré doit porter le code du support dans l’attribut `format` de `PlateExperiment` et le code de la machine dans l’attribut `model` de `MachineConfig`. | Les codes de support autorisés sont `24`, `48`, `96`, `384`, `H100` et `R72`. Les codes de machine autorisés sont `3`, `6` et `9`. Par exemple, un plan H100 sur PIPETOR 9 écrit `<PlateExperiment format="H100">` et `<MachineConfig model="9">`. La réouverture restitue la paire et les données. Le pilotage lit un fichier de référence de chaque support. |
| 40.10.60 | **(V4)** L’application doit écrire uniquement les positions remplies sous forme de `Well`, avec `Id` puis les éléments `Volume reagent="…" value="…"`. L’identifiant est celui du référentiel PIPETOR. | Une position vide est absente. Une position remplie conserve son identifiant et ses dépôts à la réouverture. Sur H100 et R72, la position 57 s’écrit `<Id>57</Id>`. |
| 40.10.65 | **(V2)** L’application doit conserver intacte, à l’enregistrement, une section `ContextualData` lue dans un fichier `.hts`, même si son contenu n’est pas reconnu. | Après la modification d’un puits et l’enregistrement, toutes les sections `ContextualData` du fichier sont réécrites identiques et dans leur ordre : texte libre avec ses espaces, attributs, éléments inconnus, sections CDATA et commentaires compris. Seule l’indentation entre des éléments sans texte peut changer, ainsi que l’écriture d’un caractère (`&#233;` devient `é`), sans effet sur le contenu XML. Elles sont replacées entre `MachineConfig` et le premier `Well`. Un fichier qui contient plusieurs sections, ou une section qui n’est pas faite de lignes clé / valeur, les affiche en lecture seule dans la fenêtre Traçabilité. |
| 40.10.67 | **(V2, modifiée après l’essai opérateur)** L’application doit proposer pour chaque plan des champs de traçabilité clé / valeur, propres au plan et enregistrés dans `ContextualData` de son `.hts` ; un nouveau plan reçoit les champs par défaut, conservés dans une section `ContextualDataConfig` de `machine.config` ; comme pour les réactifs, l’opérateur peut charger les champs par défaut dans le plan ou enregistrer les champs du plan comme champs par défaut, chaque fois après confirmation ; champs et valeurs se saisissent ensemble dans la fenêtre Traçabilité, et la saisie des valeurs est facultative. | La fenêtre Traçabilité (bouton du panneau Contrôle du plan ou menu Outils) explique son rôle en une phrase et présente une ligne par champ, avec son nom et sa valeur ; on y ajoute, renomme ou retire librement les champs du plan, avec des suggestions en un clic (Opérateur, Lot, Projet, Date, Remarque) ; Valider modifie ce seul plan, en une étape d’Annuler, et retirer un champ rempli demande confirmation. « Par défaut ▾ → Enregistrer les noms de ces champs comme champs par défaut (sans les valeurs) » écrit **uniquement les clés** dans `ContextualDataConfig`, jamais les valeurs, après une confirmation qui le rappelle et montre l’avant et l’après ; tout nouveau plan reçoit ces champs vides. « Par défaut ▾ → Charger les noms de champs par défaut dans ce plan » remplace les champs affichés après confirmation ; les champs de même nom gardent la valeur déjà saisie, les autres arrivent vides ; le chargement s’applique au plan avec Valider. Avec les champs Opérateur et Lot, saisir « Alice » dans Opérateur puis enregistrer écrit `<Entry key="Opérateur">Alice</Entry>` et `<Entry key="Lot"></Entry>` entre `MachineConfig` et le premier `Well` ; le champ Lot laissé vide n’empêche pas l’enregistrement et se retrouve vide à la réouverture. Un plan sans champ n’écrit pas la section. Un nom de champ vide, de plus de 40 caractères ou en double sans tenir compte de la casse est refusé. `ContextualDataConfig` n’est jamais écrit dans un `.hts`. |
| 40.10.70 | L’application doit écrire les nombres XML avec le point décimal et une décimale. | 30 µL devient `30.0`, y compris sur un système en français. |
| 40.10.80 | **(V4)** L’application doit contrôler les codes `format` et `model` avant de valider les identifiants, les emplacements de réactifs et les dépôts du plan. Le cas historique suit 40.10.82. | Un code inconnu, la présence d’un seul des deux attributs, un repère invalide ou dupliqué, un numéro de réactif extérieur au modèle ou dupliqué, ou un volume négatif entraîne un refus explicite et conserve le plan courant. Par exemple, H100 refuse `<Id>101</Id>` et R72 refuse `<Id>73</Id>`. Un fichier produit par la démonstration avec les anciens attributs de racine `support` et `machine` est refusé avec un message d’incompatibilité. |
| 40.10.82 | **(V4)** L’application doit ouvrir un ancien plan du laboratoire avec une `MachineConfig` valide, sans attributs `format` et `model`, comme un plan de 96 puits à 200,0 µL sur PIPETOR 6. | L’ancien plan conserve ses identifiants, réactifs, volumes et données de traçabilité. Après « Enregistrer sous », le nouveau fichier porte `format="96"` et `model="6"`. Il se relit avec les mêmes données dans l’éditeur et est accepté par le pilotage. |
| 40.10.84 | **(V4)** À l’ouverture d’un `.hts`, l’application doit arrondir au dixième de µL les volumes trop précis et rendre opaques les couleurs transparentes. Elle doit signaler les positions et les réactifs corrigés et marquer le plan comme modifié. | Le volume `1.25` devient 1,3 µL et `#D8205EE4` devient `#FF205EE4`. Le message cite les positions et les réactifs corrigés, avec un maximum de 12 positions suivies de « … et N autres ». Les dépôts qui s’arrondissent à zéro sont supprimés et listés intégralement en tête, avec leur position, leur réactif et leur valeur d’origine. Un arrondi qui crée un dépassement le laisse visible (10.10.80). Les éléments et attributs de la racine étrangers au contrat sont signalés et omis à l’enregistrement. Les attributs reconnus `format` et `model` sont conservés. Le fichier source est réécrit uniquement à l’enregistrement. |
| 40.10.86 | **(V2)** L’application doit refuser l’ouverture d’un fichier `.hts` sans section `MachineConfig`, avec un message clair, sans planter et sans modifier le plan en cours. | Un `.hts` sans `MachineConfig` affiche « Le fichier ne contient pas de configuration des réactifs (section MachineConfig). Seuls les plans .hts qui contiennent leur configuration peuvent être ouverts. » ; l’application reste ouverte et le plan en cours est inchangé. |
| 40.10.88 | **(V2)** L’application doit refuser l’ouverture d’un `.hts` dont un `Volume` désigne un réactif absent de sa `MachineConfig`, en indiquant le réactif et les puits concernés. | Un fichier où A3 référence `Inconnu` affiche « A3 : Inconnu » ; aucun volume n’est effacé ni réattribué et le plan courant est conservé. |
| 40.10.90 | L’application doit préserver le fichier cible et le plan en mémoire en cas d’échec de lecture ou d’écriture. | Une erreur de disque ou un XML invalide n’écrase ni l’ancien fichier valide ni le document en cours. |
| 40.10.100 | **(V3)** L’application doit permettre d’enregistrer un plan contenant des positions en dépassement après un avertissement qui en indique le nombre. | Pour deux positions dépassant la capacité du support, Enregistrer et Enregistrer sous avertissent et nomment les deux positions. L’avertissement précède le choix du fichier. « Enregistrer quand même » conserve les volumes à la réouverture. Annuler n’écrit rien. Au-delà de 12 positions, le message en nomme 12 puis ajoute « … et N autres ». À la fermeture, l’annulation de cet avertissement laisse le plan ouvert. |
| 40.10.110 | **(V3)** La commande Nouveau du menu Fichier doit proposer le choix du support et de la machine. | Après validation des choix et les confirmations nécessaires, le plan ouvre toutes les positions du support à vide et charge la configuration par défaut de la machine. Annuler conserve le document courant. |
| 40.10.120 | L’application doit proposer Ouvrir dans le menu Fichier. | La commande charge le `.hts` choisi après confirmation si le plan courant est modifié. |
| 40.10.130 | L’application doit proposer Enregistrer dans le menu Fichier. | La commande écrit le plan courant dans son `.hts` ; si le plan n’a pas encore de chemin, elle demande où l’enregistrer. |
| 40.10.140 | L’application doit proposer Enregistrer sous dans le menu Fichier. | La commande demande un autre chemin, y écrit le plan et met à jour le nom du fichier courant. |
| 40.10.150 | L’application doit proposer Quitter dans le menu Fichier. | La commande ferme l’application après confirmation si le plan courant est modifié. |
| 40.10.160 | **(V3)** L’application doit proposer les raccourcis habituels d’Office pour les commandes disponibles sur le support actif, dont Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+Maj+S, Ctrl+C, Ctrl+X, Ctrl+V, Suppr, Ctrl+Z et Ctrl+Y. | Les raccourcis des commandes disponibles figurent dans les menus et déclenchent les actions correspondantes. Dans un champ de saisie, Ctrl+C, Ctrl+X, Ctrl+V, Suppr, Ctrl+Z et Ctrl+Y agissent sur le texte. Les commandes propres aux plaques rectangulaires suivent 30.10.155. |

### 50 — Consultation et sorties

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 50.10.10 | **(V3)** L’application doit fournir la liste des positions non vides avec leurs repères, réactifs, volumes, total et statut. Le tri des volumes doit être numérique. | Deux positions remplies du rotor ou d’une plaque figurent avec leurs valeurs. Une position vide est absente. En tri croissant des volumes, 30,0 µL précède 100,0 µL. |
| 50.10.15 | **(V3)** L’application doit indiquer, pour chaque réactif configuré, le volume total déposé sur le support et le nombre de positions concernées dans « Béchers à installer », le récapitulatif et la fiche imprimée. | Des dépôts de 30,0 et 12,5 µL sur deux positions donnent un total de 42,5 µL pour deux positions. Un réactif inutilisé donne 0,0 µL et zéro position. L’écran suit les modifications du plan et la fiche affiche le total à l’emplacement du réactif. Le calcul utilise les volumes de dépôt exacts, sans ajout pour le volume mort. |
| 50.10.20 | **(V3)** L’application doit produire une fiche imprimable contenant le support en couleurs, sa légende, les positions remplies et la configuration machine. | L’aperçu et la fiche indiquent le modèle de machine et le support. Le dessin reprend la géométrie et les repères du plan, y compris pour le nid d’abeilles et le rotor. |
| 50.10.30 | L’application doit exporter un CSV importable dans Excel avec une ligne par couple puits–réactif de volume non nul. | Un puits à deux réactifs produit deux lignes contenant son identifiant, les noms des réactifs et leurs volumes. |
| 50.10.35 | **(V4)** Le récapitulatif par défaut et la fiche doivent suivre l’ordre des positions du support. Le CSV suit le même ordre, puis celui des emplacements machine. Il utilise l’UTF-8 avec marqueur initial, les colonnes `Puits,Position,Réactif,Volume (µL)`, la virgule comme séparateur et le point décimal. | Sur les plaques rectangulaires, A2 précède A10 lorsqu’il existe et la dernière position d’une rangée précède la première de la suivante. Sur H100 et R72, 2 précède 10 et 10 précède 11. Pour une même position, l’emplacement 1 précède le 4 lorsqu’il existe. Les noms contenant une virgule ou un guillemet sont encadrés de guillemets et les guillemets internes sont doublés. L’import Excel préserve les accents. |

## Contraintes techniques

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.10 | **(V3)** L’application doit être utilisable sous Windows 11 sur un écran de 1920 × 1080 à une mise à l’échelle de 125 %. | La fenêtre, la barre d’outils, le contrôle du plan et les dialogues essentiels restent utilisables sans commandes coupées. Sur la 384, l’opérateur peut identifier une position, sélectionner un bloc et vérifier les volumes du résultat. |

## Performances et ergonomie

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.20 | **(V2, modifiée)** L’application doit permettre à un opérateur habitué aux applications Office, sans formation, de saisir les trois puits de référence, de calculer un dégradé sur toute la plaque et d’en contrôler le résultat à l’œil en 3 minutes au maximum. | Scénario D (ci-dessous) : de la remise de la consigne à l’annonce « contrôle terminé », le chronomètre indique 3 min 00 s au plus, et le plan obtenu correspond au résultat attendu du scénario. |
| 60.10.30 | **(V2, modifiée)** L’application doit permettre à un opérateur habitué aux applications Office, sans formation, de saisir et de contrôler 5 puits contenant chacun 2 à 3 réactifs en 5 minutes au maximum. | Scénario P (ci-dessous) : de la remise de la consigne à l’annonce « contrôle terminé », le chronomètre indique 5 min 00 s au plus, et le plan obtenu correspond au résultat attendu du scénario. |

Les scénarios D et P de la V2 sont conservés sur la plaque historique de 96 puits. Les essais sur les différents supports figurent dans la recette V4.

**Conditions des essais chronométrés**

- **Opérateurs :** un collaborateur de NexLab différent pour chaque scénario, désigné par le client, habitué à Word et Excel, qui n’a jamais utilisé l’application. Il ne reçoit aucune explication ; il peut consulter l’aide intégrée (F1), dont le temps de lecture est compté.
- **Chronométrage :** le client, ou la personne qu’il désigne, chronomètre. Le développeur assiste sans intervenir et ne répond à aucune question pendant l’essai.
- **État initial** — Sur la plaque historique 96 et la PIPETOR 6, la configuration par défaut contient TbCl3, description « Chlorure de terbium », couleur `#FF205EE4` (bleu), en position 1 ; EDTA, description « Acide éthylènediaminetétraacétique », couleur `#FFCC2200` (rouge), en position 2 ; NaCl, description « Chlorure de sodium », couleur `#FF2E9E44` (vert), en position 4. L’application est ouverte sur un plan neuf, vue en secteurs, puits A1 sélectionné.
- **Mesure :** le chronomètre démarre à la remise de la feuille de consigne et s’arrête quand l’opérateur annonce « contrôle terminé ». Le chronométreur vérifie ensuite le résultat dans le récapitulatif ; ce temps n’est pas compté.
- **Verdict :** un seul essai par scénario est compté. L’essai est non conforme s’il dépasse le temps, si le résultat attendu n’est pas obtenu ou si l’application doit être relancée.

La feuille de consigne remise à l’opérateur reproduit exactement le tableau du scénario, colonnes dans l’ordre des positions affiché à l’écran, avec la phrase d’instruction indiquée.

- **Scénario D (dégradé).** Consigne : « Saisissez ces trois puits de référence, faites un dégradé sur toute la plaque, puis contrôlez le résultat. Annoncez “contrôle terminé” quand vous avez fini. »

  | Puits | TbCl3 (µL) | EDTA (µL) | NaCl (µL) |
  | --- | --- | --- | --- |
  | A1 | 10,0 | 50,0 | — |
  | A12 | 100,0 | 50,0 | — |
  | H1 | 10,0 | 100,0 | — |

  H12 vaut alors 100,0 + 100,0 = 200,0 µL. L’opérateur saisit ces trois puits, lance le dégradé sur toute la plaque, puis contrôle à l’œil, dans la vue de son choix, que les couleurs varient régulièrement et qu’aucun puits n’est en dépassement. **Résultat attendu :** A1, A12 et H1 conformes à la consigne ; A6 = TbCl3 50,9 + EDTA 50,0 ; E1 = TbCl3 10,0 + EDTA 78,6 ; H12 = TbCl3 100,0 + EDTA 100,0 ; 96 puits remplis ; 0 puits en dépassement.
- **Scénario P (puits par puits).** Consigne : « Saisissez ces cinq puits, puis contrôlez leurs volumes. Annoncez “contrôle terminé” quand vous avez fini. »

  | Puits | TbCl3 (µL) | EDTA (µL) | NaCl (µL) |
  | --- | --- | --- | --- |
  | B2 | 25,0 | 10,5 | — |
  | B3 | 12,5 | 5,0 | 40,0 |
  | C7 | — | 100,0 | 20,0 |
  | E4 | 0,5 | 0,5 | 150,0 |
  | G11 | 60,0 | — | 60,0 |

  L’opérateur saisit les cinq puits puis contrôle leurs volumes dans le panneau Sélection ou le récapitulatif. **Résultat attendu :** exactement ces cinq puits remplis, chacun avec les volumes de la consigne et aucun autre réactif ; 0 puits en dépassement.

## Modèle du plan et échange `.hts`

Un plan associe un **support**, un **modèle de machine**, une **configuration de réactifs**, les **dépôts par position** et la **traçabilité**. Le support fournit la géométrie, les repères ordonnés et la capacité. La machine fournit ses emplacements et leur disposition. Les règles de saisie, de dégradé, de dépassement, d’affichage et d’export utilisent les données du plan. Le profil historique est la plaque 96 puits à 200,0 µL sur PIPETOR 6.

Les valeurs par défaut des réactifs sont locales et propres au modèle de machine. Les noms de champs de traçabilité par défaut restent communs aux nouveaux plans. Chaque `.hts` contient la configuration et la traçabilité du plan. L’ouverture d’un plan conserve les valeurs par défaut locales.

### Exemple de plan H100 sur PIPETOR 9

Le code du support figure dans `PlateExperiment@format`. Le code de la machine figure dans `MachineConfig@model`. Les codes admis sont listés dans le référentiel PIPETOR. Le plan HTS ne comporte aucun numéro de version applicatif.

```xml
<?xml version="1.0" encoding="utf-8"?>
<PlateExperiment format="H100">
  <MachineConfig model="9">
    <Reagent position="9">
      <Name>Réactif A</Name>
      <Description />
      <Color>#FF205EE4</Color>
    </Reagent>
  </MachineConfig>
  <ContextualData>
    <Entry key="Opérateur">Alice</Entry>
    <Entry key="Lot">B42</Entry>
  </ContextualData>
  <Well>
    <Id>57</Id>
    <Volume reagent="Réactif A" value="30.0" />
  </Well>
</PlateExperiment>
```

Sur R72, le code est `format="R72"` et le tube 57 s’écrit aussi `<Id>57</Id>`. Sur les plaques rectangulaires, les identifiants gardent la forme `A1`, `B12` ou `P24` selon le support.

Un ancien plan du laboratoire à racine `<PlateExperiment>` et avec une section `<MachineConfig>` valide, tous deux dépourvus des nouveaux attributs, correspond au profil 96 puits / PIPETOR 6. À l’enregistrement, l’éditeur écrit `<PlateExperiment format="96">` et `<MachineConfig model="6">`. Pipeting Solutions confirme que le pilotage lit un ancien plan réenregistré selon ce contrat. Les fichiers générés par la version de démonstration utilisent un format distinct et sont refusés à l’ouverture.

Les `.hts` enregistrés contiennent les positions remplies. L’écriture préserve les sections `ContextualData` existantes selon 40.10.65 et utilise un remplacement atomique du fichier cible. Le transfert du plan à la machine reste du ressort de l’application de pilotage.

## Questions ouvertes pour Pipeting Solutions et le laboratoire

1. **Changement de machine après création** — Faut-il pouvoir passer, par exemple, d’une PIPETOR 6 à une PIPETOR 9 en conservant les réactifs et les volumes ? Si la nouvelle machine a moins d’emplacements, que doit faire l’éditeur des réactifs déjà utilisés qui ne peuvent pas être déplacés vers un emplacement libre ?
2. **Réactifs au premier lancement** — Souhaitez-vous que les emplacements soient vides au premier lancement, ou faut-il livrer une configuration initiale de réactifs pour chaque modèle de machine ?
3. **Volume mort** — Faut-il ajouter le liquide qui reste au fond du bécher à la quantité de réactif à préparer ? Si oui, quelle valeur faut-il appliquer selon la machine et le type de bécher ?
4. **Compatibilité `.hts`** — Pouvez-vous nous transmettre des exemples de fichiers que le logiciel de pilotage ouvre déjà pour une plaque rectangulaire, un nid d’abeilles et un rotor, ainsi qu’un ancien plan du laboratoire à réenregistrer ?
5. **Utilisation entièrement au clavier** — La création d’un plan, la configuration des réactifs, la saisie des volumes et l’enregistrement doivent-ils pouvoir se faire sans souris ? Si oui, quel parcours faut-il vérifier lors de la recette ?
6. **Utilisation sans clavier physique** — Ces mêmes opérations doivent-elles pouvoir se faire uniquement à la souris ou au toucher ? Si oui, un clavier à l’écran convient-il pour les volumes, les noms de réactifs et les champs de traçabilité ?
7. **Noms de réactifs** — Le logiciel de pilotage impose-t-il une longueur maximale ou des restrictions sur les caractères, notamment les accents et les symboles ?
8. **Charte graphique** — Y a-t-il des règles visuelles à respecter pour l’interface ou les fiches imprimées ?

## Recette V4

Le rapport de recette reprend les identifiants des exigences et indique le résultat **conforme**, **partiel** ou **non conforme**, avec l’observation associée. Les scénarios D et P complètent les essais ci-dessous.

| Essai | Résultat attendu | Exigences principales |
| --- | --- | --- |
| Reprendre un plan historique | Ouvrir un ancien `.hts` du laboratoire sans `format` ni `model` et vérifier le profil 96 / PIPETOR 6, les réactifs, les volumes et la traçabilité. Enregistrer sous un autre nom et vérifier `format="96"` et `model="6"`. Rouvrir les mêmes données dans l’éditeur et faire lire le fichier par le pilotage. | 40.10.55, 40.10.65, 40.10.82 |
| Créer et relire les 18 combinaisons | Pour chacun des six supports, choisir successivement les trois machines. Renseigner la première et la dernière position du support, enregistrer puis rouvrir. Vérifier les deux codes, les repères, les dépôts et leurs totaux. | 10.10.10, 10.10.15, 30.10.10, 40.10.55 |
| Contrôler la disposition et les trois configurations par défaut | Vérifier une, deux et trois colonnes de trois pour PIPETOR 3, 6 et 9. Enregistrer une configuration distincte pour chaque modèle, redémarrer et changer de support. Chaque modèle retrouve ses réactifs, y compris le dernier emplacement utilisable. | 10.10.20, 20.10.10, 20.10.50, 20.10.70, 40.10.80 |
| Vérifier les limites de capacité | Appliquer les seuils du référentiel aux six supports. Vérifier l’acceptation au seuil et le blocage à seuil + 0,1 µL. Un dépassement déjà présent dans un fichier reste signalé et se conserve après enregistrement avec avertissement. | 10.10.40, 10.10.70, 10.10.80, 40.10.100 |
| Remplir une zone de la 384 | Sélectionner un rectangle, y coller un bloc, puis appliquer un dégradé sur une zone et annuler. Vérifier les références, les positions hors zone et l’ajustement au seuil si nécessaire. Un collage qui déborde est refusé en totalité. | 30.10.60, 30.10.80, 30.10.85, 30.10.115, 30.10.125, 30.10.135 |
| Contrôler les repères des supports non rectangulaires | Sur H100, vérifier le décalage entre 1 et 11 ainsi que le passage de 10 à 11 en saisie continue. Sur R72, vérifier le 1 en haut, le 2 dans le sens horaire, puis la fin à 72. Sur les deux supports, vérifier l’identifiant numérique 57 dans la fiche et le `.hts`. | 10.10.10, 30.10.10, 30.10.35, 40.10.60, 50.10.20 |
| Éditer le nid d’abeilles et le rotor | Sur H100 et R72, sélectionner des positions disjointes, appliquer une composition commune et copier une position vers plusieurs cibles. Sur le rotor, vérifier ces gestes dans le groupe des positions 1 à 8. Contrôler les cibles, l’annulation et la désactivation du dégradé et des commandes de bloc. | 30.10.65, 30.10.70, 30.10.80, 30.10.115, 30.10.155 |
| Refuser un plan incohérent | Vérifier le refus d’un code inconnu, d’un seul attribut d’identification, d’une position extérieure au support et d’un emplacement extérieur au modèle. Un fichier sans `MachineConfig` ou au format de démonstration est refusé. Chaque refus garde le plan courant. | 40.10.80, 40.10.86, 40.10.90 |
| Vérifier les sorties et le pilotage | Contrôler l’ordre et les volumes du récapitulatif et du CSV, ainsi que la géométrie et les repères de la fiche. Faire ouvrir par le pilotage un fichier représentatif de chacun des six supports et un plan historique réenregistré. | 40.10.55, 40.10.82, 50.10.10, 50.10.20, 50.10.35 |
| Vérifier le poste Windows | Sur Windows 11 à 1920 × 1080 et 125 %, contrôler la barre d’outils, les dialogues, le panneau de saisie et la lisibilité des positions, en particulier sur la 384 et sur le rotor. | 30.10.10, 60.10.10 |

### Démonstration au salon du 10 décembre

La démonstration en direct dure cinq minutes. Ouvrir un ancien plan 96, copier un bloc ou lancer un dégradé sur une plaque 384, montrer les gestes sur le nid d’abeilles et le rotor, puis rouvrir un `.hts` pour retrouver son support et sa machine.

Le laboratoire confirme que la sélection disjointe, la composition commune et la copie d’une position vers plusieurs cibles couvrent les besoins minimums sur H100 et R72. Un exemple d’usage est la préparation d’une gamme d’étalonnage sur les positions 1 à 8 du rotor.

## Évolutions reportées

- Définir avec le laboratoire les gestes de zone, le collage de blocs et les dégradés propres au nid d’abeilles et au rotor.
- Reprendre les évolutions de la V2 concernant l’import de fichiers `.PLN` et l’assistance à la création de plans.

## Documents de référence

- [Spécification V2 de l’éditeur de plan d’expérience de criblage](SPECIFICATIONv2.md)
- [Spécification V3](SPECIFICATIONv3.md)
- Présentation interne NexLab « Gamme PIPETOR », diapositives 3 à 8.
- Réponse écrite de Pipeting Solutions (Alex MacSheen) et du laboratoire à la V3 sur les données du référentiel et les dates.
