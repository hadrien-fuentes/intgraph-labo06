# Vérification du plan de criblage

Depuis la racine du dépôt, avec le SDK .NET 10.

```sh
dotnet build app/PlateEditor.csproj
dotnet run --project app/Verification/Verification.csproj
```

Les contrôles automatisés couvrent l’aller-retour HTS sur les six supports, les machines à 3, 6 et 9 emplacements, les limites de capacité, le collage, le dégradé, la validation des profils et la migration de la configuration locale. Les essais de compatibilité historique couvrent les volumes en dépassement et la conservation des sections de traçabilité XML. Les contrôles s’appuient sur le catalogue officiel intégré et inspectent le XML des 18 combinaisons.

## Essais sur Windows 11

Essais à exécuter à 1920 × 1080 avec une mise à l’échelle de 125 %. La compilation WPF et les contrôles automatisés peuvent s’exécuter sous Linux. Les six profils officiels permettent l’essai visuel sous Windows dès le premier lancement. L’acceptation des fichiers générés par le logiciel de pilotage se vérifie pendant la recette.

1. Lancer l’application et vérifier que la fenêtre principale s’ouvre directement. Vérifier le menu et la barre d’outils jusqu’à « Imprimer », les quatre repères de la légende et le contrôle du plan. Restaurer la fenêtre, la redimensionner et déplacer le séparateur du panneau.
2. Ouvrir « Nouveau ». Vérifier les six aperçus, les trois choix de machine et le nombre de réactifs par défaut. Configurer une machine à neuf réactifs et ouvrir un plan rempli. Vérifier l’alignement des cartes, la visibilité des volumes et des contrôles, puis essayer l’échange et le retrait d’un réactif déjà utilisé.
3. Dans A1, saisir puis déplacer un curseur. Vérifier la synchronisation du champ, le total et la couleur du mélange. Réduire la fenêtre et faire défiler les neuf réactifs. Le total et « Appliquer » doivent rester visibles. Saisir 200,1 µL ou un texte invalide et vérifier que « Appliquer » est grisé. Cliquer sur A2 et choisir « Continuer la saisie », puis vérifier que les valeurs sont toujours présentes. Corriger le volume et appuyer sur Entrée. Vérifier l’application à A1 et le passage à A2.
4. Tester un rectangle par glisser et au clavier. Essayer le collage d’un puits sur plusieurs destinations, celui d’un bloc, l’annulation et le rétablissement. Vérifier l’indication au survol de « Coller ».
5. Charger un HTS contenant un puits en dépassement. Contrôler l’anneau et le symbole « ! », la composition de ce puits en secteurs et le signalement à l’ouverture. Vérifier que le dépassement est conservé après enregistrement et réouverture.
6. Ouvrir « Dégradé » sur un seul puits, puis sur un rectangle. Vérifier que la zone affichée correspond au calcul, que le résumé annonce les dépassements et qu’Annuler conserve le plan. Appliquer un ajustement et vérifier que les puits concernés totalisent 200,0 µL.
7. Ouvrir le récapitulatif contenant A1, A2 et A10 ainsi que des volumes de 30 et 100 µL. Trier les colonnes dans les deux sens. Double-cliquer sur un puits et vérifier sa sélection sur la plaque. Contrôler l’export CSV et l’aperçu avant impression.
8. Afficher un plan 384, sélectionner et coller un bloc, lancer le dégradé et vérifier l’annulation. Vérifier la lisibilité des en-têtes et des commandes. Zoomer avec + et Ctrl+molette. Vérifier les quatre flèches et Maj+flèche en vue agrandie puis après « Ajuster ». En vue agrandie, le puits sélectionné doit défiler dans la partie visible.
9. Sur le nid d’abeilles et le rotor, sélectionner plusieurs positions, coller un puits sur la sélection, annuler et vérifier les repères sur la fiche imprimée. Vérifier les commandes désactivées à la souris et au clavier.
10. Vérifier la boîte « À propos », l’ouverture et la fermeture des dialogues au clavier et la traçabilité. Chronométrer les scénarios de la V4 et faire ouvrir les fichiers de référence par l’application de pilotage.

Les règles du dégradé suivent les exigences 30.10.125 et 30.10.135. Un seul puits sélectionné propose toute la plaque. Quand le calcul produit un dépassement, l’opérateur peut ajuster les volumes ou annuler.


### Mode Vim

1. Activer le mode dans Affichage. Sur la 384, tester les quatre déplacements, les limites, `gg`, `G` et `:goto P24` en vue ajustée puis zoomée.
2. Sélectionner un rectangle avec `v`, le copier avec `y`, se déplacer et coller avec `p`. Vérifier l’annulation, le rétablissement, la confirmation avant écrasement et le retour au mode Normal.
3. Sur H100 et R72, construire une sélection disjointe avec Espace. Vérifier que déplacer le curseur seul conserve la sélection, puis appliquer une composition commune.
4. Ouvrir la saisie avec `i`. Vérifier la saisie de volumes, Entrée et Échap. Exécuter `:w`, `:q` et `:wq`, y compris une annulation de l’enregistrement. Désactiver le mode et vérifier les raccourcis habituels.
