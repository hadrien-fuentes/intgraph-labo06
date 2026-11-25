# Spécification — Éditeur de plan d’expérience de criblage

**Auteur :** Hadrien Fuentes  
**Version :** 2.0 — révisée après la revue du client du 04.11.2026, à valider par écrit  
**Objet :** application de bureau Windows 11 pour préparer une plaque de 96 puits et produire un plan XML `.hts` destiné à l’application de pilotage. L’annexe A trace les décisions de la revue client et les questions encore ouvertes, l’annexe B les évolutions envisagées hors de la première version et l’annexe C les réponses du client au questionnaire.

| Version | Date | Modifications |
| --- | --- | --- |
| 1.0 | 04.11.2026 | Première version remise au client. |
| 2.0 | 09.11.2026 | Prise en compte de la revue client (51 acceptées, 5 à modifier, 8 manques ou questions) : 20.10.30, 30.10.50, 40.10.100, 60.10.20 et 60.10.30 reformulées ; choix acceptés de l’ancienne annexe A intégrés comme exigences ; nouvelles exigences 20.10.45, 20.10.75, 20.10.76, 30.10.65, 30.10.85, 30.10.115, 30.10.125, 30.10.135, 40.10.65, 40.10.67, 40.10.84, 40.10.86, 40.10.88, 40.10.160, 50.10.15 et 50.10.35 ; import-export de fichiers de configuration retiré ; plans `.hts` sans configuration refusés (correction de Q16). Suite au message du 04.11.2026 (essai par un opérateur) : saisie continue au clavier (30.10.35), panneau « Béchers à installer » (50.10.15), champs de traçabilité propres à chaque plan, avec des champs par défaut dans `machine.config` comme pour les réactifs, saisis dans une fenêtre Traçabilité simplifiée (40.10.67) ; import `.PLN` et fonction d’IA planifiés pour la version suivante (annexe B). |

Les exigences ci-dessous décrivent ce que l’application doit faire. Chacune possède un critère d’acceptation qui servira au test final. « Doit » marque une exigence obligatoire ; « devrait » marque une exigence souhaitée par le client, réalisée dans le budget prévu, testée et rapportée comme les autres, mais dont un résultat partiel ne bloque pas la recette. Les nouveautés de la version 2.0 portent la mention **(V2)**.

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
| 20.10.30 | **(V2, modifiée)** L’application doit enregistrer pour chaque réactif configuré un nom, une description facultative et une couleur opaque au format `#FFRRGGBB`. | Le nom, la description éventuelle et la couleur saisis sont retrouvés ; une description vide est acceptée ; `#FF205EE4` est accepté ; une couleur mal formée ou transparente **saisie** est refusée ; une couleur transparente **lue dans un fichier** — plan `.hts` (40.10.84) ou `machine.config` au démarrage — est rendue opaque avec un avertissement qui nomme le réactif ; une description vide n’est pas affichée (pas de tiret orphelin sur la fiche ni dans les info-bulles). |
| 20.10.40 | L’application doit refuser les noms de réactifs vides ou dupliqués sans tenir compte de la casse. | `TbCl3` et `TBCL3` dans deux positions provoquent une erreur et ne sont pas enregistrés. |
| 20.10.45 | **(V2)** L’application doit accepter pour le nom d’un réactif de 1 à 40 caractères imprimables — lettres accentuées, chiffres, espaces et ponctuation compris — sans espace au début ni à la fin. | « Chlorure de terbium (III) 10 mM » (31 caractères) et un nom de 40 caractères sont acceptés ; un nom de 41 caractères ou contenant une tabulation est refusé avec un message ; un nom contenant `<`, `>`, `&` ou `"` est relu à l’identique depuis le `.hts` ; dans un fichier lu, les espaces et retours à la ligne autour d’un nom sont ignorés (`<Name> TbCl3 </Name>` donne `TbCl3`) et un nom de plus de 40 caractères fait refuser l’ouverture avec un message qui l’indique. Un nom tronqué à l’écran reste lisible en entier dans son info-bulle. |
| 20.10.50 | L’application doit conserver la configuration locale dans `machine.config` entre les sessions. | Après redémarrage, les positions, noms, descriptions et couleurs enregistrés sont retrouvés. |
| 20.10.60 | L’application doit démarrer avec une configuration vide si `machine.config` manque. | En l’absence du fichier, l’application démarre avec six emplacements vides. |
| 20.10.70 | L’application doit utiliser la configuration locale comme modèle lors de la création d’un nouveau plan. | Le nouveau plan reçoit une copie des six positions ; toute modification ultérieure de `machine.config` laisse ce plan inchangé. |
| 20.10.75 | **(V2)** L’application doit permettre de charger la configuration par défaut (`machine.config`) dans le plan en cours, après confirmation, en appliquant les règles 20.10.80 à 20.10.100. | La commande Outils → « Appliquer la configuration par défaut au plan… » résume les réactifs ajoutés, déplacés et retirés puis demande confirmation ; la fenêtre des réactifs propose aussi « Par défaut ▾ → Charger… », appliqué par Valider. Après confirmation, le plan reçoit les six emplacements de `machine.config` ; un réactif de même nom, sans tenir compte de la casse, garde ses volumes, même s’il change de position ; le retrait d’un réactif utilisé est annoncé avec son nom et le nombre de puits et peut être abandonné ; sans confirmation, rien ne change ; un seul Annuler rétablit la configuration et les volumes précédents. Si `machine.config` est vide, rien n’est chargé et un message l’indique. |
| 20.10.76 | **(V2)** L’application doit permettre d’enregistrer la configuration du plan en cours comme configuration par défaut (`machine.config`), après confirmation. | La commande Outils → « Enregistrer la configuration du plan comme configuration par défaut… » enregistre la configuration validée du plan ; la fenêtre des réactifs propose aussi « Par défaut ▾ → Enregistrer ces réactifs… », qui enregistre les emplacements affichés. La confirmation résume les changements par position (par exemple « Position 2 : EDTA → NaCl »). Après confirmation, `machine.config` contient ces emplacements et un nouveau plan les reçoit ; les plans existants sont inchangés ; sans confirmation, `machine.config` est inchangé ; un échec d’écriture conserve l’ancien fichier. Les champs de traçabilité (`ContextualDataConfig`) déjà enregistrés sont conservés. Si `machine.config` était illisible au démarrage (20.10.110), la confirmation avertit qu’il sera remplacé et que son contenu sera perdu. |
| 20.10.80 | L’application doit propager le renommage explicite d’un réactif à tous les dépôts du plan. | Après renommage, les volumes restent identiques et le nouveau nom apparaît dans tous les puits concernés. |
| 20.10.90 | L’application doit conserver les volumes lorsqu’un même réactif change d’emplacement. | Déplacer un réactif de 1 à 4 ne modifie aucun volume ; le `.hts` indique la position 4. |
| 20.10.100 | L’application doit avertir avant de retirer un réactif utilisé et permettre de renoncer. | L’avertissement donne son nom et le nombre de puits concernés ; Renoncer ne modifie rien. |
| 20.10.110 | L’application doit signaler un `machine.config` illisible et démarrer avec une configuration vide. | Le démarrage aboutit, un avertissement est affiché et le fichier illisible n’est pas écrasé, sauf si l’opérateur l’accepte explicitement en enregistrant une configuration par défaut (20.10.76). |

### 30 — Interface et édition

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 30.10.10 | L’application doit afficher la grille 8 × 12 avec repères A–H et 1–12. | Les 96 puits sont visibles et A1, A12, H1 et H12 sont localisables directement. |
| 30.10.20 | L’application doit rendre visibles les trois états des puits sans dépendre seulement de la couleur. | Une légende et un symbole ou contour distinguent vide, rempli et dépassement en niveaux de gris. |
| 30.10.30 | L’application doit afficher pour la sélection les dépôts, leurs volumes et le total. | Cliquer sur A1 affiche les valeurs exactes de A1 et sa capacité de 200,0 µL. |
| 30.10.35 | **(V2)** L’application doit permettre de saisir les volumes de plusieurs puits à la suite au clavier, sans souris : taper un volume sur la plaque ouvre la saisie, Entrée applique et passe au puits suivant. | Avec A1 sélectionné et la plaque active, taper `25` ouvre la saisie avec 25 dans le champ du premier réactif ; Tab ou ↓ passe au réactif suivant, ↑ au précédent ; Entrée applique la composition à A1 et sélectionne A2 avec la saisie ouverte ; après A12 vient B1 ; Maj+Entrée applique sans changer de puits ; Échap revient à la plaque sans rien modifier. Une sélection de plusieurs puits reçoit la composition sans que la sélection avance. |
| 30.10.40 | L’application doit proposer une vue en secteurs colorés proportionnels aux volumes par rapport à 200,0 µL. | Un puits à 50,0 µL d’un réactif montre un quart coloré et trois quarts blancs, sur le même fond blanc que la vue en couleur mélangée. |
| 30.10.50 | **(V2, modifiée)** L’application doit afficher, dans la vue en couleur mélangée, chaque puits avec la moyenne des composantes rouge, vert et bleu de ses réactifs pondérée par leurs volumes, et une opacité égale à min(total / 200 µL ; 1) sur un fond neutre. | Le fond neutre est blanc (`#FFFFFFFF`), comme la fiche imprimée ; chaque composante est arrondie à l’unité, les demis vers le haut. Un puits vide reste blanc, repérable par son contour ; un puits à 200,0 µL d’un seul réactif reprend exactement sa teinte ; 100,0 µL de `#FFFF0000` et 100,0 µL de `#FF0000FF` donnent `#FF800080` ; 100,0 µL de `#FFFF0000` seul donnent `#FFFF8080` ; un puits en dépassement est affiché opaque. Ce rendu est une aide visuelle et ne prédit pas une réaction chimique. |
| 30.10.60 | L’application doit permettre de sélectionner un puits, un rectangle, une ligne, une colonne ou toute la plaque. | Chaque geste sélectionne exactement les coordonnées attendues. |
| 30.10.65 | **(V2)** L’application doit permettre une sélection disjointe : Ctrl+clic ajoute ou retire un puits, et Ctrl+clic sur un repère de ligne ou de colonne l’ajoute à la sélection. | Ctrl+clic sur A1, C3 et H12 sélectionne exactement ces trois puits ; un second Ctrl+clic sur C3 le retire ; une composition saisie s’applique aux puits sélectionnés et à eux seuls. |
| 30.10.70 | L’application doit appliquer une composition commune à la sélection en une seule opération. | Trois puits sélectionnés reçoivent la même composition ; si l’un échoue, aucun n’est modifié. |
| 30.10.80 | L’application doit copier et coller un puits ou un rectangle de puits en remplaçant entièrement la composition des cibles. | Après collage dans une zone valide, les volumes des cibles correspondent aux sources ; un réactif présent seulement dans la cible disparaît. |
| 30.10.85 | **(V2)** L’application doit refuser entièrement un collage dont une partie sortirait de la plaque ou dont les copies se chevaucheraient ; un puits source unique se colle sur chacun des puits sélectionnés et, pour un bloc, chaque puits sélectionné sert de coin supérieur gauche. | Un bloc de 2 × 2 puits collé à partir de H12 est refusé avec un message et aucun puits n’est modifié ; un puits copié puis collé sur une sélection de 5 puits les remplit tous les cinq. |
| 30.10.90 | L’application doit avertir avant qu’un collage n’écrase des puits non vides. | Le nombre de puits écrasés est montré ; Annuler conserve sources et cibles. |
| 30.10.100 | L’application doit permettre de couper une zone. | Après Couper puis un collage validé, la composition se trouve à la destination et les puits sources sont vidés ; un collage refusé ne les vide pas. |
| 30.10.110 | L’application doit offrir Annuler et Rétablir sur plusieurs niveaux. | Deux opérations successives s’annulent puis se rétablissent dans l’ordre ; une nouvelle opération après Annuler supprime la suite de Rétablir. |
| 30.10.115 | **(V2)** L’application doit traiter comme une seule étape d’Annuler une composition appliquée à une sélection, un collage, un déplacement, un effacement de zone, un dégradé et un changement de configuration validé. | Après un dégradé sur toute la plaque, un seul Annuler rétablit les 96 puits ; il en va de même pour une composition appliquée à 12 puits et pour la validation de la configuration des réactifs. |
| 30.10.120 | L’application doit calculer un dégradé sur toute la plaque à partir des compositions de A1, A12 et H1, arrondi au dixième de µL, en ramenant les valeurs négatives à zéro. | Les trois références sont respectées et les volumes des autres puits varient régulièrement entre elles ; une valeur calculée de 1,26 µL devient 1,3 µL et une valeur de −1,0 µL devient 0,0 µL. |
| 30.10.125 | **(V2)** L’application **devrait** permettre d’appliquer le dégradé à une zone rectangulaire sélectionnée, à partir de ses puits supérieur gauche, supérieur droit et inférieur gauche, avec les règles d’arrondi, de valeurs négatives et de dépassement de 30.10.120, 30.10.130 et 30.10.135. | Pour la zone B2 → D6 avec 10,0 µL de TbCl3 en B2, 30,0 en B6 et 50,0 en D2, B4 reçoit 20,0 µL, C2 30,0 µL et D6 70,0 µL ; les puits hors de la zone sont inchangés. Pour une seule ligne ou une seule colonne, ses deux extrémités servent de références. Un seul puits sélectionné lance le dégradé sur toute la plaque. |
| 30.10.130 | L’application doit annoncer les dépassements calculés avant d’appliquer un dégradé. | L’aperçu donne leur nombre ; Annuler laisse la plaque inchangée. |
| 30.10.135 | **(V2)** L’application doit proposer, lorsque le dégradé calculé crée des dépassements, d’ajuster proportionnellement chaque puits concerné à 200,0 µL ou d’annuler. | Un puits calculé à 150,0 µL de TbCl3 et 100,0 µL d’EDTA devient 120,0 et 80,0 µL ; chaque puits ajusté totalise exactement 200,0 µL ; les puits sans dépassement ne changent pas ; Annuler laisse la plaque inchangée. |
| 30.10.140 | L’application doit permettre de déplacer une zone. | Après Déplacer, la composition se trouve à la destination validée et les puits sources sont vidés. Une destination invalide ne change rien. |
| 30.10.150 | L’application doit permettre d’effacer une zone. | Après Effacer, tous les puits de la zone sont vides et les autres sont inchangés. |

**Règle de calcul du dégradé (30.10.120, 30.10.125, 30.10.135).** Pour chaque réactif, sur une zone de `n` colonnes et `m` lignes dont le puits supérieur gauche vaut `v₀`, le supérieur droit `v₁` et l’inférieur gauche `v₂` : `v(x, y) = v₀ + x·(v₁ − v₀) + y·(v₂ − v₀)`, avec `x = colonne relative / (n − 1)` et `y = ligne relative / (m − 1)` (0 lorsque `n` ou `m` vaut 1). Une absence de réactif dans une référence vaut zéro. Chaque valeur est arrondie au dixième, les égalités vers le haut, et ramenée à 0 si elle est négative. Pour toute la plaque, les références sont A1, A12 et H1. L’ajustement proportionnel multiplie chaque volume du puits par `200 / total`, garde les dixièmes entiers, puis répartit les dixièmes restants selon les plus grandes parts fractionnaires, départagées par position machine.

### 40 — Documents et fichiers

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 40.10.10 | L’application doit garder un seul plan ouvert à la fois, remplacé entièrement, avec sa configuration, par le plan ouvert ou créé. | Ouvrir ou créer un plan remplace le document courant après les confirmations nécessaires ; après ouverture, les puits et réactifs affichés proviennent du fichier `.hts` et `machine.config` conserve sa configuration locale, même si elle diffère. |
| 40.10.20 | L’application doit afficher le nom du fichier et l’état modifié du plan. | Une édition marque le plan ; un enregistrement réussi retire la marque. |
| 40.10.30 | L’application doit demander Enregistrer, Ignorer ou Annuler avant de remplacer ou fermer un plan modifié. | Annuler préserve le plan ; une erreur d’enregistrement empêche sa fermeture. L’essai couvre Nouveau, Ouvrir, Quitter, la croix de la fenêtre et Alt+F4. |
| 40.10.40 | L’application doit lire et écrire des fichiers XML d’extension `.hts` avec racine `PlateExperiment`, sans espace de noms. | Un fichier produit respecte les noms et la casse du contrat XML présenté plus bas. |
| 40.10.50 | L’application doit placer `MachineConfig` avant les éléments `Well` et écrire chaque `Reagent` avec `position`, `Name`, `Description`, `Color` dans cet ordre. | L’ordre XML, les positions 1–6 et les données de configuration sont vérifiables par inspection du fichier. |
| 40.10.60 | L’application doit écrire seulement les puits non vides, chacun avec `Id` puis ses `Volume reagent="…" value="…"`. | Un puits vide est absent ; un puits rempli se relit avec le même nom et volume. |
| 40.10.65 | **(V2)** L’application doit conserver intacte, à l’enregistrement, une section `ContextualData` lue dans un fichier `.hts`, même si son contenu n’est pas reconnu. | Après la modification d’un puits et l’enregistrement, toutes les sections `ContextualData` du fichier sont réécrites identiques et dans leur ordre : texte libre avec ses espaces, attributs, éléments inconnus, sections CDATA et commentaires compris. Seule l’indentation entre des éléments sans texte peut changer, ainsi que l’écriture d’un caractère (`&#233;` devient `é`), sans effet sur le contenu XML. Elles sont replacées entre `MachineConfig` et le premier `Well`. Un fichier qui contient plusieurs sections, ou une section qui n’est pas faite de lignes clé / valeur, les affiche en lecture seule dans la fenêtre Traçabilité. |
| 40.10.67 | **(V2, modifiée après l’essai opérateur)** L’application doit proposer pour chaque plan des champs de traçabilité clé / valeur, propres au plan et enregistrés dans `ContextualData` de son `.hts` ; un nouveau plan reçoit les champs par défaut, conservés dans une section `ContextualDataConfig` de `machine.config` ; comme pour les réactifs, l’opérateur peut charger les champs par défaut dans le plan ou enregistrer les champs du plan comme champs par défaut, chaque fois après confirmation ; champs et valeurs se saisissent ensemble dans la fenêtre Traçabilité, et la saisie des valeurs est facultative. | La fenêtre Traçabilité (bouton du panneau Contrôle du plan ou menu Outils) explique son rôle en une phrase et présente une ligne par champ, avec son nom et sa valeur ; on y ajoute, renomme ou retire librement les champs du plan, avec des suggestions en un clic (Opérateur, Lot, Projet, Date, Remarque) ; Valider modifie ce seul plan, en une étape d’Annuler, et retirer un champ rempli demande confirmation. « Par défaut ▾ → Enregistrer les noms de ces champs comme champs par défaut (sans les valeurs) » écrit **uniquement les clés** dans `ContextualDataConfig`, jamais les valeurs, après une confirmation qui le rappelle et montre l’avant et l’après ; tout nouveau plan reçoit ces champs vides. « Par défaut ▾ → Charger les noms de champs par défaut dans ce plan » remplace les champs affichés après confirmation ; les champs de même nom gardent la valeur déjà saisie, les autres arrivent vides ; le chargement s’applique au plan avec Valider. Avec les champs Opérateur et Lot, saisir « Alice » dans Opérateur puis enregistrer écrit `<Entry key="Opérateur">Alice</Entry>` et `<Entry key="Lot"></Entry>` entre `MachineConfig` et le premier `Well` ; le champ Lot laissé vide n’empêche pas l’enregistrement et se retrouve vide à la réouverture. Un plan sans champ n’écrit pas la section. Un nom de champ vide, de plus de 40 caractères ou en double sans tenir compte de la casse est refusé. `ContextualDataConfig` n’est jamais écrit dans un `.hts`. |
| 40.10.70 | L’application doit écrire les nombres XML avec le point décimal et une décimale. | 30 µL devient `30.0`, y compris sur un système en français. |
| 40.10.80 | L’application doit contrôler la cohérence d’un `.hts` à l’ouverture sans remplacer le plan courant en cas d’erreur. | Un identifiant de puits dupliqué, une position de réactif dupliquée ou un volume négatif provoque une erreur explicite et conserve le plan courant. |
| 40.10.84 | **(V2)** L’application doit, à l’ouverture d’un `.hts`, arrondir au 0,1 µL le plus proche tout volume à plus d’une décimale et rendre opaque toute couleur transparente, puis afficher la liste des puits et des réactifs corrigés et marquer le plan comme modifié. | `1.25` devient 1,3 µL (égalités vers le haut) et `#D8205EE4` devient `#FF205EE4` ; le message nomme le puits et le réactif corrigés, au plus 12 puits suivis de « … et N autres » ; un dépôt arrondi à 0,0 µL (par exemple `0.04`) est supprimé et signalé à part, en tête du message et toujours en entier, avec son puits, son réactif et sa valeur d’origine ; le plan est marqué modifié et le fichier n’est réécrit qu’à l’enregistrement. Un arrondi qui crée un dépassement le laisse visible (10.10.80). Un élément ou un attribut de la racine étranger au format `.hts` (ni `MachineConfig`, ni `ContextualData`, ni `Well`) est signalé dans le même message comme ignoré et non réenregistré, et le plan est marqué modifié. |
| 40.10.86 | **(V2)** L’application doit refuser l’ouverture d’un fichier `.hts` sans section `MachineConfig`, avec un message clair, sans planter et sans modifier le plan en cours. | Un `.hts` sans `MachineConfig` affiche « Le fichier ne contient pas de configuration des réactifs (section MachineConfig). Seuls les plans .hts qui contiennent leur configuration peuvent être ouverts. » ; l’application reste ouverte et le plan en cours est inchangé. |
| 40.10.88 | **(V2)** L’application doit refuser l’ouverture d’un `.hts` dont un `Volume` désigne un réactif absent de sa `MachineConfig`, en indiquant le réactif et les puits concernés. | Un fichier où A3 référence `Inconnu` affiche « A3 : Inconnu » ; aucun volume n’est effacé ni réattribué et le plan courant est conservé. |
| 40.10.90 | L’application doit préserver le fichier cible et le plan en mémoire en cas d’échec de lecture ou d’écriture. | Une erreur de disque ou un XML invalide n’écrase ni l’ancien fichier valide ni le document en cours. |
| 40.10.100 | **(V2, modifiée)** L’application doit permettre l’enregistrement d’un plan contenant des puits en dépassement, après un avertissement qui indique le nombre de puits en dépassement. | Pour un plan à deux puits de 210,0 µL, Enregistrer et Enregistrer sous avertissent « 2 puits » et les nomment ; l’avertissement précède le choix du fichier d’Enregistrer sous ; « Enregistrer quand même » écrit le fichier et la réouverture conserve volumes et signalement ; Annuler n’écrit rien. Au-delà de 12 puits, le message en nomme 12 suivis de « … et N autres ». À la fermeture d’un plan modifié, choisir Enregistrer affiche le même avertissement ; Annuler laisse l’application ouverte et le plan intact. |
| 40.10.110 | L’application doit proposer Nouveau dans le menu Fichier. | La commande crée un plan vide avec la configuration locale par défaut, après confirmation si le plan courant est modifié. |
| 40.10.120 | L’application doit proposer Ouvrir dans le menu Fichier. | La commande charge le `.hts` choisi après confirmation si le plan courant est modifié. |
| 40.10.130 | L’application doit proposer Enregistrer dans le menu Fichier. | La commande écrit le plan courant dans son `.hts` ; si le plan n’a pas encore de chemin, elle demande où l’enregistrer. |
| 40.10.140 | L’application doit proposer Enregistrer sous dans le menu Fichier. | La commande demande un autre chemin, y écrit le plan et met à jour le nom du fichier courant. |
| 40.10.150 | L’application doit proposer Quitter dans le menu Fichier. | La commande ferme l’application après confirmation si le plan courant est modifié. |
| 40.10.160 | **(V2)** L’application doit proposer les raccourcis clavier habituels d’Office : Ctrl+N, Ctrl+O, Ctrl+S, Ctrl+Maj+S, Ctrl+C, Ctrl+X, Ctrl+V, Suppr, Ctrl+Z et Ctrl+Y. | Chaque raccourci déclenche la commande correspondante lorsque la plaque a le focus et figure dans le menu en regard de la commande ; dans un champ de saisie, Ctrl+C, Ctrl+X, Ctrl+V, Suppr, Ctrl+Z et Ctrl+Y agissent sur le texte, comme dans Office. |

### 50 — Consultation et sorties

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 50.10.10 | L’application doit fournir une liste des puits non vides avec réactifs, volumes, total et statut conforme ou en dépassement. | A1 et H12 remplis apparaissent avec toutes leurs valeurs ; un puits vide est absent. |
| 50.10.15 | **(V2)** L’application doit indiquer, pour chaque réactif configuré, le volume total à déposer sur la plaque et le nombre de puits concernés, dans le panneau « Béchers à installer » de la fenêtre principale, dans le récapitulatif et sur la fiche imprimée. | Avec 30,0 µL de TbCl3 en A1 et 12,5 µL en A6, la ligne TbCl3 indique 42,5 µL dans 2 puits ; un réactif non utilisé indique 0,0 µL dans 0 puits. Le total suit chaque modification du plan dans la fenêtre principale ; sur la fiche, il figure dans la case de l’emplacement, à côté du réactif à installer. Les totaux n’incluent ni volume mort ni marge (voir annexe A). |
| 50.10.20 | L’application doit produire une fiche imprimable contenant la plaque en couleurs, la légende, la liste des puits remplis et la configuration machine. | L’aperçu avant impression et la fiche imprimée contiennent ces quatre parties. |
| 50.10.30 | L’application doit exporter un CSV importable dans Excel avec une ligne par couple puits–réactif de volume non nul. | Un puits à deux réactifs produit deux lignes contenant son identifiant, les noms des réactifs et leurs volumes. |
| 50.10.35 | **(V2)** L’application doit classer la liste, la fiche et le CSV de A1 à H12 puis par position machine, et écrire le CSV en UTF-8 avec marqueur initial, les colonnes `Puits,Position,Réactif,Volume (µL)`, la virgule comme séparateur et le point décimal. | A1 précède A2 puis B1 ; dans un puits, la position 1 précède la position 4 ; un nom contenant une virgule ou un guillemet est entouré de guillemets, les guillemets internes doublés ; le fichier s’ouvre dans Excel par la fonction d’import CSV sans perte d’accents. |

## Contraintes techniques

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.10 | L’application doit fonctionner sur Windows 11 avec un écran de 1920 × 1080 pixels au minimum. | Menus, plaque, panneau de détails et dialogues sont utilisables sans élément coupé à cette résolution. |

## Performances et ergonomie

| ID | Exigence | Critère d’acceptation |
| --- | --- | --- |
| 60.10.20 | **(V2, modifiée)** L’application doit permettre à un opérateur habitué aux applications Office, sans formation, de saisir les trois puits de référence, de calculer un dégradé sur toute la plaque et d’en contrôler le résultat à l’œil en 3 minutes au maximum. | Scénario D (ci-dessous) : de la remise de la consigne à l’annonce « contrôle terminé », le chronomètre indique 3 min 00 s au plus, et le plan obtenu correspond au résultat attendu du scénario. |
| 60.10.30 | **(V2, modifiée)** L’application doit permettre à un opérateur habitué aux applications Office, sans formation, de saisir et de contrôler 5 puits contenant chacun 2 à 3 réactifs en 5 minutes au maximum. | Scénario P (ci-dessous) : de la remise de la consigne à l’annonce « contrôle terminé », le chronomètre indique 5 min 00 s au plus, et le plan obtenu correspond au résultat attendu du scénario. |

**Conditions des essais chronométrés.**

- **Poste :** Windows 11, écran 1920 × 1080, clavier et souris.
- **Opérateurs :** un collaborateur de NexLab différent pour chaque scénario, désigné par le client, habitué à Word et Excel, qui n’a jamais utilisé l’application. Il ne reçoit aucune explication ; il peut consulter l’aide intégrée (F1), dont le temps de lecture est compté.
- **Chronométrage :** le client, ou la personne qu’il désigne, chronomètre. Le développeur assiste sans intervenir et ne répond à aucune question pendant l’essai.
- **État initial :** `machine.config` contient TbCl3, description « Chlorure de terbium », couleur `#FF205EE4` (bleu), en position 1 ; EDTA, description « Acide éthylènediaminetétraacétique », couleur `#FFCC2200` (rouge), en position 2 ; NaCl, description « Chlorure de sodium », couleur `#FF2E9E44` (vert), en position 4. L’application est ouverte sur un plan neuf, vue en secteurs, puits A1 sélectionné.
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
      +description : texte facultatif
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

**Cycle de la configuration :** `machine.config` est la seule configuration locale, persistante, utilisée par défaut pour les nouveaux plans ; elle est conservée au format XML (racine `MachineConfig`, mêmes éléments `Reagent` que dans le `.hts`) dans `%APPDATA%\PlateEditor\`. Chaque `.hts` conserve une copie de la configuration de son plan. Éditer les réactifs modifie seulement la configuration du plan. Dans la fenêtre des réactifs, le bouton **Par défaut** permet de charger `machine.config` dans le plan (20.10.75) ou d’y enregistrer les réactifs affichés (20.10.76), chaque fois après confirmation. Enregistrer le plan écrit son `.hts` uniquement ; il n’existe pas d’import ni d’export d’autres fichiers de configuration. `machine.config` contient aussi la section `ContextualDataConfig`, qui liste les champs de traçabilité par défaut (40.10.67). Comme les réactifs, ils sont copiés dans chaque nouveau plan, puis modifiables librement pour ce plan ; dans le `.hts`, seuls les champs du plan et leurs valeurs sont écrits, dans `ContextualData`, jamais la section `ContextualDataConfig`.

```xml
<MachineConfig>
  <Reagent position="1">
    <Name>TbCl3</Name>
    <Description>Chlorure de terbium</Description>
    <Color>#FF205EE4</Color>
  </Reagent>
  <ContextualDataConfig>
    <Key>Opérateur</Key>
    <Key>Lot</Key>
  </ContextualDataConfig>
</MachineConfig>
```

**Ouverture d’un plan :** l’application lit et valide d’abord le fichier choisi, sans toucher au plan courant ni à `machine.config`. Un fichier sans `MachineConfig` ou qui référence un réactif inconnu est refusé (40.10.86, 40.10.88) ; les volumes trop précis et les couleurs transparentes sont corrigés et signalés (40.10.84). Si le plan courant est modifié, elle demande **Enregistrer**, **Ignorer** ou **Annuler**. Une annulation ou un échec d’enregistrement arrête l’ouverture. Après validation, le plan ouvert remplace entièrement le plan courant et utilise exclusivement la configuration contenue dans son `.hts` ; `machine.config` reste disponible pour les futurs nouveaux plans.

## Captures des écrans

Captures de la version 2.0, prises sous Windows 11. Les noms de réactifs `test` et `test2` sont des exemples.

### Fenêtre principale

![Fenêtre principale : plan vide, puits A1 sélectionné, panneau « Béchers à installer »](screenshot/mainwindow.png)

Plan vide avec A1 sélectionné. Le panneau Sélection invite à taper un volume directement (30.10.35). Le panneau « Béchers à installer » montre la position de chaque réactif sur la machine et la quantité à préparer (50.10.15). Les puits vides sont blancs, repérables par leur contour (30.10.20). Le bouton « Traçabilité… » se trouve dans le panneau Contrôle du plan.

### Dégradé et saisie des volumes, vue en secteurs

![Dégradé sur toute la plaque en vue en secteurs, volumes du puits H1 dans le panneau Sélection](screenshot/volume.png)

Plaque remplie par un dégradé à partir de A1, A12 et H1 (30.10.120). Chaque réactif occupe une part proportionnelle à son volume sur 200,0 µL (30.10.40). Le panneau Sélection affiche les volumes modifiables de H1 et le total ; les béchers indiquent le volume total et le nombre de puits de chaque réactif.

### Vue en couleur mélangée

![Même plan en vue en couleur mélangée](screenshot/rgbt_selection.png)

Même plan en vue en couleur mélangée : moyenne des couleurs pondérée par les volumes, opacité proportionnelle au remplissage sur fond blanc (30.10.50).

### Configuration des réactifs

![Configuration des six emplacements de réactifs](screenshot/confreactif.png)

Emplacements 1–3 à gauche et 4–6 à droite, comme sur la machine (20.10.10). La description est facultative (20.10.30). Le bouton « Par défaut ▾ » charge `machine.config` dans le plan ou y enregistre les réactifs affichés (20.10.75, 20.10.76) ; il n’y a plus d’import ni d’export de fichiers de configuration.

### Traçabilité du plan

![Fenêtre de traçabilité : champs Opérateur, Projet et Remarque, suggestions Lot et Date](screenshot/tracabilite.png)

Une ligne par champ, avec son nom et sa valeur facultative ; les champs courants s’ajoutent en un clic. « Par défaut ▾ » charge les noms de champs par défaut ou enregistre ceux du plan comme champs par défaut, sans les valeurs (40.10.67).

### Aperçu avant impression

![Aperçu de la fiche imprimable](screenshot/impression.png)

La fiche contient la plaque en couleurs, la légende, la configuration à installer avec les quantités à préparer par bécher, et la liste des puits remplis (50.10.15, 50.10.20).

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

Le fichier ne contient que les puits remplis. La machine accepte tout ordre pour les éléments `Well`. La description d’un réactif peut être vide (`<Description />`). Le client autorise une section facultative `ContextualData` pour sa traçabilité interne, placée entre `MachineConfig` et le premier `Well` (40.10.65, 40.10.67). Aucun transfert direct vers la machine n’est prévu.

```xml
<ContextualData>
  <Entry key="Opérateur">Alice</Entry>
  <Entry key="Lot">B42</Entry>
</ContextualData>
```

## Validation et test d’acceptation

La spécification est remise en semaine 2 et validée par écrit par le client avant le développement. Le rapport de test final reprend chaque identifiant, indique **conforme**, **partiel** ou **non conforme** et ajoute un commentaire. Les essais de performance suivent les conditions et les scénarios D et P décrits sous 60.10.30. Une exigence « devrait » non satisfaite est rapportée comme **partiel** ou **non conforme** sans bloquer la recette. Les livrables sont la spécification validée, l’application avec son code source et le rapport de test d’acceptation.

## Annexe A — Décisions de la revue client du 04.11.2026 et questions ouvertes

Le client a accepté la spécification 1.0 sous réserve des modifications intégrées dans cette version. Il a validé les choix provisoires de l’ancienne annexe A, désormais intégrés comme exigences et testés au même titre que les autres.

### Choix validés et exigences correspondantes

| Choix de la version 1.0 | Décision du client | Exigences V2 |
| --- | --- | --- |
| A/1 — Volumes au dixième, 0,1 µL minimum, arrondi à l’ouverture | Accepté | 10.10.90, 40.10.84 |
| A/2 — Réactif inconnu dans un fichier : ouverture refusée | Accepté | 40.10.88 |
| A/3 — Couleur transparente d’un fichier rendue opaque avec avertissement | Accepté ; le critère de 20.10.30 doit le dire | 20.10.30, 40.10.84 |
| A/4 — `machine.config` modèle des nouveaux plans, bouton « Par défaut » | Accepté ; **import-export de fichiers de configuration retiré** : une seule configuration par défaut suffit | 20.10.70, 20.10.75, 20.10.76 |
| A/4 — Retrait d’un réactif utilisé avec avertissement et renoncement | Accepté (« exactement ce que je demandais ») | 20.10.100 |
| A/5 — Traçabilité `ContextualData` en lignes clé / valeur, contenu inconnu conservé | Accepté | 40.10.65, 40.10.67 |
| A/6 — Couleur mélangée par moyenne pondérée et opacité | Accepté ; la règle doit figurer dans l’exigence | 30.10.50 |
| A/6 — Sélection disjointe avec Ctrl | Accepté | 30.10.65 |
| A/6 — Collage refusé s’il sort de la plaque | Accepté | 30.10.85 |
| A/6 — Découpage des étapes d’Annuler | Accepté | 30.10.115 |
| A/6 — Ajustement proportionnel des dépassements du dégradé | Accepté (« très bonne idée ») | 30.10.135 |
| A/6 — Dégradé sur une zone choisie reporté | **Refusé** : à livrer dès la première version, au moins comme « devrait » | 30.10.125 |
| A/7 — Ordre et format du CSV | Accepté | 50.10.35 |

### Autres demandes de la revue

| Demande du client | Exigence V2 |
| --- | --- |
| Raccourcis clavier habituels d’Office | 40.10.160 |
| Enregistrement d’un plan en dépassement après avertissement chiffré (précision de Q4) | 40.10.100 |
| Anciens `.hts` sans configuration refusés avec un message clair (correction de Q16) | 40.10.86 |
| Scénarios chronométrés reproductibles | 60.10.20, 60.10.30 |
| Essai de fermeture couvrant la croix et Alt+F4 | 40.10.30 |

### Réponses aux questions du client

**Longueur et caractères du nom d’un réactif (question posée après 20.10.40).** Nous proposons 1 à 40 caractères, ce qui couvre les noms usuels comme « Chlorure de terbium (III) 10 mM ». Tous les caractères imprimables sont acceptés : lettres accentuées, chiffres, espaces et ponctuation. Les caractères réservés du XML (`<`, `>`, `&`, `"`) sont échappés automatiquement dans le `.hts` et relus à l’identique. Seuls les caractères de contrôle (tabulation, retour à la ligne) et les espaces en début ou en fin de nom sont refusés. La limite de 40 caractères garde le nom lisible dans le panneau de saisie, la légende et la fiche imprimée ; elle peut être relevée si vos noms sont plus longs. Exigence 20.10.45.

**Quantité de chaque réactif à préparer dans chaque bécher (question posée après 50.10.10).** Pour chaque emplacement de la machine, l’application indique le volume total du réactif déposé sur la plaque et le nombre de puits concernés : sous le nom du réactif dans le panneau « Béchers à installer » de la fenêtre principale, dans le récapitulatif, et sur la fiche imprimée dans la case de l’emplacement, à côté du réactif à installer. Exigence 50.10.15. Ce total correspond aux volumes exacts du plan, sans volume mort.

### Retour de l’essai par un opérateur (message du 04.11.2026)

Un opérateur expérimenté a essayé la version de démonstration. Ses remarques ont été traitées ainsi :

| Remarque | Modification |
| --- | --- |
| La saisie des quantités demande trop d’efforts au clavier et à la souris. | Saisie continue au clavier, comme dans Excel : taper un volume sur la plaque ouvre la saisie, Tab ou ↑/↓ changent de réactif, Entrée applique et passe au puits suivant (30.10.35). Une série de puits se saisit sans toucher la souris. |
| L’utilité de l’affichage de la configuration machine n’est pas claire. | Le panneau s’appelle désormais « Béchers à installer » et explique son rôle : il indique où placer chaque réactif sur la machine et quelle quantité préparer pour le plan (50.10.15). |
| La traçabilité est peu claire et demande beaucoup d’étapes ; la formation de l’équipe inquiète. | Une seule fenêtre, qui explique son rôle en une phrase : une ligne par champ (nom et valeur), des suggestions en un clic (Opérateur, Lot…), et plus d’étape d’ajout de ligne pour les champs habituels. Les champs par défaut sont définis une fois et copiés dans chaque nouveau plan, comme les réactifs ; un plan peut les modifier librement. Remplir les valeurs est facultatif (40.10.67). |
| Intérêt des fonctions d’intelligence artificielle. | Planifiée pour la version suivante, avec l’import des anciens fichiers `.PLN` (annexe B). |

Ces modifications seront vérifiées dans les essais chronométrés 60.10.20 et 60.10.30, réalisés par des opérateurs qui découvrent l’application.

### Questions encore ouvertes

1. **Volume mort des béchers.** Faut-il ajouter au total de 50.10.15 une marge fixe ou un pourcentage pour le volume que la machine ne peut pas aspirer ? Si oui, lequel ? Sans réponse, le total reste le volume exact déposé.
2. **Longueur et caractères des noms.** La limite de 40 caractères de 20.10.45 vous convient-elle ? Surtout, le logiciel de pilotage, qui impose le format `.hts`, limite-t-il la longueur des noms (l’ancien PIPETPLAN se limitait à 8 caractères) ou refuse-t-il certains caractères, comme les lettres accentuées ou `&` ? Si oui, la règle de 20.10.45 sera alignée sur cette limite pour que la machine accepte tous les fichiers produits.
3. **Style visuel (ancienne question A/8).** Y a-t-il une charte graphique, une palette ou des préférences de présentation à respecter ? Sans réponse, le style des captures ci-dessus est conservé.

**Réponse du client :**

> &nbsp;
>
> &nbsp;
>
> &nbsp;

## Annexe B — Évolutions prévues pour la version suivante

Ces fonctions seront réalisées dans la prochaine version de l’application. Elles ne font pas partie des exigences ni du test d’acceptation de la première version.

| Évolution | Origine | Planification |
| --- | --- | --- |
| Importer les fichiers binaires `.PLN` de l’ancien PIPETPLAN. | Import souhaité par le client ; voir l’annexe C (Q16). Fichiers de test et description du format déjà fournis. | Prochaine version. |
| Intégrer une fonction d’intelligence artificielle, par exemple proposer un brouillon de plaque à partir d’une consigne en français (« dégradé de TbCl3 de 0 à 100 µL sur la ligne B »). Le brouillon serait présenté en aperçu et appliqué seulement après validation par l’opérateur, avec Annuler. | Le client est ouvert à des fonctions d’IA (Q18) ; intérêt confirmé par le message du 04.11.2026. | Prochaine version. |

Le dégradé sur une zone choisie, d’abord proposé ici, fait partie de la première version à la demande du client (exigence 30.10.125). L’export CSV, l’impression, le récapitulatif des puits et le dégradé sur toute la plaque figurent aussi dans les exigences. L’import et l’export de fichiers de configuration, proposés dans la version 1.0, ont été retirés : le client n’en a pas besoin.

## Annexe C — Questionnaire et réponses du client

Cette annexe reprend les questions posées, les réponses initiales du client et ses compléments aux questions 1, 2, 8 et 15, ainsi que les précisions apportées lors de la revue du 04.11.2026 (Q4, Q9, Q12, Q16). Les commentaires ajoutés ensuite sont indiqués séparément. La question 16 conserve sa formulation initiale ; la clarification sur les fichiers de test figure après la réponse.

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

**Précision du client (revue du 04.11.2026) :**

> Je précise ma réponse 4 : l’enregistrement reste possible, mais l’application doit me prévenir avant, avec le nombre de puits concernés.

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

**Décision de la revue (04.11.2026) :** `machine.config` sert de modèle à la création du plan ; le bouton « Par défaut » de la fenêtre des réactifs permet de charger `machine.config` dans le plan en cours ou d’y enregistrer la configuration du plan, après confirmation (20.10.75, 20.10.76). L’import et l’export de fichiers de configuration ne sont pas nécessaires et ont été retirés.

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

**Précision du client (revue du 04.11.2026) :**

> Après réflexion, pouvoir appliquer le dégradé à une zone choisie, et pas seulement à toute la plaque, nous serait très utile. Nous préparons souvent plusieurs séries sur une même plaque : une ligne de témoins, puis un dégradé sur une partie des puits, puis un autre sur le reste. Je souhaiterais donc l’avoir dès la première version, au moins comme exigence « devrait », si c’est faisable dans le budget prévu.

**Décision :** intégré comme exigence « devrait » 30.10.125, réalisable dans le budget prévu.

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

**Correction du client (revue du 04.11.2026) :**

> Je corrige ma réponse 16 : les anciens .hts sans configuration ne sont pas à ouvrir, ils doivent être refusés avec un message clair. Seul le format .hts actuel, avec sa configuration, est géré.

**Décision :** exigence 40.10.86.

#### Q17

**Question posée :** **Machine :** l’application doit-elle seulement produire un `.hts` pour l’application de pilotage, ou également transmettre le plan directement ? Le sujet décrit la remise du fichier à l’application de pilotage ; la transmission série de 1987 ne doit pas être supposée.

**Réponse initiale du client :**

> 17 – L’application produit seulement le fichier .hts. C’est l’application de pilotage qui le charge : il n’y a plus de liaison directe avec la machine.

#### Q18

**Question posée :** **Priorités de livraison :** quelles fonctions additionnelles ont le plus de valeur si le temps manque : dégradé, récapitulatif, export, impression, déplacement de blocs ?

**Réponse initiale du client :**

> 18 – Ces fonctions sont utiles, mais nous n’avons pas de budget supplémentaire pour elles. C’est à vous de me dire ce qui est faisable dans le budget prévu. Vous pouvez aussi proposer des fonctions qui font appel à l’intelligence artificielle, si elles nous rendent encore plus efficaces.
