# Psycko — règles de travail verrouillées

## 1. Hiérarchie documentaire et cadre

- Notion = source of truth between sessions; if Notion and CLAUDE.md conflict, CLAUDE.md wins (locked); if Notion and code conflict, code wins; update Notion right after each merge.
- `CLAUDE.md` fixe les règles verrouillées pour l’exécution. `ARCHITECTURE.md` décrit les dossiers, noms de fichiers, contrats et événements.
- Ne jamais corriger silencieusement une divergence. Vérifier si elle concerne une règle verrouillée ou le code effectivement livré, puis mettre à jour Notion après le merge.
- Dépôt : https://github.com/HashCtrlShift/Psycko. `v0-legacy` est une archive : ne jamais fusionner ce tag.
- Vocabulaire : Phase = Travail, Talent, Chance ; Étape = plan de développement ; Palier = groupe de tickets.

## 2. Projet, stack et outils

- Psycko est un jeu de cartes compétitif en ligne, lancé en français en France ; plateformes prévues : Android puis PC via Steam. iOS est reporté.
- Unity 6000.3.19f1 LTS, gabarit 2D Universel (URP), C#, Photon Fusion 2.x, PlayFab ; achats via Unity IAP sur Android et système de paiement Steam sur PC.
- Éditeur : VS Code avec C# Dev Kit et extension Unity. Versioning : Git, GitHub et GitHub Desktop.
- Tests : NUnit EditMode et Unity Code Coverage. Simulation : console dotnet `Tools/PsyckoConsole/`, plus application Unity locale. Le Core partagé compile dans Unity et avec dotnet. Projets dotnet verrouillés : Core et Bots en `netstandard2.1`, console en `net10.0`; `LangVersion` 9.0 partout. Le SDK requis est .NET 10. Commande : `dotnet build Tools/PsyckoConsole/PsyckoConsole.csproj`. La console reste à la racine du dépôt sous `Tools/PsyckoConsole/`, jamais sous `Assets/`; les projets lient les mêmes sources, sans copie.
- Outils graphiques : Figma, Inkscape et GIMP. Fichier Figma « Psycko » : `XY8CweX7ldWJPqZ3YAiWqH` (maquettes des écrans de menu ; la table de jeu se règle dans Unity).
- Ne pas changer la version Unity en cours de phase ; l’équipe utilise la même version.
- Les achats ne touchent qu’aux cosmétiques, jamais aux règles. Les PowerCards ne sont pas à vendre : elles se débloquent par l’ELO uniquement.

## 3. Couches, dépendances et frontières

- **Domain** : modèles immuables en C# pur ; aucune dépendance.
- **Rules** : services métier, C# pur, dépend de Domain ; une responsabilité métier par fichier.
- **Interfaces** : contrats Core ↔ Bots ↔ Présentation, appuyés sur les modèles du Core.
- **Core** regroupe Domain, Rules, Interfaces, événements, journaux et services ; aucun `UnityEngine`, Photon ou code de présentation. Il compile seul et la console dotnet partage ses fichiers.
- **Bots** : C# pur, dépend du Core uniquement. `RandomBot` est le seul bot de base et le seul bot de remplacement. Ne pas créer `BasisBot` ni `DiscardBot`.
- **Progression** : assembly C# pur `Psycko.Progression`, dépend du Core, sans dépendance Unity ; dossier créé vide au Palier 0, contenu réalisé au Palier 5.
- **Présentation** : Unity 2D, utilise Core et Bots par leurs contrats. Zéro logique de jeu : afficher l’état du Core, transmettre des intentions et réagir aux événements, sans recalculer de règle.
- Une Assembly Definition par couche (Core, Bots, Presentation, Progression, Tests) ; interdire les dépendances inverses. Le sens général est Présentation → Bots → Core.
- Les dossiers et assemblies Réseau et Serveur dédié ne sont créés qu’au Palier 5. Photon reste une couche externe et le Core ne connaît pas Photon.

### Conventions de code

- Modèles de domaine immuables ; noms explicites ; éviter les classes fourre-tout.
- Une responsabilité métier par fichier. Le découpage des règles suit les familles du GDD et de `ARCHITECTURE.md` (`Setup/`, `Validation/`, `Detection/`, `Phase/`, `Pickup/`, `SpecialCards/`, `Jokers/`, `Trump/`, `PowerCards/`, `Activity/`).
- Chaque service métier a une responsabilité unique ; les Services du Core assemblent les règles au lieu de réimplémenter les effets.
- Les règles et contrats sont en C# pur. Les conventions de formatage communes sont celles du `.editorconfig` partagé.
- Aucun texte de présentation dans le Core : seulement identifiants, données et événements ; la Présentation associe les événements à des clés de texte et animations.
- `GameConfig` immuable décrit les paramètres d’une partie ; `MatchType` distingue Classée, Personnalisée et Entraînement. Le catalogue des configurations classées est `RankedConfigCatalog`.
- Le journal se nomme `Logs/`, pas `Replay/` ; les types prévus sont `GameLog`, `GameLogWriter`, `GameLogReader` et `GameReplayer`.
- Les contrats Core nommés dans l’architecture sont `IGameStateQuery`, `IGameStateCommand`, `ICardPlayabilityChecker`, `IPlayerAgent`, `IRandomSource` et `IGameEventSink`.
- Dans les règles, noms de services et fichiers distincts identifient les responsabilités (par exemple `SevenHandler`, `TwoHandler`, `JackHandler`, `PriestHandler`). Ne pas fusionner les responsabilités dans un service généraliste.
- Les assemblies isolent Core, Bots, Presentation, Progression et Tests ; Unity doit empêcher les références inverses.

## 4. Données de cartes et composition

- Rangs, du plus bas au plus haut : 3, 4, 5, 6, 7, 8, 9, 10, Prêtre, Valet, Cavalier, Dame, Roi, As, 2. Le 2 est le plus haut en ordre normal.
- Deck normal : **64 cartes** = 60 cartes (4 couleurs × 15 rangs) et 4 Jokers : Verre, Noir/Passe, Bombe et Inversion.
- Deck avec Atouts : **80 cartes** = deck normal + 15 Atouts (cinquième couleur, 15 rangs) + Joker Switch.
- Modes : Classique = deck normal ; Atout = deck avec Atouts ; PowerCard = Classique avec une PowerCard par joueur ; Total = Atouts et PowerCards avec les cartes normales.
- PowerCards : une par joueur dans les modes concernés, **hors deck et hors Main**. Zone distincte ; ne pas les compter dans la composition du deck ou de la Main.
- Un coup contient une ou plusieurs cartes de même hauteur : quatre au plus, cinq au plus avec un Atout dans les modes Atout et Total. Un Joker se joue seul, jamais dans un coup multi-cartes.
- La sélection des cartes fixe l’ordre de pose ; la dernière carte posée fait foi pour la contrainte suivante.
- Les couleurs sont cosmétiques, sauf départage du premier joueur. Les Atouts et Jokers ne comptent pas, sauf cas particulier du GDD où aucun joueur n’a de carte normale en Main.
- Les zones d’un joueur sont Main, FaceUp, FaceDown et, seulement en modes PowerCard/Total, une PowerCard personnelle. Une PowerCard n’est ni une carte Normale ni un Atout.
- Les joueurs échangent simultanément des cartes entre Main et leurs propres FaceUp, une pour une ; Main reste privée et FaceUp est visible en temps réel par tous.
- L’ordre couleur pour le premier joueur, à hauteur égale : Pique, Carreau, Trèfle, Cœur. S’il n’existe aucune carte Normale en Main, choisir le plus petit Atout.
- Ne pas inventer de configuration classée : valeurs par défaut, minimums et maximums sont à fixer après les tests de masse. Les parties personnalisées et entraînements acceptent les configurations que `GameConfigValidator` valide.

## 5. Règles de jeu que le Core doit respecter

1. **Ordre d’un tour** : valider sans muter, poser ; reconstruire la Main/transitionner ; résoudre les effets spéciaux et le Don ; repiocher ou transitionner si requis ; vérifier Carré avant Doublon ; enfin rejouer/sauter puis avancer dans le sens courant.
2. **Départ** : après l’échange pré-partie, la plus petite hauteur en Main commence ; à égalité, couleurs Pique > Carreau > Trèfle > Cœur. Atouts et Jokers sont ignorés. Si personne n’a de carte normale en Main, le plus petit Atout décide.
3. **Échange pré-partie** : il se fait à la table, après la distribution, sans changement d’écran. Chaque joueur échange simultanément une carte de sa Main avec une de ses FaceUp ; les échanges conservés à expiration du délai le restent. Le choix d’effet de PowerCard peut être changé à ce moment, selon les déblocages, et devient ensuite fixe.
4. **Jouabilité de base** : pile vide = toute carte jouable ; sinon hauteur ≥ référence. La contrainte peut être modifiée par le Prêtre, l’Inversion, le verrou Atout ou Switch. Si aucune carte valide ne peut être jouée, ramasser la pile ; ramassage volontaire possible même si un coup légal existe.
5. **Travail** : seule la Main est jouable. Après pose ou Don, compléter jusqu’à la taille de Main de la configuration si la pioche le permet. La phase finit lorsque Main et pioche sont vides ; les FaceUp deviennent alors la Main de Talent.
6. **Talent** : les FaceUp deviennent la Main en un bloc ; mêmes règles de jeu que Travail, mais sans pioche. Main vide : passage à Chance.
7. **Chance** : une FaceDown révélée par tour, uniquement quand Main vide. Si elle est jouable, elle est posée et ses effets s’appliquent ; sinon, ramasser la pile et vider la Main obtenue avant toute autre FaceDown. Une FaceDown n’est jamais donnée. Un 7 révélé depuis FaceDown ne déclenche pas de Don.
8. **Fin de joueur** : Finished lorsque Main, FaceUp et FaceDown sont vides ; ignorer ce joueur dans l’ordre du tour. La PowerCard est facultative et ne bloque pas la fin.
9. **7 — Don** : quand applicable, donner une carte choisie de la Main à un adversaire actif choisi ; jamais de FaceDown ni de joueur Finished. Pas de rejeu : le joueur suivant doit respecter la hauteur 7. Résoudre selon les phases et transitions décrites au GDD ; le délai expiré applique le choix par défaut du GDD.
10. **2 — Fermeture** : détruit la pile et son poseur rejoue. Il est interdit de terminer une phase sur un 2, y compris en révélant une FaceDown : ramasser la pile, 2 inclus, et passer le tour, sans destruction ni rejeu.
11. **Valet** : inverse durablement le sens après la pose, avant le Doublon. Plusieurs Valets dans un même coup n’inversent qu’une fois ; les Jokers transparents ne brisent pas la chaîne.
12. **Prêtre** : impose au joueur suivant une hauteur ≤ Prêtre pour un tour. Un Verre transmet cette contrainte ; un Prêtre sur Prêtre maintient la contrainte après le saut. La contrainte disparaît avec la pile.
13. **Joker Verre** : transparent en hauteur et pour Doublon/Carré ; transmet la contrainte active. Aucun effet propre de destruction ou rejeu.
14. **Joker Noir/Passe** : casse les chaînes et réinitialise la contrainte ; le suivant joue librement. Pas de destruction ni rejeu.
15. **Joker Bombe** : détruit la pile sans la ramasser ; son poseur ne rejoue pas, le suivant ouvre une pile libre.
16. **Joker Inversion** : inverse l’ordre des hauteurs pour la pile entière (le 3 devient le plus fort) ; transparent pour la référence, Doublon et Carré. La pile détruite ou ramassée met fin à l’inversion ; une Inversion sur Inversion annule l’inversion.
17. **Joker Switch** : en modes Atout et Total seulement, inverse la contrainte de type Normale/Atout en conservant la dernière hauteur ; transparent pour hauteur et chaînes. Sur pile vide, neutre ; Switch sur Switch ré-inverse la contrainte.
18. **Atouts** : cinquième couleur de 15 rangs, présente en Atout et Total. Verrou applicable au joueur suivant selon le GDD ; Atout-2 seul est jouable sur pile Atout (un 2 normal ne l’est pas). Les règles de hauteur, Prêtre, Jokers et transitions suivent les interactions détaillées au GDD.
19. **Doublon** : cumul de hauteurs identiques sur la pile ; saute le joueur suivant si le seuil est atteint. Désactivé à deux joueurs actifs ou moins. Carré vérifié avant Doublon.
20. **Carré** : quatre cartes ou plus de même hauteur dans la chaîne, incluant Atout et Normale de même hauteur ; Verre, Inversion et Switch peuvent être transparents. Détruit la pile et fait rejouer, sauf si le poseur est Finished ; reste actif à deux joueurs.
21. **PowerCards** : une seule par joueur ; certaines ont effet de pile, les autres sont retirées après effet. Règles/effets selon GDD 10.2 ; choix d’effet via déblocage ELO, définitivement au plus haut ELO atteint en mode PowerCard ou Total. Facultative pour gagner.
22. **Absent/remplacement** : état Absent non affiché aux autres. Un coup légal est joué par `RandomBot`, jamais un simple passage. À reconnexion, le joueur reprend selon les règles de délai du GDD. L’Absent encore absent est classé derrière les joueurs présents, Psycko compris.
23. **Classement et fin** : ordre de sortie des joueurs présents ; un seul Psycko si le dernier joueur non sorti est présent. La partie s’arrête lorsqu’il ne reste que des bots. Si tous sont Absents avant une sortie, partie annulée, sans ELO ni succès.
24. **Plateforme** : Android/PC ne s’affiche jamais aux autres joueurs. L’identifiant de plateforme existe seulement dans l’en-tête du journal et la fiche de partie ; le Core en est ignorant.
25. **Fin d’une partie** : classement des présents selon leur ordre de sortie ; un bot ne prend pas de place. Un joueur Absent reconnecté est classé selon sa sortie comme joueur présent. Un Absent encore absent est classé derrière tous les présents, Psycko inclus ; aucun Psycko si la partie s’arrête parce qu’il ne reste que des bots.
26. **Joker de Verre** : une référence de hauteur sous-jacente et la contrainte active sont transmises ; sur pile vide il ne crée aucune contrainte.
27. **Joker Noir/Passe et Inversion** : Noir ouvre la contrainte au joueur suivant mais n’annule pas l’inversion de rangs en cours ; l’inversion persiste jusqu’à pile vidée.
28. **Atout** : il peut être joué sur pile vide, après un Atout, à hauteur identique de la dernière carte ou sous contrainte Switch. Le verrou ne concerne que le joueur suivant et se réinitialise selon GDD 9.3.
29. **Coup multi-cartes** : mêmes hauteurs obligatoires, Jokers jamais combinés ; lorsqu’il y a un Atout, l’ordre choisi par le joueur fixe précisément la carte supérieure.
30. **Effets et séquence** : le Don du 7 est traité après reconstruction et avant Doublon/Carré. Le Carré est contrôlé avant le Doublon ; la présentation ne choisit pas l’ordre de résolution.

## 6. Déterminisme, événements et données

- Core déterministe : graine fournie et source de hasard injectée pour le mélange uniquement ; aucune lecture d’horloge ni hasard non contrôlé.
- `RulesVersion` est porté par le Core, l’événement « Début de partie » et l’en-tête du journal. La connexion client/hôte/serveur refuse une version incompatible.
- Le Core émet identifiants et événements, jamais de texte d’interface. Aucun texte affiché codé en dur ; Unity Localization et clés de traduction sont utilisées côté Présentation.
- Les événements servent à la Présentation, au journal/rejeu et aux statistiques de console. Ils sont ordonnés ; les versions publiques/privées protègent les cartes privées.
- Journal JSON rejouable : version, configuration, graine, actions, échanges pré-partie, dons, actions de bots, numéro de tour, zone d’origine, causes de ramassage et pioches. CSV produits depuis le journal ou les fiches selon le besoin.
- Réseau extérieur au Core. Entraînement : Core local hors réseau ; personnalisé : appareil de l’hôte ; classé : serveur dédié autoritaire. Les mains privées ne sont transmises qu’à leur propriétaire.
- PlayFab gère comptes, ELO par mode, inventaire et progression. La fonction ELO hébergée calcule et écrit l’ELO ; le client ne fait que lire. Matchmaking classé PlayFab, puis session Photon.
- Les succès sont cumulés selon le compte et les paliers ; les compteurs (par exemple parties classées jouées) sont incrémentés par le serveur en fin de partie classée, puis comparés aux seuils configurés dans PlayFab. Les succès de partie sont évalués à partir des événements et accordés côté serveur en fin de partie classée terminée. Le Core ne porte aucun compteur.
- Les succès ne sont jamais validés par le téléphone et ne sont accordés que si la partie classée va à son terme. Une partie abandonnée ou annulée n’accorde pas de succès.
- Les événements publics/privés et les vues par joueur ne doivent pas révéler les cartes cachées ou les cartes des mains adverses.
- `IRandomSource` est un contrat du Core destiné au mélange ; il n’est pas un contrat de Présentation.
- Le tchat utilise des identifiants d’emojis et phrases préécrites, jamais de texte libre ni de règle dans le Core.
- État Absent, délai expiré, tour joué par RandomBot et reconnexion sont des événements de suivi ; l’état Absent n’est pas montré aux autres.

## 7. Tests et validation

- Palier 1 : compilation du Core dans Unity et `dotnet build`. Aucun test NUnit pendant le développement du Core et des Bots ; consigner les vérifications à effectuer ensuite.
- Palier 2 : console, scénarios manuels/scriptés et simulations de masse. Exécuter un million de parties par mode et par configuration candidate ; rechercher blocages, boucles infinies, coups illégaux et états invalides ; fixer les configurations par les mesures.
- Le ticket de scénarios console P1-T56 est supprimé et son identifiant n’est jamais réutilisé. Dans la liste GDD des cas limites, le numéro 25 est libre ; ne pas réattribuer ce numéro.
- Palier 3 : tests NUnit EditMode du Core et des Bots, après stabilisation par la console. Chaque cas limite actif du GDD doit avoir un test identifié.
- Couverture cible : au moins 90 % sur le Core avec Unity Code Coverage ; seuil en CI. À partir du Palier 3, tests obligatoires et CI verte avant tout merge.
- Invariants de simulation : nombre total de cartes constant, aucune carte en double, un seul joueur courant ; mêmes graines donnent les mêmes résultats.

## 8. Tickets, Git et organisation

- Une fonctionnalité = un ticket = les tests associés = un merge. Chaque ticket porte une responsabilité. Identifiants au format `Px-Ty` ; ajout d’un ticket au numéro suivant du Palier, jamais de renumérotation.
- Ajouter un ✅ devant le titre d’un ticket une fois fusionné. Notion est mis à jour juste après chaque merge.
- Une branche par ticket (`feature/p1-t12-nom-court`), `main` protégée, sans push direct ; Pull Request liée au ticket et relue par l’autre développeur ; merge squash.
- `v0-legacy` reste une archive non fusionnée. Chaque ticket, PR et merge est de portée unique.
- Unity/Git : Visible Meta Files, Force Text, `.meta` versionnés, `.gitignore` Unity, Git LFS pour images/audio/PSD/vidéos, UnityYAMLMerge. Conventions dans `.editorconfig`.
- Une personne par scène ou prefab à la fois ; ne pas renommer/déplacer un asset sans prévenir. Même version Unity pour toute l’équipe.

## 9. Paliers et critères de sortie

- **Palier 0 — Documents et cadre** : dépôt vide compilable dans Unity et dotnet, CI opérationnelle, `CLAUDE.md` et `ARCHITECTURE.md` reflètent le GDD, outils et assemblies en place. Pour P0-T7 : Core/Bots `netstandard2.1`, console `net10.0`, `LangVersion` 9.0, SDK .NET 10.
- **Palier 1 — Core** : toutes les règles en C# pur ; compile sans erreur ni avertissement dans Unity et `dotnet build`.
- **Palier 2 — Bots et Console** : un million de parties par mode sans blocage, boucle infinie ni état invalide ; configurations par défaut choisies.
- **Palier 3 — Tests NUnit** : au moins 90 % de couverture Core, cas limites couverts par test nommé, CI refuse les régressions.
- **Palier 4 — Présentation locale** : **4A** jeu d’entraînement jouable dans l’éditeur Unity dans les quatre modes et relisible depuis journal ; tous tickets sauf P4-T1, P4-T22 et P4-T28. **4B** builds Android et PC jouables, ces trois tickets (1, 22, 28) réalisés après validation du 4A. Ne pas renuméroter.
- **Palier 5 — Réseau et backend** : une partie classée complète entre téléphones réels, ELO mis à jour, reconnexion fonctionnelle ; créer ici les dossiers/assemblies réseau et serveur dédié.
- **Palier 6 — Boutique** : achat de test de bout en bout et cosmétique visible par les autres ; cosmétiques seulement, aucune PowerCard en vente.
- **Palier 7 — Test fermé** : exigences Google Play remplies, aucun bug bloquant, réglages ELO et temps fixés.
- **Palier 8 — Lancement** : jeu public sur Google Play en France, stable sous charge réelle ; Steam ensuite selon la feuille de route.
- **Palier 9 — Après lancement et premiers achats** : premiers achats encaissés et rythme de mise à jour tenu.

## 10. Interdits synthétiques

- Ne pas inverser la priorité documentaire définie en section 1.
- Ne pas inventer une règle, une configuration, un seuil ni une donnée non décidée ; consulter les sources et placer les vrais points ouverts dans « À trancher ».
- Ne pas introduire Unity, Photon, interface ou texte affiché dans le Core ; aucune règle de jeu dans la Présentation.
- Ne jamais exposer les mains privées ni afficher aux autres la plateforme d’un joueur.
- Ne pas calculer/écrire l’ELO depuis le client ; ne pas accorder succès ou déblocages depuis le seul appareil.
- Ne pas vendre/récompenser une PowerCard ; ne pas utiliser `BasisBot` ou `DiscardBot` comme bot de base/remplacement.
- Ne pas fusionner `v0-legacy`, réutiliser P1-T56, renuméroter un ticket ou réattribuer le cas limite 25.

## À TRANCHER

### Configuration et équilibrage
- Configurations classées par mode, pioche minimale et bornes de joueurs, après simulations de masse.
- Paramètres de temps indicatifs, après simulations ; facteur K et pénalités ELO éventuelles des Absents, après bêta.
- Seuils ELO des PowerCards et des Ligues, et nombre de Ligues.
- Plafond de coups, seuil d’alerte et traitement d’une partie qui atteint ce plafond.

### Réseau, données et conformité
- Hébergeur du serveur dédié et responsabilité de création/allocation de session après matchmaking.
- Coût Azure de la fonction ELO hébergée par PlayFab ; comparaison Photon Fusion / Realtime.
- Conformité RGPD des fiches conservées sans limite, pseudos des journaux et effacement/suppression des données au départ d’un compte.
- Durée de conservation du journal après mesure console ; 30 jours, un an si signalé ou anormal, reste à confirmer après mesure.
- Livraison des illustrations téléchargeables des offres limitées.

### Contenu, plateformes et financement
- Récompenses des succès et ajouts ultérieurs à la liste officielle ; le service et le flux d’obtention sont décrits dans la page Succès.
- Liste de départ du tchat, contenus gratuits/débloqués/achetés, délai anti-spam et durée d’affichage.
- Pays de lancement internationaux et vérifications réglementaires.
- Mise en page commune téléphone/PC ; décision d’utiliser Steam Playtest.
- Catalogue de lancement, prix des cosmétiques et contenu exclusif offert aux testeurs.
- Moment et cible des demandes d’aides ; statut juridique, forme de l’investissement, rôles des amis et accord écrit avec l’ami développeur.
