# Spécification — Éditeur de plans PIPETOR

**Auteur** — Hadrien Fuentes  
**Version 3.0 — proposée à la validation de NexLab**  
**Livraison cible** — 2 décembre 2026, Salon international HTS

L’éditeur permet à un opérateur de préparer et de contrôler un plan sur l’un des six supports de la gamme PIPETOR, puis de l’enregistrer au format `.hts` pour l’application de pilotage. Il conserve la lecture des plans historiques du laboratoire. Cette version s’appuie sur la spécification 2.0 et sur la présentation de la gamme PIPETOR, diapositives 3 à 8.

| Version | Date | Évolution |
| --- | --- | --- |
| 1.0 | 04.11.2026 | Première spécification soumise à NexLab. |
| 2.0 | 09.11.2026 | Exigences révisées après la revue client et l’essai opérateur. |
| 3.0 | 25.11.2026 | Six supports, machines à 3, 6 ou 9 emplacements, édition adaptée au support et évolution du contrat `.hts`. |

## Périmètre de la livraison

| Support | Positions | Édition prévue |
| --- | ---: | --- |
| Plaque rectangulaire 24 | 24 | Saisie, sélection de zone, collage de blocs, coupe, déplacement et dégradé. |
| Plaque rectangulaire 48 | 48 | Mêmes gestes que sur la plaque 24. |
| Plaque rectangulaire 96 | 96 | Mêmes gestes que sur la plaque 24 et reprise des plans historiques. |
| Plaque rectangulaire 384 | 384 | Mêmes gestes que sur la plaque 24, avec recette des opérations en série sur une plaque dense. |
| Nid d’abeilles | 100 | Saisie sur les rangées décalées, sélection individuelle ou multiple, composition commune et copie d’une position vers une ou plusieurs cibles. |
| Rotor | 72 | Saisie sur des positions numérotées en cercle et mêmes gestes que sur le nid d’abeilles. |

« Doit » indique une exigence obligatoire et « devrait » une exigence souhaitée. Les exigences nouvelles ou modifiées portent la mention **(V3)**. Les autres exigences conservent leur identifiant et leur formulation de la V2. Dans les règles communes, « puits », « plaque » et « support » couvrent aussi les positions du rotor lorsque le geste est disponible.

## Fonctionnalités

### 10 — Données du plan

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 10.10.10 | **(V3)** L’application doit représenter six supports dans le même éditeur. Le support détermine le nombre, les identifiants et l’ordre des positions. | Les plaques comptent 24, 48, 96 et 384 puits, le nid d’abeilles 100 puits et le rotor 72 positions. Chaque identifiant du support est unique. La plaque historique conserve ses repères A1 à H12. |
| 10.10.15 | **(V3)** L’opérateur doit choisir le support et la machine à la création du plan parmi les combinaisons validées par NexLab. Ces deux choix restent attachés au plan. | Le sélecteur propose les machines compatibles avec le support choisi. Annuler garde le plan courant. Le plan créé affiche les deux choix et les retrouve après enregistrement et réouverture. |
| 10.10.20 | **(V3)** Chaque position doit accepter de zéro à autant de dépôts qu’il y a d’emplacements de réactifs sur la machine, avec un dépôt au plus par réactif configuré. | Un puits vide et un puits utilisant tous les réactifs configurés se relisent sans perte sur des machines à 3, 6 et 9 emplacements. Un dépôt qui désigne un réactif absent de la configuration est refusé. |
| 10.10.30 | L’application doit calculer le total d’un puits comme somme de ses dépôts, en µL. | Pour 25,0 et 10,5 µL, le total affiché est 35,5 µL ; il n’existe pas de total saisi séparément. |
| 10.10.40 | **(V3)** L’application doit utiliser la capacité par puits du support choisi pour la saisie, l’affichage et le contrôle des dépassements. | Le seuil affiché correspond à la valeur validée pour chaque support. Sur la plaque historique de 96 puits, il reste à 200,0 µL. |
| 10.10.50 | L’application doit refuser un volume saisi négatif ou non numérique. | Une saisie de −0,1 µL ou de texte laisse le puits inchangé et affiche une erreur. |
| 10.10.60 | **(V3)** L’application doit distinguer les positions vides, remplies et en dépassement en fonction de la capacité du support. | Un total de 0,0 µL donne l’état vide. Un total positif inférieur ou égal à la capacité donne l’état rempli. Un total supérieur à la capacité de 0,1 µL donne l’état en dépassement. |
| 10.10.70 | **(V3)** L’application doit empêcher la validation d’une saisie invalide ou dont le total dépasse la capacité du support. | Une composition au seuil est acceptée. Dès que le total le dépasse de 0,1 µL, « Appliquer » est grisé, le seuil est indiqué et les dépôts du plan restent intacts. |
| 10.10.80 | **(V3)** L’application doit conserver les positions déjà en dépassement lors de la lecture d’un plan. | Un fichier dont une position dépasse la capacité de son support de 0,1 µL s’ouvre avec un signalement. Ses volumes restent visibles et enregistrables après avertissement. |
| 10.10.90 | L’application doit limiter la saisie des volumes au dixième de µL. | 0,1 µL est accepté ; 0,05 µL saisi est refusé sans modifier le puits. |

### 20 — Configuration des réactifs

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 20.10.10 | **(V3)** L’application doit présenter les 3, 6 ou 9 emplacements physiques de la machine choisie, selon les repères et la disposition validés par NexLab. | La configuration, les « Béchers à installer » et la fiche imprimée reproduisent le nombre et la disposition de chaque machine. La machine historique conserve ses positions 1–3 à gauche et 4–6 à droite, de haut en bas. |
| 20.10.20 | L’application doit permettre de laisser un emplacement vide. | Un emplacement vide est inutilisable pour un dépôt et absent du `.hts`. |
| 20.10.30 | **(V2, modifiée)** L’application doit enregistrer pour chaque réactif configuré un nom, une description facultative et une couleur opaque au format `#FFRRGGBB`. | Le nom, la description éventuelle et la couleur saisis sont retrouvés ; une description vide est acceptée ; `#FF205EE4` est accepté ; une couleur mal formée ou transparente **saisie** est refusée ; une couleur transparente **lue dans un fichier** — plan `.hts` (40.10.84) ou `machine.config` au démarrage — est rendue opaque avec un avertissement qui nomme le réactif ; une description vide n’est pas affichée (pas de tiret orphelin sur la fiche ni dans les info-bulles). |
| 20.10.40 | L’application doit refuser les noms de réactifs vides ou dupliqués sans tenir compte de la casse. | `TbCl3` et `TBCL3` dans deux positions provoquent une erreur et ne sont pas enregistrés. |
| 20.10.45 | **(V2)** L’application doit accepter pour le nom d’un réactif de 1 à 40 caractères imprimables — lettres accentuées, chiffres, espaces et ponctuation compris — sans espace au début ni à la fin. | « Chlorure de terbium (III) 10 mM » (31 caractères) et un nom de 40 caractères sont acceptés ; un nom de 41 caractères ou contenant une tabulation est refusé avec un message ; un nom contenant `<`, `>`, `&` ou `"` est relu à l’identique depuis le `.hts` ; dans un fichier lu, les espaces et retours à la ligne autour d’un nom sont ignorés (`<Name> TbCl3 </Name>` donne `TbCl3`) et un nom de plus de 40 caractères fait refuser l’ouverture avec un message qui l’indique. Un nom tronqué à l’écran reste lisible en entier dans son info-bulle. |
| 20.10.50 | **(V3)** L’application doit conserver une configuration locale de réactifs par modèle de machine dans `machine.config`. | Après redémarrage, deux modèles disposant de valeurs par défaut distinctes retrouvent leurs propres positions, noms, descriptions et couleurs. Un fichier historique reste lisible et ses six positions sont rattachées au modèle historique. |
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
| 30.10.10 | **(V3)** L’application doit afficher les quatre plaques rectangulaires en grille avec leurs repères, le nid d’abeilles en rangées décalées et les positions du rotor numérotées sur un cercle. | Sur chacun des six supports, l’opérateur retrouve et sélectionne chaque position selon les repères validés par NexLab. La plaque 384 reste utilisable dans les conditions de 60.10.10. |
| 30.10.20 | L’application doit rendre visibles les trois états des puits sans dépendre seulement de la couleur. | Une légende et un symbole ou contour distinguent vide, rempli et dépassement en niveaux de gris. |
| 30.10.30 | **(V3)** L’application doit afficher pour la sélection les dépôts, leurs volumes, le total et la capacité par position. | Sur un rotor et sur une plaque, sélectionner une position affiche ses valeurs exactes et la capacité de son support. |
| 30.10.35 | **(V3)** L’application doit permettre la saisie continue au clavier dans l’ordre des positions du support. | Taper un volume avec le support actif ouvre le premier champ de réactif. Tab ou ↓ passe au réactif suivant et ↑ au précédent. Entrée applique et avance à la position suivante si elle existe. Sur la 96, A12 est suivi de B1. Maj+Entrée applique sans avancer. Échap abandonne la saisie. Sur une sélection multiple, Entrée applique la composition aux positions sélectionnées et conserve la sélection. |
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
| 40.10.40 | **(V3)** L’application doit lire et écrire des fichiers XML d’extension `.hts` avec racine `PlateExperiment`, sans espace de noms. | Le fichier respecte les noms et la casse des éléments de base et le contrat V3 validé pour les deux identifiants (40.10.55). |
| 40.10.50 | **(V3)** L’application doit placer `MachineConfig` avant les éléments `Well`. Chaque `Reagent` doit porter l’attribut `position` et contenir `Name`, `Description` et `Color` dans cet ordre. | Les positions écrites correspondent à la machine du plan. Un réactif placé en position 9 se relit à cette position sur une machine à neuf emplacements. |
| 40.10.55 | **(V3)** Tout `.hts` enregistré doit identifier le support et le modèle de machine. L’écriture de ces informations doit respecter le contrat XML validé avec NexLab. | Après sauvegarde et réouverture, les deux identifiants et les données du plan sont retrouvés. Un fichier représentatif de chaque support est accepté par l’application de pilotage pour la combinaison de référence validée. |
| 40.10.60 | L’application doit écrire seulement les puits non vides, chacun avec `Id` puis ses `Volume reagent="…" value="…"`. | Un puits vide est absent ; un puits rempli se relit avec le même nom et volume. |
| 40.10.65 | **(V2)** L’application doit conserver intacte, à l’enregistrement, une section `ContextualData` lue dans un fichier `.hts`, même si son contenu n’est pas reconnu. | Après la modification d’un puits et l’enregistrement, toutes les sections `ContextualData` du fichier sont réécrites identiques et dans leur ordre : texte libre avec ses espaces, attributs, éléments inconnus, sections CDATA et commentaires compris. Seule l’indentation entre des éléments sans texte peut changer, ainsi que l’écriture d’un caractère (`&#233;` devient `é`), sans effet sur le contenu XML. Elles sont replacées entre `MachineConfig` et le premier `Well`. Un fichier qui contient plusieurs sections, ou une section qui n’est pas faite de lignes clé / valeur, les affiche en lecture seule dans la fenêtre Traçabilité. |
| 40.10.67 | **(V2, modifiée après l’essai opérateur)** L’application doit proposer pour chaque plan des champs de traçabilité clé / valeur, propres au plan et enregistrés dans `ContextualData` de son `.hts` ; un nouveau plan reçoit les champs par défaut, conservés dans une section `ContextualDataConfig` de `machine.config` ; comme pour les réactifs, l’opérateur peut charger les champs par défaut dans le plan ou enregistrer les champs du plan comme champs par défaut, chaque fois après confirmation ; champs et valeurs se saisissent ensemble dans la fenêtre Traçabilité, et la saisie des valeurs est facultative. | La fenêtre Traçabilité (bouton du panneau Contrôle du plan ou menu Outils) explique son rôle en une phrase et présente une ligne par champ, avec son nom et sa valeur ; on y ajoute, renomme ou retire librement les champs du plan, avec des suggestions en un clic (Opérateur, Lot, Projet, Date, Remarque) ; Valider modifie ce seul plan, en une étape d’Annuler, et retirer un champ rempli demande confirmation. « Par défaut ▾ → Enregistrer les noms de ces champs comme champs par défaut (sans les valeurs) » écrit **uniquement les clés** dans `ContextualDataConfig`, jamais les valeurs, après une confirmation qui le rappelle et montre l’avant et l’après ; tout nouveau plan reçoit ces champs vides. « Par défaut ▾ → Charger les noms de champs par défaut dans ce plan » remplace les champs affichés après confirmation ; les champs de même nom gardent la valeur déjà saisie, les autres arrivent vides ; le chargement s’applique au plan avec Valider. Avec les champs Opérateur et Lot, saisir « Alice » dans Opérateur puis enregistrer écrit `<Entry key="Opérateur">Alice</Entry>` et `<Entry key="Lot"></Entry>` entre `MachineConfig` et le premier `Well` ; le champ Lot laissé vide n’empêche pas l’enregistrement et se retrouve vide à la réouverture. Un plan sans champ n’écrit pas la section. Un nom de champ vide, de plus de 40 caractères ou en double sans tenir compte de la casse est refusé. `ContextualDataConfig` n’est jamais écrit dans un `.hts`. |
| 40.10.70 | L’application doit écrire les nombres XML avec le point décimal et une décimale. | 30 µL devient `30.0`, y compris sur un système en français. |
| 40.10.80 | **(V3)** L’application doit contrôler le `.hts` à l’ouverture. Elle doit valider le support et la machine avant les identifiants des positions, les emplacements et les dépôts. | Un profil inconnu, un couple incompatible, un seul des deux identifiants, une position extérieure au support, un emplacement extérieur à la machine, un doublon ou un volume négatif provoquent chacun un message explicite. Le plan courant reste ouvert et intact. |
| 40.10.82 | **(V3)** L’application doit ouvrir les anciens `.hts` du laboratoire qui contiennent une `MachineConfig` valide et aucun des deux identifiants. Ce cas correspond au profil historique 96 puits, 200,0 µL, six emplacements. | Un ancien fichier s’ouvre avec le profil historique et retrouve ses positions, ses réactifs, ses volumes et sa traçabilité. Après « Enregistrer sous » en V3, le nouveau fichier porte les deux identifiants historiques et se relit avec les mêmes données. |
| 40.10.84 | **(V2)** L’application doit, à l’ouverture d’un `.hts`, arrondir au 0,1 µL le plus proche tout volume à plus d’une décimale et rendre opaque toute couleur transparente, puis afficher la liste des puits et des réactifs corrigés et marquer le plan comme modifié. | `1.25` devient 1,3 µL (égalités vers le haut) et `#D8205EE4` devient `#FF205EE4` ; le message nomme le puits et le réactif corrigés, au plus 12 puits suivis de « … et N autres » ; un dépôt arrondi à 0,0 µL (par exemple `0.04`) est supprimé et signalé à part, en tête du message et toujours en entier, avec son puits, son réactif et sa valeur d’origine ; le plan est marqué modifié et le fichier n’est réécrit qu’à l’enregistrement. Un arrondi qui crée un dépassement le laisse visible (10.10.80). Un élément ou un attribut de la racine étranger au format `.hts` (ni `MachineConfig`, ni `ContextualData`, ni `Well`) est signalé dans le même message comme ignoré et non réenregistré, et le plan est marqué modifié. |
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
| 50.10.35 | **(V3)** L’application doit présenter le récapitulatif par défaut et la fiche dans l’ordre des positions du support. Le CSV suit ce même ordre, puis celui des emplacements machine. Il utilise l’UTF-8 avec marqueur initial, les colonnes `Puits,Position,Réactif,Volume (µL)`, la virgule comme séparateur et le point décimal. | Sur la 96, A2 précède A10 et A12 précède B1. Le rotor suit l’ordre numérique validé. Pour une même position, l’emplacement machine 1 précède le 4. Les noms contenant une virgule ou un guillemet sont encadrés de guillemets et les guillemets internes sont doublés. L’import Excel préserve les accents. |

## Contraintes techniques

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.10 | **(V3)** L’application doit être utilisable sous Windows 11 sur un écran de 1920 × 1080 à une mise à l’échelle de 125 %. | La fenêtre, la barre d’outils, le contrôle du plan et les dialogues essentiels restent utilisables sans commandes coupées. Sur la 384, l’opérateur peut identifier une position, sélectionner un bloc et vérifier les volumes du résultat. |

## Performances et ergonomie

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.20 | **(V2, modifiée)** L’application doit permettre à un opérateur habitué aux applications Office, sans formation, de saisir les trois puits de référence, de calculer un dégradé sur toute la plaque et d’en contrôler le résultat à l’œil en 3 minutes au maximum. | Scénario D (ci-dessous) : de la remise de la consigne à l’annonce « contrôle terminé », le chronomètre indique 3 min 00 s au plus, et le plan obtenu correspond au résultat attendu du scénario. |
| 60.10.30 | **(V2, modifiée)** L’application doit permettre à un opérateur habitué aux applications Office, sans formation, de saisir et de contrôler 5 puits contenant chacun 2 à 3 réactifs en 5 minutes au maximum. | Scénario P (ci-dessous) : de la remise de la consigne à l’annonce « contrôle terminé », le chronomètre indique 5 min 00 s au plus, et le plan obtenu correspond au résultat attendu du scénario. |

Les scénarios D et P de la V2 sont conservés sur la plaque historique de 96 puits. Les essais multi-supports figurent dans la recette V3.

**Conditions des essais chronométrés**

- **Opérateurs :** un collaborateur de NexLab différent pour chaque scénario, désigné par le client, habitué à Word et Excel, qui n’a jamais utilisé l’application. Il ne reçoit aucune explication ; il peut consulter l’aide intégrée (F1), dont le temps de lecture est compté.
- **Chronométrage :** le client, ou la personne qu’il désigne, chronomètre. Le développeur assiste sans intervenir et ne répond à aucune question pendant l’essai.
- **État initial** — Sur la plaque historique 96 et la machine à six emplacements, la configuration par défaut contient TbCl3, description « Chlorure de terbium », couleur `#FF205EE4` (bleu), en position 1 ; EDTA, description « Acide éthylènediaminetétraacétique », couleur `#FFCC2200` (rouge), en position 2 ; NaCl, description « Chlorure de sodium », couleur `#FF2E9E44` (vert), en position 4. L’application est ouverte sur un plan neuf, vue en secteurs, puits A1 sélectionné.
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

Un plan associe un **support**, un **modèle de machine**, une **configuration de réactifs**, les **dépôts par position** et la **traçabilité**. Le support fournit la géométrie, les repères ordonnés et la capacité. La machine fournit ses emplacements et leur disposition. Les règles de saisie, de dégradé, de dépassement, d’affichage et d’export utilisent les données du plan. Les nombres 96, 200,0 µL et six emplacements sont des caractéristiques du profil historique.

Les valeurs par défaut des réactifs sont locales et propres au modèle de machine. Les noms de champs de traçabilité par défaut restent communs aux nouveaux plans. Chaque `.hts` contient la configuration et la traçabilité du plan. L’ouverture d’un plan conserve les valeurs par défaut locales.

### Exemple de fichier historique

Cet exemple est lisible en V3 et correspond au profil historique. Le nom, l’emplacement et les valeurs autorisées des deux identifiants dans les fichiers V3 seront établis avec NexLab. La remise d’un exemple V3 accepté par le pilotage fait partie de la recette de 40.10.55.

```xml
<?xml version="1.0" encoding="utf-8"?>
<PlateExperiment>
  <MachineConfig>
    <Reagent position="1">
      <Name>TbCl3</Name>
      <Description>Chlorure de terbium</Description>
      <Color>#FF205EE4</Color>
    </Reagent>
  </MachineConfig>
  <ContextualData>
    <Entry key="Opérateur">Alice</Entry>
    <Entry key="Lot">B42</Entry>
  </ContextualData>
  <Well>
    <Id>A1</Id>
    <Volume reagent="TbCl3" value="30.0" />
  </Well>
</PlateExperiment>
```

Les `.hts` enregistrés contiennent les positions remplies. L’écriture préserve les sections `ContextualData` existantes selon 40.10.65 et utilise un remplacement atomique du fichier cible. Le transfert du plan à la machine reste du ressort de l’application de pilotage.

## Données à confirmer par NexLab

Les capacités des nouveaux supports et les paramètres d’échange restent à renseigner après validation. Le catalogue officiel des supports, les combinaisons proposées à l’opérateur et la recette avec l’application de pilotage dépendent de ces réponses.

| Sujet | Confirmation demandée | Référent proposé |
| --- | --- | --- |
| Plaques 24, 48 et 384 | Capacité utile par puits en µL, nombre de lignes et de colonnes, identifiants et ordre des puits. | Alex MacSheen |
| Nid d’abeilles 100 | Capacité utile par puits, nombre de puits par rangée, décalage, orientation, identifiants et ordre de lecture. | Alex MacSheen |
| Rotor 72 | Capacité utile par position, repère de départ, sens de numérotation et identifiants reconnus par le pilotage. | Alex MacSheen |
| Machines à 3, 6 ou 9 emplacements | Identifiants et noms officiels, implantation et ordre des emplacements, combinaisons autorisées avec les six supports et identification du modèle historique. | Alex MacSheen |
| Contrat `.hts` V3 | Emplacement XML et valeurs des identifiants de support et de machine, règles de version éventuelles et exemples acceptés par le pilotage. Confirmer aussi la lecture dans le pilotage des plans 96 réenregistrés en V3. | Alex MacSheen |
| Gestes sur le nid d’abeilles et le rotor | Confirmer que la sélection disjointe, l’édition commune et la copie d’une position vers plusieurs cibles couvrent les usages prioritaires du salon. | Dr Pipetaz |

Les questions de la V2 sur le volume mort, les éventuelles limites de caractères du pilotage et la charte graphique restent ouvertes. Les règles de calcul des totaux et la limite actuelle des noms continuent de s’appliquer pour cette proposition.

## Recette V3

Le rapport de recette reprend les identifiants des exigences et indique le résultat **conforme**, **partiel** ou **non conforme**, avec l’observation associée. Les scénarios D et P complètent les essais ci-dessous.

| Essai | Résultat attendu | Exigences principales |
| --- | --- | --- |
| Reprendre un plan historique | Ouvrir un `.hts` historique avec une configuration et une traçabilité. Retrouver le profil 96, les réactifs, les volumes et les informations de traçabilité. Enregistrer sous un autre nom, vérifier la présence des deux identifiants et rouvrir le fichier sans perte. | 40.10.55, 40.10.65, 40.10.82 |
| Créer et relire les six supports | Pour chaque support, créer un plan sur une machine compatible, renseigner des positions proches des deux extrémités de l’ordre du support, enregistrer et rouvrir. Le support, la machine, les identifiants, les dépôts et leurs totaux sont retrouvés. | 10.10.10, 10.10.15, 30.10.10, 40.10.55 |
| Contrôler les trois tailles de machine | Créer un plan pour chacune des capacités de 3, 6 et 9 emplacements dans une combinaison validée. Vérifier l’affichage du premier et du dernier emplacement, la sauvegarde et les valeurs par défaut propres à la machine. Refuser un emplacement extérieur à la machine. | 10.10.20, 20.10.10, 20.10.50, 40.10.80 |
| Vérifier les limites de capacité | Pour chaque support, accepter une saisie à sa capacité et griser « Appliquer » à capacité + 0,1 µL. Sur un fichier contenant déjà un dépassement, retrouver le volume à l’ouverture et après sauvegarde avec avertissement. | 10.10.40, 10.10.70, 10.10.80, 40.10.100 |
| Remplir une zone de la 384 | Sélectionner un rectangle, y coller un bloc, puis appliquer un dégradé sur une zone et annuler. Vérifier les références, les positions hors zone et l’ajustement au seuil si nécessaire. Un collage qui déborde est refusé en totalité. | 30.10.60, 30.10.80, 30.10.85, 30.10.115, 30.10.125, 30.10.135 |
| Éditer le nid d’abeilles et le rotor | Sélectionner des positions disjointes, appliquer une composition, puis copier une position sur plusieurs cibles. Vérifier que seules les positions visées changent, qu’Annuler les rétablit ensemble et que les commandes de bloc ou de dégradé sont désactivées. | 30.10.65, 30.10.70, 30.10.80, 30.10.115, 30.10.155 |
| Refuser un plan incohérent | Essayer un `.hts` avec un profil inconnu, un identifiant manquant ou une combinaison incompatible. Vérifier le message et la conservation du plan en cours. Vérifier aussi qu’un fichier sans `MachineConfig` est refusé. | 40.10.80, 40.10.86, 40.10.90 |
| Vérifier les sorties et le pilotage | Contrôler l’ordre et les volumes du récapitulatif et du CSV, ainsi que la géométrie et les repères de la fiche. Faire ouvrir par le pilotage un fichier représentatif de chacun des six supports et un plan historique réenregistré. | 40.10.55, 40.10.82, 50.10.10, 50.10.20, 50.10.35 |
| Vérifier le poste Windows | Sur Windows 11 à 1920 × 1080 et 125 %, contrôler la barre d’outils, les dialogues, le panneau de saisie et la lisibilité des positions, en particulier sur la 384 et sur le rotor. | 30.10.10, 60.10.10 |

### Démonstration au salon

En cinq minutes, ouvrir un ancien plan 96, copier un bloc ou lancer un dégradé sur une plaque 384, montrer les gestes de sélection sur le nid d’abeilles et le rotor, puis rouvrir un nouveau `.hts` pour retrouver son support et sa machine.

## Évolutions reportées

- Définir avec le laboratoire les gestes de zone, le collage de blocs et les dégradés propres au nid d’abeilles et au rotor.
- Reprendre les évolutions de la V2 concernant l’import de fichiers `.PLN` et l’assistance à la création de plans.

## Documents de référence

- [Spécification V2 de l’éditeur de plan d’expérience de criblage](SPECIFICATIONv2.md)
- Présentation interne NexLab « Gamme PIPETOR », diapositives 3 à 8.
