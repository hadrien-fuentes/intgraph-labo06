ANNEXE D - FORMAT DES FICHIERS

Cette annexe est destinée aux services informatiques qui souhaitent lire les
plans PIPETPLAN depuis d'autres programmes. Les fichiers ne doivent jamais être
modifiés en dehors de PIPETPLAN.

D.1 FICHIERS DE PLAN (.PLN)

Un fichier .PLN occupe exactement 1 152 octets, soit 9 enregistrements de 128
octets. Les nombres sont des entiers de 16 bits, octet de poids faible en
premier (format des entiers du BASIC).

Enregistrement 1 - En-tête

    Octets      Contenu
    0 à 7       Signature : les 8 caractères PIPETPLN
    8           Version, partie entière (1)
    9           Version, partie décimale (2)
    10 à 17     Nom du plan, 8 caractères, complété par des espaces
    18 à 25     Date de la dernière sauvegarde, sous la forme JJ/MM/AA
    26 et 27    Nombre de puits non vides
    28 et 29    Somme de contrôle : total de tous les volumes du plan,
                modulo 65 536
    30 à 127    Réservé (zéros)

Enregistrements 2 à 9 - Lignes A à H (enregistrement 2 = ligne A)

    Octets      Contenu
    0 à 95      12 puits, de la colonne 1 à la colonne 12. Pour chaque puits,
                4 entiers : volumes des godets 1 à 4, en µl
    96 à 127    Réservé (zéros)

Le volume du godet g dans le puits de la colonne c se trouve à l'octet
8 x (c - 1) + 2 x (g - 1) de l'enregistrement de sa ligne.

Chaque volume est compris entre 0 et 250 µl. Le total d'un puits peut dépasser
250 µl si le plan a été obtenu par dégradé (chapitre 9) : ces puits sont
marqués « ! » à l'écran.

Un fichier dont la taille, la signature, le nombre de puits ou la somme de
contrôle est incorrect provoque l'ERREUR 44.

D.2 FICHIER DE CONFIGURATION (PIPETPLN.CFG)

Fichier texte ASCII. Chaque ligne se termine par les caractères CR et LF. La
fin du fichier est marquée par le caractère ^Z (code 26).

    Ligne       Contenu
    1           PIPETPLAN 1.2
    2 à 5       Un godet par ligne, du godet 1 au godet 4

Chaque ligne de godet est écrite en colonnes fixes :

    Colonnes    Contenu
    1           Numéro du godet (1 à 4)
    3 à 10      Nom, 8 caractères, complété par des espaces
    12 à 31     Description, 20 caractères, complétée par des espaces
    33 et 34    Code couleur EGA sur deux chiffres

Un godet non utilisé a un nom et une description vides et le code couleur 00.

Exemple :

    PIPETPLAN 1.2
    1 TBCL3    CHLORURE DE TERBIUM  09
    2 EDTA     ACIDE EDTA 0,1M      12
    3 OPHEN    O-PHENANTHROLINE     14
    4                               00

Codes couleur EGA :

    0  NOIR          4  ROUGE         8  GRIS FONCÉ    12 ROUGE CLAIR
    1  BLEU          5  MAGENTA       9  BLEU CLAIR    13 MAGENTA CLAIR
    2  VERT          6  MARRON        10 VERT CLAIR    14 JAUNE
    3  CYAN          7  GRIS CLAIR    11 CYAN CLAIR    15 BLANC

Le code 0 (NOIR) n'est pas utilisable pour un godet.
